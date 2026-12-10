Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports System.Linq
Imports System.Text.RegularExpressions

''' <summary>
''' Working papers for the tax audit report (Form 3CD) from the books:
'''   Clause 21(d) / 40A(3) - expenses paid in cash above the limit in a day to one payee
'''   Clause 31 - loans / deposits (269SS accepted, 269T repaid): opening, accepted, repaid, maximum outstanding, cash entries
'''   Clause 44 - break-up of expenditure: GST-registered vs unregistered suppliers
'''   Clause 40 - turnover, gross profit, net profit and stock ratios with the previous year
'''   Clause 34 - TDS by nature: amount, TDS deducted, TDS deposited
''' Entries counted as in the P&amp;L: Pay_mode &lt;&gt; '-' and not BANKREC. Double-click an account line to open its ledger.
''' </summary>
Public Class frmTaxAudit3CD

    Private Class Acc
        Public Code As String
        Public Name As String
        Public Group As String
        Public Gstin As String
        Public Odr As Decimal
        Public Ocr As Decimal
    End Class

    Private Class Line
        Public VDate As DateTime
        Public VType As String
        Public VNo As String
        Public Code As String
        Public Dr As Decimal
        Public Cr As Decimal
        Public ReadOnly Property Key As String
            Get
                Return VType & "|" & VNo
            End Get
        End Property
    End Class

    Private _from As DateTime, _to As DateTime
    Private _acc As Dictionary(Of String, Acc)
    Private _lines As List(Of Line)
    Private ReadOnly _tables As New Dictionary(Of String, DataTable)
    Private ReadOnly _summary As New Dictionary(Of String, String)

    Private Shared ReadOnly GstinPattern As New Regex("^\d{2}[A-Z]{5}\d{4}[A-Z][0-9A-Z]Z[0-9A-Z]$", RegexOptions.IgnoreCase)

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub frmTaxAudit3CD_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Text = "Tax Audit - Form 3CD working papers  [" & GMod.Cmpname & "]  " & GMod.Session
        dtpFrom.Value = SessionStart()
        Dim today As DateTime = GMod.ServerNow().Date
        dtpTo.Value = If(today > SessionStart().AddYears(1).AddDays(-1), SessionStart().AddYears(1).AddDays(-1), today)
        txtCashLimit.Text = "10000"
        txtTransportLimit.Text = "35000"
        txtLoanLimit.Text = "20000"
        For Each g As DataGridView In AllGrids()
            g.AutoGenerateColumns = True
            AddHandler g.CellDoubleClick, AddressOf Grid_CellDoubleClick
            AddHandler g.DataBindingComplete, AddressOf Grid_DataBindingComplete
            AddHandler g.CellFormatting, AddressOf Grid_CellFormatting
        Next
        lblStatus.Text = "Set the period (financial year) and press Show.  Stock figures are used only for clause 40."
    End Sub

    Private Function AllGrids() As DataGridView()
        Return {dgCash, dgLoans, dgGst, dgRatios, dgTds}
    End Function

    Private Function SessionStart() As DateTime
        If GMod.SessionStartDate > DateTime.MinValue Then Return GMod.SessionStartDate.Date
        Dim y As Integer
        If GMod.Session IsNot Nothing AndAlso GMod.Session.Length >= 2 AndAlso Integer.TryParse(GMod.Session.Substring(0, 2), y) Then Return New DateTime(2000 + y, 4, 1)
        Return New DateTime(DateTime.Today.Year, 4, 1)
    End Function

    Private Shared Function Num(ByVal t As TextBox) As Decimal
        Dim d As Decimal
        Decimal.TryParse(t.Text.Replace(",", ""), d)
        Return d
    End Function

    Private Shared Function IsCash(ByVal a As Acc) As Boolean
        Return a IsNot Nothing AndAlso a.Group.IndexOf("CASH", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Private Shared Function IsBank(ByVal a As Acc) As Boolean
        Return a IsNot Nothing AndAlso (a.Group.IndexOf("BANK", StringComparison.OrdinalIgnoreCase) >= 0)
    End Function

    Private Function A(ByVal code As String) As Acc
        Dim x As Acc = Nothing
        _acc.TryGetValue(code, x)
        Return x
    End Function

    ' =====================================================================================
    ' Show
    ' =====================================================================================
    Private Sub btnShow_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnShow.Click
        _from = dtpFrom.Value.Date : _to = dtpTo.Value.Date
        If _from > _to Then
            MessageBox.Show("'From' date is after the 'To' date.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Cursor = Cursors.WaitCursor
        Try
            LoadData()
            Run("cash", dgCash, AddressOf BuildCash)
            Run("loans", dgLoans, AddressOf BuildLoans)
            Run("gst", dgGst, AddressOf BuildGst)
            Run("ratios", dgRatios, AddressOf BuildRatios)
            Run("tds", dgTds, AddressOf BuildTds)
            ShowSummary()
        Catch ex As Exception
            MessageBox.Show("Could not read the books: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>Each clause on its own, so one failing (e.g. no TDS table) does not stop the others.</summary>
    Private Sub Run(ByVal key As String, ByVal grid As DataGridView, ByVal build As Func(Of DataTable))
        Try
            Dim t As DataTable = build()
            _tables(key) = t
            grid.DataSource = t
        Catch ex As Exception
            _tables.Remove(key)
            grid.DataSource = Nothing
            _summary(key) = "Could not prepare: " & ex.Message
        End Try
    End Sub

    Private Sub LoadData()
        Dim heads As DataTable = Db.GetTable("select account_code, account_head_name, group_name, isnull(account_type,'') account_type, " &
                                             "isnull(opening_dr,0) odr, isnull(opening_cr,0) ocr from " & GMod.ACC_HEAD)
        _acc = New Dictionary(Of String, Acc)(StringComparer.OrdinalIgnoreCase)
        For Each r As DataRow In heads.Rows
            Dim code As String = r("account_code").ToString().Trim()
            If code = "" OrElse _acc.ContainsKey(code) Then Continue For
            _acc(code) = New Acc With {.Code = code, .Name = r("account_head_name").ToString().Trim(), .Group = r("group_name").ToString().Trim(),
                                       .Gstin = r("account_type").ToString().Trim().ToUpperInvariant(), .Odr = ToDec(r("odr")), .Ocr = ToDec(r("ocr"))}
        Next
        Dim t As DataTable = Db.GetTable("select vou_date, Vou_type, Vou_no, Acc_head_code, dramt, cramt from " & GMod.VENTRY &
                                         " where vou_date >= @from and vou_date < @toNext and Pay_mode<>'-' and vou_type<>'BANKREC' and (dramt<>0 or cramt<>0)",
                                         Db.P("@from", _from), Db.P("@toNext", _to.AddDays(1)))
        _lines = New List(Of Line)(t.Rows.Count)
        For Each r As DataRow In t.Rows
            _lines.Add(New Line With {.VDate = CDate(r("vou_date")).Date, .VType = r("Vou_type").ToString().Trim(), .VNo = r("Vou_no").ToString().Trim(),
                                      .Code = r("Acc_head_code").ToString().Trim(), .Dr = ToDec(r("dramt")), .Cr = ToDec(r("cramt"))})
        Next
    End Sub

    ' =====================================================================================
    ' Clause 21(d) / 40A(3): cash payments above the limit in a day to one payee
    ' =====================================================================================
    Private Function BuildCash() As DataTable
        Dim limit As Decimal = Num(txtCashLimit), transLimit As Decimal = Num(txtTransportLimit)
        Dim cashVouchers As New HashSet(Of String)(_lines.Where(Function(l) l.Cr > 0 AndAlso IsCash(A(l.Code))).Select(Function(l) l.Key))
        ' loans / deposits repaid in cash are clause 31 (269T), not expenditure
        Dim isLoanAcc = Function(x As Acc) x IsNot Nothing AndAlso Regex.IsMatch(x.Group, "LOAN|DEPOSIT|BORROW", RegexOptions.IgnoreCase)
        Dim pays = _lines.Where(Function(l) l.Dr > 0 AndAlso cashVouchers.Contains(l.Key) AndAlso Not IsCash(A(l.Code)) AndAlso Not IsBank(A(l.Code)) AndAlso Not isLoanAcc(A(l.Code))).ToList()
        Dim t As New DataTable()
        t.Columns.Add("Date", GetType(DateTime)) : t.Columns.Add("Code", GetType(String)) : t.Columns.Add("Payee / Account", GetType(String))
        t.Columns.Add("Group", GetType(String)) : t.Columns.Add("Cash paid", GetType(Decimal)) : t.Columns.Add("Limit", GetType(Decimal))
        t.Columns.Add("Vouchers", GetType(String))
        Dim total As Decimal = 0
        For Each g In pays.GroupBy(Function(l) l.VDate.ToString("yyyyMMdd") & "|" & l.Code).OrderBy(Function(x) x.Key)
            Dim acc As Acc = A(g.First().Code)
            Dim nm As String = If(acc Is Nothing, g.First().Code, acc.Name), grp As String = If(acc Is Nothing, "", acc.Group)
            Dim lim As Decimal = If(Regex.IsMatch(nm & " " & grp, "TRANSPORT|TRUCK|LORRY|FREIGHT|CARRIAGE", RegexOptions.IgnoreCase), transLimit, limit)
            Dim amt As Decimal = g.Sum(Function(l) l.Dr)
            If amt <= lim Then Continue For
            total += amt
            t.Rows.Add(g.First().VDate, g.First().Code, nm, grp, amt, lim, String.Join(", ", g.Select(Function(l) l.VType & " " & l.VNo).Distinct().ToArray()))
        Next
        _summary("cash") = t.Rows.Count.ToString() & " payee-days above the limit, total Rs " & total.ToString("#,##0.00") &
                           "   (limit Rs " & limit.ToString("#,##0") & ", transport Rs " & transLimit.ToString("#,##0") &
                           ").  Check each: exempt cases under rule 6DD are not excluded automatically."
        Return t
    End Function

    ' =====================================================================================
    ' Clause 31: loans and deposits (269SS / 269T)
    ' =====================================================================================
    Private Function BuildLoans() As DataTable
        Dim limit As Decimal = Num(txtLoanLimit)
        Dim isLoan = Function(x As Acc) x IsNot Nothing AndAlso Regex.IsMatch(x.Group, "LOAN|DEPOSIT|BORROW", RegexOptions.IgnoreCase) AndAlso Not IsBank(x)
        Dim byVoucher = _lines.GroupBy(Function(l) l.Key).ToDictionary(Function(g) g.Key, Function(g) g.ToList())
        ' balance before the period (opening of the head + earlier entries in this year's table)
        Dim pre As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
        If _from > SessionStart() Then
            For Each r As DataRow In Db.GetTable("select Acc_head_code, sum(dramt - cramt) b from " & GMod.VENTRY & " where vou_date < @from and Pay_mode<>'-' and vou_type<>'BANKREC' group by Acc_head_code",
                                                 Db.P("@from", _from)).Rows
                pre(r("Acc_head_code").ToString().Trim()) = ToDec(r("b"))
            Next
        End If
        Dim t As New DataTable()
        For Each c As String In {"Code", "Lender / Depositor", "Group"}
            t.Columns.Add(c, GetType(String))
        Next
        For Each c As String In {"Opening", "Accepted", "Repaid", "Closing", "Max outstanding", "Accepted in cash", "Repaid in cash"}
            t.Columns.Add(c, GetType(Decimal))
        Next
        t.Columns.Add("Mode", GetType(String))
        Dim flagged As Integer = 0
        For Each acc In _acc.Values.Where(Function(x) isLoan(x)).OrderBy(Function(x) x.Name)
            Dim code As String = acc.Code
            Dim own = _lines.Where(Function(l) l.Code = code).OrderBy(Function(l) l.VDate).ToList()
            Dim p As Decimal = 0
            pre.TryGetValue(code, p)
            Dim opening As Decimal = -(acc.Odr - acc.Ocr + p)               ' credit balance = amount owed
            If own.Count = 0 AndAlso opening = 0 Then Continue For
            Dim bal As Decimal = opening, maxBal As Decimal = Math.Max(0D, opening)
            Dim accepted As Decimal = 0, repaid As Decimal = 0, cashIn As Decimal = 0, cashOut As Decimal = 0
            Dim modes As New HashSet(Of String)
            For Each l In own
                bal += l.Cr - l.Dr
                maxBal = Math.Max(maxBal, bal)
                accepted += l.Cr : repaid += l.Dr
                Dim other = byVoucher(l.Key).Where(Function(x) x IsNot l).Select(Function(x) A(x.Code)).ToList()
                Dim viaCash As Boolean = other.Any(Function(x) IsCash(x))
                modes.Add(If(viaCash, "Cash", If(other.Any(Function(x) IsBank(x)), "Bank", "Journal")))
                If viaCash AndAlso l.Cr >= limit Then cashIn += l.Cr
                If viaCash AndAlso l.Dr >= limit Then cashOut += l.Dr
            Next
            If cashIn > 0 OrElse cashOut > 0 Then flagged += 1
            t.Rows.Add(code, acc.Name, acc.Group, opening, accepted, repaid, bal, maxBal, cashIn, cashOut, String.Join(" / ", modes.OrderBy(Function(x) x).ToArray()))
        Next
        _summary("loans") = t.Rows.Count.ToString() & " loan / deposit accounts (groups named LOAN / DEPOSIT / BORROW).  " &
                            flagged.ToString() & " with cash entries of Rs " & limit.ToString("#,##0") & " or more (269SS / 269T)." &
                            "  'Bank' does not prove an account-payee cheque - confirm from the instruments."
        Return t
    End Function

    ' =====================================================================================
    ' Clause 44: expenditure - GST registered vs unregistered
    ' =====================================================================================
    Private Function BuildGst() As DataTable
        Dim info As Dictionary(Of String, String()) = GroupInfo()
        Dim isExpense = Function(x As Acc) As Boolean
                            If x Is Nothing Then Return False
                            Dim gi As String() = Nothing
                            If Not info.TryGetValue(x.Group, gi) Then Return False
                            If gi(0) = "PL" AndAlso gi(1).Equals("Dr", StringComparison.OrdinalIgnoreCase) Then Return True
                            Return gi(0) = "BS" AndAlso Regex.IsMatch(x.Group, "FIXED|MACHINER|BUILDING|VEHICLE|FURNITURE|EQUIPMENT|COMPUTER", RegexOptions.IgnoreCase)
                        End Function
        ' supplier of a voucher = the account credited that is not cash / bank (largest amount)
        Dim supplier As New Dictionary(Of String, Acc)
        For Each g In _lines.Where(Function(l) l.Cr > 0).GroupBy(Function(l) l.Key)
            Dim s = g.Where(Function(l) Not IsCash(A(l.Code)) AndAlso Not IsBank(A(l.Code)) AndAlso Not isExpense(A(l.Code))).OrderByDescending(Function(l) l.Cr).FirstOrDefault()
            If s IsNot Nothing Then supplier(g.Key) = A(s.Code)
        Next
        Dim t As New DataTable()
        t.Columns.Add("Expense group", GetType(String))
        For Each c As String In {"Total expenditure", "Registered suppliers", "Unregistered / cash"}
            t.Columns.Add(c, GetType(Decimal))
        Next
        t.Columns.Add("Registered %", GetType(Decimal))
        Dim tt, tr As Decimal
        For Each g In _lines.Where(Function(l) l.Dr > 0 AndAlso isExpense(A(l.Code))).GroupBy(Function(l) A(l.Code).Group).OrderBy(Function(x) x.Key)
            Dim total As Decimal = 0, reg As Decimal = 0
            For Each l In g
                total += l.Dr
                Dim s As Acc = Nothing
                If supplier.TryGetValue(l.Key, s) AndAlso s IsNot Nothing AndAlso GstinPattern.IsMatch(s.Gstin) Then reg += l.Dr
            Next
            tt += total : tr += reg
            t.Rows.Add(g.Key, total, reg, total - reg, If(total = 0, 0D, Math.Round(reg * 100D / total, 2)))
        Next
        t.Rows.Add("TOTAL", tt, tr, tt - tr, If(tt = 0, 0D, Math.Round(tr * 100D / tt, 2)))
        _summary("gst") = "Total expenditure Rs " & tt.ToString("#,##0.00") & ":  registered Rs " & tr.ToString("#,##0.00") & ",  unregistered Rs " & (tt - tr).ToString("#,##0.00") &
                          ".  Registered = supplier account has a valid GSTIN.  Composition / exempt supplies are not recorded in the books - split them by hand."
        Return t
    End Function

    Private Function GroupInfo() As Dictionary(Of String, String())
        Dim d As New Dictionary(Of String, String())(StringComparer.OrdinalIgnoreCase)
        Dim t As DataTable = Nothing
        Try
            t = Db.GetTable("select group_name, BS_PL, dr_cr from Groups where cmp_id=@c and session=@s", Db.P("@c", GMod.Cmpid), Db.P("@s", GMod.Session))
        Catch
        End Try
        If t Is Nothing OrElse t.Rows.Count = 0 Then t = Db.GetTable("select group_name, BS_PL, dr_cr from Groups where cmp_id=@c", Db.P("@c", GMod.Cmpid))
        For Each r As DataRow In t.Rows
            Dim g As String = r("group_name").ToString().Trim()
            If g <> "" AndAlso Not d.ContainsKey(g) Then d(g) = {r("BS_PL").ToString().Trim().ToUpperInvariant(), r("dr_cr").ToString().Trim()}
        Next
        Return d
    End Function

    ' =====================================================================================
    ' Clause 40: turnover, gross profit, net profit, stock ratios (with previous year)
    ' =====================================================================================
    Private Function YearFigures(ByVal accHead As String, ByVal ventry As String, ByVal fromD As DateTime, ByVal toD As DateTime,
                                 ByVal openStock As Decimal, ByVal closeStock As Decimal, ByVal info As Dictionary(Of String, String())) As Decimal()
        Dim t As DataTable = Db.GetTable(
            "select a.group_name, sum(isnull(a.opening_dr,0) - isnull(a.opening_cr,0) + isnull(p.mv,0)) bal from " & accHead & " a left join " &
            "(select acc_head_code, sum(dramt - cramt) mv from " & ventry & " where vou_date >= @from and vou_date < @toNext and Pay_mode<>'-' and vou_type<>'BANKREC' group by acc_head_code) p " &
            "on p.acc_head_code=a.account_code group by a.group_name",
            Db.P("@from", fromD), Db.P("@toNext", toD.AddDays(1)))
        Dim turnover, purchases, plNet As Decimal
        For Each r As DataRow In t.Rows
            Dim g As String = r("group_name").ToString().Trim()
            Dim gi As String() = Nothing
            If Not info.TryGetValue(g, gi) OrElse gi(0) <> "PL" Then Continue For
            Dim bal As Decimal = ToDec(r("bal"))
            plNet += -bal
            If gi(1).Equals("Cr", StringComparison.OrdinalIgnoreCase) AndAlso Regex.IsMatch(g, "SALE", RegexOptions.IgnoreCase) Then turnover += -bal
            If gi(1).Equals("Dr", StringComparison.OrdinalIgnoreCase) AndAlso Regex.IsMatch(g, "PURCHASE", RegexOptions.IgnoreCase) Then purchases += bal
        Next
        Dim gp As Decimal = turnover - (openStock + purchases - closeStock)
        Dim np As Decimal = plNet + closeStock - openStock
        Return {turnover, purchases, openStock, closeStock, gp, np}
    End Function

    Private Function BuildRatios() As DataTable
        Dim info = GroupInfo()
        Dim ost As Decimal = Num(txtOpenStock), cst As Decimal = Num(txtCloseStock), post As Decimal = Num(txtPrevOpenStock)
        Dim cur As Decimal() = YearFigures(GMod.ACC_HEAD, GMod.VENTRY, _from, _to, ost, cst, info)
        Dim prev As Decimal() = Nothing
        Dim pHead As String = PrevTable(GMod.ACC_HEAD), pVen As String = PrevTable(GMod.VENTRY)
        If TableExists(pHead) AndAlso TableExists(pVen) Then
            prev = YearFigures(pHead, pVen, SessionStart().AddYears(-1), SessionStart().AddDays(-1), post, ost, info)
        End If
        Dim t As New DataTable()
        t.Columns.Add("Particulars", GetType(String)) : t.Columns.Add("Current year", GetType(Decimal)) : t.Columns.Add("Previous year", GetType(Decimal))
        Dim add = Sub(label As String, i As Integer)
                      t.Rows.Add(label, cur(i), If(prev Is Nothing, CObj(DBNull.Value), prev(i)))
                  End Sub
        Dim pct = Function(f As Decimal(), a As Integer) As Object
                      If f Is Nothing Then Return DBNull.Value
                      Return If(f(0) = 0, 0D, Math.Round(f(a) * 100D / f(0), 2))
                  End Function
        add("Turnover (Revenue from operations - groups named SALE)", 0)
        add("Purchases (groups named PURCHASE)", 1)
        add("Opening stock", 2)
        add("Closing stock", 3)
        add("Gross profit  (Turnover - Opening stock - Purchases + Closing stock)", 4)
        add("Net profit  (as per P&L)", 5)
        t.Rows.Add("Gross profit / Turnover  %", pct(cur, 4), pct(prev, 4))
        t.Rows.Add("Net profit / Turnover  %", pct(cur, 5), pct(prev, 5))
        t.Rows.Add("Stock-in-trade / Turnover  %", pct(cur, 3), pct(prev, 3))
        _summary("ratios") = If(prev Is Nothing, "Previous year tables not found - previous year column left blank.  ", "") &
                             "Material consumed / finished goods produced: fill from stock records (manufacturing units)."
        Return t
    End Function

    Private Function PrevTable(ByVal current As String) As String
        Dim s As String = If(GMod.Session, "").Trim()
        Dim a, b As Integer
        If s.Length <> 4 OrElse Not Integer.TryParse(s.Substring(0, 2), a) OrElse Not Integer.TryParse(s.Substring(2, 2), b) Then Return ""
        If Not current.EndsWith("_" & s, StringComparison.OrdinalIgnoreCase) Then Return ""
        Return current.Substring(0, current.Length - s.Length) & ((a + 99) Mod 100).ToString("00") & ((b + 99) Mod 100).ToString("00")
    End Function

    Private Function TableExists(ByVal name As String) As Boolean
        If name = "" Then Return False
        Try
            Dim o As Object = Db.Scalar("select OBJECT_ID(@t)", Db.P("@t", "dbo." & name))
            Return o IsNot Nothing AndAlso Not IsDBNull(o)
        Catch
            Return False
        End Try
    End Function

    ' =====================================================================================
    ' Clause 34: TDS
    ' =====================================================================================
    Private Function BuildTds() As DataTable
        Dim e As DataTable = Db.GetTable(
            "select isnull(TdsType,'') TdsType, max(isnull(Per,0)) Per, count(*) n, sum(isnull(Actualamt,0)) actual, sum(isnull(Paidamt,0)) paid, sum(isnull(TdsAmt,0)) tds " &
            "from TdsEntry where cmp_id=@c and vou_date >= @from and vou_date < @toNext group by isnull(TdsType,'') order by 1",
            Db.P("@c", GMod.Cmpid), Db.P("@from", _from), Db.P("@toNext", _to.AddDays(1)))
        Dim master As DataTable = Nothing
        Try
            master = Db.GetTable("select TdsType, Acc_Code from TdsMater where cmp_id=@c", Db.P("@c", GMod.Cmpid))
        Catch
        End Try
        Dim t As New DataTable()
        t.Columns.Add("Nature / Section", GetType(String)) : t.Columns.Add("Rate %", GetType(Decimal)) : t.Columns.Add("Entries", GetType(Integer))
        For Each c As String In {"Amount (actual)", "Amount paid", "TDS deducted", "TDS deposited", "Balance payable"}
            t.Columns.Add(c, GetType(Decimal))
        Next
        t.Columns.Add("TDS account", GetType(String))
        Dim tD, tP As Decimal
        For Each r As DataRow In e.Rows
            Dim typ As String = r("TdsType").ToString().Trim()
            Dim accCode As String = ""
            If master IsNot Nothing Then
                Dim m = master.Rows.Cast(Of DataRow)().FirstOrDefault(Function(x) x("TdsType").ToString().Trim().Equals(typ, StringComparison.OrdinalIgnoreCase))
                If m IsNot Nothing Then accCode = m("Acc_Code").ToString().Trim()
            End If
            ' deposited = payments debited to the TDS payable account in the period
            Dim dep As Decimal = If(accCode = "", 0D, _lines.Where(Function(l) l.Code.Equals(accCode, StringComparison.OrdinalIgnoreCase) AndAlso l.Dr > 0).Sum(Function(l) l.Dr))
            Dim tds As Decimal = ToDec(r("tds"))
            tD += tds : tP += dep
            Dim ac As Acc = If(accCode = "", Nothing, A(accCode))
            t.Rows.Add(typ, ToDec(r("Per")), CInt(ToDec(r("n"))), ToDec(r("actual")), ToDec(r("paid")), tds, dep, tds - dep,
                       If(ac Is Nothing, accCode, ac.Name & " (" & accCode & ")"))
        Next
        _summary("tds") = "TDS deducted Rs " & tD.ToString("#,##0.00") & ",  deposited Rs " & tP.ToString("#,##0.00") & ",  balance Rs " & (tD - tP).ToString("#,##0.00") &
                          ".  'Deposited' = debits to the TDS account set in TDS master.  Dates of deposit / late deposit interest: see the challans."
        Return t
    End Function

    ' =====================================================================================
    ' Look, drill, print, export
    ' =====================================================================================
    Private Sub Grid_DataBindingComplete(ByVal sender As Object, ByVal e As DataGridViewBindingCompleteEventArgs)
        Dim g As DataGridView = DirectCast(sender, DataGridView)
        For Each c As DataGridViewColumn In g.Columns
            c.SortMode = DataGridViewColumnSortMode.Automatic
            c.ReadOnly = True
            If c.ValueType Is GetType(Decimal) Then
                c.DefaultCellStyle.Format = If(c.HeaderText.Contains("%"), "0.00", "#,##0.00;(#,##0.00)")
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                c.Width = If(g Is dgLoans, 112, 125)
            ElseIf c.ValueType Is GetType(DateTime) Then
                c.DefaultCellStyle.Format = "dd/MM/yyyy"
                c.Width = 85
            ElseIf c.ValueType Is GetType(Integer) Then
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                c.Width = 70
            Else
                c.Width = If(c.HeaderText = "Code", 90, If(c.HeaderText = "Group", 150, If(c.HeaderText = "Mode", 105, 200)))
            End If
        Next
        Dim last As DataGridViewColumn = g.Columns.Cast(Of DataGridViewColumn)().FirstOrDefault(Function(c) c.HeaderText.StartsWith("Payee") OrElse c.HeaderText.StartsWith("Lender") OrElse
                                                                                                    c.HeaderText = "Particulars" OrElse c.HeaderText = "Expense group" OrElse c.HeaderText.StartsWith("Nature"))
        If last IsNot Nothing Then
            last.MinimumWidth = 220
            last.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If
    End Sub

    Private Sub Grid_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs)
        Dim g As DataGridView = DirectCast(sender, DataGridView)
        If e.RowIndex < 0 Then Return
        If g Is dgLoans AndAlso (g.Columns(e.ColumnIndex).Name = "Accepted in cash" OrElse g.Columns(e.ColumnIndex).Name = "Repaid in cash") AndAlso
           e.Value IsNot Nothing AndAlso TypeOf e.Value Is Decimal AndAlso CDec(e.Value) > 0 Then
            e.CellStyle.ForeColor = Color.Firebrick
            e.CellStyle.Font = New Font(g.Font, FontStyle.Bold)
        End If
        If g Is dgGst AndAlso Convert.ToString(g.Rows(e.RowIndex).Cells(0).Value) = "TOTAL" Then
            e.CellStyle.Font = New Font(g.Font, FontStyle.Bold)
            e.CellStyle.BackColor = Color.FromArgb(255, 244, 200)
        End If
        If g Is dgTds AndAlso g.Columns(e.ColumnIndex).Name = "Balance payable" AndAlso e.Value IsNot Nothing AndAlso TypeOf e.Value Is Decimal AndAlso CDec(e.Value) > 0 Then
            e.CellStyle.ForeColor = Color.Firebrick
        End If
    End Sub

    Private Sub Grid_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        Dim g As DataGridView = DirectCast(sender, DataGridView)
        If e.RowIndex < 0 OrElse Not g.Columns.Contains("Code") Then Return
        Dim code As String = Convert.ToString(g.Rows(e.RowIndex).Cells("Code").Value)
        If code = "" Then Return
        Dim acc As Acc = A(code)
        Using f As New frmTrialDrill()
            f.StartWithLedger(code, If(acc Is Nothing, code, acc.Name), _from, _to)
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub tabs_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles tabs.SelectedIndexChanged
        ShowSummary()
    End Sub

    Private Function CurrentKey() As String
        Return {"cash", "loans", "gst", "ratios", "tds"}(Math.Max(0, tabs.SelectedIndex))
    End Function

    Private Sub ShowSummary()
        Dim s As String = Nothing
        _summary.TryGetValue(CurrentKey(), s)
        lblStatus.Text = If(s, "Press Show.")
        lblStatus.ForeColor = If(s IsNot Nothing AndAlso s.StartsWith("Could not"), Color.Firebrick, SystemColors.ControlText)
    End Sub

    Private Function CurrentGrid() As DataGridView
        Return AllGrids()(Math.Max(0, tabs.SelectedIndex))
    End Function

    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrint.Click
        Dim g As DataGridView = CurrentGrid()
        If g.DataSource Is Nothing Then Return
        Dim p As New frmTrialDrill.GridPrinter(g, GMod.Cmpname, "Form 3CD - " & tabs.SelectedTab.Text & "   (" & _from.ToString("dd/MM/yyyy") & " to " & _to.ToString("dd/MM/yyyy") & ")", lblStatus.Text)
        p.Preview(Me)
    End Sub

    Private Sub btnExport_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExport.Click
        Dim g As DataGridView = CurrentGrid()
        If g.DataSource Is Nothing Then Return
        Using dlg As New SaveFileDialog() With {.Filter = "Excel CSV (*.csv)|*.csv", .FileName = "3CD " & Regex.Replace(tabs.SelectedTab.Text, "[^\w\s\(\)-]", "") & ".csv"}
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim cols = g.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).OrderBy(Function(c) c.DisplayIndex).ToList()
            Dim q = Function(s As String) """" & If(s, "").Replace("""", """""") & """"
            Using sw As New StreamWriter(dlg.FileName, False, Global.System.Text.Encoding.UTF8)
                sw.WriteLine(q(GMod.Cmpname)) : sw.WriteLine(q("Form 3CD - " & tabs.SelectedTab.Text & "  " & _from.ToString("dd/MM/yyyy") & " to " & _to.ToString("dd/MM/yyyy")))
                sw.WriteLine(String.Join(",", cols.Select(Function(c) q(c.HeaderText)).ToArray()))
                For Each row As DataGridViewRow In g.Rows
                    sw.WriteLine(String.Join(",", cols.Select(Function(c) q(Convert.ToString(row.Cells(c.Index).FormattedValue))).ToArray()))
                Next
                sw.WriteLine(q(lblStatus.Text))
            End Using
        End Using
    End Sub

    Private Sub btnClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Shared Function ToDec(ByVal o As Object) As Decimal
        If o Is Nothing OrElse IsDBNull(o) Then Return 0
        Dim d As Decimal
        Decimal.TryParse(o.ToString(), d)
        Return d
    End Function

End Class
