Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Linq

''' <summary>
''' Upload a bank statement (Excel / CSV) for Bank Reconciliation. The columns are recognised from their
''' captions and can be corrected here; every statement line is matched to a bank-book entry and shown with
''' its result before anything is applied. "Apply" puts the statement dates as bank dates (not saved until
''' Save is pressed on the reconciliation screen).
''' </summary>
Public Class frmBankStmtImport

    Private _book As DataTable
    Private _asOn As DateTime
    Private ReadOnly _standalone As Boolean
    Private _raw As DataTable
    Private _map As StatementMap
    Private _lines As New List(Of StatementLine)
    Private _view As DataTable
    Private _busy As Boolean

    ''' <summary>Book rows to update with the bank date (statement transaction date).</summary>
    Public ReadOnly Property Matches As List(Of KeyValuePair(Of DataRow, DateTime))
        Get
            Return _lines.Where(Function(l) l.BookRow IsNot Nothing AndAlso (l.StatusKind = 1 OrElse l.StatusKind = 3)) _
                         .Select(Function(l) New KeyValuePair(Of DataRow, DateTime)(l.BookRow, l.TxnDate)).ToList()
        End Get
    End Property

    ''' <summary>Statement balance at the end of the "as on" day, if the statement has a balance column.</summary>
    Public ReadOnly Property ClosingBalance As Decimal?
        Get
            If _lines.Count = 0 Then Return Nothing
            Return BankStatementReader.BalanceOn(_lines, _asOn)
        End Get
    End Property

    Public ReadOnly Property MatchedLines As List(Of StatementLine)
        Get
            Return _lines.Where(Function(l) l.BookRow IsNot Nothing).ToList()
        End Get
    End Property

    Public ReadOnly Property NotInBooks As List(Of StatementLine)
        Get
            Return _lines.Where(Function(l) l.StatusKind = 0).ToList()
        End Get
    End Property

    ''' <summary>
    ''' Opened by itself (e.g. from a menu): the upload needs the bank book of one bank and date, so the
    ''' Bank Reconciliation screen is opened instead - its "Upload bank statement" button brings this window up.
    ''' </summary>
    Public Sub New()
        InitializeComponent()
        _standalone = True
    End Sub

    Public Sub New(ByVal book As DataTable, ByVal asOn As DateTime, ByVal bankName As String)
        InitializeComponent()
        _book = book
        _asOn = asOn
        Text = "Upload bank statement - " & bankName
    End Sub

    Private Sub frmBankStmtImport_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        If _standalone Then
            Opacity = 0
            ShowInTaskbar = False
            BeginInvoke(New MethodInvoker(AddressOf OpenReconciliation))
            Return
        End If
        SetupGrid()
        SetMapEnabled(False)
        lblSummary.Text = "Choose the statement file downloaded from net banking (Excel .xls / .xlsx or .csv)."
        btnApply.Enabled = False
    End Sub

    ' Opened from a menu with "Dim t As New frmBankStmtImport : t.ShowDialog()": this window cannot work on its
    ' own, so these open the Bank Reconciliation screen (which asks bank + date and goes straight to the upload).
    Public Shadows Function ShowDialog() As DialogResult
        If _standalone Then Return RunFromMenu(Nothing)
        Return MyBase.ShowDialog()
    End Function

    Public Shadows Function ShowDialog(ByVal owner As IWin32Window) As DialogResult
        If _standalone Then Return RunFromMenu(owner)
        Return MyBase.ShowDialog(owner)
    End Function

    Public Shadows Sub Show()
        If _standalone Then
            RunFromMenu(Nothing)
        Else
            MyBase.Show()
        End If
    End Sub

    Private Shared Function RunFromMenu(ByVal owner As IWin32Window) As DialogResult
        Using f As New frmBankReco()
            f.StartUpload = True
            Return If(owner Is Nothing, f.ShowDialog(), f.ShowDialog(owner))
        End Using
    End Function

    ' Fallback if shown through a plain Form reference.
    Private Sub OpenReconciliation()
        Dim owner As IWin32Window = Me.Owner
        Hide()
        RunFromMenu(owner)
        Close()
    End Sub

    Private Sub frmBankStmtImport_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Shown
        If _standalone Then Return
        If txtFile.Text = "" Then btnBrowse.PerformClick()
    End Sub

    Private Sub SetupGrid()
        dg.AutoGenerateColumns = False
        dg.Columns.Clear()
        Dim add = Sub(name As String, header As String, w As Integer, fmt As String, right As Boolean)
                      Dim c As New DataGridViewTextBoxColumn() With {.Name = name, .DataPropertyName = name, .HeaderText = header, .Width = w, .ReadOnly = True}
                      If fmt IsNot Nothing Then c.DefaultCellStyle.Format = fmt
                      If right Then c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                      dg.Columns.Add(c)
                  End Sub
        add("Row", "Row", 45, Nothing, True)
        add("TxnDate", "Bank Date", 85, "dd/MM/yyyy", False)
        add("ChequeNo", "Chq / Ref", 95, Nothing, False)
        add("Description", "Description", 240, Nothing, False)
        add("Withdrawal", "Withdrawal", 100, "#,##0.00", True)
        add("Deposit", "Deposit", 100, "#,##0.00", True)
        add("Balance", "Balance", 110, "#,##0.00", True)
        add("Status", "Result", 190, Nothing, False)
        add("Book", "Book entry", 260, Nothing, False)
        dg.Columns("Book").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
    End Sub

    ' ------------------------------------------------------------------ file

    Private Sub btnBrowse_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBrowse.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "Bank statement"
            dlg.Filter = "Bank statement (*.xls;*.xlsx;*.csv;*.txt)|*.xls;*.xlsx;*.csv;*.txt|All files (*.*)|*.*"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            txtFile.Text = dlg.FileName
        End Using
        LoadFile()
    End Sub

    Friend Sub LoadFile()
        Try
            Cursor = Cursors.WaitCursor
            _raw = BankStatementReader.ReadRaw(txtFile.Text)
            _map = BankStatementReader.Detect(_raw)
            FillMapCombos()
            SetMapEnabled(True)
            If Not _map.IsUsable Then
                lblSummary.Text = "Could not find the column captions (Date, Withdrawal, Deposit...). Set the caption row and the columns above."
                _lines = New List(Of StatementLine)
                ShowLines()
                Return
            End If
            Reparse()
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ' ------------------------------------------------------------------ column mapping

    Private Function MapCombos() As ComboBox()
        Return {cmbDate, cmbCheque, cmbDesc, cmbWithdrawal, cmbDeposit, cmbAmount, cmbDrCr, cmbBalance}
    End Function

    Private Sub SetMapEnabled(ByVal enable As Boolean)
        For Each c As ComboBox In MapCombos()
            c.Enabled = enable
        Next
        nudHeader.Enabled = enable
    End Sub

    Private Sub FillMapCombos()
        _busy = True
        Try
            nudHeader.Maximum = Math.Max(1, _raw.Rows.Count)
            nudHeader.Value = Math.Max(1, Math.Min(nudHeader.Maximum, _map.HeaderRow + 1))
            RefreshComboItems()
            Dim sel = Sub(c As ComboBox, col As Integer)
                          c.SelectedIndex = col + 1
                      End Sub
            sel(cmbDate, _map.DateCol) : sel(cmbCheque, _map.ChequeCol) : sel(cmbDesc, _map.DescCol)
            sel(cmbWithdrawal, _map.WithdrawalCol) : sel(cmbDeposit, _map.DepositCol)
            sel(cmbAmount, _map.AmountCol) : sel(cmbDrCr, _map.DrCrCol) : sel(cmbBalance, _map.BalanceCol)
        Finally
            _busy = False
        End Try
    End Sub

    ''' <summary>Combo items: "(none)", then "A: Txn Date", "B: Description"... from the caption row.</summary>
    Private Sub RefreshComboItems()
        Dim hr As Integer = CInt(nudHeader.Value) - 1
        Dim items As New List(Of String) From {"(none)"}
        For c As Integer = 0 To _raw.Columns.Count - 1
            Dim cap As String = If(hr >= 0 AndAlso hr < _raw.Rows.Count, _raw.Rows(hr)(c).ToString(), "")
            If cap.Length > 28 Then cap = cap.Substring(0, 28) & "..."
            items.Add(ColLetter(c) & ": " & cap)
        Next
        For Each cb As ComboBox In MapCombos()
            Dim keep As Integer = cb.SelectedIndex
            cb.Items.Clear()
            cb.Items.AddRange(items.Cast(Of Object)().ToArray())
            cb.SelectedIndex = If(keep >= 0 AndAlso keep < items.Count, keep, 0)
        Next
    End Sub

    Private Shared Function ColLetter(ByVal c As Integer) As String
        Dim s As String = ""
        c += 1
        While c > 0
            Dim m As Integer = (c - 1) Mod 26
            s = ChrW(65 + m) & s
            c = (c - m) \ 26
        End While
        Return s
    End Function

    Private Sub nudHeader_ValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles nudHeader.ValueChanged
        If _busy OrElse _raw Is Nothing Then Return
        _busy = True
        Try
            RefreshComboItems()
        Finally
            _busy = False
        End Try
        Reparse()
    End Sub

    Private Sub AnyMap_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles _
        cmbDate.SelectedIndexChanged, cmbCheque.SelectedIndexChanged, cmbDesc.SelectedIndexChanged, cmbWithdrawal.SelectedIndexChanged,
        cmbDeposit.SelectedIndexChanged, cmbAmount.SelectedIndexChanged, cmbDrCr.SelectedIndexChanged, cmbBalance.SelectedIndexChanged
        If _busy OrElse _raw Is Nothing Then Return
        Reparse()
    End Sub

    Private Sub Reparse()
        _map = New StatementMap() With {
            .HeaderRow = CInt(nudHeader.Value) - 1,
            .DateCol = cmbDate.SelectedIndex - 1, .ChequeCol = cmbCheque.SelectedIndex - 1, .DescCol = cmbDesc.SelectedIndex - 1,
            .WithdrawalCol = cmbWithdrawal.SelectedIndex - 1, .DepositCol = cmbDeposit.SelectedIndex - 1,
            .AmountCol = cmbAmount.SelectedIndex - 1, .DrCrCol = cmbDrCr.SelectedIndex - 1, .BalanceCol = cmbBalance.SelectedIndex - 1}
        _lines = BankStatementReader.Parse(_raw, _map)
        BankStatementReader.Match(_lines, _book)
        ShowLines()
    End Sub

    ' ------------------------------------------------------------------ results

    Private Sub ShowLines()
        _view = New DataTable()
        _view.Columns.Add("Row", GetType(Integer))
        _view.Columns.Add("TxnDate", GetType(DateTime))
        _view.Columns.Add("ChequeNo", GetType(String))
        _view.Columns.Add("Description", GetType(String))
        _view.Columns.Add("Withdrawal", GetType(Decimal))
        _view.Columns.Add("Deposit", GetType(Decimal))
        _view.Columns.Add("Balance", GetType(Object))
        _view.Columns.Add("Status", GetType(String))
        _view.Columns.Add("Book", GetType(String))
        _view.Columns.Add("Kind", GetType(Integer))
        For Each l As StatementLine In _lines
            Dim book As String = ""
            If l.BookRow IsNot Nothing Then
                Dim r As DataRow = l.BookRow
                book = CDate(r("Vou_date")).ToString("dd/MM/yyyy") & "  " & r("Vou_type").ToString() & " " & r("Vou_no").ToString() &
                       "  " & r("Particulars").ToString() & If(r("Cheque_no").ToString().Trim("-"c, " "c) <> "", "  chq " & r("Cheque_no").ToString(), "")
            End If
            _view.Rows.Add(l.RowNo, l.TxnDate, l.ChequeNo, l.Description,
                           If(l.Withdrawal = 0, CObj(DBNull.Value), l.Withdrawal), If(l.Deposit = 0, CObj(DBNull.Value), l.Deposit),
                           If(l.HasBalance, CObj(l.Balance), DBNull.Value), l.Status, book, l.StatusKind)
        Next
        dg.DataSource = _view
        ApplyFilter()

        Dim n As Integer = _lines.Count
        Dim matched As Integer = _lines.Where(Function(l) l.StatusKind = 1).Count()
        Dim already As Integer = _lines.Where(Function(l) l.StatusKind = 2).Count()
        Dim changed As Integer = _lines.Where(Function(l) l.StatusKind = 3).Count()
        Dim missing = _lines.Where(Function(l) l.StatusKind = 0).ToList()
        If n = 0 Then
            lblSummary.Text = "No transactions found with these columns."
        Else
            lblSummary.Text = n.ToString() & " statement lines (" & _lines.Min(Function(l) l.TxnDate).ToString("dd/MM/yyyy") & " to " &
                              _lines.Max(Function(l) l.TxnDate).ToString("dd/MM/yyyy") & "):  " &
                              matched.ToString() & " matched,  " & already.ToString() & " already reconciled,  " &
                              If(changed > 0, changed.ToString() & " date to change,  ", "") &
                              missing.Count.ToString() & " not in books (Rs. " &
                              missing.Sum(Function(l) l.Deposit - l.Withdrawal).ToString("#,##0.00") & ")"
        End If
        btnApply.Enabled = (matched + changed) > 0
        btnApply.Text = "&Apply " & (matched + changed).ToString() & " bank date(s)"
    End Sub

    Private Sub chkProblems_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkProblems.CheckedChanged
        ApplyFilter()
    End Sub

    Private Sub ApplyFilter()
        If _view Is Nothing Then Return
        _view.DefaultView.RowFilter = If(chkProblems.Checked, "Kind = 0 or Kind = 3", "")
    End Sub

    Private Sub dg_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs) Handles dg.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim drv As DataRowView = TryCast(dg.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If drv Is Nothing Then Return
        Select Case CInt(drv("Kind"))
            Case 0 : e.CellStyle.BackColor = Color.FromArgb(253, 228, 228)
            Case 1 : e.CellStyle.BackColor = Color.FromArgb(226, 244, 230)
            Case 3 : e.CellStyle.BackColor = Color.FromArgb(255, 244, 200)
        End Select
    End Sub

    ''' <summary>Bank entries not in the books (charges, interest, direct credits) - to paste into Excel / mail.</summary>
    Private Sub btnCopy_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCopy.Click
        Dim miss = NotInBooks
        If miss.Count = 0 Then
            MessageBox.Show("Every statement line was found in the books.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim sb As New Global.System.Text.StringBuilder()
        sb.AppendLine("Date" & ControlTab() & "Chq/Ref" & ControlTab() & "Description" & ControlTab() & "Withdrawal" & ControlTab() & "Deposit")
        For Each l As StatementLine In miss
            sb.AppendLine(l.TxnDate.ToString("dd/MM/yyyy") & ControlTab() & l.ChequeNo & ControlTab() & l.Description & ControlTab() &
                          If(l.Withdrawal = 0, "", l.Withdrawal.ToString("0.00")) & ControlTab() & If(l.Deposit = 0, "", l.Deposit.ToString("0.00")))
        Next
        Try
            Clipboard.SetText(sb.ToString())
            MessageBox.Show(miss.Count.ToString() & " lines copied - paste them into Excel or a mail.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Shared Function ControlTab() As String
        Return ChrW(9).ToString()
    End Function

    Private Sub btnApply_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnApply.Click
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

End Class
