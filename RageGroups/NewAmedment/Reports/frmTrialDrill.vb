Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms
Imports System.Linq

''' <summary>
''' Trial Balance with drill-down:  Trial (or Group summary)  >  Ledger  >  Voucher.
''' Same options as "Trial As on" (frmTrial2): date, group type / group / all groups, area, with / without
''' opening, Dr / Cr / Both, order by name / code, Advance / General format, Print (same Crystal reports)
''' and DOS print. Enter or double-click opens the next level; Back, Esc or Backspace returns.
''' The ledger uses the same entries as the trial (Pay_mode &lt;&gt; '-'), so its closing always equals the trial figure.
''' </summary>
Public Class frmTrialDrill

    ' ---------------------------------------------------------------- navigation
    Private Enum ViewKind
        Groups
        Accounts
        Ledger
        Voucher
    End Enum

    Private Class NavEntry
        Public Kind As ViewKind
        Public Title As String
        Public Table As DataTable
        Public RowIndex As Integer = -1
        Public FirstRow As Integer = -1
        Public AccountCode As String = ""
        Public AccountName As String = ""
        Public GroupName As String = ""
        Public Totals As String = ""
    End Class

    Private ReadOnly _stack As New List(Of NavEntry)
    Private _accounts As DataTable            ' account balances of the last Show (for Print / DOS print)
    Private _asOn As DateTime
    Private _withOpening As Boolean
    Private _paramText As String = ""
    Private _loading As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ---------------------------------------------------------------- opened from P&L / Balance Sheet
    ' Period mode: amounts between _fromDate and _asOn (opening = everything before), optionally without
    ' BANKREC vouchers - the same rule as the P&L / Balance Sheet, so the figures tie.
    Private _fromDate As DateTime = DateTime.MinValue
    Private _excludeBankRec As Boolean
    Private _fixedGroups As List(Of String)
    Private _pendingTitle As String
    Private _pendingLedgerCode As String
    Private _pendingLedgerName As String

    Private ReadOnly Property BankRecRule As String
        Get
            Return If(_excludeBankRec, " and vou_type<>'BANKREC'", "")
        End Get
    End Property

    ''' <summary>Opens straight at the accounts of the given groups for a period (used by P&amp;L / Balance Sheet).</summary>
    Public Sub StartWithGroups(ByVal title As String, ByVal groups As IEnumerable(Of String), ByVal fromD As DateTime, ByVal toD As DateTime)
        _fixedGroups = groups.ToList()
        _pendingTitle = title
        _fromDate = fromD.Date : _asOn = toD.Date
        _excludeBankRec = True
    End Sub

    ''' <summary>Opens straight at one account's ledger for a period (used by P&amp;L / Balance Sheet).</summary>
    Public Sub StartWithLedger(ByVal code As String, ByVal name As String, ByVal fromD As DateTime, ByVal toD As DateTime)
        _pendingLedgerCode = code : _pendingLedgerName = name
        _fromDate = fromD.Date : _asOn = toD.Date
        _excludeBankRec = True
    End Sub

    Private Sub frmTrialDrill_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Shown
        If _fixedGroups Is Nothing AndAlso _pendingLedgerCode Is Nothing Then Return
        pnlOptions.Visible = False
        btnDos.Visible = False
        _withOpening = True
        _loading = True
        dtpAsOn.Value = _asOn
        dtpLedgerFrom.Value = _fromDate
        _loading = False
        Try
            Cursor = Cursors.WaitCursor
            If _fixedGroups IsNot Nothing Then
                _accounts = LoadAccounts()
                Push(New NavEntry With {.Kind = ViewKind.Accounts, .Title = _pendingTitle, .GroupName = _pendingTitle,
                                        .Table = AccountTable(_accounts, _fixedGroups.Count > 1, "TOTAL  " & _pendingTitle)})
            Else
                OpenLedger(_pendingLedgerCode, _pendingLedgerName)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub


    ' =====================================================================================
    ' Load
    ' =====================================================================================
    Private Sub frmTrialDrill_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        _loading = True
        Try
            Text = "Trial Balance (drill down)  [" & GMod.Cmpname & "]  " & GMod.Session
            Dim today As DateTime = GMod.ServerNow().Date
            Dim sEnd As DateTime = SessionEnd()
            dtpAsOn.Value = If(today > sEnd, sEnd, today)
            dtpLedgerFrom.Value = SessionStart()

            ' group list - same rules as Trial As on
            Dim grpSql As String
            If GMod.staff1 = 1 AndAlso GMod.role = "VIEWER LEVEL-1" Then
                grpSql = "select distinct group_name from " & GMod.ACC_HEAD & " where group_name not in ('') order by group_name"
            ElseIf GMod.staff1 = 2 AndAlso GMod.role = "VIEWER LEVEL-1" Then
                grpSql = "select distinct group_name from " & GMod.ACC_HEAD & " where group_name not in ('PARTY') order by group_name"
            Else
                grpSql = "select distinct group_name from " & GMod.ACC_HEAD & " where group_name not in (select GroupNameConcealed from GroupNameConcealed where Cmp_id=@c) order by group_name"
            End If
            Dim groups As DataTable = Db.GetTable(grpSql, Db.P("@c", GMod.Cmpid))
            cmbGroup.DisplayMember = "group_name"
            cmbGroup.ValueMember = "group_name"
            cmbGroup.DataSource = groups

            Try
                Dim areas As DataTable = Db.GetTable("select prefix, Areaname from Area order by Areaname")
                cmbArea.DisplayMember = "Areaname"
                cmbArea.ValueMember = "prefix"
                cmbArea.DataSource = areas
            Catch
                chkArea.Enabled = False
            End Try
            cmbArea.Enabled = False
        Catch ex As Exception
            MessageBox.Show("Could not load groups: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            _loading = False
        End Try
        UpdateNav()
        lblTotals.Text = "Choose the options and press Show.  Enter / double-click = open,  Esc / Backspace = back."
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

    ' group type radios behave like Trial As on
    Private Sub GroupType_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles rdGeneral.CheckedChanged, rdParty.CheckedChanged, rdCustomer.CheckedChanged, rdInternal.CheckedChanged
        If rdParty.Checked Then
            cmbGroup.Text = "PARTY" : cmbGroup.Enabled = False
        ElseIf rdCustomer.Checked Then
            cmbGroup.Text = "CUSTOMER" : cmbGroup.Enabled = False
        ElseIf rdInternal.Checked Then
            cmbGroup.Text = "INTERNAL PARTY" : cmbGroup.Enabled = False
        Else
            cmbGroup.Enabled = Not chkAllGroups.Checked
        End If
    End Sub

    Private Sub chkAllGroups_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkAllGroups.CheckedChanged
        cmbGroup.Enabled = Not chkAllGroups.Checked AndAlso rdGeneral.Checked
        If Not chkAllGroups.Checked AndAlso rdGroups.Checked Then rdAccounts.Checked = True
    End Sub

    Private Sub chkArea_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkArea.CheckedChanged
        cmbArea.Enabled = chkArea.Checked
    End Sub

    Private Sub Format_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles rdAdvance.CheckedChanged
        If _stack.Count > 0 Then ShowEntry(_stack(_stack.Count - 1))
    End Sub

    ' =====================================================================================
    ' Trial (level 1)
    ' =====================================================================================
    Private Sub btnShow_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnShow.Click
        Try
            Cursor = Cursors.WaitCursor
            _asOn = dtpAsOn.Value.Date
            _withOpening = rdWithOpening.Checked
            If dtpLedgerFrom.Value.Date > _asOn Then dtpLedgerFrom.Value = SessionStart()
            _accounts = LoadAccounts()
            _paramText = If(chkAllGroups.Checked, "ALL GENERAL GROUPS", "GROUP: " & cmbGroup.Text) &
                         If(chkArea.Checked, "  AREA : [ " & cmbArea.Text & " ]", " [ ALL AREA ]")
            _stack.Clear()
            If chkAllGroups.Checked AndAlso rdGroups.Checked Then
                Push(New NavEntry With {.Kind = ViewKind.Groups, .Title = "Trial as on " & _asOn.ToString("dd/MM/yyyy") & " (groups)", .Table = GroupTable(_accounts)})
            Else
                Push(New NavEntry With {.Kind = ViewKind.Accounts, .Title = "Trial as on " & _asOn.ToString("dd/MM/yyyy") &
                                        If(chkAllGroups.Checked, "", " - " & cmbGroup.Text),
                                        .Table = AccountTable(_accounts, chkAllGroups.Checked)})
            End If
        Catch ex As Exception
            MessageBox.Show("Could not prepare the trial: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>One row per account: opening, debits / credits up to the date, closing (same rules as Trial As on).</summary>
    Private Function LoadAccounts() As DataTable
        Dim headFilter As String
        Dim fromD As DateTime = If(_fromDate > DateTime.MinValue, _fromDate, SessionStart())
        Dim ps As New List(Of Global.System.Data.SqlClient.SqlParameter) From {Db.P("@toNext", _asOn.AddDays(1)), Db.P("@c", GMod.Cmpid), Db.P("@from", fromD)}
        If _fixedGroups IsNot Nothing Then
            Dim names As New List(Of String)
            For i As Integer = 0 To _fixedGroups.Count - 1
                names.Add("@g" & i.ToString())
                ps.Add(Db.P("@g" & i.ToString(), _fixedGroups(i)))
            Next
            headFilter = "group_name in (" & String.Join(",", names.ToArray()) & ")"
        ElseIf chkAllGroups.Checked Then
            headFilter = "group_name not in (select GroupNameConcealed from GroupNameConcealed where Cmp_id=@c)" &
                         If(_withOpening, "", " and group_name<>'CASH IN HAND'")
        Else
            headFilter = "group_name=@g"
            ps.Add(Db.P("@g", cmbGroup.Text))
        End If
        If _fixedGroups Is Nothing AndAlso chkArea.Checked AndAlso cmbArea.SelectedValue IsNot Nothing Then
            headFilter &= " and left(account_code,2)=@area"
            ps.Add(Db.P("@area", cmbArea.SelectedValue.ToString()))
        End If
        Dim raw As DataTable = Db.GetTable(
            "select q.account_code, q.acname, q.group_name, q.odr, q.ocr, isnull(p.pre,0) pre, isnull(p.dramt,0) dramt, isnull(p.cramt,0) cramt from " &
            "(select acc_head_code, sum(case when vou_date < @from then dramt - cramt else 0 end) pre, " &
            " sum(case when vou_date >= @from then dramt else 0 end) dramt, sum(case when vou_date >= @from then cramt else 0 end) cramt from " & GMod.VENTRY &
            " where vou_date < @toNext and Pay_mode<>'-'" & BankRecRule & " group by acc_head_code) p " &
            "right join (select account_code, account_head_name acname, group_name, isnull(opening_dr,0) odr, isnull(opening_cr,0) ocr from " & GMod.ACC_HEAD &
            " where " & headFilter & ") q on p.acc_head_code=q.account_code", ps.ToArray())

        Dim t As New DataTable("accounts")
        t.Columns.Add("Code", GetType(String)) : t.Columns.Add("Name", GetType(String)) : t.Columns.Add("Grp", GetType(String))
        t.Columns.Add("Odr", GetType(Decimal)) : t.Columns.Add("Ocr", GetType(Decimal))
        t.Columns.Add("Opening", GetType(Decimal)) : t.Columns.Add("Debit", GetType(Decimal)) : t.Columns.Add("Credit", GetType(Decimal))
        t.Columns.Add("Closing", GetType(Decimal))
        For Each r As DataRow In raw.Rows
            Dim odr As Decimal = ToDec(r("odr")), ocr As Decimal = ToDec(r("ocr"))
            Dim op As Decimal = If(_withOpening, odr - ocr, 0D) + ToDec(r("pre"))
            Dim dr As Decimal = ToDec(r("dramt")), cr As Decimal = ToDec(r("cramt"))
            Dim cl As Decimal = op + dr - cr
            If cl = 0 AndAlso (_fixedGroups Is Nothing OrElse (dr = 0 AndAlso cr = 0)) Then Continue For
            If _fixedGroups Is Nothing AndAlso rdDr.Checked AndAlso cl <= 0 Then Continue For
            If _fixedGroups Is Nothing AndAlso rdCr.Checked AndAlso cl >= 0 Then Continue For
            t.Rows.Add(r("account_code").ToString().Trim(), r("acname").ToString().Trim(), r("group_name").ToString().Trim(), odr, ocr, op, dr, cr, cl)
        Next
        t.DefaultView.Sort = If(chkAllGroups.Checked OrElse (_fixedGroups IsNot Nothing AndAlso _fixedGroups.Count > 1), "Grp, ", "") & If(rdByCode.Checked, "Code", "Name")
        Return t.DefaultView.ToTable("accounts")
    End Function

    Private Shared Function NewAccountView() As DataTable
        Dim t As New DataTable()
        t.Columns.Add("Kind", GetType(String)) : t.Columns.Add("Code", GetType(String)) : t.Columns.Add("Name", GetType(String))
        t.Columns.Add("Grp", GetType(String))
        t.Columns.Add("Opening", GetType(Decimal)) : t.Columns.Add("Debit", GetType(Decimal)) : t.Columns.Add("Credit", GetType(Decimal))
        t.Columns.Add("CloseDr", GetType(Decimal)) : t.Columns.Add("CloseCr", GetType(Decimal))
        Return t
    End Function

    ''' <summary>Accounts with group headings and group totals (all groups) and a grand total.</summary>
    Private Function AccountTable(ByVal acc As DataTable, ByVal grouped As Boolean, Optional ByVal totalCaption As String = "GRAND TOTAL") As DataTable
        Dim t As DataTable = NewAccountView()
        Dim totals As Decimal() = New Decimal(4) {}
        Dim g As Decimal() = New Decimal(4) {}
        Dim currentGroup As String = Nothing
        Dim addTotal = Sub(kind As String, caption As String, v As Decimal())
                           t.Rows.Add(kind, "", caption, "", v(0), v(1), v(2), v(3), v(4))
                       End Sub
        For Each r As DataRow In acc.Rows
            Dim grp As String = r("Grp").ToString()
            If grouped AndAlso grp <> currentGroup Then
                If currentGroup IsNot Nothing Then addTotal("T", "Total  " & currentGroup, g)
                g = New Decimal(4) {}
                currentGroup = grp
                t.Rows.Add("H", "", grp, grp, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value)
            End If
            Dim cl As Decimal = CDec(r("Closing"))
            Dim v As Decimal() = {CDec(r("Opening")), CDec(r("Debit")), CDec(r("Credit")), If(cl > 0, cl, 0D), If(cl < 0, -cl, 0D)}
            t.Rows.Add("A", r("Code"), r("Name"), grp, v(0), v(1), v(2), v(3), v(4))
            For i As Integer = 0 To 4
                g(i) += v(i) : totals(i) += v(i)
            Next
        Next
        If grouped AndAlso currentGroup IsNot Nothing Then addTotal("T", "Total  " & currentGroup, g)
        addTotal("Z", totalCaption, totals)
        Return t
    End Function

    ''' <summary>One row per group (group summary view).</summary>
    Private Shared Function GroupTable(ByVal acc As DataTable) As DataTable
        Dim t As DataTable = NewAccountView()
        Dim totals As Decimal() = New Decimal(4) {}
        For Each grp In acc.Rows.Cast(Of DataRow)().GroupBy(Function(r) r("Grp").ToString())
            Dim v As Decimal() = New Decimal(4) {}
            For Each r As DataRow In grp
                Dim cl As Decimal = CDec(r("Closing"))
                v(0) += CDec(r("Opening")) : v(1) += CDec(r("Debit")) : v(2) += CDec(r("Credit"))
                If cl > 0 Then v(3) += cl Else v(4) += -cl
            Next
            t.Rows.Add("G", grp.Count().ToString() & " a/c", grp.Key, grp.Key, v(0), v(1), v(2), v(3), v(4))
            For i As Integer = 0 To 4
                totals(i) += v(i)
            Next
        Next
        t.Rows.Add("Z", "", "GRAND TOTAL", "", totals(0), totals(1), totals(2), totals(3), totals(4))
        Return t
    End Function

    ' =====================================================================================
    ' Ledger (level 2) and Voucher (level 3)
    ' =====================================================================================
    Private Function LedgerTable(ByVal code As String, ByVal fromD As DateTime) As DataTable
        Dim toNext As DateTime = _asOn.AddDays(1)
        Dim openObj As Object = Db.Scalar(
            "select " & If(_withOpening, "isnull((select sum(isnull(opening_dr,0) - isnull(opening_cr,0)) from " & GMod.ACC_HEAD & " where account_code=@a),0) + ", "") &
            "isnull((select sum(dramt - cramt) from " & GMod.VENTRY & " where Acc_head_code=@a and vou_date < @from and Pay_mode<>'-'" & BankRecRule & "),0)",
            Db.P("@a", code), Db.P("@from", fromD))
        Dim opening As Decimal = ToDec(openObj)
        Dim raw As DataTable = Db.GetTable(
            "select v.Vou_date, v.Vou_type, v.Vou_no, isnull(v.Cheque_no,'') Cheque_no, cast(isnull(v.Narration,'') as varchar(1000)) Narration, " &
            "v.dramt, v.cramt from " & GMod.VENTRY & " v " &
            "where v.Acc_head_code=@a and v.vou_date >= @from and v.vou_date < @toNext and v.Pay_mode<>'-' " & If(_excludeBankRec, "and v.vou_type<>'BANKREC' ", "") &
            "and (v.dramt<>0 or v.cramt<>0) order by v.vou_date, v.Vou_type, v.Vou_no",
            Db.P("@a", code), Db.P("@from", fromD), Db.P("@toNext", toNext))

        Dim t As New DataTable()
        t.Columns.Add("Kind", GetType(String)) : t.Columns.Add("Date", GetType(DateTime)) : t.Columns.Add("Type", GetType(String))
        t.Columns.Add("VouNo", GetType(String)) : t.Columns.Add("ChqNo", GetType(String))
        t.Columns.Add("Narration", GetType(String)) : t.Columns.Add("Debit", GetType(Decimal)) : t.Columns.Add("Credit", GetType(Decimal))
        t.Columns.Add("Balance", GetType(Decimal))
        t.Rows.Add("O", fromD, "", "", "", "Opening Balance", If(opening > 0, CObj(opening), DBNull.Value), If(opening < 0, CObj(-opening), DBNull.Value), opening)
        Dim bal As Decimal = opening, totDr As Decimal = 0, totCr As Decimal = 0
        For Each r As DataRow In raw.Rows
            Dim dr As Decimal = ToDec(r("dramt")), cr As Decimal = ToDec(r("cramt"))
            bal += dr - cr : totDr += dr : totCr += cr
            Dim chq As String = r("Cheque_no").ToString().Trim()
            t.Rows.Add("L", CDate(r("Vou_date")), r("Vou_type").ToString().Trim(), r("Vou_no").ToString().Trim(),
                       If(chq = "-" OrElse chq = "0", "", chq), r("Narration").ToString().Trim(),
                       If(dr <> 0, CObj(dr), DBNull.Value), If(cr <> 0, CObj(cr), DBNull.Value), bal)
        Next
        t.Rows.Add("Z", _asOn, "", "", "", "Total  /  Closing Balance", totDr + If(opening > 0, opening, 0D), totCr + If(opening < 0, -opening, 0D), bal)
        Return t
    End Function

    Private Function VoucherTable(ByVal vouType As String, ByVal vouNo As String) As DataTable
        Dim raw As DataTable = Db.GetTable(
            "select Acc_head_code, isnull(Acc_head,'') Acc_head, dramt, cramt, isnull(Cheque_no,'') Cheque_no, cast(isnull(Narration,'') as varchar(1000)) Narration, " &
            "Vou_date, isnull(Uname,'') Uname from " & GMod.VENTRY & " where Vou_type=@t and Vou_no=@v order by case when dramt > 0 then 0 else 1 end",
            Db.P("@t", vouType), Db.P("@v", vouNo))
        Dim t As New DataTable()
        t.Columns.Add("Kind", GetType(String)) : t.Columns.Add("Code", GetType(String)) : t.Columns.Add("Account", GetType(String))
        t.Columns.Add("Debit", GetType(Decimal)) : t.Columns.Add("Credit", GetType(Decimal))
        t.Columns.Add("ChqNo", GetType(String)) : t.Columns.Add("Narration", GetType(String))
        t.Columns.Add("Date", GetType(DateTime)) : t.Columns.Add("EnteredBy", GetType(String))
        Dim totDr As Decimal = 0, totCr As Decimal = 0
        For Each r As DataRow In raw.Rows
            Dim dr As Decimal = ToDec(r("dramt")), cr As Decimal = ToDec(r("cramt"))
            totDr += dr : totCr += cr
            Dim chq As String = r("Cheque_no").ToString().Trim()
            t.Rows.Add("L", r("Acc_head_code").ToString().Trim(), r("Acc_head").ToString().Trim(),
                       If(dr <> 0, CObj(dr), DBNull.Value), If(cr <> 0, CObj(cr), DBNull.Value),
                       If(chq = "-" OrElse chq = "0", "", chq), r("Narration").ToString().Trim(), r("Vou_date"), r("Uname").ToString().Trim())
        Next
        t.Rows.Add("Z", "", "TOTAL", totDr, totCr, "", "", DBNull.Value, "")
        Return t
    End Function

    ' ---------------------------------------------------------------- drill
    Private Sub dg_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dg.CellDoubleClick
        If e.RowIndex >= 0 Then DrillDown()
    End Sub

    Private Sub dg_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles dg.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True : e.SuppressKeyPress = True
            DrillDown()
        ElseIf e.KeyCode = Keys.Back Then
            e.Handled = True : e.SuppressKeyPress = True
            GoBack()
        End If
    End Sub

    Private Sub frmTrialDrill_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape AndAlso _stack.Count > 1 Then
            e.Handled = True : e.SuppressKeyPress = True
            GoBack()
        End If
    End Sub

    Private Function CurrentRow() As DataRow
        If dg.CurrentRow Is Nothing Then Return Nothing
        Dim drv As DataRowView = TryCast(dg.CurrentRow.DataBoundItem, DataRowView)
        Return If(drv Is Nothing, Nothing, drv.Row)
    End Function

    Private Sub DrillDown()
        If _stack.Count = 0 Then Return
        Dim cur As NavEntry = _stack(_stack.Count - 1)
        Dim r As DataRow = CurrentRow()
        If r Is Nothing Then Return
        Dim kind As String = r("Kind").ToString()
        Try
            Cursor = Cursors.WaitCursor
            Select Case cur.Kind
                Case ViewKind.Groups
                    If kind <> "G" Then Return
                    Dim grp As String = r("Grp").ToString()
                    Dim sub1 As DataTable = _accounts.Clone()
                    For Each a As DataRow In _accounts.Rows
                        If a("Grp").ToString() = grp Then sub1.ImportRow(a)
                    Next
                    Push(New NavEntry With {.Kind = ViewKind.Accounts, .Title = grp, .GroupName = grp, .Table = AccountTable(sub1, False, "TOTAL  " & grp)})
                Case ViewKind.Accounts
                    If kind <> "A" Then Return
                    OpenLedger(r("Code").ToString(), r("Name").ToString())
                Case ViewKind.Ledger
                    If kind <> "L" Then Return
                    Dim vt As String = r("Type").ToString(), vn As String = r("VouNo").ToString()
                    Push(New NavEntry With {.Kind = ViewKind.Voucher, .Title = vt & " " & vn & "  (" & CDate(r("Date")).ToString("dd/MM/yyyy") & ")",
                                            .Table = VoucherTable(vt, vn)})
                Case ViewKind.Voucher
                    If kind <> "L" Then Return
                    OpenLedger(r("Code").ToString(), r("Account").ToString())
            End Select
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub OpenLedger(ByVal code As String, ByVal name As String)
        If code = "" Then Return
        Push(New NavEntry With {.Kind = ViewKind.Ledger, .Title = name & " (" & code & ")", .AccountCode = code, .AccountName = name,
                                .Table = LedgerTable(code, dtpLedgerFrom.Value.Date)})
    End Sub

    Private Sub dtpLedgerFrom_ValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dtpLedgerFrom.ValueChanged
        If _loading OrElse _stack.Count = 0 Then Return
        Dim cur As NavEntry = _stack(_stack.Count - 1)
        If cur.Kind <> ViewKind.Ledger Then Return
        Try
            cur.Table = LedgerTable(cur.AccountCode, dtpLedgerFrom.Value.Date)
            cur.RowIndex = -1
            ShowEntry(cur)
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        GoBack()
    End Sub

    Private Sub Push(ByVal entry As NavEntry)
        If _stack.Count > 0 Then SaveScroll(_stack(_stack.Count - 1))
        _stack.Add(entry)
        txtSearch.Text = ""
        ShowEntry(entry)
    End Sub

    Private Sub GoBack()
        If _stack.Count <= 1 Then Return
        _stack.RemoveAt(_stack.Count - 1)
        txtSearch.Text = ""
        ShowEntry(_stack(_stack.Count - 1))
    End Sub

    Private Sub SaveScroll(ByVal e As NavEntry)
        If dg.CurrentRow IsNot Nothing Then e.RowIndex = dg.CurrentRow.Index
        e.FirstRow = dg.FirstDisplayedScrollingRowIndex
    End Sub

    ' ---------------------------------------------------------------- show a level
    Private Sub ShowEntry(ByVal e As NavEntry)
        dg.DataSource = Nothing
        dg.Columns.Clear()
        dg.AutoGenerateColumns = False
        Dim adv As Boolean = rdAdvance.Checked
        Select Case e.Kind
            Case ViewKind.Groups, ViewKind.Accounts
                If e.Kind = ViewKind.Accounts Then AddCol("Code", "Code", 90, Nothing)
                AddCol("Name", If(e.Kind = ViewKind.Groups, "Group", "Account Name"), 300, Nothing, True)
                If e.Kind = ViewKind.Groups Then AddCol("Code", "Accounts", 80, Nothing)
                If adv Then
                    AddCol("Opening", "Opening", 140, "DRCR")
                    AddCol("Debit", "Debit", 130, "#,##0.00")
                    AddCol("Credit", "Credit", 130, "#,##0.00")
                End If
                AddCol("CloseDr", "Closing Dr", 140, "#,##0.00")
                AddCol("CloseCr", "Closing Cr", 140, "#,##0.00")
            Case ViewKind.Ledger
                AddCol("Date", "Date", 85, "dd/MM/yyyy")
                AddCol("Type", "Type", 75, Nothing)
                AddCol("VouNo", "Vou No", 75, Nothing)
                AddCol("ChqNo", "Chq No", 80, Nothing)
                AddCol("Narration", "Narration", 250, Nothing, True)
                AddCol("Debit", "Debit", 120, "#,##0.00")
                AddCol("Credit", "Credit", 120, "#,##0.00")
                AddCol("Balance", "Balance", 140, "DRCR")
            Case ViewKind.Voucher
                AddCol("Code", "Code", 90, Nothing)
                AddCol("Account", "Account", 280, Nothing)
                AddCol("Debit", "Debit", 130, "#,##0.00")
                AddCol("Credit", "Credit", 130, "#,##0.00")
                AddCol("ChqNo", "Chq No", 90, Nothing)
                AddCol("Narration", "Narration", 300, Nothing, True)
                AddCol("EnteredBy", "Entered by", 90, Nothing)
        End Select
        dg.DataSource = e.Table
        ApplySearch()
        e.Totals = TotalsText(e)
        lblTotals.Text = e.Totals
        If e.RowIndex >= 0 AndAlso e.RowIndex < dg.Rows.Count Then
            Try
                If e.FirstRow >= 0 AndAlso e.FirstRow < dg.Rows.Count Then dg.FirstDisplayedScrollingRowIndex = e.FirstRow
                dg.CurrentCell = dg(0, e.RowIndex)
            Catch
            End Try
        ElseIf dg.Rows.Count > 0 Then
            ' first real line (skip headings / opening)
            For i As Integer = 0 To dg.Rows.Count - 1
                Dim k As String = DirectCast(dg.Rows(i).DataBoundItem, DataRowView)("Kind").ToString()
                If k = "A" OrElse k = "G" OrElse k = "L" Then dg.CurrentCell = dg(0, i) : Exit For
            Next
        End If
        UpdateNav()
        dg.Focus()
    End Sub

    Private Sub AddCol(ByVal prop As String, ByVal header As String, ByVal width As Integer, ByVal fmt As String, Optional ByVal fill As Boolean = False)
        Dim c As New DataGridViewTextBoxColumn() With {.Name = prop, .DataPropertyName = prop, .HeaderText = header, .Width = width, .ReadOnly = True,
                                                       .SortMode = DataGridViewColumnSortMode.NotSortable}
        If fmt IsNot Nothing AndAlso fmt <> "DRCR" Then c.DefaultCellStyle.Format = fmt
        If fmt IsNot Nothing Then c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        If fmt = "dd/MM/yyyy" Then c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        If fmt = "DRCR" Then c.Tag = "DRCR"
        If fill Then c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        dg.Columns.Add(c)
    End Sub

    Private Sub dg_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs) Handles dg.CellFormatting
        If e.RowIndex < 0 OrElse e.RowIndex >= dg.Rows.Count Then Return
        Dim drv As DataRowView = TryCast(dg.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If drv Is Nothing Then Return
        Dim kind As String = drv("Kind").ToString()
        If CStr(dg.Columns(e.ColumnIndex).Tag) = "DRCR" AndAlso e.Value IsNot Nothing AndAlso Not IsDBNull(e.Value) Then
            Dim v As Decimal = CDec(e.Value)
            e.Value = If(v = 0, If(dg.Columns(e.ColumnIndex).Name = "Balance", "0.00", ""), Math.Abs(v).ToString("#,##0.00") & If(v > 0, " Dr", " Cr"))
            e.FormattingApplied = True
        End If
        If (kind = "Z" OrElse kind = "T") AndAlso dg.Columns(e.ColumnIndex).Name = "Date" Then
            e.Value = "" : e.FormattingApplied = True
        End If
        Select Case kind
            Case "H"
                e.CellStyle.BackColor = Color.FromArgb(232, 238, 247)
                e.CellStyle.Font = New Font(dg.Font, FontStyle.Bold)
            Case "T", "O"
                e.CellStyle.Font = New Font(dg.Font, FontStyle.Bold)
                e.CellStyle.BackColor = Color.FromArgb(245, 246, 248)
            Case "Z"
                e.CellStyle.Font = New Font(dg.Font, FontStyle.Bold)
                e.CellStyle.BackColor = Color.FromArgb(255, 244, 200)
        End Select
    End Sub

    Private Function TotalsText(ByVal e As NavEntry) As String
        Dim z As DataRow = e.Table.Rows.Cast(Of DataRow)().LastOrDefault(Function(r) r("Kind").ToString() = "Z")
        If z Is Nothing Then Return ""
        Select Case e.Kind
            Case ViewKind.Groups, ViewKind.Accounts
                Dim dr As Decimal = ToDec(z("CloseDr")), cr As Decimal = ToDec(z("CloseCr"))
                Dim n As Integer = e.Table.Rows.Cast(Of DataRow)().Count(Function(r) r("Kind").ToString() = If(e.Kind = ViewKind.Groups, "G", "A"))
                Dim wholeTrial As Boolean = chkAllGroups.Checked AndAlso e.GroupName = ""
                Return n.ToString() & If(e.Kind = ViewKind.Groups, " groups", " accounts") & "     Total Dr  " & dr.ToString("#,##0.00") &
                       "     Total Cr  " & cr.ToString("#,##0.00") &
                       If(wholeTrial, "     Difference  " & (dr - cr).ToString("#,##0.00"), "     Net balance  " & DrCr(dr - cr))
            Case ViewKind.Ledger
                Dim o As DataRow = e.Table.Rows(0)
                Dim ob As Decimal = ToDec(o("Balance")), cb As Decimal = ToDec(z("Balance"))
                Return "Opening  " & DrCr(ob) & "     Debit  " & (ToDec(z("Debit")) - If(ob > 0, ob, 0D)).ToString("#,##0.00") &
                       "     Credit  " & (ToDec(z("Credit")) - If(ob < 0, -ob, 0D)).ToString("#,##0.00") & "     Closing  " & DrCr(cb)
            Case Else
                Dim first As DataRow = e.Table.Rows.Cast(Of DataRow)().FirstOrDefault(Function(r) r("Kind").ToString() = "L")
                Return "Debit  " & ToDec(z("Debit")).ToString("#,##0.00") & "     Credit  " & ToDec(z("Credit")).ToString("#,##0.00") &
                       If(first IsNot Nothing AndAlso first("EnteredBy").ToString() <> "", "     Entered by " & first("EnteredBy").ToString(), "") &
                       "     (Enter on an account opens its ledger)"
        End Select
    End Function

    Private Shared Function DrCr(ByVal v As Decimal) As String
        Return Math.Abs(v).ToString("#,##0.00") & If(v >= 0, " Dr", " Cr")
    End Function

    Private Sub UpdateNav()
        btnBack.Enabled = _stack.Count > 1
        lblPath.Text = If(_stack.Count = 0, "Trial Balance", String.Join("  >  ", _stack.Select(Function(s) s.Title).ToArray()))
        Dim ledger As Boolean = _stack.Count > 0 AndAlso _stack(_stack.Count - 1).Kind = ViewKind.Ledger
        lblLedgerFrom.Visible = ledger
        dtpLedgerFrom.Visible = ledger
        btnDos.Enabled = _accounts IsNot Nothing
    End Sub

    ' ---------------------------------------------------------------- search
    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        ApplySearch()
    End Sub

    Private Sub ApplySearch()
        If _stack.Count = 0 Then Return
        Dim cur As NavEntry = _stack(_stack.Count - 1)
        Dim s As String = txtSearch.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
        If s = "" Then
            cur.Table.DefaultView.RowFilter = ""
            Return
        End If
        Dim lk = Function(col As String) "Convert(" & col & ", 'System.String') like '%" & s & "%'"
        Select Case cur.Kind
            Case ViewKind.Groups, ViewKind.Accounts
                cur.Table.DefaultView.RowFilter = "Kind='Z' or ((Kind='A' or Kind='G') and (" & lk("Name") & " or " & lk("Code") & "))"
            Case ViewKind.Ledger
                cur.Table.DefaultView.RowFilter = "Kind<>'L' or " & lk("Narration") & " or " & lk("VouNo") & " or " &
                                                  lk("ChqNo") & " or " & lk("Debit") & " or " & lk("Credit")
            Case Else
                cur.Table.DefaultView.RowFilter = "Kind<>'L' or " & lk("Account") & " or " & lk("Code")
        End Select
    End Sub

    ' =====================================================================================
    ' Print / DOS print / Export
    ' =====================================================================================
    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrint.Click
        If _stack.Count = 0 Then Return
        Dim cur As NavEntry = _stack(_stack.Count - 1)
        If _stack.Count = 1 AndAlso cur.Kind = ViewKind.Accounts Then
            PrintTrialReport()            ' same Crystal reports as Trial As on
        Else
            Dim p As New GridPrinter(dg, GMod.Cmpname, String.Join("  >  ", _stack.Select(Function(s) s.Title).ToArray()), cur.Totals)
            p.Preview(Me)
        End If
    End Sub

    ''' <summary>The "trial2" table the CrTrial2 / CrTrial2Simple reports expect.</summary>
    Private Function Trial2Table() As DataTable
        Dim t As New DataTable("trial2")
        t.Columns.Add("account_code", GetType(String)) : t.Columns.Add("acname", GetType(String))
        t.Columns.Add("DrAmt", GetType(Decimal)) : t.Columns.Add("CrAmt", GetType(Decimal)) : t.Columns.Add("group_name", GetType(String))
        t.Columns.Add("d", GetType(Decimal)) : t.Columns.Add("c", GetType(Decimal)) : t.Columns.Add("odr", GetType(Decimal)) : t.Columns.Add("ocr", GetType(Decimal))
        For Each r As DataRow In _accounts.Rows
            Dim cl As Decimal = CDec(r("Closing"))
            Dim odr As Decimal = If(_withOpening, CDec(r("Odr")), 0D), ocr As Decimal = If(_withOpening, CDec(r("Ocr")), 0D)
            t.Rows.Add(r("Code"), r("Name"), If(cl > 0, cl, 0D), If(cl < 0, -cl, 0D), r("Grp"),
                       CDec(r("Debit")) + odr, CDec(r("Credit")) + ocr, CDec(r("Odr")), CDec(r("Ocr")))
        Next
        Return t
    End Function

    Private Sub PrintTrialReport()
        Dim data As DataTable = Trial2Table()
        Dim r As CrystalDecisions.CrystalReports.Engine.ReportClass
        If rdAdvance.Checked Then r = New CrTrial2() Else r = New CrTrial2Simple()
        Try
            r.SetDataSource(data)
            r.SetParameterValue("cmpname", GMod.Cmpname)
            r.SetParameterValue("s1", "Trial Balance as on " & _asOn.ToString("dd/MM/yyyy"))
            r.SetParameterValue("s2", _paramText)
            r.SetParameterValue("uid", GMod.username)
            Using f As New Form()
                f.Text = "Trial Balance as on " & _asOn.ToString("dd/MM/yyyy")
                f.WindowState = FormWindowState.Maximized
                f.ShowIcon = False
                Dim v As New CrystalDecisions.Windows.Forms.CrystalReportViewer() With {.Dock = DockStyle.Fill, .ReportSource = r}
                f.Controls.Add(v)
                f.ShowDialog(Me)
                v.Dispose()
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not open the report: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            r.Dispose()
        End Try
    End Sub

    ''' <summary>Text print for dot-matrix printers - same layout as Trial As on (trial.txt + printfile.bat).</summary>
    Private Sub btnDos_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDos.Click
        If _accounts Is Nothing OrElse _accounts.Rows.Count = 0 Then Return
        Dim grouped As Boolean = chkAllGroups.Checked
        Dim page As Integer = 0, ln As Integer = 1
        Dim dr As Decimal = 0, cr As Decimal = 0, gdr As Decimal = 0, gcr As Decimal = 0
        Dim ff As String = ChrW(12).ToString()
        Using sw As StreamWriter = File.CreateText("trial.txt")
            Dim heads = Sub(gr As String)
                            page += 1
                            sw.WriteLine("")
                            sw.WriteLine(New String(" "c, 31) & ChrW(14) & GMod.Cmpname.ToUpper())
                            sw.WriteLine(New String(" "c, 31) & "TRIAL AS ON : " & _asOn.ToString("dd/MM/yyyy"))
                            sw.WriteLine("    GROUP NAME :" & ChrW(20) & " " & gr & New String(" "c, 42) & "Page No: " & page.ToString())
                            If chkArea.Checked Then sw.WriteLine("    AREA : " & cmbArea.Text)
                            sw.WriteLine(New String("-"c, 85))
                            sw.WriteLine("   A/c CODE    A/c NAME                             DEBIT R/s            CREDIT R/s ")
                            sw.WriteLine(New String("-"c, 85))
                        End Sub
            Dim footer = Sub(d As Decimal, c As Decimal)
                             sw.WriteLine(New String("-"c, 85))
                             sw.WriteLine(New String(" "c, 44) & "TOTAL:" & d.ToString("0.00").PadLeft(12) & "     " & c.ToString("0.00").PadLeft(12))
                             sw.WriteLine(New String("-"c, 85))
                             Dim b As Decimal = d - c
                             sw.WriteLine(New String(" "c, 41) & If(b > 0, "BALANCE: " & b.ToString("0.00").PadLeft(12) & " Dr",
                                                                   New String(" "c, 20) & "BALANCE:" & Math.Abs(b).ToString("0.00").PadLeft(12) & " Cr"))
                         End Sub
            Dim rows = _accounts.Rows.Cast(Of DataRow)().ToList()
            heads(If(grouped, rows(0)("Grp").ToString(), cmbGroup.Text))
            For i As Integer = 0 To rows.Count - 1
                Dim r As DataRow = rows(i)
                Dim s As String = ("   " & r("Code").ToString() & "    " & r("Name").ToString()).PadRight(49)
                Dim bl As Decimal = CDec(r("Closing"))
                If bl > 0 Then
                    s &= bl.ToString("0.00").PadLeft(12) : dr += bl : gdr += bl
                Else
                    s &= New String(" "c, 18) & Math.Abs(bl).ToString("0.00").PadLeft(12) : cr += -bl : gcr += -bl
                End If
                sw.WriteLine(s) : sw.WriteLine("") : ln += 2
                If ln > 60 Then
                    sw.WriteLine(ff) : heads(If(grouped, r("Grp").ToString(), cmbGroup.Text)) : ln = 1
                End If
                If grouped AndAlso i < rows.Count - 1 AndAlso rows(i + 1)("Grp").ToString() <> r("Grp").ToString() Then
                    footer(gdr, gcr) : gdr = 0 : gcr = 0
                    sw.WriteLine(ff) : heads(rows(i + 1)("Grp").ToString()) : ln = 1
                End If
            Next
            footer(dr, cr)
            sw.WriteLine(ff)
        End Using
        Try
            Dim p As New Global.System.Diagnostics.Process()
            p.StartInfo.FileName = "printfile.bat"
            p.StartInfo.Arguments = "trial.txt"
            p.StartInfo.UseShellExecute = False
            p.StartInfo.RedirectStandardOutput = True
            p.Start()
        Catch ex As Exception
            MessageBox.Show("trial.txt was written, but printfile.bat could not be started: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>The level on screen to a CSV file that opens in Excel.</summary>
    Private Sub btnExport_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExport.Click
        If _stack.Count = 0 OrElse dg.Columns.Count = 0 Then Return
        Using dlg As New SaveFileDialog()
            dlg.Filter = "Excel CSV (*.csv)|*.csv"
            dlg.FileName = String.Join(" - ", _stack.Select(Function(s) s.Title).ToArray()).Replace("/", "-").Replace(">", "").Replace(":", "")
            If dlg.FileName.Length > 120 Then dlg.FileName = dlg.FileName.Substring(0, 120)
            dlg.FileName &= ".csv"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim cols = dg.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).OrderBy(Function(c) c.DisplayIndex).ToList()
            Dim q = Function(s As String) """" & If(s, "").Replace("""", """""") & """"
            Using sw As New StreamWriter(dlg.FileName, False, Global.System.Text.Encoding.UTF8)
                sw.WriteLine(q(GMod.Cmpname))
                sw.WriteLine(q(String.Join("  >  ", _stack.Select(Function(s) s.Title).ToArray())))
                sw.WriteLine(String.Join(",", cols.Select(Function(c) q(c.HeaderText)).ToArray()))
                For Each row As DataGridViewRow In dg.Rows
                    sw.WriteLine(String.Join(",", cols.Select(Function(c) q(Convert.ToString(row.Cells(c.Index).FormattedValue))).ToArray()))
                Next
            End Using
            lblTotals.Text = "Saved " & dlg.FileName
        End Using
    End Sub

    Private Sub btnClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub frmTrialDrill_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If File.Exists("trial.txt") Then File.Delete("trial.txt")
        Catch
        End Try
    End Sub

    Private Shared Function ToDec(ByVal o As Object) As Decimal
        If o Is Nothing OrElse IsDBNull(o) Then Return 0
        Dim d As Decimal
        Decimal.TryParse(o.ToString(), d)
        Return d
    End Function

    ' =====================================================================================
    ' Simple print of the grid on screen (ledger / voucher / group views)
    ' =====================================================================================
    Friend Class GridPrinter
        Private ReadOnly _grid As DataGridView
        Private ReadOnly _title As String, _sub As String, _foot As String
        Private _rows As List(Of DataGridViewRow)
        Private _index As Integer, _page As Integer

        Public Sub New(ByVal grid As DataGridView, ByVal title As String, ByVal subTitle As String, ByVal foot As String)
            _grid = grid : _title = title : _sub = subTitle : _foot = foot
        End Sub

        Public Sub Preview(ByVal owner As IWin32Window)
            Using doc As New PrintDocument()
                doc.DefaultPageSettings.Landscape = _grid.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).Sum(Function(c) c.Width) > 760
                doc.DefaultPageSettings.Margins = New Margins(40, 40, 40, 40)
                AddHandler doc.BeginPrint, Sub(s, e)
                                               _rows = _grid.Rows.Cast(Of DataGridViewRow)().ToList()
                                               _index = 0 : _page = 0
                                           End Sub
                AddHandler doc.PrintPage, AddressOf PrintPage
                Using dlg As New PrintPreviewDialog() With {.Document = doc, .WindowState = FormWindowState.Maximized}
                    dlg.ShowDialog(owner)
                End Using
            End Using
        End Sub

        Private Sub PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs)
            Dim g As Graphics = e.Graphics
            Dim m As Rectangle = e.MarginBounds
            _page += 1
            Dim cols = _grid.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).OrderBy(Function(c) c.DisplayIndex).ToList()
            Dim total As Single = cols.Sum(Function(c) CSng(c.Width))
            Dim scale As Single = m.Width / total
            Using fT As New Font("Arial", 12, FontStyle.Bold), fS As New Font("Arial", 9), f As New Font("Arial", 8), fB As New Font("Arial", 8, FontStyle.Bold),
                  pen As New Pen(Color.Black), light As New Pen(Color.Gainsboro)
                Dim y As Single = m.Top
                Dim center As New StringFormat() With {.Alignment = StringAlignment.Center}
                g.DrawString(_title, fT, Brushes.Black, New RectangleF(m.Left, y, m.Width, 22), center) : y += 22
                g.DrawString(_sub, fS, Brushes.Black, New RectangleF(m.Left, y, m.Width, 18), center) : y += 24
                Dim lineH As Single = f.GetHeight(g) + 4
                Dim drawRow = Sub(texts As List(Of String), font As Font, rightAlign As List(Of Boolean))
                                  Dim x As Single = m.Left
                                  For i As Integer = 0 To cols.Count - 1
                                      Dim w As Single = cols(i).Width * scale
                                      Dim sf As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap,
                                                                         .Alignment = If(rightAlign(i), StringAlignment.Far, StringAlignment.Near)}
                                      g.DrawString(texts(i), font, Brushes.Black, New RectangleF(x + 2, y, w - 4, lineH), sf)
                                      x += w
                                  Next
                              End Sub
                Dim rights = cols.Select(Function(c) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight).ToList()
                drawRow(cols.Select(Function(c) c.HeaderText).ToList(), fB, rights)
                y += lineH
                g.DrawLine(pen, m.Left, y - 1, m.Right, y - 1)
                While _index < _rows.Count
                    If y + lineH > m.Bottom - 20 Then
                        e.HasMorePages = True
                        g.DrawString("Page " & _page.ToString(), f, Brushes.Gray, m.Right - 50, m.Bottom)
                        Return
                    End If
                    Dim row As DataGridViewRow = _rows(_index)
                    Dim drv As DataRowView = TryCast(row.DataBoundItem, DataRowView)
                    Dim kind As String = If(drv Is Nothing, "", drv("Kind").ToString())
                    drawRow(cols.Select(Function(c) Convert.ToString(row.Cells(c.Index).FormattedValue)).ToList(),
                            If(kind = "L" OrElse kind = "A" OrElse kind = "G", f, fB), rights)
                    y += lineH
                    g.DrawLine(If(kind = "Z" OrElse kind = "T", pen, light), m.Left, y - 1, m.Right, y - 1)
                    _index += 1
                End While
                If _foot <> "" AndAlso y + lineH * 2 < m.Bottom Then g.DrawString(_foot, fS, Brushes.Black, m.Left, y + 6)
                g.DrawString("Page " & _page.ToString(), f, Brushes.Gray, m.Right - 50, m.Bottom)
                e.HasMorePages = False
            End Using
        End Sub
    End Class

End Class
