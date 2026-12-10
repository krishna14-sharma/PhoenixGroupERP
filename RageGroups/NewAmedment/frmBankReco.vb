Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Windows.Forms
Imports System.Linq

''' <summary>
''' Bank Reconciliation Statement (BRS) by clearing date.
''' Pick a bank account and the "as on" date; every bank-book entry is listed and you enter the date it
''' cleared in the bank statement (Space = put the bank date, Delete = remove it). The statement shows:
'''   Balance as per books
'''   + cheques issued but not yet presented
'''   - cheques / deposits not yet cleared
'''   +/- entries in the bank not yet in the books
'''   = Balance as per bank
''' Clearing dates are stored in the BankReco table (created automatically the first time). The key is the
''' voucher (type, no., cheque no., amount) - not the row id - so a date stays even if the voucher is re-saved.
''' </summary>
Public Class frmBankReco

    Private _lines As DataTable
    Private _bankTable As DataTable
    Private _bookBalance As Decimal
    Private _loaded As Boolean
    Private _loadedTo As DateTime
    Private _loadedBank As String = ""
    Private _loadedBankName As String = ""
    Private _loadedFrom As DateTime
    ' bank statement lines not found in the books (from the last upload for this bank / period)
    Private _stmtMissing As New List(Of StatementLine)
    ' bank statement line matched to each book row (from the last upload) - printed beside the book entry
    Private _stmtMatch As New Dictionary(Of DataRow, StatementLine)
    Private _stmtUploaded As Boolean
    Private _stmtAll As New List(Of StatementLine)
    Private _tableReady As Boolean

    ''' <summary>Opened from "Upload bank statement" directly: prompt for bank / date, then the upload.</summary>
    Public Property StartUpload As Boolean

    ' print state
    Private _printRows As List(Of String())
    Private _printIndex As Integer
    Private _printPage As Integer

    Public Sub New()
        InitializeComponent()
    End Sub

    ' =====================================================================================
    ' Load
    ' =====================================================================================
    Private Sub frmBankReco_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Text = "Bank Reconciliation  [" & GMod.Cmpname & "]"
        Dim today As DateTime = GMod.ServerNow().Date
        Dim sStart As DateTime = SessionStart()
        dtpTo.Value = If(today > SessionEnd(), SessionEnd(), today)
        dtpFrom.Value = New DateTime(dtpTo.Value.Year, dtpTo.Value.Month, 1)
        If dtpFrom.Value < sStart Then dtpFrom.Value = sStart
        dtpBankDate.Value = dtpTo.Value
        cmbShow.Items.AddRange(New Object() {"Not cleared (pending)", "All entries", "Cleared"})
        cmbShow.SelectedIndex = 0

        Try
            _bankTable = Db.GetTable("select account_code, account_head_name from " & GMod.ACC_HEAD &
                                     " where Group_name='BANK' order by account_head_name")
            cmbBank.DisplayMember = "account_head_name"
            cmbBank.ValueMember = "account_code"
            cmbBank.DataSource = _bankTable
        Catch ex As Exception
            MessageBox.Show("Could not load bank accounts: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

        SetupGrid()
        UpdateSummary()
        lblStatus.Text = "Choose the bank and the 'As on' date, then press Show."
        If StartUpload Then
            lblStatus.Text = "Choose the bank account and the 'As on' date, then press 'Upload bank statement...'."
            btnImport.Focus()
        End If
    End Sub

    Private Function SessionStart() As DateTime
        If GMod.SessionStartDate > DateTime.MinValue Then Return GMod.SessionStartDate.Date
        Dim y As Integer
        If GMod.Session IsNot Nothing AndAlso GMod.Session.Length >= 2 AndAlso Integer.TryParse(GMod.Session.Substring(0, 2), y) Then
            Return New DateTime(2000 + y, 4, 1)
        End If
        Return New DateTime(DateTime.Today.Year, 4, 1)
    End Function

    Private Function SessionEnd() As DateTime
        If GMod.SessionEndDate > DateTime.MinValue Then Return GMod.SessionEndDate.Date
        Return SessionStart().AddYears(1).AddDays(-1)
    End Function

    ''' <summary>"2627" -> "2526" (previous financial year).</summary>
    Private Shared Function PreviousSession() As String
        Dim s As String = If(GMod.Session, "").Trim()
        Dim a, b As Integer
        If s.Length = 4 AndAlso Integer.TryParse(s.Substring(0, 2), a) AndAlso Integer.TryParse(s.Substring(2, 2), b) Then
            Return ((a + 99) Mod 100).ToString("00") & ((b + 99) Mod 100).ToString("00")
        End If
        Return ""
    End Function

    Private Function PreviousVentryTable() As String
        Dim prev As String = PreviousSession()
        Dim cur As String = If(GMod.Session, "").Trim()
        If prev = "" OrElse Not GMod.VENTRY.EndsWith("_" & cur, StringComparison.OrdinalIgnoreCase) Then Return ""
        Return GMod.VENTRY.Substring(0, GMod.VENTRY.Length - cur.Length) & prev
    End Function

    Private Sub EnsureTable()
        If _tableReady Then Return
        Db.Execute("IF OBJECT_ID('dbo.BankReco') IS NULL " &
                   "CREATE TABLE dbo.BankReco(" &
                   " id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY," &
                   " Cmp_id varchar(5) NOT NULL, Session varchar(10) NOT NULL, Bank_code varchar(18) NOT NULL," &
                   " Vou_type varchar(20) NOT NULL, Vou_no varchar(12) NOT NULL, Cheque_no varchar(15) NOT NULL DEFAULT('')," &
                   " dramt numeric(18,2) NOT NULL DEFAULT(0), cramt numeric(18,2) NOT NULL DEFAULT(0)," &
                   " Vou_date datetime NULL, Bank_date datetime NOT NULL, Uname varchar(15) NULL, Updated datetime NOT NULL DEFAULT(getdate()))")
        Db.Execute("IF NOT EXISTS (select 1 from sys.indexes where name='IX_BankReco_Key' and object_id=OBJECT_ID('dbo.BankReco')) " &
                   "CREATE INDEX IX_BankReco_Key ON dbo.BankReco(Cmp_id, Bank_code, Session, Vou_type, Vou_no)")
        Db.Execute("IF OBJECT_ID('dbo.BankStmtLine') IS NULL " &
                   "CREATE TABLE dbo.BankStmtLine(" &
                   " id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY," &
                   " Cmp_id varchar(5) NOT NULL, Bank_code varchar(18) NOT NULL, Txn_date datetime NOT NULL," &
                   " Description varchar(500) NOT NULL DEFAULT(''), Ref_no varchar(60) NOT NULL DEFAULT('')," &
                   " Withdrawal numeric(18,2) NOT NULL DEFAULT(0), Deposit numeric(18,2) NOT NULL DEFAULT(0), Balance numeric(18,2) NULL," &
                   " Seq int NOT NULL DEFAULT(0), Row_no int NOT NULL DEFAULT(0), File_name varchar(260) NULL," &
                   " Uname varchar(15) NULL, Uploaded datetime NOT NULL DEFAULT(getdate()), Batch_id uniqueidentifier NULL)")
        Db.Execute("IF COL_LENGTH('dbo.BankStmtLine','Batch_id') IS NULL ALTER TABLE dbo.BankStmtLine ADD Batch_id uniqueidentifier NULL")
        Db.Execute("IF NOT EXISTS (select 1 from sys.indexes where name='IX_BankStmtLine_Key' and object_id=OBJECT_ID('dbo.BankStmtLine')) " &
                   "CREATE INDEX IX_BankStmtLine_Key ON dbo.BankStmtLine(Cmp_id, Bank_code, Txn_date)")
        _tableReady = True
    End Sub

    ' =====================================================================================
    ' Grid
    ' =====================================================================================
    Private Sub SetupGrid()
        dg.AutoGenerateColumns = False
        dg.Columns.Clear()
        AddCol("Vou_date", "Vou Date", 82, "dd/MM/yyyy", True)
        AddCol("Vou_type", "Type", 70, Nothing, True)
        AddCol("Vou_no", "Vou No", 70, Nothing, True)
        AddCol("Particulars", "Particulars", 220, Nothing, True)
        AddCol("Cheque_no", "Chq No", 80, Nothing, True)
        AddCol("Deposit", "Deposit (Dr)", 105, "#,##0.00", True)
        AddCol("Withdrawal", "Withdrawal (Cr)", 105, "#,##0.00", True)
        AddCol("Bank_date", "Bank Date", 92, "dd/MM/yyyy", False)
        AddCol("Narration", "Narration", 200, Nothing, True)
        dg.Columns("Narration").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        dg.Columns("Deposit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dg.Columns("Withdrawal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dg.Columns("Bank_date").DefaultCellStyle.Font = New Font(dg.Font, FontStyle.Bold)
        dg.Columns("Bank_date").HeaderCell.Style.Font = New Font(dg.Font, FontStyle.Bold)
    End Sub

    Private Sub AddCol(ByVal prop As String, ByVal header As String, ByVal width As Integer, ByVal fmt As String, ByVal ro As Boolean)
        Dim c As New DataGridViewTextBoxColumn() With {.Name = prop, .DataPropertyName = prop, .HeaderText = header, .Width = width, .ReadOnly = ro}
        c.SortMode = DataGridViewColumnSortMode.Automatic
        If fmt IsNot Nothing Then c.DefaultCellStyle.Format = fmt
        dg.Columns.Add(c)
    End Sub

    Private Sub btnLoad_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLoad.Click
        If Not ConfirmDiscard() Then Return
        LoadLines()
    End Sub

    Private Shared _lastBank As String = ""

    Private Sub frmBankReco_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Shown
        If StartUpload Then BeginInvoke(New MethodInvoker(AddressOf StartUploadFlow))
    End Sub

    ''' <summary>Opened from "Upload bank statement" on the menu: ask the bank and date, then go straight to the file.</summary>
    Private Sub StartUploadFlow()
        If _bankTable Is Nothing OrElse _bankTable.Rows.Count = 0 Then Return
        Using dlg As New ThemedForm()
            dlg.Text = "Upload bank statement"
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.MaximizeBox = False : dlg.MinimizeBox = False
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.ClientSize = New Size(470, 150)
            Dim l1 As New Label() With {.Text = "Bank account:", .AutoSize = True, .Location = New Point(16, 22)}
            Dim cb As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Location = New Point(120, 18), .Width = 330}
            cb.DisplayMember = "account_head_name" : cb.ValueMember = "account_code"
            cb.DataSource = _bankTable.Copy()
            Dim l2 As New Label() With {.Text = "As on date:", .AutoSize = True, .Location = New Point(16, 60)}
            Dim dt As New DateTimePicker() With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd/MM/yyyy", .Location = New Point(120, 56), .Width = 120, .Value = dtpTo.Value}
            Dim l3 As New Label() With {.Text = "(the statement's last date)", .AutoSize = True, .Location = New Point(250, 60), .ForeColor = Color.Gray}
            Dim ok As New Button() With {.Text = "Choose &file...", .DialogResult = DialogResult.OK, .Location = New Point(214, 102), .Size = New Size(130, 30)}
            Dim cancel As New Button() With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .Location = New Point(350, 102), .Size = New Size(100, 30)}
            dlg.Controls.AddRange(New Control() {l1, cb, l2, dt, l3, ok, cancel})
            dlg.AcceptButton = ok : dlg.CancelButton = cancel
            AddHandler dlg.Shown, Sub(s, ev)
                                      If _lastBank <> "" Then
                                          Try
                                              cb.SelectedValue = _lastBank
                                          Catch
                                          End Try
                                      End If
                                  End Sub
            If dlg.ShowDialog(Me) <> DialogResult.OK OrElse cb.SelectedValue Is Nothing Then Return
            cmbBank.SelectedValue = cb.SelectedValue
            dtpTo.Value = dt.Value.Date
            If dtpFrom.Value.Date > dtpTo.Value.Date Then dtpFrom.Value = New DateTime(dtpTo.Value.Year, dtpTo.Value.Month, 1)
            dtpBankDate.Value = dtpTo.Value
        End Using
        btnImport.PerformClick()
    End Sub

    Private Function SelectedBankCode() As String
        If cmbBank.SelectedValue Is Nothing Then Return ""
        Return cmbBank.SelectedValue.ToString()
    End Function

    Private Sub LoadLines()
        Dim bank As String = SelectedBankCode()
        If bank = "" Then
            MessageBox.Show("Select the bank account.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If dtpFrom.Value.Date > dtpTo.Value.Date Then
            MessageBox.Show("'From' date is after the 'As on' date.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim fromD As DateTime = dtpFrom.Value.Date, toD As DateTime = dtpTo.Value.Date, toNext As DateTime = toD.AddDays(1)
        Try
            Cursor = Cursors.WaitCursor
            EnsureTable()

            ' balance as per books on the "as on" date (same rule as the General Ledger)
            Dim bb As Object = Db.Scalar(
                "select isnull((select sum(isnull(opening_dr,0) - isnull(opening_cr,0)) from " & GMod.ACC_HEAD & " where account_code=@b),0) + " &
                "isnull((select sum(dramt - cramt) from " & GMod.VENTRY & " where Acc_head_code=@b and vou_date < @toNext " &
                "and vou_type<>'BANKREC' and Pay_mode<>'-' and left(Uname,1)<>'$'),0)",
                Db.P("@b", bank), Db.P("@toNext", toNext))
            _bookBalance = If(bb Is Nothing, 0D, Convert.ToDecimal(bb))

            _lines = Db.GetTable(LinesSql(GMod.VENTRY, False),
                                 Db.P("@b", bank), Db.P("@c", GMod.Cmpid), Db.P("@sess", GMod.Session),
                                 Db.P("@from", fromD), Db.P("@toNext", toNext))

            Dim prevCount As Integer = 0
            If chkPrevYear.Checked Then
                Dim prevTable As String = PreviousVentryTable()
                If prevTable <> "" AndAlso Db.Scalar("select OBJECT_ID(@t)", Db.P("@t", "dbo." & prevTable)) IsNot Nothing Then
                    Dim prev As DataTable = Db.GetTable(LinesSql(prevTable, True),
                                                        Db.P("@b", bank), Db.P("@c", GMod.Cmpid), Db.P("@sess", PreviousSession()),
                                                        Db.P("@from", fromD), Db.P("@toNext", toNext))
                    prevCount = prev.Rows.Count
                    _lines.Merge(prev)
                End If
            End If

            ' working columns
            For Each c As DataColumn In _lines.Columns
                c.ReadOnly = False
            Next
            _lines.Columns.Add("Orig_date", GetType(DateTime))
            _lines.Columns.Add("Pending", GetType(Boolean))
            For Each r As DataRow In _lines.Rows
                r("Orig_date") = r("Bank_date")
                r("Pending") = IsPendingOn(r, toD)
            Next
            _lines.AcceptChanges()
            _lines.DefaultView.Sort = "Vou_date, Vou_type, Vou_no"

            dg.DataSource = _lines
            _loaded = True
            _loadedTo = toD
            _loadedFrom = fromD
            _stmtMissing = New List(Of StatementLine)       ' upload the statement again after a reload
            _stmtMatch = New Dictionary(Of DataRow, StatementLine)
            _stmtUploaded = False
            _stmtAll = New List(Of StatementLine)
            _loadedBank = bank
            _lastBank = bank
            _loadedBankName = cmbBank.Text
            ApplyFilter()
            LoadStatementData(False)
            UpdateSummary()
            Dim pend As Integer = _lines.Rows.Cast(Of DataRow)().Count(Function(r) CBool(r("Pending")))
            lblStatus.Text = _lines.Rows.Count.ToString() & " entries, " & pend.ToString() & " not cleared on " & toD.ToString("dd/MM/yyyy") &
                             If(prevCount > 0, "  (" & prevCount.ToString() & " from last year)", "") &
                             If(_stmtUploaded, "  Bank statement on file for this period", "  No bank statement uploaded for this period") &
                             ".  Space = put bank date,  Delete = remove it,  Ctrl+S = save."
        Catch ex As Exception
            MessageBox.Show("Could not load the bank book: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>
    ''' Bank lines with their clearing date. Current year: entries up to the "as on" date that are in the period
    ''' or still open at its start, plus later entries already cleared by the bank. Previous year: open items only.
    ''' </summary>
    Private Shared Function LinesSql(ByVal ventry As String, ByVal previousYear As Boolean) As String
        Dim period As String
        If previousYear Then
            period = "(r.Bank_date is null or r.Bank_date >= @from)"
        Else
            period = "((v.vou_date < @toNext and (v.vou_date >= @from or r.Bank_date is null or r.Bank_date >= @from)) " &
                     " or (v.vou_date >= @toNext and r.Bank_date < @toNext))"
        End If
        Return "select @sess as Sess, v.Vou_date, v.Vou_type, v.Vou_no, isnull(o.acc,'') as Particulars, " &
               "isnull(v.Cheque_no,'') as Cheque_no, v.dramt as Deposit, v.cramt as Withdrawal, r.Bank_date, " &
               "cast(isnull(v.Narration,'') as varchar(500)) as Narration " &
               "from " & ventry & " v " &
               "outer apply (select top 1 x.Bank_date from BankReco x where x.Cmp_id=@c and x.Session=@sess and x.Bank_code=@b " &
               "  and x.Vou_type=v.Vou_type and x.Vou_no=v.Vou_no and x.Cheque_no=isnull(v.Cheque_no,'') and x.dramt=v.dramt and x.cramt=v.cramt) r " &
               "left join (select y.Vou_type, y.Vou_no, " &
               "  case when count(distinct y.Acc_head) > 1 then max(y.Acc_head) + ' etc.' else max(y.Acc_head) end as acc " &
               "  from " & ventry & " y where y.Acc_head_code<>@b and exists (select 1 from " & ventry & " z where z.Acc_head_code=@b " &
               "  and z.Vou_type=y.Vou_type and z.Vou_no=y.Vou_no) group by y.Vou_type, y.Vou_no) o " &
               "  on o.Vou_type=v.Vou_type and o.Vou_no=v.Vou_no " &
               "where v.Acc_head_code=@b and v.vou_type<>'BANKREC' and v.Pay_mode<>'-' and left(v.Uname,1)<>'$' " &
               "and (v.dramt<>0 or v.cramt<>0) and " & period
    End Function

    Private Shared Function IsPendingOn(ByVal r As DataRow, ByVal asOn As DateTime) As Boolean
        If IsDBNull(r("Bank_date")) Then Return True
        Return CDate(r("Bank_date")).Date > asOn
    End Function

    Private Sub cmbShow_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbShow.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        ApplyFilter()
    End Sub

    ''' <summary>Filter is on the status at load time, so a row you just cleared stays on screen until you reload.</summary>
    Private Sub ApplyFilter()
        If _lines Is Nothing Then Return
        Dim parts As New List(Of String)
        If cmbShow.SelectedIndex = 0 Then parts.Add("Pending = true")
        If cmbShow.SelectedIndex = 2 Then parts.Add("Pending = false")
        Dim s As String = txtSearch.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
        If s <> "" Then
            parts.Add("(Particulars like '%" & s & "%' or Cheque_no like '%" & s & "%' or Vou_no like '%" & s & "%' or Narration like '%" & s &
                      "%' or Convert(Deposit, 'System.String') like '%" & s & "%' or Convert(Withdrawal, 'System.String') like '%" & s & "%')")
        End If
        _lines.DefaultView.RowFilter = String.Join(" and ", parts.ToArray())
    End Sub

    ' ------------------------------ editing bank dates ----------------------------------

    Private Sub dg_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles dg.KeyDown
        If dg.IsCurrentCellInEditMode Then Return
        If e.KeyCode = Keys.Space Then
            SetBankDate(dtpBankDate.Value.Date)
            e.Handled = True : e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Delete Then
            SetBankDate(Nothing)
            e.Handled = True : e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub dg_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dg.CellDoubleClick
        If e.RowIndex < 0 OrElse dg.Columns(e.ColumnIndex).Name = "Bank_date" Then Return
        Dim drv As DataRowView = TryCast(dg.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If drv Is Nothing Then Return
        ' double-click toggles: no date -> bank date; date -> none
        drv.Row("Bank_date") = If(IsDBNull(drv.Row("Bank_date")), CObj(dtpBankDate.Value.Date), DBNull.Value)
        AfterEdit()
    End Sub

    Private Sub btnSetDate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSetDate.Click
        SetBankDate(dtpBankDate.Value.Date)
    End Sub

    Private Sub btnClearDate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClearDate.Click
        SetBankDate(Nothing)
    End Sub

    Private Sub SetBankDate(ByVal d As DateTime?)
        If _lines Is Nothing Then Return
        Dim rows As New HashSet(Of Integer)
        For Each c As DataGridViewCell In dg.SelectedCells
            rows.Add(c.RowIndex)
        Next
        For Each r As DataGridViewRow In dg.SelectedRows
            rows.Add(r.Index)
        Next
        If rows.Count = 0 AndAlso dg.CurrentRow IsNot Nothing Then rows.Add(dg.CurrentRow.Index)
        For Each i As Integer In rows
            Dim drv As DataRowView = TryCast(dg.Rows(i).DataBoundItem, DataRowView)
            If drv Is Nothing Then Continue For
            drv.Row("Bank_date") = If(d.HasValue, CObj(d.Value), DBNull.Value)
        Next
        ' move to the next row so you can tick through the list with the Space bar
        If rows.Count = 1 AndAlso dg.CurrentRow IsNot Nothing AndAlso dg.CurrentRow.Index < dg.Rows.Count - 1 Then
            dg.CurrentCell = dg(dg.CurrentCell.ColumnIndex, dg.CurrentRow.Index + 1)
        End If
        AfterEdit()
    End Sub

    ''' <summary>Typed dates: 25/11/2026, 25.11.26, 251126, 25-11 (current year)...; blank removes the date.</summary>
    Private Sub dg_CellParsing(ByVal sender As Object, ByVal e As DataGridViewCellParsingEventArgs) Handles dg.CellParsing
        If dg.Columns(e.ColumnIndex).Name <> "Bank_date" Then Return
        Dim s As String = If(e.Value, "").ToString().Trim()
        If s = "" Then
            e.Value = DBNull.Value : e.ParsingApplied = True : Return
        End If
        Dim d As DateTime
        Dim fmts As String() = {"dd/MM/yyyy", "d/M/yyyy", "dd/MM/yy", "d/M/yy", "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy", "dd-MM-yyyy", "d-M-yyyy", "dd-MM-yy", "ddMMyyyy", "ddMMyy"}
        If DateTime.TryParseExact(s, fmts, Global.System.Globalization.CultureInfo.InvariantCulture, Global.System.Globalization.DateTimeStyles.None, d) Then
            e.Value = d.Date : e.ParsingApplied = True : Return
        End If
        Dim dm As String() = {"dd/MM", "d/M", "dd.MM", "d.M", "dd-MM", "d-M"}
        If DateTime.TryParseExact(s, dm, Global.System.Globalization.CultureInfo.InvariantCulture, Global.System.Globalization.DateTimeStyles.None, d) Then
            ' no year typed: the year that falls inside the financial year
            Dim fy As DateTime = SessionStart()
            Dim c As New DateTime(fy.Year, d.Month, Math.Min(d.Day, DateTime.DaysInMonth(fy.Year, d.Month)))
            If c < fy Then c = c.AddYears(1)
            e.Value = c : e.ParsingApplied = True : Return
        End If
        If DateTime.TryParse(s, d) Then
            e.Value = d.Date : e.ParsingApplied = True
        End If
    End Sub

    Private Sub dg_DataError(ByVal sender As Object, ByVal e As DataGridViewDataErrorEventArgs) Handles dg.DataError
        lblStatus.Text = "Not a date - type it like 25/11/2026 (or leave blank)."
        e.Cancel = True
    End Sub

    Private Sub dg_CellEndEdit(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dg.CellEndEdit
        AfterEdit()
    End Sub

    Private Sub AfterEdit()
        dg.Invalidate()
        UpdateSummary()
    End Sub

    ''' <summary>Cleared rows green, changed rows yellow, bank date before the voucher date in orange.</summary>
    Private Sub dg_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs) Handles dg.CellFormatting
        If e.RowIndex < 0 OrElse e.RowIndex >= dg.Rows.Count Then Return
        Dim drv As DataRowView = TryCast(dg.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If drv Is Nothing Then Return
        Dim r As DataRow = drv.Row
        Dim bd As Object = r("Bank_date")
        If Changed(r) Then
            e.CellStyle.BackColor = Color.FromArgb(255, 244, 200)
        ElseIf Not IsDBNull(bd) AndAlso CDate(bd).Date <= _loadedTo Then
            e.CellStyle.BackColor = Color.FromArgb(226, 244, 230)
        End If
        If dg.Columns(e.ColumnIndex).Name = "Bank_date" AndAlso Not IsDBNull(bd) AndAlso CDate(bd).Date < CDate(r("Vou_date")).Date Then
            e.CellStyle.ForeColor = Color.DarkOrange
        End If
        If dg.Columns(e.ColumnIndex).Name = "Vou_date" AndAlso CStr(r("Sess")) <> GMod.Session Then
            e.CellStyle.ForeColor = Color.SteelBlue          ' last year's entry
        End If
    End Sub

    Private Shared Function Changed(ByVal r As DataRow) As Boolean
        Dim a As Object = r("Bank_date"), b As Object = r("Orig_date")
        If IsDBNull(a) AndAlso IsDBNull(b) Then Return False
        If IsDBNull(a) OrElse IsDBNull(b) Then Return True
        Return CDate(a).Date <> CDate(b).Date
    End Function

    Private Function ChangedRows() As List(Of DataRow)
        If _lines Is Nothing Then Return New List(Of DataRow)
        Return _lines.Rows.Cast(Of DataRow)().Where(Function(r) Changed(r)).ToList()
    End Function

    ''' <summary>First-time setup: mark everything up to a date as cleared on its own voucher date.</summary>
    Private Sub btnMarkOld_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnMarkOld.Click
        If _lines Is Nothing Then
            MessageBox.Show("Press Show first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim upTo As DateTime = dtpBankDate.Value.Date
        Dim n As Integer = _lines.Rows.Cast(Of DataRow)().Count(Function(r) IsDBNull(r("Bank_date")) AndAlso CDate(r("Vou_date")).Date <= upTo)
        If n = 0 Then
            MessageBox.Show("No open entries up to " & upTo.ToString("dd/MM/yyyy") & ".", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show("Starting reconciliation for the first time?" & Environment.NewLine & Environment.NewLine &
                           "This marks " & n.ToString() & " open entries dated up to " & upTo.ToString("dd/MM/yyyy") &
                           " (the 'Bank date' box) as cleared on their own voucher date." & Environment.NewLine &
                           "Then remove the date from the few cheques that were still pending on that day and press Save.",
                           Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) <> DialogResult.OK Then Return
        For Each r As DataRow In _lines.Rows
            If IsDBNull(r("Bank_date")) AndAlso CDate(r("Vou_date")).Date <= upTo Then r("Bank_date") = CDate(r("Vou_date")).Date
        Next
        AfterEdit()
    End Sub

    ' =====================================================================================
    ' Upload bank statement
    ' =====================================================================================
    Private Sub btnImport_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnImport.Click
        If _lines Is Nothing OrElse _loadedBank <> SelectedBankCode() OrElse _loadedTo <> dtpTo.Value.Date Then
            If Not ConfirmDiscard() Then Return
            LoadLines()
            If _lines Is Nothing Then Return
        End If
        If cmbShow.SelectedIndex = 0 Then cmbShow.SelectedIndex = 1 ' show everything so the new dates are visible
        Using dlg As New frmBankStmtImport(_lines, _loadedTo, _loadedBankName)
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim n As Integer = 0
            For Each kv As KeyValuePair(Of DataRow, DateTime) In dlg.Matches
                kv.Key("Bank_date") = kv.Value.Date
                n += 1
            Next
            Dim all As List(Of StatementLine) = dlg.MatchedLines.Concat(dlg.NotInBooks).ToList()
            Dim saved As Integer = 0, skipped As Integer = 0
            Try
                Cursor = Cursors.WaitCursor
                SaveStatementLines(all, dlg.txtFile.Text, saved, skipped)
            Catch ex As Exception
                MessageBox.Show("The bank dates were filled, but the statement lines could not be saved: " & ex.Message,
                                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                Cursor = Cursors.Default
            End Try
            LoadStatementData(True)
            AfterEdit()
            lblStatus.Text = n.ToString() & " bank date(s) filled - check and press Save.  Statement: " & saved.ToString() & " line(s) saved" &
                             If(skipped > 0, ", " & skipped.ToString() & " already saved earlier", "") & "." &
                             If(_stmtMissing.Count > 0, "  " & _stmtMissing.Count.ToString() & " bank line(s) not in the books - enter those vouchers.", "")
        End Using
    End Sub

    ''' <summary>
    ''' Keeps the uploaded statement in BankStmtLine. A line already saved (same bank, date, description, ref,
    ''' amounts and balance) is not saved again, so the same or an overlapping statement can be uploaded any time.
    ''' </summary>
    Private Sub SaveStatementLines(ByVal lines As List(Of StatementLine), ByVal fileName As String, ByRef saved As Integer, ByRef skipped As Integer)
        EnsureTable()
        If lines.Count = 0 Then Return
        ' chronological order inside the file (statements come newest-first or oldest-first)
        Dim byRow = lines.OrderBy(Function(l) l.RowNo).ToList()
        Dim ascending As Boolean = byRow.First().TxnDate <= byRow.Last().TxnDate
        Dim seqOf As New Dictionary(Of StatementLine, Integer)
        For i As Integer = 0 To byRow.Count - 1
            seqOf(byRow(i)) = If(ascending, i + 1, byRow.Count - i)
        Next
        Dim occurrence As New Dictionary(Of String, Integer)
        Dim batch As Guid = Guid.NewGuid()
        Dim fname As String = Global.System.IO.Path.GetFileName(If(fileName, ""))
        If fname.Length > 260 Then fname = fname.Substring(0, 260)
        Using conn As New SqlConnection(GMod.Connstr)
            conn.Open()
            Using tx As SqlTransaction = conn.BeginTransaction()
                For Each l As StatementLine In byRow
                    Dim desc As String = Cut(l.Description, 500), refNo As String = Cut(l.ChequeNo, 60)
                    Dim key As String = l.TxnDate.ToString("yyyyMMdd") & "|" & desc & "|" & refNo & "|" & l.Withdrawal.ToString() & "|" &
                                        l.Deposit.ToString() & "|" & If(l.HasBalance, l.Balance.ToString(), "-")
                    Dim nth As Integer = 0
                    occurrence.TryGetValue(key, nth)
                    nth += 1
                    occurrence(key) = nth
                    Using cmd As New SqlCommand(
                        "IF (select count(*) from BankStmtLine where Cmp_id=@c and Bank_code=@b and Txn_date=@d and Description=@ds and Ref_no=@rf " &
                        "    and Withdrawal=@w and Deposit=@dp and isnull(Balance, -0.01)=isnull(@bl, -0.01)) < @nth " &
                        "BEGIN insert into BankStmtLine(Cmp_id, Bank_code, Txn_date, Description, Ref_no, Withdrawal, Deposit, Balance, Seq, Row_no, File_name, Uname, Batch_id) " &
                        "values(@c, @b, @d, @ds, @rf, @w, @dp, @bl, @sq, @rn, @fn, @u, @bt); select 1 END ELSE select 0", conn, tx)
                        cmd.Parameters.AddWithValue("@c", GMod.Cmpid)
                        cmd.Parameters.AddWithValue("@b", _loadedBank)
                        cmd.Parameters.AddWithValue("@d", l.TxnDate.Date)
                        cmd.Parameters.AddWithValue("@ds", desc)
                        cmd.Parameters.AddWithValue("@rf", refNo)
                        cmd.Parameters.AddWithValue("@w", l.Withdrawal)
                        cmd.Parameters.AddWithValue("@dp", l.Deposit)
                        cmd.Parameters.AddWithValue("@bl", If(l.HasBalance, CObj(l.Balance), DBNull.Value))
                        cmd.Parameters.AddWithValue("@nth", nth)
                        cmd.Parameters.AddWithValue("@sq", seqOf(l))
                        cmd.Parameters.AddWithValue("@rn", l.RowNo)
                        cmd.Parameters.AddWithValue("@fn", fname)
                        cmd.Parameters.AddWithValue("@u", Left15(GMod.username))
                        cmd.Parameters.AddWithValue("@bt", batch)
                        If Convert.ToInt32(cmd.ExecuteScalar()) = 1 Then saved += 1 Else skipped += 1
                    End Using
                Next
                tx.Commit()
            End Using
        End Using
    End Sub

    Private Shared Function Cut(ByVal s As String, ByVal n As Integer) As String
        s = If(s, "").Trim()
        Return If(s.Length > n, s.Substring(0, n), s)
    End Function

    ''' <summary>
    ''' Reads the saved statement for the loaded bank and period and matches it to the bank book: gives the bank
    ''' line for each entry (printed under orange entries), the bank lines not in the books, and the statement
    ''' balance on the "as on" date.
    ''' </summary>
    Private Sub LoadStatementData(ByVal fillBalance As Boolean)
        _stmtAll = New List(Of StatementLine)
        _stmtMissing = New List(Of StatementLine)
        _stmtMatch = New Dictionary(Of DataRow, StatementLine)
        _stmtUploaded = False
        If _lines Is Nothing OrElse _loadedBank = "" Then Return
        Try
            Dim lo As DateTime = _loadedFrom
            For Each r As DataRow In _lines.Rows
                If Not IsDBNull(r("Bank_date")) AndAlso CDate(r("Bank_date")).Date < lo Then lo = CDate(r("Bank_date")).Date
            Next
            Dim t As DataTable = Db.GetTable(
                "IF OBJECT_ID('dbo.BankStmtLine') IS NOT NULL " &
                "select Txn_date, Description, Ref_no, Withdrawal, Deposit, Balance, Seq, Row_no from BankStmtLine " &
                "where Cmp_id=@c and Bank_code=@b and Txn_date >= @lo and Txn_date < @toNext order by Txn_date, Uploaded, Seq",
                Db.P("@c", GMod.Cmpid), Db.P("@b", _loadedBank), Db.P("@lo", lo), Db.P("@toNext", _loadedTo.AddDays(1)))
            Dim i As Integer = 0
            For Each r As DataRow In t.Rows
                i += 1
                _stmtAll.Add(New StatementLine() With {
                    .RowNo = i, .TxnDate = CDate(r("Txn_date")).Date, .Description = r("Description").ToString(), .ChequeNo = r("Ref_no").ToString(),
                    .Withdrawal = ToDec(r("Withdrawal")), .Deposit = ToDec(r("Deposit")),
                    .HasBalance = Not IsDBNull(r("Balance")), .Balance = ToDec(r("Balance"))})
            Next
        Catch ex As Exception
            lblStatus.Text = "Saved bank statement could not be read: " & ex.Message
            Return
        End Try

        Dim period = _stmtAll.Where(Function(l) l.TxnDate >= _loadedFrom AndAlso l.TxnDate <= _loadedTo).ToList()
        If period.Count = 0 Then Return
        _stmtUploaded = True
        BankStatementReader.Match(period, _lines)
        For Each l As StatementLine In period
            If l.BookRow Is Nothing Then
                _stmtMissing.Add(l)
            Else
                _stmtMatch(l.BookRow) = l
            End If
        Next
        If fillBalance OrElse txtStatement.Text.Trim() = "" Then
            Dim lastBal = _stmtAll.Where(Function(l) l.HasBalance).LastOrDefault()     ' list is in date / statement order
            If lastBal IsNot Nothing Then txtStatement.Text = lastBal.Balance.ToString("0.00")
        End If
    End Sub


    ' =====================================================================================
    ' Remove an uploaded bank statement
    ' =====================================================================================
    ' One upload = one Batch_id; statements saved before Batch_id existed are grouped by file, user and minute.
    Private Shared Function BatchExpr(ByVal a As String) As String
        Return "isnull(cast(" & a & ".Batch_id as varchar(36)), isnull(" & a & ".File_name,'') + '|' + isnull(" & a & ".Uname,'') + '|' + convert(varchar(16), " & a & ".Uploaded, 120))"
    End Function

    Private Sub btnRemoveStmt_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRemoveStmt.Click
        Dim bank As String = SelectedBankCode()
        If bank = "" Then Return
        Dim batches As DataTable
        Try
            EnsureTable()
            batches = Db.GetTable(
                "select " & BatchExpr("s") & " as BatchKey, max(isnull(s.File_name,'')) as [File], min(s.Uploaded) as [Uploaded On], " &
                "max(isnull(s.Uname,'')) as [By], min(s.Txn_date) as [From], max(s.Txn_date) as [To], count(*) as [Lines] " &
                "from BankStmtLine s where s.Cmp_id=@c and s.Bank_code=@b group by " & BatchExpr("s") & " order by min(s.Uploaded) desc",
                Db.P("@c", GMod.Cmpid), Db.P("@b", bank))
        Catch ex As Exception
            MessageBox.Show("Could not read the uploaded statements: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        If batches.Rows.Count = 0 Then
            MessageBox.Show("No bank statement has been uploaded for " & cmbBank.Text & ".", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using dlg As New ThemedForm()
            dlg.Text = "Remove uploaded bank statement - " & cmbBank.Text
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.ClientSize = New Size(820, 420)
            dlg.MinimizeBox = False
            Dim lbl As New Label() With {.Text = "Select the upload(s) to remove:", .AutoSize = True, .Location = New Point(12, 12)}
            Dim grid As New DataGridView() With {
                .Location = New Point(12, 36), .Size = New Size(796, 290), .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
                .ReadOnly = True, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .MultiSelect = True,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .DataSource = batches}
            Dim chk As New CheckBox() With {.Text = "Also remove the bank dates in my books that came from these lines (same date and amount)",
                                            .AutoSize = True, .Location = New Point(12, 338), .Anchor = AnchorStyles.Left Or AnchorStyles.Bottom}
            Dim ok As New Button() With {.Text = "&Remove selected", .Size = New Size(150, 30), .Location = New Point(546, 376),
                                         .Anchor = AnchorStyles.Right Or AnchorStyles.Bottom}
            Dim cancel As New Button() With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .Size = New Size(100, 30), .Location = New Point(708, 376),
                                             .Anchor = AnchorStyles.Right Or AnchorStyles.Bottom}
            dlg.Controls.AddRange(New Control() {lbl, grid, chk, ok, cancel})
            dlg.CancelButton = cancel
            AddHandler grid.DataBindingComplete, Sub(s, ev)
                                                     If grid.Columns.Contains("BatchKey") Then grid.Columns("BatchKey").Visible = False
                                                     For Each c As String In New String() {"From", "To"}
                                                         If grid.Columns.Contains(c) Then grid.Columns(c).DefaultCellStyle.Format = "dd/MM/yyyy"
                                                     Next
                                                     If grid.Columns.Contains("Uploaded On") Then grid.Columns("Uploaded On").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
                                                 End Sub
            AddHandler ok.Click, Sub(s, ev)
                                     If grid.SelectedRows.Count = 0 Then Return
                                     Dim n As Integer = grid.SelectedRows.Cast(Of DataGridViewRow)().Sum(Function(r) CInt(DirectCast(r.DataBoundItem, DataRowView)("Lines")))
                                     If MessageBox.Show("Remove " & grid.SelectedRows.Count.ToString() & " upload(s), " & n.ToString() & " statement line(s)?" &
                                                        If(chk.Checked, Environment.NewLine & "The matching bank dates in your books will be removed too.", ""),
                                                        dlg.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                                         dlg.DialogResult = DialogResult.OK
                                     End If
                                 End Sub
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim keys As List(Of String) = grid.SelectedRows.Cast(Of DataGridViewRow)() _
                                              .Select(Function(r) CStr(DirectCast(r.DataBoundItem, DataRowView)("BatchKey"))).ToList()
            If Not ConfirmDiscard() Then Return
            Dim linesGone As Integer = 0, datesGone As Integer = 0
            Try
                Cursor = Cursors.WaitCursor
                Using conn As New SqlConnection(GMod.Connstr)
                    conn.Open()
                    Using tx As SqlTransaction = conn.BeginTransaction()
                        For Each k As String In keys
                            If chk.Checked Then
                                Using cmd As New SqlCommand(
                                    "delete r from BankReco r where r.Cmp_id=@c and r.Bank_code=@b and exists (select 1 from BankStmtLine s " &
                                    "where s.Cmp_id=@c and s.Bank_code=@b and " & BatchExpr("s") & "=@k and s.Txn_date=r.Bank_date " &
                                    "and s.Deposit=r.dramt and s.Withdrawal=r.cramt)", conn, tx)
                                    cmd.Parameters.AddWithValue("@c", GMod.Cmpid) : cmd.Parameters.AddWithValue("@b", bank) : cmd.Parameters.AddWithValue("@k", k)
                                    datesGone += cmd.ExecuteNonQuery()
                                End Using
                            End If
                            Using cmd As New SqlCommand("delete s from BankStmtLine s where s.Cmp_id=@c and s.Bank_code=@b and " & BatchExpr("s") & "=@k", conn, tx)
                                cmd.Parameters.AddWithValue("@c", GMod.Cmpid) : cmd.Parameters.AddWithValue("@b", bank) : cmd.Parameters.AddWithValue("@k", k)
                                linesGone += cmd.ExecuteNonQuery()
                            End Using
                        Next
                        tx.Commit()
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Could not remove: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Finally
                Cursor = Cursors.Default
            End Try
            txtStatement.Text = ""
            If _lines IsNot Nothing AndAlso _loadedBank = bank Then LoadLines()
            lblStatus.Text = "Removed " & linesGone.ToString() & " statement line(s)" &
                             If(chk.Checked, " and " & datesGone.ToString() & " bank date(s)", "") & "."
        End Using
    End Sub

    ' =====================================================================================
    ' Summary
    ' =====================================================================================
    Private Structure Summary
        Public Books As Decimal
        Public Unpresented As Decimal       ' issued (Cr in books) not yet debited by bank -> add
        Public Uncleared As Decimal         ' deposited (Dr in books) not yet credited by bank -> less
        Public BankOnlyIn As Decimal        ' in bank by the date, entered in books later: deposits
        Public BankOnlyOut As Decimal       ' ... withdrawals
        Public StmtIn As Decimal            ' credited by bank, not in books at all (from the uploaded statement)
        Public StmtOut As Decimal           ' debited by bank, not in books (charges, interest...)
        Public ReadOnly Property Bank As Decimal
            Get
                Return Books + Unpresented - Uncleared + BankOnlyIn - BankOnlyOut + StmtIn - StmtOut
            End Get
        End Property
    End Structure

    Private Function Compute() As Summary
        Dim s As New Summary With {.Books = _bookBalance}
        If _lines Is Nothing Then Return s
        For Each r As DataRow In _lines.Rows
            Dim vd As DateTime = CDate(r("Vou_date")).Date
            Dim dep As Decimal = ToDec(r("Deposit")), wd As Decimal = ToDec(r("Withdrawal"))
            Dim bd As Object = r("Bank_date")
            Dim clearedByAsOn As Boolean = Not IsDBNull(bd) AndAlso CDate(bd).Date <= _loadedTo
            If vd <= _loadedTo Then
                If Not clearedByAsOn Then
                    s.Unpresented += wd
                    s.Uncleared += dep
                End If
            ElseIf clearedByAsOn Then
                s.BankOnlyIn += dep
                s.BankOnlyOut += wd
            End If
        Next
        For Each l As StatementLine In _stmtMissing
            s.StmtIn += l.Deposit
            s.StmtOut += l.Withdrawal
        Next
        Return s
    End Function

    Private Sub UpdateSummary()
        Dim s As Summary = Compute()
        lblBooks.Text = DrCr(s.Books)
        lblUnpresented.Text = Money(s.Unpresented)
        lblUncleared.Text = Money(s.Uncleared)
        lblBankOnly.Text = Money(s.BankOnlyIn - s.BankOnlyOut + s.StmtIn - s.StmtOut)
        lblBank.Text = DrCr(s.Bank)
        Dim stmt As Decimal
        If _loaded AndAlso Decimal.TryParse(txtStatement.Text.Replace(",", ""), stmt) Then
            Dim diff As Decimal = stmt - s.Bank
            lblDiff.Text = If(diff = 0, "Matched", Money(Math.Abs(diff)) & If(diff > 0, "  (statement higher)", "  (statement lower)"))
            lblDiff.ForeColor = If(diff = 0, Color.SeaGreen, Color.Firebrick)
        Else
            lblDiff.Text = "-"
            lblDiff.ForeColor = lblBank.ForeColor
        End If
        Dim n As Integer = ChangedRows().Count
        btnSave.Text = If(n > 0, "&Save (" & n.ToString() & ")", "&Save")
    End Sub

    Private Sub txtStatement_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtStatement.TextChanged
        UpdateSummary()
    End Sub

    Private Shared Function Money(ByVal d As Decimal) As String
        Return d.ToString("#,##0.00")
    End Function

    ''' <summary>Bank account balance: Dr = money in the bank, Cr = overdraft.</summary>
    Private Shared Function DrCr(ByVal d As Decimal) As String
        Return Money(Math.Abs(d)) & If(d >= 0, " Dr", " Cr")
    End Function

    ' =====================================================================================
    ' Save
    ' =====================================================================================
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSave.Click
        SaveChanges()
    End Sub

    Private Function SaveChanges() As Boolean
        dg.EndEdit()
        Dim rows As List(Of DataRow) = ChangedRows()
        If rows.Count = 0 Then
            lblStatus.Text = "Nothing to save."
            Return True
        End If
        Try
            Cursor = Cursors.WaitCursor
            EnsureTable()
            Using conn As New SqlConnection(GMod.Connstr)
                conn.Open()
                Using tx As SqlTransaction = conn.BeginTransaction()
                    For Each r As DataRow In rows
                        Dim keyWhere As String = " where Cmp_id=@c and Session=@s and Bank_code=@b and Vou_type=@t and Vou_no=@v and Cheque_no=@q and dramt=@dr and cramt=@cr"
                        Using cmd As New SqlCommand("delete from BankReco" & keyWhere, conn, tx)
                            AddKey(cmd, r)
                            cmd.ExecuteNonQuery()
                        End Using
                        If Not IsDBNull(r("Bank_date")) Then
                            Using cmd As New SqlCommand("insert into BankReco(Cmp_id, Session, Bank_code, Vou_type, Vou_no, Cheque_no, dramt, cramt, Vou_date, Bank_date, Uname) " &
                                                        "values(@c, @s, @b, @t, @v, @q, @dr, @cr, @vd, @bd, @u)", conn, tx)
                                AddKey(cmd, r)
                                cmd.Parameters.AddWithValue("@vd", CDate(r("Vou_date")))
                                cmd.Parameters.AddWithValue("@bd", CDate(r("Bank_date")).Date)
                                cmd.Parameters.AddWithValue("@u", Left15(GMod.username))
                                cmd.ExecuteNonQuery()
                            End Using
                        End If
                    Next
                    tx.Commit()
                End Using
            End Using
            For Each r As DataRow In rows
                r("Orig_date") = r("Bank_date")
            Next
            _lines.AcceptChanges()
            AfterEdit()
            lblStatus.Text = "Saved " & rows.Count.ToString() & " bank date(s)."
            Return True
        Catch ex As Exception
            MessageBox.Show("Could not save: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Finally
            Cursor = Cursors.Default
        End Try
    End Function

    Private Sub AddKey(ByVal cmd As SqlCommand, ByVal r As DataRow)
        cmd.Parameters.AddWithValue("@c", GMod.Cmpid)
        cmd.Parameters.AddWithValue("@s", CStr(r("Sess")))
        cmd.Parameters.AddWithValue("@b", _loadedBank)
        cmd.Parameters.AddWithValue("@t", CStr(r("Vou_type")))
        cmd.Parameters.AddWithValue("@v", CStr(r("Vou_no")))
        cmd.Parameters.AddWithValue("@q", CStr(r("Cheque_no")))
        cmd.Parameters.AddWithValue("@dr", ToDec(r("Deposit")))
        cmd.Parameters.AddWithValue("@cr", ToDec(r("Withdrawal")))
    End Sub

    Private Shared Function Left15(ByVal s As String) As String
        s = If(s, "")
        Return If(s.Length > 15, s.Substring(0, 15), s)
    End Function

    Private Function ConfirmDiscard() As Boolean
        Dim n As Integer = ChangedRows().Count
        If n = 0 Then Return True
        Select Case MessageBox.Show(n.ToString() & " bank date(s) not saved. Save them now?", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
            Case DialogResult.Yes : Return SaveChanges()
            Case DialogResult.No : Return True
            Case Else : Return False
        End Select
    End Function

    Private Sub frmBankReco_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles Me.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.S Then
            SaveChanges()
            e.Handled = True : e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub frmBankReco_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        If Not ConfirmDiscard() Then e.Cancel = True
    End Sub

    Private Sub btnClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    ' =====================================================================================
    ' Print the statement
    ' =====================================================================================
    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrint.Click
        If _lines Is Nothing Then
            MessageBox.Show("Press Show first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using doc As New PrintDocument()
            doc.DocumentName = "Bank Reconciliation " & _loadedBankName
            AddHandler doc.BeginPrint, AddressOf Doc_BeginPrint
            AddHandler doc.PrintPage, AddressOf Doc_PrintPage
            Using dlg As New PrintPreviewDialog()
                dlg.Document = doc
                dlg.WindowState = FormWindowState.Maximized
                dlg.ShowDialog(Me)
            End Using
        End Using
    End Sub

    ''' <summary>Rows: {kind, c1..c5}. kind: H heading, S summary line, T total line, D detail, G group caption.</summary>
    Private Function BuildPrintRows() As List(Of String())
        Dim s As Summary = Compute()
        Dim list As New List(Of String())
        Dim ordered = _lines.Rows.Cast(Of DataRow)().OrderBy(Function(r) CDate(r("Vou_date"))).ThenBy(Function(r) CStr(r("Vou_no"))).ToList()
        Dim pendingOn = Function(r As DataRow) IsDBNull(r("Bank_date")) OrElse CDate(r("Bank_date")).Date > _loadedTo
        Dim unpresented = ordered.Where(Function(r) CDate(r("Vou_date")).Date <= _loadedTo AndAlso pendingOn(r) AndAlso ToDec(r("Withdrawal")) <> 0).ToList()
        Dim uncleared = ordered.Where(Function(r) CDate(r("Vou_date")).Date <= _loadedTo AndAlso pendingOn(r) AndAlso ToDec(r("Deposit")) <> 0).ToList()
        Dim later = ordered.Where(Function(r) CDate(r("Vou_date")).Date > _loadedTo AndAlso Not pendingOn(r)).ToList()
        Dim stmtIn = _stmtMissing.Where(Function(l) l.Deposit > 0).OrderBy(Function(l) l.TxnDate).ToList()
        Dim stmtOut = _stmtMissing.Where(Function(l) l.Withdrawal > 0).OrderBy(Function(l) l.TxnDate).ToList()
        Dim cnt = Function(n As Integer) If(n = 0, "", "  (" & n.ToString() & ")")

        list.Add({"S", "Balance as per Books on " & _loadedTo.ToString("dd/MM/yyyy"), "", "", "", DrCr(s.Books)})
        list.Add({"S", "Add : Cheques issued but not presented in bank" & cnt(unpresented.Count), "", "", "", Money(s.Unpresented)})
        list.Add({"S", "Less : Cheques / amounts deposited, not yet credited by bank" & cnt(uncleared.Count), "", "", "", Money(s.Uncleared)})
        If _stmtMissing.Count > 0 OrElse s.StmtIn <> 0 Then
            list.Add({"S", "Add : Credited by bank, not entered in books" & cnt(stmtIn.Count), "", "", "", Money(s.StmtIn)})
        End If
        If _stmtMissing.Count > 0 OrElse s.StmtOut <> 0 Then
            list.Add({"S", "Less : Debited by bank (charges / interest), not entered in books" & cnt(stmtOut.Count), "", "", "", Money(s.StmtOut)})
        End If
        If s.BankOnlyIn <> 0 OrElse s.BankOnlyOut <> 0 Then
            list.Add({"S", "Add / (Less) : In bank by this date, entered in books later" & cnt(later.Count), "", "", "", Money(s.BankOnlyIn - s.BankOnlyOut)})
        End If
        list.Add({"T", "Balance as per Bank", "", "", "", DrCr(s.Bank)})
        Dim stmt As Decimal
        If Decimal.TryParse(txtStatement.Text.Replace(",", ""), stmt) Then
            list.Add({"S", "Balance as per Bank Statement", "", "", "", DrCr(stmt)})
            list.Add({"T", "Difference", "", "", "", If(stmt = s.Bank, "NIL", Money(stmt - s.Bank))})
        End If
        If Not _stmtUploaded Then
            list.Add({"N", "Bank statement not uploaded for this date - charges / interest / direct credits are not included.", "", "", "", ""})
        End If

        AddGroup(list, "1. Cheques issued but not presented in bank (missing in bank statement)", unpresented, "Withdrawal")
        AddGroup(list, "2. Cheques / amounts deposited, not yet credited by bank", uncleared, "Deposit")
        AddStmtGroup(list, "3. Credited by bank, not entered in books (to be accounted)", stmtIn, False)
        AddStmtGroup(list, "4. Debited by bank, not entered in books (to be accounted)", stmtOut, True)
        AddGroup(list, "5. In bank by this date, entered in books later", later, Nothing)

        ' for checking: bank date earlier than the voucher date (orange on screen) - not part of the totals.
        ' Each entry as per my books, with the bank statement line printed below it.
        Dim early = ordered.Where(Function(r) Not IsDBNull(r("Bank_date")) AndAlso CDate(r("Bank_date")).Date < CDate(r("Vou_date")).Date).ToList()
        If early.Count > 0 Then
            list.Add({"G", "6. To check: bank date earlier than voucher date (" & early.Count.ToString() & ") - for information, already in the figures above", "", "", "", ""})
            list.Add({"H", "Date", "My books / Bank", "Particulars / Bank description", "Chq / Ref", "Amount"})
            For Each r As DataRow In early
                Dim chq As String = CStr(r("Cheque_no")).Trim()
                Dim amt As Decimal = ToDec(r("Deposit")) - ToDec(r("Withdrawal"))
                Dim bd As DateTime = CDate(r("Bank_date")).Date
                list.Add({"D1", CDate(r("Vou_date")).ToString("dd/MM/yyyy"), "Books " & CStr(r("Vou_no")),
                          CStr(r("Particulars")), If(chq = "-", "", chq), Money(amt)})
                Dim sl As StatementLine = FindStatementLine(r, bd, amt)
                If sl IsNot Nothing Then
                    list.Add({"D2", sl.TxnDate.ToString("dd/MM/yyyy"), "Bank stmt",
                              sl.Description, sl.ChequeNo, Money(sl.Deposit - sl.Withdrawal)})
                Else
                    list.Add({"D2", bd.ToString("dd/MM/yyyy"), "Bank stmt",
                              If(_stmtUploaded, "(no line of this amount on this date in the uploaded statement)", "(upload the statement to see the bank's entry)"), "", ""})
                End If
            Next
        End If
        Return list
    End Function

    ''' <summary>Statement line for a book row: the one it was matched to, else same date / amount / direction.</summary>
    Private Function FindStatementLine(ByVal r As DataRow, ByVal bankDate As DateTime, ByVal amt As Decimal) As StatementLine
        Dim sl As StatementLine = Nothing
        If _stmtMatch.TryGetValue(r, sl) AndAlso sl.TxnDate = bankDate Then Return sl
        Return _stmtAll.Where(Function(l) l.TxnDate = bankDate AndAlso (l.Deposit - l.Withdrawal) = amt) _
                       .OrderBy(Function(l) If(l.BookRow Is r, 0, 1)).FirstOrDefault()
    End Function

    Private Shared Sub AddStmtGroup(ByVal list As List(Of String()), ByVal caption As String, ByVal lines As List(Of StatementLine), ByVal debit As Boolean)
        If lines.Count = 0 Then Return
        list.Add({"G", caption, "", "", "", ""})
        list.Add({"H", "Bank Date", "Sl No", "Description", "Chq / Ref", "Amount"})
        Dim tot As Decimal = 0
        For Each l As StatementLine In lines
            Dim amt As Decimal = If(debit, l.Withdrawal, l.Deposit)
            tot += amt
            list.Add({"D", l.TxnDate.ToString("dd/MM/yyyy"), l.RowNo.ToString(), l.Description, l.ChequeNo, Money(amt)})
        Next
        list.Add({"T", "Total (" & lines.Count.ToString() & ")", "", "", "", Money(tot)})
    End Sub

    Private Shared Sub AddGroup(ByVal list As List(Of String()), ByVal caption As String, ByVal rows As IEnumerable(Of DataRow), ByVal amtCol As String)
        Dim arr = rows.ToList()
        If arr.Count = 0 Then Return
        list.Add({"G", caption, "", "", "", ""})
        list.Add({"H", "Date", "Voucher", "Particulars", "Chq No", "Amount"})
        Dim tot As Decimal = 0
        For Each r As DataRow In arr
            Dim amt As Decimal = If(amtCol Is Nothing, ToDec(r("Deposit")) - ToDec(r("Withdrawal")), ToDec(r(amtCol)))
            tot += amt
            list.Add({"D", CDate(r("Vou_date")).ToString("dd/MM/yyyy"), CStr(r("Vou_type")) & " " & CStr(r("Vou_no")), CStr(r("Particulars")),
                      CStr(r("Cheque_no")), Money(amt)})
        Next
        list.Add({"T", "Total (" & arr.Count.ToString() & ")", "", "", "", Money(tot)})
    End Sub

    Private Sub Doc_BeginPrint(ByVal sender As Object, ByVal e As PrintEventArgs)
        _printRows = BuildPrintRows()
        _printIndex = 0
        _printPage = 0
    End Sub

    Private Sub Doc_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim m As Rectangle = e.MarginBounds
        _printPage += 1
        Using fTitle As New Font("Arial", 13, FontStyle.Bold), fSub As New Font("Arial", 9.5F),
              f As New Font("Arial", 9), fB As New Font("Arial", 9, FontStyle.Bold),
              pen As New Pen(Color.Black, 1), light As New Pen(Color.Silver, 1)
            Dim y As Single = m.Top
            Dim center As New StringFormat() With {.Alignment = StringAlignment.Center}
            If _printPage = 1 Then
                g.DrawString(GMod.Cmpname, fTitle, Brushes.Black, New RectangleF(m.Left, y, m.Width, 24), center) : y += 24
                g.DrawString("Bank Reconciliation Statement", fB, Brushes.Black, New RectangleF(m.Left, y, m.Width, 18), center) : y += 18
                g.DrawString(_loadedBankName & "   as on " & _loadedTo.ToString("dd/MM/yyyy"), fSub, Brushes.Black, New RectangleF(m.Left, y, m.Width, 18), center) : y += 28
            Else
                g.DrawString("Bank Reconciliation - " & _loadedBankName & " as on " & _loadedTo.ToString("dd/MM/yyyy") & "  (contd.)", fSub, Brushes.Black, m.Left, y) : y += 24
            End If

            ' column layout: date | voucher | particulars | chq | amount
            Dim xs As Single() = {m.Left, m.Left + 80, m.Left + 205, m.Right - 205, m.Right - 115, m.Right}
            Dim right As New StringFormat() With {.Alignment = StringAlignment.Far}
            Dim clip As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
            Dim lineH As Single = f.GetHeight(g) + 5

            While _printIndex < _printRows.Count
                Dim row As String() = _printRows(_printIndex)
                Dim need As Single = If(row(0) = "G", lineH * 3, If(row(0) = "D1", lineH * 2, lineH))
                If y + need > m.Bottom Then
                    e.HasMorePages = True
                    g.DrawString("Page " & _printPage.ToString(), f, Brushes.Gray, m.Right - 60, m.Bottom + 10)
                    Return
                End If
                Select Case row(0)
                    Case "S", "T"
                        Dim ft As Font = If(row(0) = "T", fB, f)
                        g.DrawString(row(1), ft, Brushes.Black, New RectangleF(xs(0), y, xs(4) - xs(0), lineH), clip)
                        g.DrawString(row(5), ft, Brushes.Black, New RectangleF(xs(4) - 60, y, xs(5) - xs(4) + 60, lineH), right)
                        If row(0) = "T" Then g.DrawLine(pen, xs(4) - 40, y - 1, xs(5), y - 1)
                        y += lineH + If(row(0) = "T", 4, 0)
                    Case "D1", "D2"
                        ' book entry (D1) with its bank statement line below (D2)
                        Using fi As New Font("Arial", 9, If(row(0) = "D2", FontStyle.Italic, FontStyle.Regular))
                            Dim br As Brush = If(row(0) = "D2", Brushes.DimGray, Brushes.Black)
                            For c As Integer = 1 To 5
                                g.DrawString(row(c), fi, br, New RectangleF(xs(c - 1), y, xs(c) - xs(c - 1) - 4, lineH), If(c = 5, right, clip))
                            Next
                        End Using
                        y += lineH
                        If row(0) = "D2" Then g.DrawLine(light, xs(0), y - 1, xs(5), y - 1)
                    Case "N"
                        y += 4
                        g.DrawString(row(1), f, Brushes.DimGray, New RectangleF(xs(0), y, xs(5) - xs(0), lineH), clip)
                        y += lineH
                    Case "G"
                        y += 8
                        g.DrawString(row(1), fB, Brushes.Black, xs(0), y)
                        y += lineH
                    Case "H"
                        For c As Integer = 1 To 5
                            g.DrawString(row(c), fB, Brushes.Black, New RectangleF(xs(c - 1), y, xs(c) - xs(c - 1) - 4, lineH), If(c = 5, right, clip))
                        Next
                        y += lineH
                        g.DrawLine(pen, xs(0), y - 2, xs(5), y - 2)
                    Case Else
                        For c As Integer = 1 To 5
                            g.DrawString(row(c), f, Brushes.Black, New RectangleF(xs(c - 1), y, xs(c) - xs(c - 1) - 4, lineH), If(c = 5, right, clip))
                        Next
                        y += lineH
                        g.DrawLine(light, xs(0), y - 2, xs(5), y - 2)
                End Select
                _printIndex += 1
            End While
            g.DrawString("Page " & _printPage.ToString(), f, Brushes.Gray, m.Right - 60, m.Bottom + 10)
            e.HasMorePages = False
        End Using
    End Sub

    Private Shared Function ToDec(ByVal o As Object) As Decimal
        If o Is Nothing OrElse IsDBNull(o) Then Return 0
        Dim d As Decimal
        Decimal.TryParse(o.ToString(), d)
        Return d
    End Function

End Class
