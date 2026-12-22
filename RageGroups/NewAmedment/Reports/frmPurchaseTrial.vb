Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms

''' <summary>
''' PURCHASE TRIAL - product-wise purchase for a period, in two parts:
'''   1. TAXABLE PURCHASE  (items with GST / IGST)  : Qty, Taxable amount, GST, IGST, Amount with GST
'''   2. TAX FREE PURCHASE (items without GST)      : Qty, Purchase amount
''' Source: the purchase vouchers in VENTRY (narration "BILL NO ... DT. ...").
'''   - Amount   : the item Dr line of the voucher (Entry_id -4)
'''   - GST/IGST : the GST Dr lines of the same voucher and item (Entry_id -3, TaxType GST / IGST)
'''   - Product, Qty, Unit, Rate : read from the narration  "PRODUCT,ITEM 100 KG @25.5,W-S,"
''' Double-click a product to see its bills. Excel button saves both parts (two sheets).
''' No designer file: the screen is built in code.
''' </summary>
Public Class frmPurchaseTrial
    Inherits Form

    Private ReadOnly dtFrom As New DateTimePicker()
    Private ReadOnly dtTo As New DateTimePicker()
    Private ReadOnly txtFind As New TextBox()
    Private ReadOnly chkItem As New CheckBox()
    Private ReadOnly chkDrNote As New CheckBox()
    Private ReadOnly chkState As New CheckBox()
    Private ReadOnly btnShow As New Button()
    Private ReadOnly btnExcel As New Button()
    Private ReadOnly btnClose As New Button()
    Private ReadOnly lblStatus As New Label()
    Private ReadOnly tabs As New TabControl()
    Private ReadOnly gridGst As New DataGridView()
    Private ReadOnly gridFree As New DataGridView()

    Private Shared ReadOnly INR As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    ''' <summary>One item line of one purchase bill.</summary>
    Public Class PurLine
        Public VouType As String = ""
        Public VouNo As String = ""
        Public VouDate As Date
        Public BillNo As String = ""
        Public Party As String = ""
        Public ItemCode As String = ""
        Public ItemName As String = ""
        Public Product As String = ""
        Public Qty As Double
        Public Unit As String = ""
        Public State As String = ""     ' W-S (within state) / O-S (out of state)
        Public IsDrNote As Boolean       ' debit note line (minus)
        Public Rate As Double
        Public Amount As Double
        Public Gst As Double
        Public Igst As Double
        Public ReadOnly Property Taxable As Boolean
            Get
                Return Math.Abs(Gst) + Math.Abs(Igst) >= 0.005
            End Get
        End Property
        Public ReadOnly Property Total As Double
            Get
                Return Amount + Gst + Igst
            End Get
        End Property
    End Class

    Private _lines As New List(Of PurLine)

    Public Sub New()
        Text = "Purchase Trial"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1360, 680)
        MinimumSize = New Size(820, 450)
        Font = New Font("Segoe UI", 9.0!)
        KeyPreview = True

        Dim top As New Panel() With {.Dock = DockStyle.Top, .Height = 46}
        Dim x As Integer = 10
        Dim add = Sub(c As Control, w As Integer)
                      c.Location = New Point(x, 12) : c.Width = w
                      top.Controls.Add(c) : x += w + 6
                  End Sub
        add(New Label() With {.Text = "From", .TextAlign = ContentAlignment.MiddleRight, .Height = 23}, 40)
        dtFrom.Format = DateTimePickerFormat.Custom : dtFrom.CustomFormat = "dd/MM/yyyy"
        add(dtFrom, 105)
        add(New Label() With {.Text = "To", .TextAlign = ContentAlignment.MiddleRight, .Height = 23}, 25)
        dtTo.Format = DateTimePickerFormat.Custom : dtTo.CustomFormat = "dd/MM/yyyy"
        add(dtTo, 105)
        btnShow.Text = "&Show" : add(btnShow, 80)
        add(New Label() With {.Text = "Find product", .TextAlign = ContentAlignment.MiddleRight, .Height = 23}, 80)
        add(txtFind, 160)
        chkState.Text = "W-S / O-S wise" : chkState.Checked = True : chkState.Height = 23 : add(chkState, 110)
        chkItem.Text = "Item-wise" : chkItem.Height = 23 : add(chkItem, 80)
        chkDrNote.Text = "Less Dr Note" : chkDrNote.Checked = True : chkDrNote.Height = 23 : add(chkDrNote, 100)
        btnExcel.Text = "&Excel" : add(btnExcel, 80)
        btnClose.Text = "&Close" : add(btnClose, 80)

        lblStatus.Dock = DockStyle.Bottom
        lblStatus.Height = 24
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        lblStatus.Text = "  Select the period and press Show.   Double-click a product to see its bills."

        SetupGrid(gridGst)
        SetupGrid(gridFree)
        Dim tp1 As New TabPage("TAXABLE PURCHASE  (GST / IGST)")
        Dim tp2 As New TabPage("TAX FREE PURCHASE  (NO GST)")
        tp1.Controls.Add(gridGst)
        tp2.Controls.Add(gridFree)
        tabs.TabPages.Add(tp1)
        tabs.TabPages.Add(tp2)
        tabs.Dock = DockStyle.Fill

        Controls.Add(tabs)
        Controls.Add(lblStatus)
        Controls.Add(top)

        Try
            dtTo.Value = Date.Today
            dtFrom.Value = New Date(If(Date.Today.Month >= 4, Date.Today.Year, Date.Today.Year - 1), 4, 1)
            dtFrom.Value = GMod.SessionStartDate
            dtTo.Value = If(GMod.SessionEndDate < Date.Today, GMod.SessionEndDate, Date.Today)
        Catch
        End Try

        AddHandler btnShow.Click, Sub(s, e) LoadData()
        AddHandler btnExcel.Click, Sub(s, e) ExportExcel()
        AddHandler btnClose.Click, Sub(s, e) Close()
        AddHandler txtFind.TextChanged, Sub(s, e) FillGrids()
        AddHandler chkItem.CheckedChanged, Sub(s, e) FillGrids()
        AddHandler chkDrNote.CheckedChanged, Sub(s, e) FillGrids()
        AddHandler chkState.CheckedChanged, Sub(s, e) FillGrids()
        AddHandler gridGst.CellDoubleClick, Sub(s, e) ShowBills(gridGst, e.RowIndex, True)
        AddHandler gridFree.CellDoubleClick, Sub(s, e) ShowBills(gridFree, e.RowIndex, False)
        AddHandler KeyDown, Sub(s, e)
                                If e.KeyCode = Keys.Escape Then Close()
                                If e.KeyCode = Keys.F5 Then LoadData()
                            End Sub
    End Sub

    Private Shared Sub SetupGrid(ByVal g As DataGridView)
        g.Dock = DockStyle.Fill
        g.ReadOnly = True
        g.AllowUserToAddRows = False
        g.AllowUserToDeleteRows = False
        g.AllowUserToResizeRows = False
        g.RowHeadersVisible = False
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        g.MultiSelect = False
        g.BackgroundColor = Color.White
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        g.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252)
        g.DefaultCellStyle.FormatProvider = INR
    End Sub

    ' ======================================================== data
    Private Sub LoadData()
        If dtFrom.Value.Date > dtTo.Value.Date Then
            MessageBox.Show("From date is after To date.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Cursor = Cursors.WaitCursor
        lblStatus.Text = "  Reading purchase vouchers ..."
        lblStatus.Refresh()
        Try
            _lines = ReadLines(dtFrom.Value.Date, dtTo.Value.Date)
            FillGrids()
        Catch ex As Exception
            MessageBox.Show("Could not read the purchases:" & Environment.NewLine & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblStatus.Text = "  " & ex.Message
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Shared Function ReadLines(ByVal fromD As Date, ByVal toD As Date) As List(Of PurLine)
        Dim lines As New List(Of PurLine)
        Dim gstMap As New Dictionary(Of String, Double())(StringComparer.OrdinalIgnoreCase)  ' voucher|item -> {gst, igst}
        Dim wsMap As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)     ' voucher|item -> W-S / O-S
        Dim party As New Dictionary(Of String, KeyValuePair(Of String, Double))(StringComparer.OrdinalIgnoreCase)
        Dim t As String = GMod.VENTRY
        Dim where As String = " cmp_id = @cmp and vou_date >= @f and vou_date < @t and isnull(Narration,'') like 'BILL NO%' and upper(vou_type) not like '%DR NOTE%' "

        Using cn As New SqlConnection(GMod.Connstr)
            cn.Open()
            ' 1. item lines
            Using cmd As New SqlCommand(
                "select vou_type, vou_no, vou_date, Acc_head_code, Acc_head, isnull(item_name,'') item_name, " &
                "       isnull(dramt,0) - isnull(cramt,0) amt, isnull(Narration,'') Narration " &
                "from " & t & " where " & where & " and Entry_id = '-4' " &
                "order by vou_date, vou_type, vou_no", cn)
                AddParams(cmd, fromD, toD)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim l As New PurLine()
                        l.VouType = S(rd(0)) : l.VouNo = S(rd(1))
                        l.VouDate = If(Convert.IsDBNull(rd(2)), Date.MinValue, Convert.ToDateTime(rd(2)))
                        l.ItemCode = S(rd(3)) : l.ItemName = S(rd(4))
                        l.Product = S(rd(5))
                        l.Amount = Convert.ToDouble(rd(6), CultureInfo.InvariantCulture)
                        l.BillNo = BillNoOf(S(rd(7)))
                        ParseNarration(S(rd(7)), l, CountSame(lines, l))
                        lines.Add(l)
                    End While
                End Using
            End Using

            ' 2. GST / IGST lines (posted on the item account of the same voucher)
            Using cmd As New SqlCommand(
                "select vou_type, vou_no, Acc_head_code, " &
                "       sum(case when upper(isnull(TaxType,'')) like '%IGST%' then 0 else isnull(dramt,0) - isnull(cramt,0) end) gst, " &
                "       sum(case when upper(isnull(TaxType,'')) like '%IGST%' then isnull(dramt,0) - isnull(cramt,0) else 0 end) igst, " &
                "       max(isnull(WinOut,'')) winout " &
                "from " & t & " where " & where & " and Entry_id = '-3' group by vou_type, vou_no, Acc_head_code", cn)
                AddParams(cmd, fromD, toD)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        wsMap(S(rd(0)) & "|" & S(rd(1)) & "|" & S(rd(2))) = NormState(S(rd(5)))
                        gstMap(S(rd(0)) & "|" & S(rd(1)) & "|" & S(rd(2))) =
                            New Double() {Convert.ToDouble(rd(3), CultureInfo.InvariantCulture), Convert.ToDouble(rd(4), CultureInfo.InvariantCulture)}
                    End While
                End Using
            End Using

            ' 3. party = the biggest Cr line of the voucher
            Using cmd As New SqlCommand(
                "select vou_type, vou_no, Acc_head, isnull(cramt,0) from " & t & " where " & where & " and isnull(cramt,0) > 0", cn)
                AddParams(cmd, fromD, toD)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim k As String = S(rd(0)) & "|" & S(rd(1))
                        Dim amt As Double = Convert.ToDouble(rd(3), CultureInfo.InvariantCulture)
                        If Not party.ContainsKey(k) OrElse party(k).Value < amt Then party(k) = New KeyValuePair(Of String, Double)(S(rd(2)), amt)
                    End While
                End Using
            End Using
        End Using

        ' share the GST of voucher+item over its item lines (an item can appear twice in one bill)
        For Each grp In lines.GroupBy(Function(l) l.VouType & "|" & l.VouNo & "|" & l.ItemCode, StringComparer.OrdinalIgnoreCase)
            Dim g As Double() = Nothing
            If Not gstMap.TryGetValue(grp.Key, g) Then Continue For
            Dim tot As Double = grp.Sum(Function(l) l.Amount)
            Dim n As Integer = grp.Count()
            For Each l In grp
                Dim share As Double = If(Math.Abs(tot) > 0.005, l.Amount / tot, 1.0 / n)
                l.Gst = Math.Round(g(0) * share, 2)
                l.Igst = Math.Round(g(1) * share, 2)
            Next
        Next
        For Each l In lines
            ' W-S / O-S: narration, else the GST line, else IGST means out of state, GST means within state
            If l.State = "" Then
                Dim w As String = Nothing
                If wsMap.TryGetValue(l.VouType & "|" & l.VouNo & "|" & l.ItemCode, w) Then l.State = w
            End If
            If l.State = "" Then
                If Math.Abs(l.Igst) >= 0.005 Then
                    l.State = "O-S"
                ElseIf Math.Abs(l.Gst) >= 0.005 Then
                    l.State = "W-S"
                End If
            End If
            If l.State = "" Then l.State = "-"
            Dim p As KeyValuePair(Of String, Double) = Nothing
            If party.TryGetValue(l.VouType & "|" & l.VouNo, p) Then l.Party = p.Key
        Next
        Dim notes = ReadDrNotes(fromD, toD, lines)
        lines.AddRange(notes)
        Return lines
    End Function

    ''' <summary>
    ''' Debit notes (purchase returns, vou_type like "DR NOTE", saved by frmDrNote) as minus lines,
    ''' so they are taken off the product they belong to. Qty / GST come from Purchase_Data of the note.
    ''' Unit and W-S / O-S, when the note has none, are taken from the purchases of the same product + item.
    ''' </summary>
    Private Shared Function ReadDrNotes(ByVal fromD As Date, ByVal toD As Date, ByVal purchases As List(Of PurLine)) As List(Of PurLine)
        Dim res As New List(Of PurLine)
        Dim sql As String =
            "select p.vou_type, p.vou_no, v.vou_date, isnull(p.Bill_no,''), isnull(p.item_code,''), isnull(p.item_name,''), " &
            "       isnull(p.itemname,''), p.qty, p.rate, p.amt, p.gst_amt, p.varcst_amt, p.cst_amt, v.Acc_head " &
            "from Purchase_Data p " &
            "join " & GMod.VENTRY & " v on v.vou_type = p.vou_type and v.vou_no = p.vou_no and v.cmp_id = p.cmp_id and v.Entry_id = '1' " &
            "where p.cmp_id = @cmp and p.session = @ses and upper(p.vou_type) like '%DR NOTE%' " &
            "  and v.vou_date >= @f and v.vou_date < @t " &
            "order by v.vou_date, p.vou_type, p.vou_no"
        Using cn As New SqlConnection(GMod.Connstr)
            cn.Open()
            Using cmd As New SqlCommand(sql, cn)
                AddParams(cmd, fromD, toD)
                cmd.Parameters.Add("@ses", SqlDbType.VarChar, 50).Value = Convert.ToString(GMod.Session)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim l As New PurLine()
                        l.IsDrNote = True
                        l.VouType = S(rd(0)) : l.VouNo = S(rd(1))
                        l.VouDate = If(Convert.IsDBNull(rd(2)), Date.MinValue, Convert.ToDateTime(rd(2)))
                        l.BillNo = S(rd(3)) : l.ItemCode = S(rd(4)) : l.ItemName = S(rd(5))
                        l.Product = S(rd(6))
                        If l.Product = "" OrElse l.Product = "-" Then l.Product = l.ItemName
                        l.Product = l.Product.ToUpperInvariant()
                        l.Qty = -Num(S(rd(7)))
                        l.Rate = Num(S(rd(8)))
                        l.Amount = -Num(S(rd(9)))
                        l.Gst = -(Num(S(rd(10))) + Num(S(rd(11))))   ' CGST + SGST
                        l.Igst = -Num(S(rd(12)))
                        l.Party = S(rd(13))
                        res.Add(l)
                    End While
                End Using
            End Using
        End Using

        ' unit and W-S / O-S of the note: as most used in the purchases of the same product + item
        For Each l In res
            Dim same = purchases.Where(Function(p) p.Product = l.Product AndAlso String.Equals(p.ItemName, l.ItemName, StringComparison.OrdinalIgnoreCase)).ToList()
            If same.Count = 0 Then same = purchases.Where(Function(p) p.Product = l.Product).ToList()
            If same.Count > 0 Then
                l.Unit = same.GroupBy(Function(p) p.Unit).OrderByDescending(Function(g) g.Count()).First().Key
            End If
            If Math.Abs(l.Igst) >= 0.005 Then
                l.State = "O-S"
            ElseIf Math.Abs(l.Gst) >= 0.005 Then
                l.State = "W-S"
            Else
                Dim sameTax = same.Where(Function(p) Not p.Taxable).ToList()
                l.State = If(sameTax.Count > 0, sameTax.GroupBy(Function(p) p.State).OrderByDescending(Function(g) g.Count()).First().Key, "-")
            End If
        Next
        Return res
    End Function

    Private Shared Sub AddParams(ByVal cmd As SqlCommand, ByVal f As Date, ByVal t As Date)
        cmd.CommandTimeout = 300
        cmd.Parameters.Add("@cmp", SqlDbType.VarChar, 50).Value = Convert.ToString(GMod.Cmpid)
        cmd.Parameters.Add("@f", SqlDbType.DateTime).Value = f
        cmd.Parameters.Add("@t", SqlDbType.DateTime).Value = t.AddDays(1)
    End Sub

    Private Shared Function S(ByVal o As Object) As String
        If o Is Nothing OrElse Convert.IsDBNull(o) Then Return ""
        Return Convert.ToString(o, CultureInfo.InvariantCulture).Trim()
    End Function

    ''' <summary>How many earlier lines of the same voucher have the same item (to pick the right narration part).</summary>
    Private Shared Function CountSame(ByVal lines As List(Of PurLine), ByVal l As PurLine) As Integer
        Dim n As Integer = 0
        For k As Integer = lines.Count - 1 To 0 Step -1
            Dim o = lines(k)
            If o.VouType <> l.VouType OrElse o.VouNo <> l.VouNo Then Exit For
            If String.Equals(o.ItemName, l.ItemName, StringComparison.OrdinalIgnoreCase) Then n += 1
        Next
        Return n
    End Function

    ' ======================================================== narration
    Private Shared ReadOnly HeadRx As New Regex("^\s*BILL\s+NO\.?\s*(?<bill>.*?)\s+DT\.\s*\S*\s*", RegexOptions.IgnoreCase)

    Public Shared Function BillNoOf(ByVal narration As String) As String
        Dim m = HeadRx.Match(If(narration, ""))
        Return If(m.Success, m.Groups("bill").Value.Trim(), "")
    End Function

    ''' <summary>
    ''' Reads product, qty, unit and rate of one item from the narration.
    '''   new form : BILL NO 12 DT.21/05/2026 FEED,MAIZE 1000 KG @20.5,W-S,SOYA,DOC 500 KG @40,W-S,#...
    '''   old form : BILL NO 12 DT.21/05/2026 MAIZE 1000 KG @20.5,DOC 500 KG @40,#...
    ''' occurrence = 0 for the first time the item is in the bill, 1 for the second, ...
    ''' </summary>
    Public Shared Sub ParseNarration(ByVal narration As String, ByVal l As PurLine, ByVal occurrence As Integer)
        Dim body As String = If(narration, "")
        Dim hash As Integer = body.IndexOf("#"c)
        If hash >= 0 Then body = body.Substring(0, hash)
        Dim head = HeadRx.Match(body)
        If head.Success Then body = body.Substring(head.Length)

        Dim item As String = l.ItemName.Trim()
        If item <> "" Then
            Dim rx As New Regex("(?:^|,)(?:(?<prod>[^,]*),)?\s*" & Regex.Escape(item) &
                                "\s+(?<qty>-?\d+(?:\.\d+)?)\s*(?<unit>[^\s@,]*)\s*@\s*(?<rate>-?\d+(?:\.\d+)?)" &
                                "(?:\s*,\s*(?<ws>[WO0]\s*-?\s*S)(?=\s*(?:,|$)))?", RegexOptions.IgnoreCase)
            Dim ms = rx.Matches(body)
            If ms.Count > 0 Then
                Dim m = ms(Math.Min(occurrence, ms.Count - 1))
                l.Qty = Num(m.Groups("qty").Value)
                l.Unit = m.Groups("unit").Value.Trim().ToUpperInvariant()
                l.Rate = Num(m.Groups("rate").Value)
                Dim p As String = m.Groups("prod").Value.Trim()
                l.State = NormState(m.Groups("ws").Value)
                ' the product written in the narration (e.g. "PARIYAT FEED,MAIZE 100 KG @20,W-S,") comes first;
                ' in the old narration the text before the item is the previous item: ignore it
                If p <> "" AndAlso Not Regex.IsMatch(p, "@|^[WO0]\s*-?\s*S$|^-$", RegexOptions.IgnoreCase) Then l.Product = p
            End If
        End If
        If l.Product = "" OrElse l.Product = "-" Then l.Product = If(item = "", "(NO ITEM)", item)
        l.Product = l.Product.ToUpperInvariant()
    End Sub

    ''' <summary>"W-S", "WS", "w-s" gives W-S ; "O-S", "0-S", "OS" gives O-S ; anything else gives ""</summary>
    Public Shared Function NormState(ByVal s As String) As String
        Dim t As String = Regex.Replace(If(s, ""), "[\s-]", "").ToUpperInvariant()
        If t = "WS" Then Return "W-S"
        If t = "OS" OrElse t = "0S" Then Return "O-S"
        Return ""
    End Function

    Private Shared Function Num(ByVal s As String) As Double
        Dim d As Double
        Double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, d)
        Return d
    End Function

    ' ======================================================== summary
    Public Class ProdRow
        Public Product As String = ""
        Public Item As String = ""
        Public State As String = ""
        Public Unit As String = ""
        Public Qty As Double
        Public Amount As Double
        Public Gst As Double
        Public Igst As Double
        Public Bills As Integer
        Public DrNote As Double         ' value of debit notes taken off (shown as a plus figure)
        Public Kind As Integer          ' 0 = product row, 1 = W-S / O-S sub total, 2 = grand total
        Public ReadOnly Property Total As Double
            Get
                Return Amount + Gst + Igst
            End Get
        End Property
    End Class

    ''' <summary>Product-wise rows (optionally item-wise and W-S / O-S wise), with W-S / O-S sub totals and a grand total.</summary>
    Public Shared Function Summary(ByVal lines As IEnumerable(Of PurLine), ByVal taxable As Boolean,
                                   ByVal byItem As Boolean, ByVal byState As Boolean) As List(Of ProdRow)
        Dim sel = lines.Where(Function(l) l.Taxable = taxable).ToList()
        Dim mk = Function(g As IEnumerable(Of PurLine), kind As Integer) As ProdRow
                     Dim f = g.First()
                     Return New ProdRow() With {
                         .Product = f.Product, .Item = If(byItem, f.ItemName, ""), .State = If(byState, f.State, ""), .Unit = f.Unit,
                         .Qty = g.Sum(Function(l) l.Qty), .Amount = g.Sum(Function(l) l.Amount),
                         .Gst = g.Sum(Function(l) l.Gst), .Igst = g.Sum(Function(l) l.Igst),
                         .Bills = g.Where(Function(l) Not l.IsDrNote).Select(Function(l) l.VouType & "|" & l.VouNo).Distinct().Count(),
                         .DrNote = -g.Where(Function(l) l.IsDrNote).Sum(Function(l) l.Total), .Kind = kind}
                 End Function
        Dim res As New List(Of ProdRow)
        If sel.Count = 0 Then Return res
        Dim states As IEnumerable(Of String) = If(byState, sel.Select(Function(l) l.State).Distinct().OrderBy(Function(s) StateOrder(s)).ToList(), New List(Of String) From {""})
        For Each st In states
            Dim part = sel.Where(Function(l) Not byState OrElse l.State = st).ToList()
            res.AddRange(part.GroupBy(Function(l) l.Product & "|" & If(byItem, l.ItemName, "") & "|" & l.Unit) _
                             .Select(Function(g) mk(g, 0)) _
                             .OrderBy(Function(r) r.Product).ThenBy(Function(r) r.Item).ThenBy(Function(r) r.Unit))
            If byState Then
                Dim sub1 = mk(part, 1)
                sub1.Product = StateName(st) & " - TOTAL" : sub1.Item = "" : sub1.Unit = "" : sub1.Qty = 0
                res.Add(sub1)
            End If
        Next
        Dim tot = mk(sel, 2)
        tot.Product = "GRAND TOTAL" : tot.Item = "" : tot.State = "" : tot.Unit = "" : tot.Qty = 0
        res.Add(tot)
        Return res
    End Function

    Private Shared Function StateOrder(ByVal s As String) As Integer
        Return If(s = "W-S", 0, If(s = "O-S", 1, 2))
    End Function

    Public Shared Function StateName(ByVal s As String) As String
        Return If(s = "W-S", "W-S (WITHIN STATE)", If(s = "O-S", "O-S (OUT OF STATE)", "W-S / O-S NOT GIVEN"))
    End Function

    Private Function Filtered() As IEnumerable(Of PurLine)
        Dim f As String = txtFind.Text.Trim()
        Dim src As IEnumerable(Of PurLine) = If(chkDrNote.Checked, _lines, _lines.Where(Function(l) Not l.IsDrNote))
        If f = "" Then Return src
        Return src.Where(Function(l) l.Product.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                        l.ItemName.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0)
    End Function

    Private Sub FillGrids()
        Dim src = Filtered().ToList()
        Dim a = Summary(src, True, chkItem.Checked, chkState.Checked)
        Dim b = Summary(src, False, chkItem.Checked, chkState.Checked)
        FillGrid(gridGst, a, True, chkItem.Checked, chkState.Checked, chkDrNote.Checked)
        FillGrid(gridFree, b, False, chkItem.Checked, chkState.Checked, chkDrNote.Checked)
        Dim ta As Double = a.Where(Function(r) r.Kind = 2).Sum(Function(r) r.Total)
        Dim tb As Double = b.Where(Function(r) r.Kind = 2).Sum(Function(r) r.Total)
        tabs.TabPages(0).Text = "TAXABLE PURCHASE  (GST / IGST)  - " & a.Where(Function(r) r.Kind = 0).Count() & " rows"
        tabs.TabPages(1).Text = "TAX FREE PURCHASE  (NO GST)  - " & b.Where(Function(r) r.Kind = 0).Count() & " rows"
        Dim ws As Double = src.Where(Function(l) l.State = "W-S").Sum(Function(l) l.Total)
        Dim os As Double = src.Where(Function(l) l.State = "O-S").Sum(Function(l) l.Total)
        Dim dn As Double = -src.Where(Function(l) l.IsDrNote).Sum(Function(l) l.Total)
        lblStatus.Text = String.Format(INR, "  {0} bill lines.   With GST: {1:N2}    No GST: {2:N2}    Total: {3:N2}      W-S: {4:N2}    O-S: {5:N2}" &
                                       If(chkDrNote.Checked, "      (Dr Notes taken off: {6:N2})", ""),
                                       src.Count, ta, tb, ta + tb, ws, os, dn)
    End Sub

    Private Shared Sub FillGrid(ByVal g As DataGridView, ByVal rows As List(Of ProdRow), ByVal taxable As Boolean,
                                ByVal byItem As Boolean, ByVal byState As Boolean, ByVal showDn As Boolean)
        Dim dt As New DataTable()
        dt.Columns.Add("S.NO.", GetType(String))
        dt.Columns.Add("PRODUCTS", GetType(String))
        If byItem Then dt.Columns.Add("ITEM", GetType(String))
        If byState Then dt.Columns.Add("W-S / O-S", GetType(String))
        dt.Columns.Add("QTY.", GetType(Double))
        dt.Columns.Add("UNIT", GetType(String))
        dt.Columns.Add("BILLS", GetType(Integer))
        If taxable Then
            dt.Columns.Add("TAXABLE AMOUNT", GetType(Double))
            dt.Columns.Add("GST (CGST+SGST)", GetType(Double))
            dt.Columns.Add("IGST", GetType(Double))
            If showDn Then dt.Columns.Add("LESS DR NOTE", GetType(Double))
            dt.Columns.Add("PURCHASE AMOUNT WITH GST", GetType(Double))
        Else
            If showDn Then dt.Columns.Add("LESS DR NOTE", GetType(Double))
            dt.Columns.Add("PURCHASE AMOUNT", GetType(Double))
        End If
        dt.Columns.Add("_kind", GetType(Integer))
        dt.Columns.Add("_state", GetType(String))
        dt.Columns.Add("_item", GetType(String))

        Dim n As Integer = 0
        For Each r In rows
            Dim dr = dt.NewRow()
            If r.Kind = 0 Then
                n += 1
                dr("S.NO.") = n.ToString()
                dr("QTY.") = r.Qty
            End If
            dr("PRODUCTS") = r.Product
            If byItem Then dr("ITEM") = r.Item
            If byState Then dr("W-S / O-S") = If(r.Kind = 0, r.State, "")
            dr("UNIT") = r.Unit
            dr("BILLS") = r.Bills
            If taxable Then
                dr("TAXABLE AMOUNT") = r.Amount : dr("GST (CGST+SGST)") = r.Gst : dr("IGST") = r.Igst : dr("PURCHASE AMOUNT WITH GST") = r.Total
            Else
                dr("PURCHASE AMOUNT") = r.Amount
            End If
            If showDn Then
                dr("LESS DR NOTE") = r.DrNote
            End If
            dr("_kind") = r.Kind
            dr("_state") = r.State
            dr("_item") = r.Item
            dt.Rows.Add(dr)
        Next
        g.DataSource = dt
        For Each c As DataGridViewColumn In g.Columns
            c.SortMode = DataGridViewColumnSortMode.NotSortable
            If c.Name.StartsWith("_") Then c.Visible = False
            If c.ValueType Is GetType(Double) Then
                c.DefaultCellStyle.Format = If(c.Name = "QTY.", "#,##,##0.###", "N2")
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                c.Width = If(c.Name = "QTY.", 110, 150)
            End If
        Next
        g.Columns("S.NO.").Width = 50
        g.Columns("PRODUCTS").Width = 240
        If byItem Then g.Columns("ITEM").Width = 180
        If byState Then g.Columns("W-S / O-S").Width = 80
        g.Columns("UNIT").Width = 60
        g.Columns("BILLS").Width = 60
        g.Columns("BILLS").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dim boldFont As New Font(g.Font, FontStyle.Bold)
        For Each row As DataGridViewRow In g.Rows
            Dim k As Integer = Convert.ToInt32(row.Cells("_kind").Value)
            If k = 1 Then
                row.DefaultCellStyle.Font = boldFont
                row.DefaultCellStyle.BackColor = Color.FromArgb(232, 240, 254)
            ElseIf k = 2 Then
                row.DefaultCellStyle.Font = boldFont
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205)
            End If
        Next
    End Sub

    ' ======================================================== bills of one row
    Private Sub ShowBills(ByVal g As DataGridView, ByVal rowIndex As Integer, ByVal taxable As Boolean)
        If rowIndex < 0 Then Exit Sub
        Dim row = g.Rows(rowIndex)
        Dim kind As Integer = Convert.ToInt32(row.Cells("_kind").Value)
        Dim prod As String = Convert.ToString(row.Cells("PRODUCTS").Value)
        Dim unit As String = Convert.ToString(row.Cells("UNIT").Value)
        Dim st As String = Convert.ToString(row.Cells("_state").Value)
        Dim item As String = Convert.ToString(row.Cells("_item").Value)
        Dim byItem As Boolean = chkItem.Checked, byState As Boolean = chkState.Checked

        Dim sel = Filtered().Where(Function(l) l.Taxable = taxable AndAlso
                                       (kind = 2 OrElse
                                        (kind = 1 AndAlso l.State = st) OrElse
                                        (kind = 0 AndAlso l.Product = prod AndAlso l.Unit = unit AndAlso
                                         (Not byItem OrElse l.ItemName = item) AndAlso (Not byState OrElse l.State = st)))).ToList()

        Dim dt As New DataTable()
        dt.Columns.Add("DATE", GetType(Date))
        dt.Columns.Add("VOU TYPE", GetType(String))
        dt.Columns.Add("VOU NO", GetType(String))
        dt.Columns.Add("BILL NO", GetType(String))
        dt.Columns.Add("PARTY", GetType(String))
        dt.Columns.Add("PRODUCT", GetType(String))
        dt.Columns.Add("ITEM", GetType(String))
        dt.Columns.Add("W-S / O-S", GetType(String))
        dt.Columns.Add("QTY", GetType(Double))
        dt.Columns.Add("UNIT", GetType(String))
        dt.Columns.Add("RATE", GetType(Double))
        dt.Columns.Add("AMOUNT", GetType(Double))
        If taxable Then
            dt.Columns.Add("GST", GetType(Double))
            dt.Columns.Add("IGST", GetType(Double))
            dt.Columns.Add("TOTAL", GetType(Double))
        End If
        For Each l In sel
            If taxable Then
                dt.Rows.Add(l.VouDate, l.VouType, l.VouNo, l.BillNo, l.Party, l.Product, l.ItemName, l.State, l.Qty, l.Unit, l.Rate, l.Amount, l.Gst, l.Igst, l.Total)
            Else
                dt.Rows.Add(l.VouDate, l.VouType, l.VouNo, l.BillNo, l.Party, l.Product, l.ItemName, l.State, l.Qty, l.Unit, l.Rate, l.Amount)
            End If
        Next

        Dim title As String = If(kind = 0, prod & " " & item & " " & unit & " " & If(byState, st, ""), prod)
        Dim f As New Form() With {.Text = title.Trim() & "  -  " & sel.Count & " bill lines",
                                  .Size = New Size(1200, 560), .StartPosition = FormStartPosition.CenterParent,
                                  .Font = Font, .KeyPreview = True}
        Dim dg As New DataGridView()
        SetupGrid(dg)
        dg.AllowUserToOrderColumns = True
        f.Controls.Add(dg)
        dg.DataSource = dt
        AddHandler f.Shown, Sub()
                                For Each c As DataGridViewColumn In dg.Columns
                                    If c.ValueType Is GetType(Double) Then
                                        c.DefaultCellStyle.Format = If(c.Name = "QTY" OrElse c.Name = "RATE", "#,##,##0.###", "N2")
                                        c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                                    ElseIf c.ValueType Is GetType(Date) Then
                                        c.DefaultCellStyle.Format = "dd/MM/yyyy"
                                    End If
                                Next
                                dg.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells)
                            End Sub
        AddHandler f.KeyDown, Sub(s, e)
                                  If e.KeyCode = Keys.Escape Then f.Close()
                              End Sub
        f.ShowDialog(Me)
    End Sub

    ' ======================================================== excel
    Private Sub ExportExcel()
        If _lines.Count = 0 Then
            MessageBox.Show("Press Show first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Using dlg As New SaveFileDialog()
            dlg.Filter = "Excel workbook (*.xlsx)|*.xlsx"
            dlg.FileName = "PURCHASE_TRIAL_" & dtFrom.Value.ToString("ddMMyy") & "_" & dtTo.Value.ToString("ddMMyy") & ".xlsx"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            Try
                Dim src = Filtered().ToList()
                Dim period As String = "From " & dtFrom.Value.ToString("dd/MM/yyyy") & " To " & dtTo.Value.ToString("dd/MM/yyyy")
                SaveWorkbook(dlg.FileName, period,
                             Summary(src, True, chkItem.Checked, chkState.Checked),
                             Summary(src, False, chkItem.Checked, chkState.Checked),
                             chkItem.Checked, chkState.Checked, chkDrNote.Checked)
                If MessageBox.Show("Saved." & Environment.NewLine & dlg.FileName & Environment.NewLine & Environment.NewLine & "Open it now?",
                                   Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    System.Diagnostics.Process.Start(dlg.FileName)
                End If
            Catch ex As Exception
                MessageBox.Show("Could not save:" & Environment.NewLine & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ''' <summary>Two sheets in the layout of PURCHASE_TRIAL.xlsx: TAXABLE PURCHASE and TAX FREE PURCHASE.</summary>
    Public Shared Sub SaveWorkbook(ByVal path As String, ByVal period As String, ByVal taxable As List(Of ProdRow), ByVal free As List(Of ProdRow),
                                   ByVal byItem As Boolean, ByVal byState As Boolean, Optional ByVal showDn As Boolean = False)
        Dim x As New MiniXlsx()
        For part As Integer = 0 To 1
            Dim isTax As Boolean = (part = 0)
            Dim rows = If(isTax, taxable, free)
            Dim head As New List(Of Object) From {"S.NO.", "PRODUCTS"}
            Dim widths As New List(Of Double) From {7, 34}
            If byItem Then head.Add("ITEM") : widths.Add(24)
            If byState Then head.Add("W-S / O-S") : widths.Add(11)
            head.AddRange(New Object() {"QTY.", "UNIT", "BILLS"}) : widths.AddRange(New Double() {14, 8, 8})
            If isTax Then
                head.AddRange(New Object() {"TAXABLE AMOUNT", "GST (CGST+SGST)", "IGST"})
                widths.AddRange(New Double() {17, 17, 15})
                If showDn Then head.Add("LESS DR NOTE") : widths.Add(15)
                head.Add("PURCHASE AMOUNT WITH GST") : widths.Add(22)
            Else
                If showDn Then head.Add("LESS DR NOTE") : widths.Add(15)
                head.Add("PURCHASE AMOUNT") : widths.Add(20)
            End If

            Dim s = x.AddSheet(If(isTax, "TAXABLE PURCHASE", "TAX FREE PURCHASE"), widths.ToArray())
            s.Row(New Object() {Nothing, If(isTax, "TAXABLE PURCHASE (GST / IGST)", "TAX FREE PURCHASE (NO GST)")}, MiniXlsx.Bold)
            s.Row(New Object() {Nothing, period}, MiniXlsx.Normal)
            s.Row(head.ToArray(), MiniXlsx.Header)
            Dim n As Integer = 0
            For Each r In rows
                Dim c As New List(Of Object)
                If r.Kind = 0 Then n += 1 : c.Add(n) Else c.Add(Nothing)
                c.Add(If(r.Kind = 2, If(isTax, "WITH GST - GRAND TOTAL", "NO GST - GRAND TOTAL"), r.Product))
                If byItem Then c.Add(If(r.Kind = 0, r.Item, Nothing))
                If byState Then c.Add(If(r.Kind = 0, r.State, Nothing))
                If r.Kind = 0 Then c.Add(r.Qty) Else c.Add(Nothing)
                c.Add(If(r.Kind = 0, r.Unit, Nothing))
                c.Add(r.Bills)
                If isTax Then
                    c.AddRange(New Object() {r.Amount, r.Gst, r.Igst})
                    If showDn Then c.Add(r.DrNote)
                    c.Add(r.Total)
                Else
                    If showDn Then c.Add(r.DrNote)
                    c.Add(r.Amount)
                End If
                s.Row(c.ToArray(), If(r.Kind = 0, MiniXlsx.Normal, MiniXlsx.Total))
            Next
        Next
        x.Save(path)
    End Sub

    ''' <summary>Very small .xlsx writer (no Excel, no extra DLL): text, numbers, 4 styles.</summary>
    Public NotInheritable Class MiniXlsx
        Public Const Normal As Integer = 0
        Public Const Bold As Integer = 1
        Public Const Header As Integer = 2
        Public Const Total As Integer = 3

        Public NotInheritable Class Sheet
            Public Name As String
            Public Widths As Double()
            Public ReadOnly Xml As New StringBuilder()
            Public Rows As Integer
            Public Sub Row(ByVal cells As Object(), ByVal style As Integer)
                Rows += 1
                Xml.Append("<row r=""").Append(Rows).Append(""">")
                For c As Integer = 0 To cells.Length - 1
                    Dim v As Object = cells(c)
                    If v Is Nothing Then
                        If style = Header OrElse style = Total Then Xml.Append("<c r=""").Append(Ref(c, Rows)).Append(""" s=""").Append(TextStyle(style)).Append("""/>")
                        Continue For
                    End If
                    Dim r As String = Ref(c, Rows)
                    If TypeOf v Is String Then
                        Xml.Append("<c r=""").Append(r).Append(""" t=""inlineStr"" s=""").Append(TextStyle(style)).Append("""><is><t>") _
                           .Append(Esc(CStr(v))).Append("</t></is></c>")
                    Else
                        Dim d As Double = Convert.ToDouble(v, CultureInfo.InvariantCulture)
                        Dim st As Integer = If(TypeOf v Is Integer, TextStyle(style), NumStyle(style))
                        Xml.Append("<c r=""").Append(r).Append(""" s=""").Append(st).Append("""><v>") _
                           .Append(d.ToString("R", CultureInfo.InvariantCulture)).Append("</v></c>")
                    End If
                Next
                Xml.Append("</row>")
            End Sub
        End Class

        ' styles: 0 normal, 1 bold, 2 header (bold, grey, border, wrap), 3 total bold text, 4 number, 5 bold number
        Private Shared Function TextStyle(ByVal st As Integer) As Integer
            Return If(st = Normal, 0, If(st = Bold, 1, If(st = Header, 2, 3)))
        End Function
        Private Shared Function NumStyle(ByVal st As Integer) As Integer
            Return If(st = Normal, 4, 5)
        End Function

        Private ReadOnly _sheets As New List(Of Sheet)

        Public Function AddSheet(ByVal name As String, ByVal widths As Double()) As Sheet
            Dim s As New Sheet() With {.Name = name, .Widths = widths}
            _sheets.Add(s)
            Return s
        End Function

        Private Shared Function Ref(ByVal col As Integer, ByVal row As Integer) As String
            Dim s As String = ""
            Dim c As Integer = col + 1
            While c > 0
                Dim m As Integer = (c - 1) Mod 26
                s = Convert.ToChar(65 + m) & s
                c = (c - m - 1) \ 26
            End While
            Return s & row.ToString(CultureInfo.InvariantCulture)
        End Function

        Private Shared Function Esc(ByVal s As String) As String
            Dim b As New StringBuilder(s.Length)
            For Each ch As Char In s
                Select Case ch
                    Case "&"c : b.Append("&amp;")
                    Case "<"c : b.Append("&lt;")
                    Case ">"c : b.Append("&gt;")
                    Case """"c : b.Append("&quot;")
                    Case Else
                        If Convert.ToInt32(ch) >= 32 OrElse ch = Convert.ToChar(9) OrElse ch = Convert.ToChar(10) OrElse ch = Convert.ToChar(13) Then b.Append(ch)
                End Select
            Next
            Return b.ToString()
        End Function

        Public Sub Save(ByVal path As String)
            Dim files As New List(Of KeyValuePair(Of String, String))
            Dim ct As New StringBuilder("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types""><Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/><Default Extension=""xml"" ContentType=""application/xml""/><Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/><Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>")
            Dim wb As New StringBuilder("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""><sheets>")
            Dim rels As New StringBuilder("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">")
            For i As Integer = 0 To _sheets.Count - 1
                Dim s = _sheets(i)
                Dim n As Integer = i + 1
                ct.Append("<Override PartName=""/xl/worksheets/sheet").Append(n).Append(".xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>")
                wb.Append("<sheet name=""").Append(Esc(s.Name)).Append(""" sheetId=""").Append(n).Append(""" r:id=""rId").Append(n).Append("""/>")
                rels.Append("<Relationship Id=""rId").Append(n).Append(""" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet").Append(n).Append(".xml""/>")
                Dim sx As New StringBuilder("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main""><sheetViews><sheetView workbookViewId=""0""><pane ySplit=""3"" topLeftCell=""A4"" activePane=""bottomLeft"" state=""frozen""/></sheetView></sheetViews><cols>")
                For c As Integer = 0 To s.Widths.Length - 1
                    sx.Append("<col min=""").Append(c + 1).Append(""" max=""").Append(c + 1).Append(""" width=""").Append(s.Widths(c).ToString(CultureInfo.InvariantCulture)).Append(""" customWidth=""1""/>")
                Next
                sx.Append("</cols><sheetData>").Append(s.Xml.ToString()).Append("</sheetData>")
                sx.Append("<pageMargins left=""0.5"" right=""0.5"" top=""0.6"" bottom=""0.6"" header=""0.3"" footer=""0.3""/><pageSetup paperSize=""9"" orientation=""portrait"" fitToHeight=""0""/></worksheet>")
                files.Add(New KeyValuePair(Of String, String)("xl/worksheets/sheet" & n & ".xml", sx.ToString()))
            Next
            ct.Append("</Types>")
            wb.Append("</sheets></workbook>")
            rels.Append("<Relationship Id=""rId").Append(_sheets.Count + 1).Append(""" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/></Relationships>")

            Const styles As String = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">" &
                "<numFmts count=""1""><numFmt numFmtId=""164"" formatCode=""#,##0.00""/></numFmts>" &
                "<fonts count=""2""><font><sz val=""11""/><name val=""Calibri""/></font><font><b/><sz val=""11""/><name val=""Calibri""/></font></fonts>" &
                "<fills count=""4""><fill><patternFill patternType=""none""/></fill><fill><patternFill patternType=""gray125""/></fill>" &
                "<fill><patternFill patternType=""solid""><fgColor rgb=""FFD9E1F2""/></patternFill></fill>" &
                "<fill><patternFill patternType=""solid""><fgColor rgb=""FFFFF2CC""/></patternFill></fill></fills>" &
                "<borders count=""2""><border/><border><left style=""thin""/><right style=""thin""/><top style=""thin""/><bottom style=""thin""/></border></borders>" &
                "<cellStyleXfs count=""1""><xf/></cellStyleXfs><cellXfs count=""6"">" &
                "<xf/>" &
                "<xf fontId=""1"" applyFont=""1""/>" &
                "<xf fontId=""1"" fillId=""2"" borderId=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment wrapText=""1"" vertical=""center"" horizontal=""center""/></xf>" &
                "<xf fontId=""1"" fillId=""3"" borderId=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1""/>" &
                "<xf numFmtId=""164"" applyNumberFormat=""1""/>" &
                "<xf numFmtId=""164"" fontId=""1"" fillId=""3"" borderId=""1"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1""/>" &
                "</cellXfs><cellStyles count=""1""><cellStyle name=""Normal"" xfId=""0"" builtinId=""0""/></cellStyles></styleSheet>"

            files.Insert(0, New KeyValuePair(Of String, String)("[Content_Types].xml", ct.ToString()))
            files.Insert(1, New KeyValuePair(Of String, String)("_rels/.rels", "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships""><Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/></Relationships>"))
            files.Insert(2, New KeyValuePair(Of String, String)("xl/workbook.xml", wb.ToString()))
            files.Insert(3, New KeyValuePair(Of String, String)("xl/_rels/workbook.xml.rels", rels.ToString()))
            files.Insert(4, New KeyValuePair(Of String, String)("xl/styles.xml", styles))
            WriteZip(path, files)
        End Sub

        ''' <summary>Plain (stored) zip - Excel opens it fine.</summary>
        Private Shared Sub WriteZip(ByVal path As String, ByVal files As List(Of KeyValuePair(Of String, String)))
            Using fs As New IO.FileStream(path, IO.FileMode.Create, IO.FileAccess.Write)
                Using bw As New IO.BinaryWriter(fs)
                    Dim central As New IO.MemoryStream()
                    Dim cw As New IO.BinaryWriter(central)
                    For Each f In files
                        Dim name As Byte() = Encoding.UTF8.GetBytes(f.Key)
                        Dim data As Byte() = Encoding.UTF8.GetBytes(f.Value)
                        Dim crc As UInteger = Crc32(data)
                        Dim offset As UInteger = CUInt(fs.Position)
                        bw.Write(&H4034B50UI) : bw.Write(CUShort(20)) : bw.Write(CUShort(&H800)) : bw.Write(CUShort(0))
                        bw.Write(CUShort(0)) : bw.Write(CUShort(&H21)) : bw.Write(crc)
                        bw.Write(CUInt(data.Length)) : bw.Write(CUInt(data.Length))
                        bw.Write(CUShort(name.Length)) : bw.Write(CUShort(0)) : bw.Write(name) : bw.Write(data)
                        cw.Write(&H2014B50UI) : cw.Write(CUShort(20)) : cw.Write(CUShort(20)) : cw.Write(CUShort(&H800)) : cw.Write(CUShort(0))
                        cw.Write(CUShort(0)) : cw.Write(CUShort(&H21)) : cw.Write(crc)
                        cw.Write(CUInt(data.Length)) : cw.Write(CUInt(data.Length))
                        cw.Write(CUShort(name.Length)) : cw.Write(CUShort(0)) : cw.Write(CUShort(0)) : cw.Write(CUShort(0)) : cw.Write(CUShort(0))
                        cw.Write(0UI) : cw.Write(offset) : cw.Write(name)
                    Next
                    cw.Flush()
                    Dim cdStart As UInteger = CUInt(fs.Position)
                    bw.Write(central.ToArray())
                    bw.Write(&H6054B50UI) : bw.Write(CUShort(0)) : bw.Write(CUShort(0))
                    bw.Write(CUShort(files.Count)) : bw.Write(CUShort(files.Count))
                    bw.Write(CUInt(central.Length)) : bw.Write(cdStart) : bw.Write(CUShort(0))
                End Using
            End Using
        End Sub

        Private Shared _crcTable As UInteger()
        Private Shared Function Crc32(ByVal data As Byte()) As UInteger
            If _crcTable Is Nothing Then
                Dim t(255) As UInteger
                For n As UInteger = 0UI To 255UI
                    Dim c As UInteger = n
                    For k As Integer = 0 To 7
                        c = If((c And 1UI) <> 0UI, &HEDB88320UI Xor (c >> 1), c >> 1)
                    Next
                    t(CInt(n)) = c
                Next
                _crcTable = t
            End If
            Dim crc As UInteger = &HFFFFFFFFUI
            For Each b As Byte In data
                crc = _crcTable(CInt((crc Xor b) And &HFFUI)) Xor (crc >> 8)
            Next
            Return crc Xor &HFFFFFFFFUI
        End Function
    End Class
End Class
