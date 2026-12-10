Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Linq

''' <summary>
''' General Ledger without Crystal Reports. Same options as the old General Ledger (frmRepGeneralLedger):
''' Party / Internal Party / Customer / General, area and area-wise, group / sub group / "on group", account by name or
''' code, date from / to, with opening, Show, Print, DOS Print, Reset, and "Select" for many ledgers with
''' Print ALL, Export (PDF per ledger into the Ledger folder) and DOS Print ALL (with the starting page number).
''' The same entries as before: vou_type &lt;&gt; 'BANKREC', Pay_mode &lt;&gt; '-', Uname not starting with '$', no nil lines.
''' Extras: running balance on screen, search, double-click a line to see the voucher (and open another account from it),
''' Back, export of the ledger to PDF or Excel (CSV), printing with brought / carried forward and "Page x of n".
''' </summary>
Public Class frmLedgerNew

    Private _loading As Boolean
    Private _accTable As DataTable
    Private _prefixes As Dictionary(Of String, String)
    Private _current As LedgerData
    Private _grid As DataTable
    Private ReadOnly _history As New Stack(Of String())
    Private ReadOnly _checked As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private _suppressCheck As Boolean

    Private Class AccItem
        Public Code As String = ""
        Public Name As String = ""
        Public Overrides Function ToString() As String
            Return Code & "   " & Name
        End Function
    End Class

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>Same name as the old form's type box, so "t.GroupBox1.Visible = False" keeps working.</summary>
    Friend ReadOnly Property GroupBox1 As Control
        Get
            Return pnlType
        End Get
    End Property

    ''' <summary>Opens straight at an account (for other screens).</summary>
    Public Sub OpenAccount(ByVal code As String, ByVal name As String, ByVal fromD As DateTime, ByVal toD As DateTime)
        _pendingCode = code : _pendingName = name : _pendingFrom = fromD : _pendingTo = toD
    End Sub
    Private _pendingCode As String, _pendingName As String, _pendingFrom As DateTime, _pendingTo As DateTime

    ' =====================================================================================
    ' Load
    ' =====================================================================================
    Private Sub frmLedgerNew_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        _loading = True
        Try
            Text = "General Ledger  [" & GMod.Cmpname & "]  " & GMod.Session
            Dim sStart As DateTime = SessionStart(), sEnd As DateTime = SessionEnd()
            For Each d As DateTimePicker In New DateTimePicker() {dtpFrom, dtpTo}
                d.MinDate = DateTimePicker.MinimumDateTime : d.MaxDate = DateTimePicker.MaximumDateTime
                d.MinDate = sStart : d.MaxDate = sEnd
            Next
            dtpFrom.Value = sStart
            Dim today As DateTime = Now.Date
            Try
                today = GMod.ServerNow().Date
            Catch
            End Try
            dtpTo.Value = If(today > sEnd, sEnd, If(today < sStart, sStart, today))

            _prefixes = LedgerSource.LoadPrefixes()

            Try
                Dim areas As DataTable = Db.GetTable("select prefix, Areaname from Area order by Areaname")
                cmbAreaName.DisplayMember = "Areaname" : cmbAreaName.ValueMember = "prefix"
                cmbAreaCode.DisplayMember = "prefix" : cmbAreaCode.ValueMember = "prefix"
                cmbAreaName.DataSource = areas
                cmbAreaCode.DataSource = areas
                For i As Integer = 0 To areas.Rows.Count - 1
                    If areas.Rows(i)("prefix").ToString().Trim().ToUpperInvariant() = "JB" Then cmbAreaCode.SelectedIndex = i : Exit For
                Next
            Catch
                chkArea.Enabled = False
            End Try

            If GMod.role = "LIMITED" Then
                rdParty.Enabled = False : rdInternal.Enabled = False : rdGeneral.Enabled = False
                rdCustomer.Checked = True
            End If
            pnlSelect.Visible = False
            chkShowBalance.Checked = ReadSetting("ShowBalance", "1") <> "0"
            cmbPaper.Items.AddRange(New Object() {"Legal  8.5 x 14 in", "FS / Folio  8.5 x 13 in", "A4"})
            Dim pp As Integer
            If Not Integer.TryParse(ReadSetting("Paper", "0"), pp) OrElse pp < 0 OrElse pp > 2 Then pp = 0
            cmbPaper.SelectedIndex = pp
        Catch ex As Exception
            MessageBox.Show("Could not load the lists: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            _loading = False
        End Try
        TypeChanged()
        ClearLedger()
        lblTotals.Text = "Choose the account and press Show (F5).   Double-click a line to see the voucher.   Tick ""Select many"" to print several ledgers."
    End Sub

    Private Sub frmLedgerNew_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Shown
        If String.IsNullOrEmpty(_pendingCode) Then
            cmbAccName.Focus()
            Return
        End If
        Try
            If _pendingFrom >= dtpFrom.MinDate AndAlso _pendingFrom <= dtpFrom.MaxDate Then dtpFrom.Value = _pendingFrom
            If _pendingTo >= dtpTo.MinDate AndAlso _pendingTo <= dtpTo.MaxDate Then dtpTo.Value = _pendingTo
        Catch
        End Try
        ShowLedger(_pendingCode, _pendingName)
    End Sub

    Private Function SessionStart() As DateTime
        If GMod.SessionStartDate > DateTime.MinValue Then Return GMod.SessionStartDate.Date
        Dim y As Integer
        If GMod.Session IsNot Nothing AndAlso GMod.Session.Length >= 2 AndAlso Integer.TryParse(GMod.Session.Substring(0, 2), y) Then Return New DateTime(2000 + y, 4, 1)
        Return New DateTime(DateTime.Today.Year, 4, 1)
    End Function

    Private Function SessionEnd() As DateTime
        If GMod.SessionEndDate > DateTime.MinValue Then Return GMod.SessionEndDate.Date
        Return SessionStart().AddYears(1).AddDays(-1)
    End Function

    ' =====================================================================================
    ' Type / group / sub group / area -> account list (same rules as the old form)
    ' =====================================================================================
    Private ReadOnly Property FixedGroup As String
        Get
            If rdParty.Checked Then Return "PARTY"
            If rdInternal.Checked Then Return "INTERNAL PARTY"
            If rdCustomer.Checked Then Return "CUSTOMER"
            Return Nothing
        End Get
    End Property

    Private ReadOnly Property AreaFilterOn As Boolean
        Get
            Return rdCustomer.Checked OrElse chkArea.Checked
        End Get
    End Property

    Private Sub Type_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles rdParty.CheckedChanged, rdInternal.CheckedChanged, rdCustomer.CheckedChanged, rdGeneral.CheckedChanged
        If _loading OrElse Not DirectCast(sender, RadioButton).Checked Then Return
        TypeChanged()
    End Sub

    Private Sub TypeChanged()
        _loading = True
        Try
            Dim fixedGrp As String = FixedGroup
            Dim prev As String = If(cmbGroup.SelectedItem Is Nothing, "", cmbGroup.SelectedItem.ToString())
            cmbGroup.BeginUpdate()
            cmbGroup.Items.Clear()
            If fixedGrp IsNot Nothing Then
                cmbGroup.Items.Add(fixedGrp)
                cmbGroup.SelectedIndex = 0
                cmbGroup.Enabled = False
            Else
                Dim sql As String
                If GMod.staff1 = 1 AndAlso GMod.role = "VIEWER LEVEL-1" Then
                    sql = "select distinct group_name from " & GMod.ACC_HEAD & " where group_name not in ('') order by group_name"
                Else
                    sql = "select distinct group_name from " & GMod.ACC_HEAD & " where group_name not in (select GroupNameConcealed from GroupNameConcealed where Cmp_id=@c) " &
                          "and group_name not in ('PARTY','CUSTOMER','INTERNAL PARTY') order by group_name"
                End If
                Try
                    For Each r As DataRow In Db.GetTable(sql, Db.P("@c", GMod.Cmpid)).Rows
                        Dim g As String = r(0).ToString().Trim()
                        If g <> "" Then cmbGroup.Items.Add(g)
                    Next
                Catch ex As Exception
                    MessageBox.Show("Could not load groups: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
                cmbGroup.Enabled = True
                Dim i As Integer = cmbGroup.Items.IndexOf(prev)
                If cmbGroup.Items.Count > 0 Then cmbGroup.SelectedIndex = If(i >= 0, i, 0)
            End If
            cmbGroup.EndUpdate()
            cmbAreaName.Enabled = AreaFilterOn : cmbAreaCode.Enabled = AreaFilterOn
            FillSubGroups()
        Finally
            _loading = False
        End Try
        RefreshAccounts()
    End Sub

    Private Sub FillSubGroups()
        Dim was As Boolean = _loading
        _loading = True
        Try
            cmbSubGroup.BeginUpdate()
            cmbSubGroup.Items.Clear()
            cmbSubGroup.Items.Add("(All)")
            If Not chkOnGroup.Checked AndAlso cmbGroup.Text <> "" Then
                Try
                    For Each r As DataRow In Db.GetTable("select distinct sub_group_name from " & GMod.ACC_HEAD &
                                                         " where group_name=@g and isnull(sub_group_name,'')<>'' order by sub_group_name",
                                                         Db.P("@g", cmbGroup.Text)).Rows
                        cmbSubGroup.Items.Add(r(0).ToString().Trim())
                    Next
                Catch
                End Try
            End If
            cmbSubGroup.SelectedIndex = 0
            cmbSubGroup.EndUpdate()
            cmbSubGroup.Enabled = cmbSubGroup.Items.Count > 1
        Finally
            _loading = was
        End Try
    End Sub

    Private Sub cmbGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbGroup.SelectedIndexChanged
        If _loading Then Return
        FillSubGroups()
        RefreshAccounts()
    End Sub

    Private Sub Filter_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles cmbSubGroup.SelectedIndexChanged, cmbAreaName.SelectedIndexChanged
        If _loading Then Return
        If sender Is cmbAreaName AndAlso Not AreaFilterOn Then Return
        RefreshAccounts()
    End Sub

    Private Sub chkOnGroup_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkOnGroup.CheckedChanged
        If _loading Then Return
        FillSubGroups()
        RefreshAccounts()
    End Sub

    Private Sub chkArea_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkArea.CheckedChanged
        cmbAreaName.Enabled = AreaFilterOn : cmbAreaCode.Enabled = AreaFilterOn
        If _loading Then Return
        RefreshAccounts()
    End Sub

    Private Sub RefreshAccounts()
        Dim sql As String = "select account_code, account_head_name from " & GMod.ACC_HEAD & " where cmp_id=@c and group_name=@g"
        Dim ps As New List(Of Global.System.Data.SqlClient.SqlParameter) From {Db.P("@c", GMod.Cmpid), Db.P("@g", If(FixedGroup, cmbGroup.Text))}
        If Not chkOnGroup.Checked AndAlso cmbSubGroup.SelectedIndex > 0 Then
            sql &= " and sub_group_name=@s" : ps.Add(Db.P("@s", cmbSubGroup.Text))
        End If
        If AreaFilterOn Then
            sql &= " and Area_code=@ar" : ps.Add(Db.P("@ar", If(cmbAreaCode.SelectedValue, CObj(cmbAreaCode.Text)).ToString()))
        End If
        sql &= " order by account_code"
        Dim keepCode As String = cmbAccCode.Text
        Try
            _accTable = Db.GetTable(sql, ps.ToArray())
        Catch ex As Exception
            MessageBox.Show("Could not load the accounts: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            _accTable = New DataTable()
            _accTable.Columns.Add("account_code") : _accTable.Columns.Add("account_head_name")
        End Try
        Dim was As Boolean = _loading
        _loading = True
        Try
            cmbAccName.DataSource = Nothing : cmbAccCode.DataSource = Nothing
            cmbAccName.DisplayMember = "account_head_name" : cmbAccName.ValueMember = "account_code"
            cmbAccCode.DisplayMember = "account_code" : cmbAccCode.ValueMember = "account_code"
            ' both combos on the same table -> they move together
            cmbAccName.DataSource = _accTable
            cmbAccCode.DataSource = _accTable
            Dim i As Integer = FindAccount(keepCode)
            If i >= 0 Then cmbAccCode.SelectedIndex = i
        Finally
            _loading = was
        End Try
        _checked.RemoveWhere(Function(c) FindAccount(c) < 0)
        RebuildSelList()
    End Sub

    Private Function FindAccount(ByVal code As String) As Integer
        If _accTable Is Nothing OrElse String.IsNullOrEmpty(code) Then Return -1
        For i As Integer = 0 To _accTable.Rows.Count - 1
            If String.Equals(_accTable.Rows(i)("account_code").ToString().Trim(), code.Trim(), StringComparison.OrdinalIgnoreCase) Then Return i
        Next
        Return -1
    End Function

    ''' <summary>The account chosen in the combos (code typed or picked), as {code, name}; Nothing if not found.</summary>
    Private Function ChosenAccount() As String()
        Dim code As String = cmbAccCode.Text.Trim()
        Dim i As Integer = FindAccount(code)
        If i < 0 AndAlso cmbAccName.SelectedIndex >= 0 AndAlso cmbAccName.Text.Trim() <> "" Then
            For j As Integer = 0 To _accTable.Rows.Count - 1
                If String.Equals(_accTable.Rows(j)("account_head_name").ToString().Trim(), cmbAccName.Text.Trim(), StringComparison.OrdinalIgnoreCase) Then i = j : Exit For
            Next
        End If
        If i >= 0 Then Return New String() {_accTable.Rows(i)("account_code").ToString().Trim(), _accTable.Rows(i)("account_head_name").ToString().Trim()}
        If code = "" Then Return Nothing
        ' a code typed that is not in the current list: look it up
        Try
            Dim nm As Object = Db.Scalar("select top 1 account_head_name from " & GMod.ACC_HEAD & " where account_code=@a", Db.P("@a", code))
            If nm IsNot Nothing AndAlso Not IsDBNull(nm) Then Return New String() {code, nm.ToString().Trim()}
        Catch
        End Try
        Return Nothing
    End Function

    ' =====================================================================================
    ' Show (screen)
    ' =====================================================================================
    Private Sub btnShow_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnShow.Click
        Dim acc As String() = ChosenAccount()
        If acc Is Nothing Then
            MessageBox.Show("Invalid A/c Head. Choose the account from the list.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbAccName.Focus()
            Return
        End If
        _history.Clear()
        ShowLedger(acc(0), acc(1))
    End Sub

    Private Function ReadLedger(ByVal code As String, ByVal name As String) As LedgerData
        If dtpTo.Value.Date < dtpFrom.Value.Date Then Throw New ApplicationException("'To' date is before 'From' date.")
        Return LedgerSource.Load(code, name, dtpFrom.Value.Date, dtpTo.Value.Date, chkWithOpening.Checked, _prefixes)
    End Function

    Private Sub ShowLedger(ByVal code As String, ByVal name As String)
        Try
            Cursor = Cursors.WaitCursor
            _current = ReadLedger(code, name)
            BindLedger()
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>The ledger on screen, re-read when the account, dates or opening option changed since.</summary>
    Private Function CurrentLedger() As LedgerData
        Dim acc As String() = ChosenAccount()
        If _current IsNot Nothing Then
            Dim same As Boolean = _current.FromDate = dtpFrom.Value.Date AndAlso _current.ToDate = dtpTo.Value.Date AndAlso
                                  _current.WithOpening = chkWithOpening.Checked
            ' a ledger opened from a voucher is kept even though the combos show another account
            If same AndAlso (_history.Count > 0 OrElse acc Is Nothing OrElse String.Equals(acc(0), _current.Code, StringComparison.OrdinalIgnoreCase)) Then Return _current
            If Not same Then
                ShowLedger(_current.Code, _current.Name)
                If acc Is Nothing OrElse _history.Count > 0 OrElse String.Equals(acc(0), _current.Code, StringComparison.OrdinalIgnoreCase) Then Return _current
            End If
        End If
        If acc Is Nothing Then
            MessageBox.Show("Choose the account first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Nothing
        End If
        _history.Clear()
        ShowLedger(acc(0), acc(1))
        Return _current
    End Function

    Private Sub ClearLedger()
        _current = Nothing
        _grid = NewGridTable()
        SetupColumns()
        dg.DataSource = _grid
        lblHead.Text = "General Ledger"
        lblTotals.Text = ""
        btnBack.Enabled = False
    End Sub

    Private Shared Function NewGridTable() As DataTable
        Dim t As New DataTable()
        t.Columns.Add("Kind", GetType(String)) : t.Columns.Add("Sr", GetType(Integer)) : t.Columns.Add("Date", GetType(DateTime))
        t.Columns.Add("Narration", GetType(String)) : t.Columns.Add("Type", GetType(String)) : t.Columns.Add("VouNo", GetType(String))
        t.Columns.Add("ChqNo", GetType(String)) : t.Columns.Add("Debit", GetType(Decimal)) : t.Columns.Add("Credit", GetType(Decimal))
        t.Columns.Add("Balance", GetType(Decimal))
        Return t
    End Function

    Private Sub SetupColumns()
        If dg.Columns.Count > 0 Then Return
        dg.AutoGenerateColumns = False
        AddCol("Sr", "Sr", 46, "R")
        AddCol("Date", "Date", 88, "dd/MM/yyyy")
        AddCol("Narration", "Narration", 380, Nothing, True)
        AddCol("Type", "Vou Type", 90, Nothing)
        AddCol("VouNo", "Vou No", 72, Nothing)
        AddCol("ChqNo", "Chq No", 84, Nothing)
        AddCol("Debit", "Debit", 120, "N2")
        AddCol("Credit", "Credit", 120, "N2")
        AddCol("Balance", "Balance", 140, "DRCR")
        dg.Columns("Balance").Visible = chkShowBalance.Checked
    End Sub

    ' ---------------------------------------------------------------- show / hide the running balance
    Private Sub chkShowBalance_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkShowBalance.CheckedChanged
        If dg.Columns.Contains("Balance") Then dg.Columns("Balance").Visible = chkShowBalance.Checked
        If Not _loading Then WriteSetting("ShowBalance", If(chkShowBalance.Checked, "1", "0"))
    End Sub

    Private Sub cmbPaper_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbPaper.SelectedIndexChanged
        If Not _loading AndAlso cmbPaper.SelectedIndex >= 0 Then WriteSetting("Paper", cmbPaper.SelectedIndex.ToString())
    End Sub

    Private Shared ReadOnly Property SettingsFile As String
        Get
            Return Global.System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PhoenixGroupERP", "Ledger.ini")
        End Get
    End Property

    Private Shared Function ReadSetting(ByVal key As String, ByVal def As String) As String
        Try
            If Global.System.IO.File.Exists(SettingsFile) Then
                For Each ln As String In Global.System.IO.File.ReadAllLines(SettingsFile)
                    Dim i As Integer = ln.IndexOf("="c)
                    If i > 0 AndAlso String.Equals(ln.Substring(0, i).Trim(), key, StringComparison.OrdinalIgnoreCase) Then Return ln.Substring(i + 1).Trim()
                Next
            End If
        Catch
        End Try
        Return def
    End Function

    Private Shared Sub WriteSetting(ByVal key As String, ByVal value As String)
        Try
            Dim lines As New List(Of String)
            If Global.System.IO.File.Exists(SettingsFile) Then lines.AddRange(Global.System.IO.File.ReadAllLines(SettingsFile))
            lines.RemoveAll(Function(l) l.StartsWith(key & "=", StringComparison.OrdinalIgnoreCase))
            lines.Add(key & "=" & value)
            Global.System.IO.Directory.CreateDirectory(Global.System.IO.Path.GetDirectoryName(SettingsFile))
            Global.System.IO.File.WriteAllLines(SettingsFile, lines.ToArray())
        Catch
        End Try
    End Sub

    Private Sub AddCol(ByVal prop As String, ByVal header As String, ByVal width As Integer, ByVal fmt As String, Optional ByVal fill As Boolean = False)
        Dim c As New DataGridViewTextBoxColumn() With {.Name = prop, .DataPropertyName = prop, .HeaderText = header, .Width = width, .ReadOnly = True,
                                                       .SortMode = DataGridViewColumnSortMode.NotSortable}
        If fmt = "N2" Then
            c.DefaultCellStyle.Format = "N2"
            c.DefaultCellStyle.FormatProvider = LedgerSource.IndianFormat
        ElseIf fmt = "dd/MM/yyyy" Then
            c.DefaultCellStyle.Format = fmt
        End If
        If fmt = "N2" OrElse fmt = "DRCR" OrElse fmt = "R" Then
            c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
        If fmt = "DRCR" Then c.Tag = "DRCR"
        If fill Then
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            c.MinimumWidth = 160
        End If
        dg.Columns.Add(c)
    End Sub

    Private Sub BindLedger()
        Dim led As LedgerData = _current
        Dim t As DataTable = NewGridTable()
        If led.WithOpening Then
            t.Rows.Add("O", DBNull.Value, led.FromDate, "Opening Balance", "", "", "",
                       If(led.Opening > 0, CObj(led.Opening), DBNull.Value), If(led.Opening < 0, CObj(-led.Opening), DBNull.Value), led.Opening)
        End If
        Dim sr As Integer = 0
        For Each l As LedgerLine In led.Lines
            sr += 1
            t.Rows.Add("L", sr, l.VouDate, l.Narration, l.VouType, l.VouNo, l.ChqNo,
                       If(l.Dr <> 0, CObj(l.Dr), DBNull.Value), If(l.Cr <> 0, CObj(l.Cr), DBNull.Value), l.Balance)
        Next
        t.Rows.Add("Z", DBNull.Value, DBNull.Value, "TOTAL", "", "", "", led.TotalDr, led.TotalCr, DBNull.Value)
        Dim cl As Decimal = led.Closing
        t.Rows.Add("C", DBNull.Value, DBNull.Value, "CLOSING BALANCE", "", "", "",
                   If(cl > 0, CObj(cl), DBNull.Value), If(cl < 0, CObj(-cl), DBNull.Value), cl)
        _grid = t
        SetupColumns()
        dg.DataSource = _grid
        ApplySearch()
        lblHead.Text = led.Code & "  —  " & led.Name & "        Period " & led.FromDate.ToString("dd/MM/yyyy") & " to " & led.ToDate.ToString("dd/MM/yyyy") &
                       If(led.WithOpening, "", "   (without opening)")
        lblTotals.Text = If(led.WithOpening, "Opening  " & LedgerSource.DrCr(led.Opening) & "      ", "") &
                         "Debit  " & LedgerSource.Amt(led.DebitTotal) & "      Credit  " & LedgerSource.Amt(led.CreditTotal) &
                         "      Closing  " & LedgerSource.DrCr(cl) & "      (" & led.Lines.Count.ToString() & If(led.Lines.Count = 1, " entry)", " entries)")
        btnBack.Enabled = _history.Count > 0
        ' first entry selected
        For i As Integer = 0 To dg.Rows.Count - 1
            If RowKind(i) = "L" Then dg.CurrentCell = dg(0, i) : Exit For
        Next
    End Sub

    Private Function RowKind(ByVal rowIndex As Integer) As String
        If rowIndex < 0 OrElse rowIndex >= dg.Rows.Count Then Return ""
        Dim drv As DataRowView = TryCast(dg.Rows(rowIndex).DataBoundItem, DataRowView)
        Return If(drv Is Nothing, "", drv("Kind").ToString())
    End Function

    Private Sub dg_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs) Handles dg.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim kind As String = RowKind(e.RowIndex)
        If CStr(dg.Columns(e.ColumnIndex).Tag) = "DRCR" AndAlso e.Value IsNot Nothing AndAlso Not IsDBNull(e.Value) Then
            e.Value = LedgerSource.DrCr(CDec(e.Value))
            e.FormattingApplied = True
        End If
        Select Case kind
            Case "O"
                e.CellStyle.Font = New Font(dg.Font, FontStyle.Bold)
                e.CellStyle.BackColor = Color.FromArgb(240, 243, 248)
            Case "Z"
                e.CellStyle.Font = New Font(dg.Font, FontStyle.Bold)
                e.CellStyle.BackColor = Color.FromArgb(245, 246, 248)
            Case "C"
                e.CellStyle.Font = New Font(dg.Font, FontStyle.Bold)
                e.CellStyle.BackColor = Color.FromArgb(255, 244, 200)
        End Select
        If e.CellStyle.BackColor <> Color.Empty AndAlso kind <> "L" Then e.CellStyle.ForeColor = Color.Black
    End Sub

    ' ---------------------------------------------------------------- search
    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        ApplySearch()
    End Sub

    Private Sub ApplySearch()
        If _grid Is Nothing Then Return
        Dim s As String = txtSearch.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
        If s = "" Then
            _grid.DefaultView.RowFilter = ""
            Return
        End If
        Dim lk = Function(col As String) "Convert(" & col & ", 'System.String') like '%" & s & "%'"
        _grid.DefaultView.RowFilter = "Kind<>'L' or " & lk("Narration") & " or " & lk("VouNo") & " or " & lk("ChqNo") & " or " & lk("Type") &
                                      " or " & lk("Debit") & " or " & lk("Credit")
    End Sub

    ' ---------------------------------------------------------------- voucher / back
    Private Sub dg_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dg.CellDoubleClick
        If e.RowIndex >= 0 Then OpenVoucher(e.RowIndex)
    End Sub

    Private Sub dg_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles dg.KeyDown
        If e.KeyCode = Keys.Enter AndAlso dg.CurrentRow IsNot Nothing Then
            e.Handled = True : e.SuppressKeyPress = True
            OpenVoucher(dg.CurrentRow.Index)
        ElseIf e.KeyCode = Keys.Back Then
            e.Handled = True : e.SuppressKeyPress = True
            GoBack()
        End If
    End Sub

    Private Sub OpenVoucher(ByVal rowIndex As Integer)
        If RowKind(rowIndex) <> "L" OrElse _current Is Nothing Then Return
        Dim drv As DataRowView = DirectCast(dg.Rows(rowIndex).DataBoundItem, DataRowView)
        Dim vt As String = drv("Type").ToString(), vn As String = drv("VouNo").ToString()
        Using f As New LedgerVoucherDialog(vt, vn, _current.Code)
            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedCode <> "" AndAlso
               Not String.Equals(f.SelectedCode, _current.Code, StringComparison.OrdinalIgnoreCase) Then
                _history.Push(New String() {_current.Code, _current.Name})
                ShowLedger(f.SelectedCode, f.SelectedName)
            End If
        End Using
    End Sub

    Private Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        GoBack()
    End Sub

    Private Sub GoBack()
        If _history.Count = 0 Then Return
        Dim p As String() = _history.Pop()
        ShowLedger(p(0), p(1))
    End Sub

    ' =====================================================================================
    ' Print / DOS print / Export (one ledger)
    ' =====================================================================================
    Private Function NewLayout() As LedgerLayout
        Return New LedgerLayout(CType(Math.Max(0, cmbPaper.SelectedIndex), LedgerPaper)) With {.CompanyName = GMod.Cmpname, .PrintedBy = GMod.username, .ShowBalance = chkShowBalance.Checked}
    End Function

    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrint.Click
        Dim led As LedgerData = CurrentLedger()
        If led Is Nothing Then Return
        Dim lay As LedgerLayout = NewLayout()
        lay.AddLedger(led)
        Try
            LedgerPageRenderer.Preview(Me, lay.Pages, "Ledger " & led.Code & " " & led.Name)
        Catch ex As Exception
            MessageBox.Show("Could not print: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnDos_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDos.Click
        Dim led As LedgerData = CurrentLedger()
        If led Is Nothing Then Return
        If Not led.HasActivity Then
            MessageBox.Show("Nothing to print - no entries and no opening balance.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Using sw As Global.System.IO.StreamWriter = Global.System.IO.File.CreateText("Ledger.txt")
                Dim dw As New DosLedgerWriter(sw, GMod.Cmpname, CInt(nudStartPage.Value))
                dw.Write(led)
            End Using
            DosLedgerWriter.SendToPrinter("Ledger.txt", Me)
        Catch ex As Exception
            MessageBox.Show("DOS print failed: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnExport_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExport.Click
        Dim led As LedgerData = CurrentLedger()
        If led Is Nothing Then Return
        Using dlg As New SaveFileDialog()
            dlg.Filter = "PDF file (*.pdf)|*.pdf|Excel CSV (*.csv)|*.csv|Excel workbook (*.xlsx)|*.xlsx"
            dlg.FileName = SafeName(led.Code & " " & led.Name)
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                If dlg.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) Then
                    LedgerExcel.Save(dlg.FileName, New List(Of LedgerData) From {led}, GMod.Cmpname, chkShowBalance.Checked)
                ElseIf dlg.FilterIndex = 2 OrElse dlg.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) Then
                    WriteCsv(dlg.FileName, led, chkShowBalance.Checked)
                Else
                    Dim lay As LedgerLayout = NewLayout()
                    lay.AddLedger(led)
                    SimplePdf.Save(dlg.FileName, lay.Pages, "Ledger " & led.Code & " " & led.Name)
                End If
                lblTotals.Text = "Saved " & dlg.FileName
                If MessageBox.Show("Saved " & dlg.FileName & vbCrLf & vbCrLf & "Open it now?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    Global.System.Diagnostics.Process.Start(dlg.FileName)
                End If
            Catch ex As Exception
                MessageBox.Show("Could not save: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    ' ---------------------------------------------------------------- Excel (.xlsx)
    Private Sub btnExcel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExcel.Click
        Dim led As LedgerData = CurrentLedger()
        If led Is Nothing Then Return
        SaveExcel(New List(Of LedgerData) From {led}, SafeName(led.Code & " " & led.Name))
    End Sub

    Private Sub btnExcelAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExcelAll.Click
        Dim skipped As Integer
        Dim leds As List(Of LedgerData)
        Try
            leds = ReadSelected(skipped)
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        If leds.Count = 0 Then
            If skipped > 0 Then MessageBox.Show("The ticked ledgers have no entries in this period.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        SaveExcel(leds, SafeName("Ledgers " & dtpFrom.Value.ToString("dd-MM-yyyy") & " to " & dtpTo.Value.ToString("dd-MM-yyyy")),
                  If(skipped > 0, skipped.ToString() & " ledgers without entries were left out.", ""))
    End Sub

    ''' <summary>Asks where to save, writes the workbook and offers to open it in Excel.</summary>
    Private Sub SaveExcel(ByVal leds As List(Of LedgerData), ByVal fileName As String, Optional ByVal note As String = "")
        Using dlg As New SaveFileDialog()
            dlg.Filter = "Excel workbook (*.xlsx)|*.xlsx"
            dlg.FileName = fileName & ".xlsx"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Cursor = Cursors.WaitCursor
                LedgerExcel.Save(dlg.FileName, leds, GMod.Cmpname, chkShowBalance.Checked)
            Catch ex As Exception
                Cursor = Cursors.Default
                MessageBox.Show("Could not save the Excel file: " & ex.Message & vbCrLf & "(Is it open in Excel? Close it and try again.)",
                                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Finally
                Cursor = Cursors.Default
            End Try
            lblTotals.Text = "Saved " & dlg.FileName
            If MessageBox.Show(If(leds.Count > 1, leds.Count.ToString() & " ledgers saved (one sheet each, with a Summary sheet) to", "Saved") & vbCrLf &
                               dlg.FileName & If(note <> "", vbCrLf & note, "") & vbCrLf & vbCrLf & "Open it in Excel now?",
                               Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                Try
                    Global.System.Diagnostics.Process.Start(dlg.FileName)
                Catch ex As Exception
                    MessageBox.Show("Could not open the file: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If
        End Using
    End Sub

    Private Shared Sub WriteCsv(ByVal path As String, ByVal led As LedgerData, ByVal withBalance As Boolean)
        Dim inv As Global.System.Globalization.CultureInfo = Global.System.Globalization.CultureInfo.InvariantCulture
        Dim q = Function(s As String) """" & If(s, "").Replace("""", """""") & """"
        Dim n = Function(v As Decimal) If(v = 0, "", v.ToString("0.00", inv))
        Using sw As New Global.System.IO.StreamWriter(path, False, Global.System.Text.Encoding.UTF8)
            sw.WriteLine(q(GMod.Cmpname))
            sw.WriteLine(q("Ledger: " & led.Code & " " & led.Name) & "," & q("Period " & led.FromDate.ToString("dd/MM/yyyy") & " to " & led.ToDate.ToString("dd/MM/yyyy")))
            Dim bal = Function(v As Decimal) If(withBalance, "," & Math.Abs(v).ToString("0.00", inv) & "," & If(v >= 0, "Dr", "Cr"), "")
            sw.WriteLine("Sr,Date,Narration,Vou Type,Vou No,Chq No,Debit,Credit" & If(withBalance, ",Balance,Dr/Cr", ""))
            If led.WithOpening Then
                sw.WriteLine(",," & q("Opening Balance") & ",,,," & n(If(led.Opening > 0, led.Opening, 0D)) & "," & n(If(led.Opening < 0, -led.Opening, 0D)) & bal(led.Opening))
            End If
            Dim sr As Integer = 0
            For Each l As LedgerLine In led.Lines
                sr += 1
                sw.WriteLine(sr.ToString() & "," & l.VouDate.ToString("dd/MM/yyyy") & "," & q(l.Narration) & "," & q(l.VouType) & "," & q(l.VouNo) & "," & q(l.ChqNo) & "," &
                             n(l.Dr) & "," & n(l.Cr) & bal(l.Balance))
            Next
            sw.WriteLine(",," & q("TOTAL") & ",,,," & led.TotalDr.ToString("0.00", inv) & "," & led.TotalCr.ToString("0.00", inv) & If(withBalance, ",,", ""))
            Dim cl As Decimal = led.Closing
            sw.WriteLine(",," & q("CLOSING BALANCE") & ",,,," & n(If(cl > 0, cl, 0D)) & "," & n(If(cl < 0, -cl, 0D)) & bal(cl))
        End Using
    End Sub

    Private Shared Function SafeName(ByVal s As String) As String
        For Each c As Char In Global.System.IO.Path.GetInvalidFileNameChars()
            s = s.Replace(c, "-"c)
        Next
        s = s.Trim().TrimStart("*"c)
        If s.Length > 100 Then s = s.Substring(0, 100)
        Return If(s = "", "Ledger", s)
    End Function

    Private Sub btnReset_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnReset.Click
        _history.Clear()
        txtSearch.Text = ""
        nudStartPage.Value = 0
        ClearLedger()
        lblTotals.Text = "Choose the account and press Show (F5)."
        cmbAccName.Focus()
    End Sub

    Private Sub btnClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    ' =====================================================================================
    ' Select many: Print ALL / Export PDF / DOS Print ALL
    ' =====================================================================================
    Private Sub chkSelect_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkSelect.CheckedChanged
        pnlSelect.Visible = chkSelect.Checked
        If chkSelect.Checked Then txtSelFind.Focus()
    End Sub

    Private Sub RebuildSelList()
        Dim f As String = txtSelFind.Text.Trim()
        _suppressCheck = True
        chkList.BeginUpdate()
        Try
            chkList.Items.Clear()
            If _accTable IsNot Nothing Then
                For Each r As DataRow In _accTable.Rows
                    Dim it As New AccItem With {.Code = r("account_code").ToString().Trim(), .Name = r("account_head_name").ToString().Trim()}
                    If f <> "" AndAlso it.Code.IndexOf(f, StringComparison.OrdinalIgnoreCase) < 0 AndAlso it.Name.IndexOf(f, StringComparison.OrdinalIgnoreCase) < 0 Then Continue For
                    chkList.Items.Add(it, _checked.Contains(it.Code))
                Next
            End If
        Finally
            chkList.EndUpdate()
            _suppressCheck = False
        End Try
        UpdateSelCount()
    End Sub

    Private Sub txtSelFind_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSelFind.TextChanged
        RebuildSelList()
    End Sub

    Private Sub chkList_ItemCheck(ByVal sender As Object, ByVal e As ItemCheckEventArgs) Handles chkList.ItemCheck
        If _suppressCheck Then Return
        Dim it As AccItem = DirectCast(chkList.Items(e.Index), AccItem)
        If e.NewValue = CheckState.Checked Then _checked.Add(it.Code) Else _checked.Remove(it.Code)
        UpdateSelCount()
    End Sub

    Private Sub chkSelAll_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkSelAll.CheckedChanged
        _suppressCheck = True
        Try
            For i As Integer = 0 To chkList.Items.Count - 1
                Dim it As AccItem = DirectCast(chkList.Items(i), AccItem)
                chkList.SetItemChecked(i, chkSelAll.Checked)
                If chkSelAll.Checked Then _checked.Add(it.Code) Else _checked.Remove(it.Code)
            Next
        Finally
            _suppressCheck = False
        End Try
        UpdateSelCount()
    End Sub

    Private Sub UpdateSelCount()
        lblSelCount.Text = _checked.Count.ToString() & " selected"
    End Sub

    Private Function SelectedAccounts() As List(Of AccItem)
        Dim l As New List(Of AccItem)
        If _accTable Is Nothing Then Return l
        For Each r As DataRow In _accTable.Rows
            Dim c As String = r("account_code").ToString().Trim()
            If _checked.Contains(c) Then l.Add(New AccItem With {.Code = c, .Name = r("account_head_name").ToString().Trim()})
        Next
        Return l
    End Function

    ''' <summary>Reads the ticked ledgers; those with nothing in them are left out (as the old Print ALL did).</summary>
    Private Function ReadSelected(ByRef skipped As Integer) As List(Of LedgerData)
        skipped = 0
        Dim accs As List(Of AccItem) = SelectedAccounts()
        Dim result As New List(Of LedgerData)
        If accs.Count = 0 Then
            MessageBox.Show("Tick the ledgers to print first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return result
        End If
        If dtpTo.Value.Date < dtpFrom.Value.Date Then
            MessageBox.Show("'To' date is before 'From' date.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return result
        End If
        Cursor = Cursors.WaitCursor
        Try
            For i As Integer = 0 To accs.Count - 1
                lblSelCount.Text = "Reading " & (i + 1).ToString() & " / " & accs.Count.ToString()
                lblSelCount.Refresh()
                Dim led As LedgerData = LedgerSource.Load(accs(i).Code, accs(i).Name, dtpFrom.Value.Date, dtpTo.Value.Date, chkWithOpening.Checked, _prefixes)
                If led.HasActivity Then result.Add(led) Else skipped += 1
            Next
        Finally
            Cursor = Cursors.Default
            UpdateSelCount()
        End Try
        Return result
    End Function

    Private Sub btnPrintAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrintAll.Click
        Dim skipped As Integer
        Dim leds As List(Of LedgerData)
        Try
            leds = ReadSelected(skipped)
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        If leds.Count = 0 Then
            If skipped > 0 Then MessageBox.Show("The ticked ledgers have no entries in this period.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim lay As LedgerLayout = NewLayout()
        For Each led As LedgerData In leds
            lay.AddLedger(led)
        Next
        Try
            If LedgerPageRenderer.PrintDirect(Me, lay.Pages, "Ledgers " & GMod.Cmpname) Then
                MessageBox.Show("ALL Ledger Printed: " & leds.Count.ToString() & " ledgers, " & lay.Pages.Count.ToString() & " pages." &
                                If(skipped > 0, vbCrLf & skipped.ToString() & " ledgers without entries were left out.", ""), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Printing failed: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnPdfAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPdfAll.Click
        Dim skipped As Integer
        Dim leds As List(Of LedgerData)
        Try
            leds = ReadSelected(skipped)
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        If leds.Count = 0 Then
            If skipped > 0 Then MessageBox.Show("The ticked ledgers have no entries in this period.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ' same place as before: <program folder>\Ledger\<code without **>.pdf
        Dim folder As String = Global.System.IO.Path.Combine(Environment.CurrentDirectory, "Ledger")
        Dim done As Integer = 0
        Try
            Cursor = Cursors.WaitCursor
            Global.System.IO.Directory.CreateDirectory(folder)
            For Each led As LedgerData In leds
                Dim lay As LedgerLayout = NewLayout()
                lay.AddLedger(led)
                SimplePdf.Save(Global.System.IO.Path.Combine(folder, SafeName(led.Code) & ".pdf"), lay.Pages, "Ledger " & led.Code & " " & led.Name)
                done += 1
            Next
        Catch ex As Exception
            MessageBox.Show("Export stopped after " & done.ToString() & " files: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        Finally
            Cursor = Cursors.Default
        End Try
        If MessageBox.Show(done.ToString() & " ledgers exported as PDF to" & vbCrLf & folder &
                           If(skipped > 0, vbCrLf & skipped.ToString() & " ledgers without entries were left out.", "") & vbCrLf & vbCrLf & "Open the folder?",
                           Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
            Try
                Global.System.Diagnostics.Process.Start(folder)
            Catch
            End Try
        End If
    End Sub

    Private Sub btnDosAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDosAll.Click
        Dim skipped As Integer
        Dim leds As List(Of LedgerData)
        Try
            leds = ReadSelected(skipped)
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        If leds.Count = 0 Then Return
        Try
            Dim pages As Integer
            Using sw As Global.System.IO.StreamWriter = Global.System.IO.File.CreateText("Ledger.txt")
                Dim dw As New DosLedgerWriter(sw, GMod.Cmpname, CInt(nudStartPage.Value))
                For Each led As LedgerData In leds
                    dw.Write(led)
                Next
                pages = dw.PageNo
            End Using
            DosLedgerWriter.SendToPrinter("Ledger.txt", Me)
            MessageBox.Show("ALL Ledger Printed: " & leds.Count.ToString() & " ledgers (last page no. " & pages.ToString() & ")." &
                            If(skipped > 0, vbCrLf & skipped.ToString() & " ledgers without entries were left out.", ""), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("DOS print failed: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' =====================================================================================
    ' Keys
    ' =====================================================================================
    Private Sub frmLedgerNew_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F5 Then
            e.Handled = True : btnShow.PerformClick()
        ElseIf e.Control AndAlso e.KeyCode = Keys.P Then
            e.Handled = True : e.SuppressKeyPress = True : btnPrint.PerformClick()
        ElseIf e.KeyCode = Keys.Escape AndAlso _history.Count > 0 Then
            e.Handled = True : e.SuppressKeyPress = True : GoBack()
        End If
    End Sub

    Private Sub Enter_Next(ByVal sender As Object, ByVal e As KeyEventArgs) Handles cmbAccName.KeyDown, cmbAccCode.KeyDown, dtpFrom.KeyDown, dtpTo.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.Handled = True : e.SuppressKeyPress = True
        If sender Is dtpTo Then
            btnShow.PerformClick()
        ElseIf sender Is dtpFrom Then
            dtpTo.Focus()
        Else
            dtpFrom.Focus()
        End If
    End Sub

    Private Sub cmbAccName_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles cmbAccName.Leave
        ' typed name: pick the matching account
        If cmbAccName.Text.Trim() = "" OrElse _accTable Is Nothing Then Return
        Dim i As Integer = cmbAccName.FindStringExact(cmbAccName.Text)
        If i < 0 Then i = cmbAccName.FindString(cmbAccName.Text)
        If i >= 0 AndAlso i <> cmbAccName.SelectedIndex Then cmbAccName.SelectedIndex = i
    End Sub

    Private Sub frmLedgerNew_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If Global.System.IO.File.Exists("Ledger.txt") Then Global.System.IO.File.Delete("Ledger.txt")
        Catch
        End Try
    End Sub
End Class

''' <summary>The voucher behind a ledger line; Enter / double-click on another account opens its ledger.</summary>
Friend Class LedgerVoucherDialog
    Inherits ThemedForm

    Public SelectedCode As String = ""
    Public SelectedName As String = ""
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _info As New Label()
    Private ReadOnly _close As New Button()
    Private ReadOnly _open As New Button()

    Public Sub New(ByVal vouType As String, ByVal vouNo As String, ByVal currentCode As String)
        Text = "Voucher  " & vouType & "  " & vouNo
        StartPosition = FormStartPosition.CenterParent
        Size = New Size(1000, 460)
        MinimizeBox = False
        ShowInTaskbar = False
        KeyPreview = True

        Dim top As New Panel() With {.Dock = DockStyle.Top, .Height = 36}
        _info.AutoSize = False : _info.Dock = DockStyle.Fill : _info.TextAlign = ContentAlignment.MiddleLeft
        _info.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold) : _info.UseMnemonic = False : _info.Padding = New Padding(8, 0, 0, 0)
        top.Controls.Add(_info)
        Dim bottom As New Panel() With {.Dock = DockStyle.Bottom, .Height = 44}
        _open.Text = "&Open ledger" : _open.Size = New Size(130, 30) : _open.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _close.Text = "&Close" : _close.Size = New Size(100, 30) : _close.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        bottom.Controls.Add(_open) : bottom.Controls.Add(_close)
        AddHandler bottom.Resize, Sub(s, e)
                                      _close.Location = New Point(bottom.Width - _close.Width - 10, 7)
                                      _open.Location = New Point(_close.Left - _open.Width - 8, 7)
                                  End Sub
        _close.DialogResult = DialogResult.Cancel
        CancelButton = _close

        _grid.Dock = DockStyle.Fill
        _grid.ReadOnly = True : _grid.AllowUserToAddRows = False : _grid.AllowUserToDeleteRows = False
        _grid.RowHeadersVisible = False : _grid.MultiSelect = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.AutoGenerateColumns = False
        Controls.Add(_grid) : Controls.Add(bottom) : Controls.Add(top)

        AddCol("Code", "Code", 95, False)
        AddCol("Account", "Account", 260, False)
        AddCol("Debit", "Debit", 115, True)
        AddCol("Credit", "Credit", 115, True)
        AddCol("ChqNo", "Chq No", 80, False)
        AddCol("Narration", "Narration", 250, False).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        Dim t As New DataTable()
        t.Columns.Add("Code") : t.Columns.Add("Account") : t.Columns.Add("Debit", GetType(Decimal)) : t.Columns.Add("Credit", GetType(Decimal))
        t.Columns.Add("ChqNo") : t.Columns.Add("Narration")
        Try
            Dim raw As DataTable = Db.GetTable(
                "select Acc_head_code, isnull(Acc_head,'') Acc_head, isnull(dramt,0) dramt, isnull(cramt,0) cramt, isnull(cast(Cheque_no as varchar(50)),'') Cheque_no, " &
                "cast(isnull(Narration,'') as varchar(1000)) Narration, Vou_date, isnull(Uname,'') Uname from " & GMod.VENTRY &
                " where Vou_type=@t and Vou_no=@v order by case when isnull(dramt,0) > 0 then 0 else 1 end",
                Db.P("@t", vouType), Db.P("@v", vouNo))
            Dim dr As Decimal = 0, cr As Decimal = 0
            Dim d As String = "", by As String = ""
            For Each r As DataRow In raw.Rows
                Dim a As Decimal = LedgerSource.ToDec(r("dramt")), b As Decimal = LedgerSource.ToDec(r("cramt"))
                dr += a : cr += b
                Dim chq As String = r("Cheque_no").ToString().Trim()
                t.Rows.Add(r("Acc_head_code").ToString().Trim(), r("Acc_head").ToString().Trim(), If(a <> 0, CObj(a), DBNull.Value), If(b <> 0, CObj(b), DBNull.Value),
                           If(chq = "-" OrElse chq = "0", "", chq), r("Narration").ToString().Trim())
                If d = "" AndAlso Not IsDBNull(r("Vou_date")) Then d = CDate(r("Vou_date")).ToString("dd/MM/yyyy")
                If by = "" Then by = r("Uname").ToString().Trim()
            Next
            t.Rows.Add("", "TOTAL", dr, cr, "", "")
            _info.Text = vouType & "  No. " & vouNo & "   Date " & d & If(by <> "", "     Entered by " & by, "") & "        (Enter / double-click an account to open its ledger)"
        Catch ex As Exception
            _info.Text = "Could not read the voucher: " & ex.Message
        End Try
        _grid.DataSource = t
        AddHandler _grid.DataBindingComplete, Sub(s, e)
                                                  For Each row As DataGridViewRow In _grid.Rows
                                                      If row.Cells(0).Value IsNot Nothing AndAlso String.Equals(row.Cells(0).Value.ToString(), currentCode, StringComparison.OrdinalIgnoreCase) Then
                                                          row.DefaultCellStyle.BackColor = Color.FromArgb(255, 244, 200)
                                                          row.DefaultCellStyle.ForeColor = Color.Black
                                                      End If
                                                      If row.Index = _grid.Rows.Count - 1 Then row.DefaultCellStyle.Font = New Font(_grid.Font, FontStyle.Bold)
                                                  Next
                                              End Sub
        AddHandler _grid.CellDoubleClick, Sub(s, e) If e.RowIndex >= 0 Then Pick()
        AddHandler _grid.KeyDown, Sub(s, e)
                                      If e.KeyCode = Keys.Enter Then e.Handled = True : e.SuppressKeyPress = True : Pick()
                                  End Sub
        AddHandler _open.Click, Sub(s, e) Pick()
    End Sub

    Private Function AddCol(ByVal prop As String, ByVal header As String, ByVal width As Integer, ByVal amount As Boolean) As DataGridViewTextBoxColumn
        Dim c As New DataGridViewTextBoxColumn() With {.DataPropertyName = prop, .Name = prop, .HeaderText = header, .Width = width,
                                                       .SortMode = DataGridViewColumnSortMode.NotSortable}
        If amount Then
            c.DefaultCellStyle.Format = "N2" : c.DefaultCellStyle.FormatProvider = LedgerSource.IndianFormat
            c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
        _grid.Columns.Add(c)
        Return c
    End Function

    Private Sub Pick()
        If _grid.CurrentRow Is Nothing Then Return
        Dim code As String = Convert.ToString(_grid.CurrentRow.Cells("Code").Value).Trim()
        If code = "" Then Return
        SelectedCode = code
        SelectedName = Convert.ToString(_grid.CurrentRow.Cells("Account").Value).Trim()
        DialogResult = DialogResult.OK
        Close()
    End Sub
End Class
