Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Windows.Forms
Imports System.Linq

' =====================================================================================================
' General Ledger without Crystal Reports
'   LedgerData / LedgerSource  - one account's ledger (same rules as the old General Ledger report)
'   LedgerLayout               - lays ledgers out on Legal landscape pages as simple drawing operations (mm)
'   LedgerPageRenderer         - draws those pages on a printer / preview (GDI+)
'   SimplePdf                  - writes the same pages to a PDF file (no external library)
'   DosLedgerWriter            - the dot-matrix text format of the old "DOS Print" (Ledger.txt)
' =====================================================================================================

Public Class LedgerLine
    Public VouDate As DateTime
    Public VouType As String = ""
    Public VouNo As String = ""
    Public Prefix As String = ""
    Public ChqNo As String = ""
    Public Narration As String = ""
    Public Dr As Decimal
    Public Cr As Decimal
    Public Balance As Decimal
End Class

Public Class LedgerData
    Public Code As String = ""
    Public Name As String = ""
    Public FromDate As DateTime
    Public ToDate As DateTime
    Public WithOpening As Boolean
    Public Opening As Decimal
    Public ReadOnly Lines As New List(Of LedgerLine)

    Public ReadOnly Property DebitTotal As Decimal
        Get
            Return Lines.Sum(Function(l) l.Dr)
        End Get
    End Property

    Public ReadOnly Property CreditTotal As Decimal
        Get
            Return Lines.Sum(Function(l) l.Cr)
        End Get
    End Property

    ''' <summary>Debit total including a debit opening balance (the TOTAL line of the report).</summary>
    Public ReadOnly Property TotalDr As Decimal
        Get
            Return DebitTotal + If(WithOpening AndAlso Opening > 0, Opening, 0D)
        End Get
    End Property

    Public ReadOnly Property TotalCr As Decimal
        Get
            Return CreditTotal + If(WithOpening AndAlso Opening < 0, -Opening, 0D)
        End Get
    End Property

    Public ReadOnly Property Closing As Decimal
        Get
            Return If(WithOpening, Opening, 0D) + DebitTotal - CreditTotal
        End Get
    End Property

    ''' <summary>False when there is nothing to print (no entries and a nil opening).</summary>
    Public ReadOnly Property HasActivity As Boolean
        Get
            Return Lines.Count > 0 OrElse (WithOpening AndAlso Opening <> 0)
        End Get
    End Property
End Class

''' <summary>Reads ledgers from VENTRY with the rules of the old General Ledger report.</summary>
Public NotInheritable Class LedgerSource
    Private Sub New()
    End Sub

    ''' <summary>Voucher-type prefixes (vtype.vprefix) used in the DOS print document number.</summary>
    Public Shared Function LoadPrefixes() As Dictionary(Of String, String)
        Dim d As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Try
            Dim t As DataTable = Db.GetTable("select vtype, isnull(vprefix,'') vprefix from vtype where cmp_id=@c", Db.P("@c", GMod.Cmpid))
            For Each r As DataRow In t.Rows
                Dim k As String = r("vtype").ToString().Trim()
                If k <> "" AndAlso Not d.ContainsKey(k) Then d(k) = r("vprefix").ToString().Trim()
            Next
        Catch
        End Try
        Return d
    End Function

    Public Shared Function Load(ByVal code As String, ByVal name As String, ByVal fromD As DateTime, ByVal toD As DateTime,
                                ByVal withOpening As Boolean, ByVal prefixes As Dictionary(Of String, String)) As LedgerData
        Dim led As New LedgerData With {.Code = code, .Name = name, .FromDate = fromD.Date, .ToDate = toD.Date, .WithOpening = withOpening}
        If withOpening Then
            ' opening of the account head + everything before the from-date (BANKREC and Pay_mode '-' excluded, as before)
            Dim o As Object = Db.Scalar(
                "select isnull((select sum(isnull(opening_dr,0) - isnull(opening_cr,0)) from " & GMod.ACC_HEAD & " where account_code=@a),0) + " &
                "isnull((select sum(isnull(dramt,0) - isnull(cramt,0)) from " & GMod.VENTRY & " where Acc_head_code=@a and vou_date < @from " &
                "and vou_type<>'BANKREC' and Pay_mode<>'-'),0)",
                Db.P("@a", code), Db.P("@from", led.FromDate))
            led.Opening = ToDec(o)
        End If
        Dim t As DataTable = Db.GetTable(
            "select Vou_date, isnull(Vou_type,'') Vou_type, isnull(cast(Vou_no as varchar(30)),'') Vou_no, isnull(cast(Cheque_no as varchar(50)),'') Cheque_no, " &
            "cast(isnull(Narration,'') as varchar(1000)) Narration, isnull(dramt,0) dramt, isnull(cramt,0) cramt from " & GMod.VENTRY &
            " where Acc_head_code=@a and vou_date >= @from and vou_date < @toNext and vou_type<>'BANKREC' and left(isnull(Uname,''),1)<>'$' " &
            "and Pay_mode<>'-' and (isnull(dramt,0)<>0 or isnull(cramt,0)<>0) order by vou_date",
            Db.P("@a", code), Db.P("@from", led.FromDate), Db.P("@toNext", led.ToDate.AddDays(1)))
        ' same order as the old report: date, then voucher number as a number
        Dim rows = t.Rows.Cast(Of DataRow)().Select(Function(r, i) New With {.R = r, .I = i}) _
                    .OrderBy(Function(x) CDate(x.R("Vou_date")).Date) _
                    .ThenBy(Function(x) NumKey(x.R("Vou_no").ToString())) _
                    .ThenBy(Function(x) x.I).ToList()
        Dim bal As Decimal = If(withOpening, led.Opening, 0D)
        For Each x In rows
            Dim r As DataRow = x.R
            Dim l As New LedgerLine()
            l.VouDate = CDate(r("Vou_date"))
            l.VouType = r("Vou_type").ToString().Trim()
            l.VouNo = r("Vou_no").ToString().Trim()
            Dim chq As String = r("Cheque_no").ToString().Trim()
            l.ChqNo = If(chq = "-" OrElse chq = "0", "", chq)
            l.Narration = r("Narration").ToString().Replace(vbCr, " ").Replace(vbLf, " ").Trim()
            l.Dr = ToDec(r("dramt")) : l.Cr = ToDec(r("cramt"))
            bal += l.Dr - l.Cr
            l.Balance = bal
            Dim p As String = Nothing
            If prefixes IsNot Nothing AndAlso prefixes.TryGetValue(l.VouType, p) Then l.Prefix = p
            led.Lines.Add(l)
        Next
        Return led
    End Function

    Private Shared Function NumKey(ByVal s As String) As Decimal
        Dim d As Decimal
        If Decimal.TryParse(s, Global.System.Globalization.NumberStyles.Number, Global.System.Globalization.CultureInfo.InvariantCulture, d) Then Return d
        Return Decimal.MaxValue
    End Function

    Friend Shared Function ToDec(ByVal o As Object) As Decimal
        If o Is Nothing OrElse IsDBNull(o) Then Return 0
        Dim d As Decimal
        If TypeOf o Is Decimal Then Return CDec(o)
        Decimal.TryParse(o.ToString(), d)
        Return d
    End Function

    ' ---------------------------------------------------------------- Indian number format (12,34,567.89)
    Private Shared _nfi As Global.System.Globalization.NumberFormatInfo

    Public Shared ReadOnly Property IndianFormat As Global.System.Globalization.NumberFormatInfo
        Get
            If _nfi Is Nothing Then
                Dim n As Global.System.Globalization.NumberFormatInfo = CType(Global.System.Globalization.CultureInfo.InvariantCulture.NumberFormat.Clone(), Global.System.Globalization.NumberFormatInfo)
                n.NumberGroupSizes = New Integer() {3, 2}
                n.NumberDecimalDigits = 2
                _nfi = n
            End If
            Return _nfi
        End Get
    End Property

    ''' <summary>The working session as a financial year, e.g. "2026-27".</summary>
    Public Shared Function SessionText() As String
        Try
            If GMod.SessionStartDate > DateTime.MinValue Then
                Dim y As Integer = GMod.SessionStartDate.Year
                Return y.ToString() & "-" & ((y + 1) Mod 100).ToString("00")
            End If
            Dim s As String = If(GMod.Session, "").Trim()
            If s.Length = 4 AndAlso s.All(AddressOf Char.IsDigit) Then Return "20" & s.Substring(0, 2) & "-" & s.Substring(2, 2)
            Return s
        Catch
            Return ""
        End Try
    End Function

    Public Shared Function Amt(ByVal v As Decimal) As String
        Return v.ToString("N2", IndianFormat)
    End Function

    Public Shared Function DrCr(ByVal v As Decimal) As String
        Return Amt(Math.Abs(v)) & If(v >= 0, " Dr", " Cr")
    End Function
End Class

' =====================================================================================================
' Page model
' =====================================================================================================
Friend Enum LedgerOpKind
    Text
    Line
    Fill
End Enum

Friend Class LedgerOp
    Public Kind As LedgerOpKind
    Public X As Single, Y As Single, W As Single, H As Single   ' mm (Line: X,Y -> W,H are the end point)
    Public Text As String = ""
    Public Size As Single = 8.0F                                 ' points
    Public Bold As Boolean
    Public Align As Integer                                      ' 0 left, 1 centre, 2 right
    Public Gray As Single                                        ' 0 = black ... 1 = white
    Public Width As Single = 0.2F                                ' line width, mm
End Class

Friend Class LedgerPage
    Public ReadOnly Ops As New List(Of LedgerOp)
    Public W As Single = 355.6F          ' paper size of this page, mm (landscape)
    Public H As Single = 215.9F
    Public Paper As LedgerPaper = LedgerPaper.Legal
End Class

''' <summary>Paper for the ledger print (always landscape).</summary>
Public Enum LedgerPaper
    Legal = 0       ' 8.5 x 14 in
    Folio = 1       ' 8.5 x 13 in (FS / "legal" in many Indian offices)
    A4 = 2
End Enum

Friend NotInheritable Class LedgerPaperInfo
    Private Sub New()
    End Sub

    ''' <summary>Landscape width and height in mm.</summary>
    Public Shared Function Size(ByVal p As LedgerPaper) As SizeF
        Select Case p
            Case LedgerPaper.Folio : Return New SizeF(330.2F, 215.9F)
            Case LedgerPaper.A4 : Return New SizeF(297.0F, 210.0F)
            Case Else : Return New SizeF(355.6F, 215.9F)
        End Select
    End Function

    ''' <summary>The printer's own paper entry for this size, or a custom size.</summary>
    Public Shared Function Find(ByVal ps As PrinterSettings, ByVal p As LedgerPaper) As PaperSize
        Try
            For Each s As PaperSize In ps.PaperSizes
                Select Case p
                    Case LedgerPaper.Legal
                        If s.Kind = PaperKind.Legal Then Return s
                    Case LedgerPaper.A4
                        If s.Kind = PaperKind.A4 Then Return s
                    Case LedgerPaper.Folio
                        Dim n As String = s.PaperName.ToUpperInvariant()
                        If s.Kind = PaperKind.Folio OrElse n.Contains("FOLIO") OrElse n.StartsWith("FS") OrElse n.Contains("F4") OrElse
                           (Math.Abs(s.Width - 850) <= 3 AndAlso Math.Abs(s.Height - 1300) <= 3) Then Return s
                End Select
            Next
        Catch
        End Try
        Select Case p
            Case LedgerPaper.Folio : Return New PaperSize("FS 8.5 x 13", 850, 1300)
            Case LedgerPaper.A4 : Return New PaperSize("A4", 827, 1169)
            Case Else : Return New PaperSize("Legal", 850, 1400)
        End Select
    End Function
End Class

''' <summary>Helvetica / Arial character widths (the two fonts have the same metrics), per 1000 em.</summary>
Friend NotInheritable Class Afm
    Private Sub New()
    End Sub

    Private Shared ReadOnly Reg As Integer() = {
        278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
        1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778,
        667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
        333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556,
        556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584}
    Private Shared ReadOnly Bld As Integer() = {
        278, 333, 474, 556, 556, 889, 722, 238, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 333, 333, 584, 584, 584, 611,
        975, 722, 722, 722, 722, 667, 611, 778, 722, 278, 556, 722, 611, 833, 722, 778,
        667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 333, 278, 333, 584, 556,
        333, 556, 611, 556, 611, 556, 333, 611, 611, 278, 278, 556, 278, 889, 611, 611,
        611, 611, 389, 556, 333, 611, 556, 778, 556, 556, 500, 389, 280, 389, 584}

    ''' <summary>Width of the text in mm at the given point size.</summary>
    Public Shared Function Width(ByVal s As String, ByVal pt As Single, ByVal bold As Boolean) As Single
        If String.IsNullOrEmpty(s) Then Return 0
        Dim tbl As Integer() = If(bold, Bld, Reg)
        Dim units As Integer = 0
        For Each ch As Char In s
            Dim c As Integer = AscW(ch)
            units += If(c >= 32 AndAlso c <= 126, tbl(c - 32), 556)
        Next
        Return units / 1000.0F * pt * 25.4F / 72.0F
    End Function

    ''' <summary>Cuts the text so that it fits the width (adds "..").</summary>
    Public Shared Function Fit(ByVal s As String, ByVal pt As Single, ByVal bold As Boolean, ByVal maxW As Single) As String
        If s Is Nothing Then Return ""
        If Width(s, pt, bold) <= maxW Then Return s
        Dim n As Integer = s.Length
        While n > 0 AndAlso Width(s.Substring(0, n) & "..", pt, bold) > maxW
            n -= 1
        End While
        Return If(n <= 0, "", s.Substring(0, n).TrimEnd() & "..")
    End Function

    ''' <summary>Word-wraps the text into at most maxLines lines of the width.</summary>
    Public Shared Function Wrap(ByVal s As String, ByVal pt As Single, ByVal bold As Boolean, ByVal maxW As Single, ByVal maxLines As Integer) As List(Of String)
        Dim lines As New List(Of String)
        Dim words As String() = If(s, "").Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        Dim cur As String = ""
        Dim i As Integer = 0
        While i < words.Length
            Dim w As String = words(i)
            Dim tryS As String = If(cur = "", w, cur & " " & w)
            If Width(tryS, pt, bold) <= maxW Then
                cur = tryS : i += 1
            ElseIf cur = "" Then
                ' one very long word: break it
                Dim n As Integer = w.Length
                While n > 1 AndAlso Width(w.Substring(0, n), pt, bold) > maxW
                    n -= 1
                End While
                lines.Add(w.Substring(0, n))
                words(i) = w.Substring(n)
            Else
                lines.Add(cur) : cur = ""
            End If
            If lines.Count = maxLines Then Exit While
        End While
        If lines.Count < maxLines Then
            If cur <> "" Then lines.Add(cur)
        ElseIf i < words.Length OrElse cur <> "" Then
            ' more text than lines: end the last line with ".."
            Dim rest As String = lines(lines.Count - 1) & " " & cur & " " & String.Join(" ", words.Skip(i).ToArray())
            lines(lines.Count - 1) = Fit(rest.Trim(), pt, bold, maxW)
        End If
        If lines.Count = 0 Then lines.Add("")
        Return lines
    End Function
End Class

' =====================================================================================================
' Layout: ledgers -> Legal landscape pages
' =====================================================================================================
Friend Class LedgerLayout
    ' paper (landscape) - Legal 8.5 x 14 in by default
    Public ReadOnly PageW As Single = 355.6F
    Public ReadOnly PageH As Single = 215.9F
    Public ReadOnly Paper As LedgerPaper = LedgerPaper.Legal
    ' a wider right margin: printers lose a few mm there, and nothing must be cut off
    Private Const ML As Single = 15.0F, MR As Single = 22.0F, MT As Single = 8.0F, MB As Single = 10.0F
    Private Const BodyPt As Single = 8.5F
    Private Const LineH As Single = 4.1F

    ' column: title, width (mm), align
    Private Shared ReadOnly ColTitle As String() = {"Sr", "Date", "Narration", "Vou Type", "Vou No", "Chq No", "Debit", "Credit", "Balance"}
    ' Narration (index 2) takes whatever is left of the page width
    Private ReadOnly BaseW As Single() = {10.0F, 21.0F, 0.0F, 24.0F, 18.0F, 18.0F, 24.0F, 24.0F, 31.0F}
    Private ColW As Single()
    Private Shared ReadOnly ColAlign As Integer() = {2, 0, 0, 0, 0, 0, 2, 2, 2}
    Private Const CSr As Integer = 0, CDate_ As Integer = 1, CNarr As Integer = 2, CType_ As Integer = 3, CNo As Integer = 4, CChq As Integer = 5,
                  CDr As Integer = 6, CCr As Integer = 7, CBal As Integer = 8

    Public ReadOnly Pages As New List(Of LedgerPage)
    Public CompanyName As String = ""
    Public PrintedBy As String = ""

    Private _page As LedgerPage
    Private _y As Single
    Private ReadOnly _colX As Single()
    Private _showBalance As Boolean = True

    Public Sub New()
        Me.New(LedgerPaper.Legal)
    End Sub

    Public Sub New(ByVal paper As LedgerPaper)
        Me.Paper = paper
        Dim sz As SizeF = LedgerPaperInfo.Size(paper)
        PageW = sz.Width : PageH = sz.Height
        Dim others As Single = 0
        For i As Integer = 0 To BaseW.Length - 1
            If i <> 2 Then others += BaseW(i)
        Next
        BaseW(2) = PageW - ML - MR - others
        _colX = New Single(BaseW.Length - 1) {}
        SetColumns()
    End Sub

    ''' <summary>With the running Balance column (default) or without it (its width goes to Narration).</summary>
    Public Property ShowBalance As Boolean
        Get
            Return _showBalance
        End Get
        Set(ByVal value As Boolean)
            _showBalance = value
            SetColumns()
        End Set
    End Property

    Private Sub SetColumns()
        ColW = CType(BaseW.Clone(), Single())
        If Not _showBalance Then
            ColW(CNarr) += ColW(CBal)
            ColW(CBal) = 0
        End If
        Dim x As Single = ML
        For i As Integer = 0 To ColW.Length - 1
            _colX(i) = x : x += ColW(i)
        Next
    End Sub

    Private ReadOnly Property Right As Single
        Get
            Return PageW - MR
        End Get
    End Property

    Private ReadOnly Property Bottom As Single
        Get
            Return PageH - MB - 6.0F      ' room for the page footer
        End Get
    End Property

    ' ---------------------------------------------------------------- primitives
    Private Sub Txt(ByVal x As Single, ByVal y As Single, ByVal w As Single, ByVal s As String, ByVal pt As Single, ByVal bold As Boolean,
                    Optional ByVal align As Integer = 0, Optional ByVal gray As Single = 0.0F)
        _page.Ops.Add(New LedgerOp With {.Kind = LedgerOpKind.Text, .X = x, .Y = y, .W = w, .H = pt * 0.3528F * 1.2F, .Text = s, .Size = pt,
                                         .Bold = bold, .Align = align, .Gray = gray})
    End Sub

    Private Sub Ln(ByVal x1 As Single, ByVal y1 As Single, ByVal x2 As Single, ByVal y2 As Single, Optional ByVal width As Single = 0.2F, Optional ByVal gray As Single = 0.0F)
        _page.Ops.Add(New LedgerOp With {.Kind = LedgerOpKind.Line, .X = x1, .Y = y1, .W = x2, .H = y2, .Width = width, .Gray = gray})
    End Sub

    Private Sub Box(ByVal x As Single, ByVal y As Single, ByVal w As Single, ByVal h As Single, ByVal gray As Single)
        _page.Ops.Add(New LedgerOp With {.Kind = LedgerOpKind.Fill, .X = x, .Y = y, .W = w, .H = h, .Gray = gray})
    End Sub

    ''' <summary>A cell; amounts that do not fit are printed smaller instead of being cut.</summary>
    Private Sub Cell(ByVal col As Integer, ByVal y As Single, ByVal s As String, Optional ByVal bold As Boolean = False)
        If String.IsNullOrEmpty(s) OrElse ColW(col) <= 0 Then Return
        Dim w As Single = ColW(col) - 1.6F
        Dim pt As Single = BodyPt
        If ColAlign(col) = 2 Then
            While pt > 5.5F AndAlso Afm.Width(s, pt, bold) > w
                pt -= 0.25F
            End While
        Else
            s = Afm.Fit(s, pt, bold, w)
        End If
        Txt(_colX(col) + 0.8F, y + (BodyPt - pt) * 0.18F, w, s, pt, bold, ColAlign(col))
    End Sub

    ' ---------------------------------------------------------------- one ledger
    Public Sub AddLedger(ByVal led As LedgerData)
        Dim firstPage As Integer = Pages.Count
        Dim runDr As Decimal = 0, runCr As Decimal = 0, runBal As Decimal = 0
        NewPage(led, False, 0, 0, 0)

        Dim sr As Integer = 0
        If led.WithOpening Then
            Dim o As Decimal = led.Opening
            Cell(CNarr, _y, "Opening Balance", True)
            If o > 0 Then Cell(CDr, _y, LedgerSource.Amt(o), True)
            If o < 0 Then Cell(CCr, _y, LedgerSource.Amt(-o), True)
            Cell(CBal, _y, LedgerSource.DrCr(o), True)
            runDr = If(o > 0, o, 0D) : runCr = If(o < 0, -o, 0D) : runBal = o
            _y += LineH + 0.6F
            Ln(ML, _y - 0.3F, Right, _y - 0.3F, 0.1F, 0.75F)
        End If

        For Each l As LedgerLine In led.Lines
            sr += 1
            Dim narr As List(Of String) = Afm.Wrap(l.Narration, BodyPt, False, ColW(CNarr) - 1.6F, 3)
            Dim h As Single = narr.Count * LineH + 0.6F
            If _y + h > Bottom - LineH - 1.0F Then
                CarryForward(runDr, runCr, runBal)
                NewPage(led, True, runDr, runCr, runBal)
            End If
            Cell(CSr, _y, sr.ToString())
            Cell(CDate_, _y, l.VouDate.ToString("dd/MM/yyyy"))
            For i As Integer = 0 To narr.Count - 1
                Cell(CNarr, _y + i * LineH, narr(i))
            Next
            Cell(CType_, _y, l.VouType)
            Cell(CNo, _y, l.VouNo)
            Cell(CChq, _y, l.ChqNo)
            If l.Dr <> 0 Then Cell(CDr, _y, LedgerSource.Amt(l.Dr))
            If l.Cr <> 0 Then Cell(CCr, _y, LedgerSource.Amt(l.Cr))
            Cell(CBal, _y, LedgerSource.DrCr(l.Balance))
            runDr += l.Dr : runCr += l.Cr : runBal = l.Balance
            _y += h
            Ln(ML, _y - 0.3F, Right, _y - 0.3F, 0.1F, 0.75F)
        Next

        ' total and closing balance
        If _y + LineH * 3 + 3 > Bottom Then
            CarryForward(runDr, runCr, runBal)
            NewPage(led, True, runDr, runCr, runBal)
        End If
        _y += 0.6F
        Ln(ML, _y, Right, _y, 0.3F)
        _y += 0.9F
        Cell(CNarr, _y, "TOTAL", True)
        Cell(CDr, _y, LedgerSource.Amt(led.TotalDr), True)
        Cell(CCr, _y, LedgerSource.Amt(led.TotalCr), True)
        _y += LineH + 0.6F
        Ln(ML, _y, Right, _y, 0.3F)
        _y += 0.9F
        Dim cl As Decimal = led.Closing
        Box(_colX(CNarr), _y - 0.5F, Right - _colX(CNarr), LineH + 1.0F, 0.92F)
        Cell(CNarr, _y, "CLOSING BALANCE", True)
        Cell(CBal, _y, LedgerSource.DrCr(cl), True)
        ' as the old report's BALANCE line: a Dr balance under Debit, a Cr balance under Credit
        If cl > 0 Then Cell(CDr, _y, LedgerSource.Amt(cl), True)
        If cl < 0 Then Cell(CCr, _y, LedgerSource.Amt(-cl), True)
        _y += LineH + 1.0F
        Ln(ML, _y, Right, _y, 0.3F)
        Ln(ML, _y + 0.6F, Right, _y + 0.6F, 0.3F)

        ' footers: page x of n for this ledger
        Dim n As Integer = Pages.Count - firstPage
        Dim stamp As String = "Printed by " & PrintedBy & " on " & Now.ToString("dd/MM/yyyy hh:mm tt")
        For i As Integer = firstPage To Pages.Count - 1
            _page = Pages(i)
            Dim fy As Single = PageH - MB - 4.0F
            Ln(ML, fy, Right, fy, 0.15F, 0.4F)
            Txt(ML, fy + 0.8F, 120, stamp, 7.0F, False, 0, 0.35F)
            Txt(Right - 60, fy + 0.8F, 60, "Page " & (i - firstPage + 1).ToString() & " of " & n.ToString(), 7.0F, False, 2, 0.35F)
        Next
    End Sub

    Private Sub CarryForward(ByVal dr As Decimal, ByVal cr As Decimal, ByVal bal As Decimal)
        _y += 0.3F
        Cell(CNarr, _y, "Carried forward", True)
        Cell(CDr, _y, LedgerSource.Amt(dr), True)
        Cell(CCr, _y, LedgerSource.Amt(cr), True)
        Cell(CBal, _y, LedgerSource.DrCr(bal), True)
    End Sub

    Private Sub NewPage(ByVal led As LedgerData, ByVal cont As Boolean, ByVal dr As Decimal, ByVal cr As Decimal, ByVal bal As Decimal)
        _page = New LedgerPage() With {.W = PageW, .H = PageH, .Paper = Paper}
        Pages.Add(_page)
        Dim y As Single = MT
        Dim w As Single = Right - ML
        Txt(ML, y, w, Afm.Fit(CompanyName.ToUpperInvariant(), 13.0F, True, w), 13.0F, True, 1) : y += 6.3F
        Txt(ML, y, w, "LEDGER ACCOUNT", 9.0F, True, 1, 0.25F)
        Dim sess As String = LedgerSource.SessionText()
        If sess <> "" Then Txt(Right - 70, y + 0.3F, 70, "Session : " & sess, 8.5F, True, 2)
        y += 5.6F
        Dim period As String = "Period : " & led.FromDate.ToString("dd/MM/yyyy") & "  to  " & led.ToDate.ToString("dd/MM/yyyy")
        Dim pw As Single = Afm.Width(period, 8.5F, False) + 2
        Txt(ML, y, w - pw - 3, Afm.Fit("Account Holder : " & led.Code & "  " & led.Name, 10.0F, True, w - pw - 3), 10.0F, True)
        Txt(Right - pw, y + 0.6F, pw, period, 8.5F, False, 2)
        y += 6.0F
        ' column heading band
        Box(ML, y, w, 6.0F, 0.88F)
        Ln(ML, y, Right, y, 0.3F)
        Ln(ML, y + 6.0F, Right, y + 6.0F, 0.3F)
        For i As Integer = 0 To ColTitle.Length - 1
            If ColW(i) <= 0 Then Continue For
            Txt(_colX(i) + 0.8F, y + 1.4F, ColW(i) - 1.6F, ColTitle(i), 8.0F, True, ColAlign(i))
        Next
        y += 7.2F
        _y = y
        If cont Then
            Cell(CNarr, _y, "Brought forward", True)
            Cell(CDr, _y, LedgerSource.Amt(dr), True)
            Cell(CCr, _y, LedgerSource.Amt(cr), True)
            Cell(CBal, _y, LedgerSource.DrCr(bal), True)
            _y += LineH + 0.6F
            Ln(ML, _y - 0.3F, Right, _y - 0.3F, 0.1F, 0.75F)
        End If
    End Sub
End Class

' =====================================================================================================
' Drawing the pages with GDI+ (printer, print preview, or a bitmap)
' =====================================================================================================
Friend NotInheritable Class LedgerPageRenderer
    Private Sub New()
    End Sub

    ''' <summary>Draws a page. k = device units per mm, (ox, oy) = where the paper's top-left corner is.</summary>
    Public Shared Sub Render(ByVal g As Graphics, ByVal page As LedgerPage, ByVal k As Single, ByVal ox As Single, ByVal oy As Single, ByVal fontUnit As GraphicsUnit)
        g.TextRenderingHint = Global.System.Drawing.Text.TextRenderingHint.AntiAlias
        Dim fonts As New Dictionary(Of String, Font)
        Try
            For Each op As LedgerOp In page.Ops
                Dim gv As Integer = CInt(Math.Max(0, Math.Min(255, op.Gray * 255)))
                Dim col As Color = Color.FromArgb(gv, gv, gv)
                Select Case op.Kind
                    Case LedgerOpKind.Fill
                        Using b As New SolidBrush(col)
                            g.FillRectangle(b, ox + op.X * k, oy + op.Y * k, op.W * k, op.H * k)
                        End Using
                    Case LedgerOpKind.Line
                        Using p As New Pen(col, Math.Max(op.Width * k, 0.1F))
                            g.DrawLine(p, ox + op.X * k, oy + op.Y * k, ox + op.W * k, oy + op.H * k)
                        End Using
                    Case LedgerOpKind.Text
                        Dim key As String = op.Size.ToString("0.00") & If(op.Bold, "b", "r")
                        Dim f As Font = Nothing
                        If Not fonts.TryGetValue(key, f) Then
                            f = New Font("Arial", Math.Max(0.5F, op.Size * 25.4F / 72.0F * k), If(op.Bold, FontStyle.Bold, FontStyle.Regular), fontUnit)
                            fonts(key) = f
                        End If
                        Using sf As New StringFormat(StringFormat.GenericTypographic)
                            sf.FormatFlags = sf.FormatFlags Or StringFormatFlags.NoWrap
                            sf.Alignment = If(op.Align = 2, StringAlignment.Far, If(op.Align = 1, StringAlignment.Center, StringAlignment.Near))
                            Using b As New SolidBrush(col)
                                g.DrawString(op.Text, f, b, New RectangleF(ox + op.X * k, oy + op.Y * k, op.W * k + 0.5F * k, op.Size * 25.4F / 72.0F * 1.4F * k), sf)
                            End Using
                        End Using
                End Select
            Next
        Finally
            For Each f As Font In fonts.Values
                f.Dispose()
            Next
        End Try
    End Sub

    ''' <summary>A print document for the pages (landscape, on the paper the pages were laid out for).</summary>
    Public Shared Function MakeDocument(ByVal pages As List(Of LedgerPage), ByVal docName As String) As PrintDocument
        Dim doc As New PrintDocument()
        doc.DocumentName = docName
        doc.OriginAtMargins = False
        doc.DefaultPageSettings.Margins = New Margins(0, 0, 0, 0)
        Try
            doc.DefaultPageSettings.PaperSize = LedgerPaperInfo.Find(doc.PrinterSettings, If(pages.Count > 0, pages(0).Paper, LedgerPaper.Legal))
        Catch
        End Try
        doc.DefaultPageSettings.Landscape = True
        Dim index As Integer = 0
        AddHandler doc.BeginPrint, Sub(s, e) index = 0
        AddHandler doc.PrintPage,
            Sub(s As Object, e As PrintPageEventArgs)
                If index >= pages.Count Then e.HasMorePages = False : Return
                Dim g As Graphics = e.Graphics
                g.PageUnit = GraphicsUnit.Millimeter
                ' a real printer's graphics start at the printable area; the preview starts at the paper's corner
                Dim hx As Single = 0, hy As Single = 0
                If Not doc.PrintController.IsPreview Then
                    hx = e.PageSettings.HardMarginX * 0.254F
                    hy = e.PageSettings.HardMarginY * 0.254F
                End If
                ' fit the layout on the paper the printer reports (a smaller paper is scaled down, never cut)
                Dim pg As LedgerPage = pages(index)
                Dim pw As Single = e.PageBounds.Width * 0.254F, ph As Single = e.PageBounds.Height * 0.254F
                Dim k As Single = Math.Min(1.0F, Math.Min(pw / pg.W, ph / pg.H))
                ' keep the content inside the printable area too (some drivers report it smaller than the paper)
                Try
                    Dim pa As RectangleF = e.PageSettings.PrintableArea
                    Dim paW As Single = Math.Max(pa.Width, pa.Height) * 0.254F, paH As Single = Math.Min(pa.Width, pa.Height) * 0.254F
                    If paW > 50 AndAlso paW + hx < pg.W * k Then k = Math.Min(k, (paW + hx) / pg.W)
                    If paH > 50 AndAlso paH + hy < pg.H * k Then k = Math.Min(k, (paH + hy) / pg.H)
                Catch
                End Try
                Render(g, pg, k, -hx, -hy, GraphicsUnit.Millimeter)
                index += 1
                e.HasMorePages = index < pages.Count
            End Sub
        Return doc
    End Function

    Public Shared Sub Preview(ByVal owner As IWin32Window, ByVal pages As List(Of LedgerPage), ByVal docName As String)
        Using doc As PrintDocument = MakeDocument(pages, docName)
            Using dlg As New PrintPreviewDialog()
                dlg.Document = doc
                dlg.WindowState = FormWindowState.Maximized
                dlg.ShowIcon = False
                dlg.Text = docName
                Try
                    DirectCast(dlg, Form).Controls.OfType(Of PrintPreviewControl)().First().Zoom = 1.0
                Catch
                End Try
                dlg.ShowDialog(owner)
            End Using
        End Using
    End Sub

    ''' <summary>Print dialog, then straight to the printer. Returns False when cancelled.</summary>
    Public Shared Function PrintDirect(ByVal owner As IWin32Window, ByVal pages As List(Of LedgerPage), ByVal docName As String) As Boolean
        Using doc As PrintDocument = MakeDocument(pages, docName)
            Using dlg As New PrintDialog()
                dlg.Document = doc
                dlg.UseEXDialog = True
                dlg.AllowSomePages = False
                If dlg.ShowDialog(owner) <> DialogResult.OK Then Return False
            End Using
            doc.Print()
        End Using
        Return True
    End Function
End Class

' =====================================================================================================
' Minimal PDF writer (PDF 1.4, Helvetica / Helvetica-Bold, WinAnsi) - replaces the Crystal PDF export
' =====================================================================================================
Friend NotInheritable Class SimplePdf
    Private Sub New()
    End Sub

    Private Shared ReadOnly Inv As Global.System.Globalization.CultureInfo = Global.System.Globalization.CultureInfo.InvariantCulture
    Private Const PtPerMm As Single = 72.0F / 25.4F

    Private Shared Function N(ByVal v As Single) As String
        Return v.ToString("0.###", Inv)
    End Function

    Private Shared Function Esc(ByVal s As String) As String
        Dim sb As New Global.System.Text.StringBuilder()
        For Each c As Char In If(s, "")
            Select Case c
                Case "\"c, "("c, ")"c : sb.Append("\"c).Append(c)
                Case ChrW(9) : sb.Append(" "c)
                Case Else
                    If AscW(c) < 32 Then sb.Append(" "c) Else sb.Append(c)
            End Select
        Next
        Return sb.ToString()
    End Function

    Private Shared Function PageContent(ByVal page As LedgerPage) As String
        Dim PageHPt As Single = page.H * PtPerMm
        Dim sb As New Global.System.Text.StringBuilder()
        For Each op As LedgerOp In page.Ops
            Dim gray As String = N(op.Gray)
            Select Case op.Kind
                Case LedgerOpKind.Fill
                    sb.Append(gray).Append(" g ").Append(N(op.X * PtPerMm)).Append(" "c).Append(N(PageHPt - (op.Y + op.H) * PtPerMm)).Append(" "c) _
                      .Append(N(op.W * PtPerMm)).Append(" "c).Append(N(op.H * PtPerMm)).Append(" re f 0 g").Append(vbLf)
                Case LedgerOpKind.Line
                    sb.Append(gray).Append(" G ").Append(N(Math.Max(op.Width * PtPerMm, 0.2F))).Append(" w ") _
                      .Append(N(op.X * PtPerMm)).Append(" "c).Append(N(PageHPt - op.Y * PtPerMm)).Append(" m ") _
                      .Append(N(op.W * PtPerMm)).Append(" "c).Append(N(PageHPt - op.H * PtPerMm)).Append(" l S 0 G").Append(vbLf)
                Case LedgerOpKind.Text
                    If op.Text = "" Then Continue For
                    Dim tw As Single = Afm.Width(op.Text, op.Size, op.Bold)
                    Dim x As Single = op.X
                    If op.Align = 2 Then x = op.X + op.W - tw
                    If op.Align = 1 Then x = op.X + (op.W - tw) / 2.0F
                    ' baseline: Arial's ascent (0.905 em) below the top, as GDI+ draws it
                    Dim baseY As Single = PageHPt - op.Y * PtPerMm - op.Size * 0.905F
                    sb.Append("BT ").Append(gray).Append(" g /").Append(If(op.Bold, "F2", "F1")).Append(" "c).Append(N(op.Size)).Append(" Tf ") _
                      .Append(N(x * PtPerMm)).Append(" "c).Append(N(baseY)).Append(" Td (").Append(Esc(op.Text)).Append(") Tj ET 0 g").Append(vbLf)
            End Select
        Next
        Return sb.ToString()
    End Function

    Public Shared Sub Save(ByVal path As String, ByVal pages As List(Of LedgerPage), ByVal title As String)
        Dim enc As Global.System.Text.Encoding
        Try
            enc = Global.System.Text.Encoding.GetEncoding(1252)
        Catch
            enc = Global.System.Text.Encoding.GetEncoding("ISO-8859-1")
        End Try
        Using ms As New Global.System.IO.MemoryStream()
            Dim offsets As New List(Of Long)
            Dim write = Sub(s As String)
                            Dim b As Byte() = enc.GetBytes(s)
                            ms.Write(b, 0, b.Length)
                        End Sub
            Dim obj = Sub(body As String)
                          offsets.Add(ms.Position)
                          write(offsets.Count.ToString() & " 0 obj" & vbLf & body & vbLf & "endobj" & vbLf)
                      End Sub
            write("%PDF-1.4" & vbLf & "%" & ChrW(226) & ChrW(227) & ChrW(207) & ChrW(211) & vbLf)
            Dim first As Integer = 6                  ' objects 1..5 are fixed, pages start at 6
            Dim kids As New List(Of String)
            For i As Integer = 0 To pages.Count - 1
                kids.Add((first + i * 2).ToString() & " 0 R")
            Next
            obj("<< /Type /Catalog /Pages 2 0 R >>")
            obj("<< /Type /Pages /Kids [" & String.Join(" ", kids.ToArray()) & "] /Count " & pages.Count.ToString() & " >>")
            obj("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>")
            obj("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>")
            obj("<< /Title (" & Esc(title) & ") /Producer (PhoenixGroupERP) /CreationDate (D:" & Now.ToString("yyyyMMddHHmmss") & ") >>")
            For i As Integer = 0 To pages.Count - 1
                Dim content As String = PageContent(pages(i))
                Dim len As Integer = enc.GetByteCount(content)
                obj("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " & N(pages(i).W * PtPerMm) & " " & N(pages(i).H * PtPerMm) & "] " &
                    "/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents " & (first + i * 2 + 1).ToString() & " 0 R >>")
                obj("<< /Length " & len.ToString() & " >>" & vbLf & "stream" & vbLf & content & vbLf & "endstream")
            Next
            Dim xref As Long = ms.Position
            Dim sb As New Global.System.Text.StringBuilder()
            sb.Append("xref" & vbLf & "0 " & (offsets.Count + 1).ToString() & vbLf & "0000000000 65535 f " & vbLf)
            For Each o As Long In offsets
                sb.Append(o.ToString("0000000000") & " 00000 n " & vbLf)
            Next
            sb.Append("trailer" & vbLf & "<< /Size " & (offsets.Count + 1).ToString() & " /Root 1 0 R /Info 5 0 R >>" & vbLf)
            sb.Append("startxref" & vbLf & xref.ToString() & vbLf & "%%EOF" & vbLf)
            write(sb.ToString())
            Global.System.IO.File.WriteAllBytes(path, ms.ToArray())
        End Using
    End Sub
End Class

' =====================================================================================================
' DOS (dot-matrix) print - the exact text layout of the old LedgerDOSPrint / header
' =====================================================================================================
Friend Class DosLedgerWriter
    Public PageNo As Integer
    Private _ln As Integer
    Private ReadOnly _sw As Global.System.IO.StreamWriter
    Private ReadOnly _company As String

    Public Sub New(ByVal sw As Global.System.IO.StreamWriter, ByVal company As String, ByVal startPage As Integer)
        _sw = sw : _company = company : PageNo = startPage
    End Sub

    Private Shared Function F(ByVal v As Decimal) As String
        Return v.ToString("0.00", Global.System.Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Sub Header(ByVal led As LedgerData)
        PageNo += 1
        _sw.WriteLine("")
        _sw.WriteLine(New String(" "c, 51) & ChrW(14) & _company.ToUpper())
        _sw.WriteLine(New String(" "c, 51) & "LEDGER :" & ChrW(20) & led.Name & " " & led.Code)
        _sw.WriteLine("Date: " & led.FromDate.ToString("dd/MM/yyyy") & " TO " & led.ToDate.ToString("dd/MM/yyyy") & New String(" "c, 86) & "Page No: " & PageNo.ToString())
        _sw.WriteLine(New String("-"c, 132))
        _sw.WriteLine("   DATE                       PARTICULAR                                      DOC NO         DEBIT R/s       CREDIT R/s")
        _sw.WriteLine(New String("-"c, 133))
        _ln += 6
    End Sub

    ''' <summary>The old spliterbook: narration in pieces of about 50 characters (3 lines).</summary>
    Private Shared Function Split3(ByVal st As String) As String()
        Dim sp As String() = {"", "", ""}
        Dim word As String() = If(st, "").Split(" "c)
        For Each w As String In word
            If sp(0).Length < 50 Then sp(0) &= w & " " Else sp(1) &= w & " "
        Next
        word = sp(1).Split(" "c)
        sp(1) = ""
        For Each w As String In word
            If sp(1).Length < 50 Then sp(1) &= w & " " Else sp(2) &= w & " "
        Next
        Return sp
    End Function

    ''' <summary>Writes one ledger. Returns False (nothing written) when it has no entries and no opening.</summary>
    Public Function Write(ByVal led As LedgerData) As Boolean
        If Not led.HasActivity Then Return False
        _ln = 1
        Header(led)
        Dim dr As Decimal = 0, cr As Decimal = 0
        Dim rows As New List(Of LedgerLine)
        If led.WithOpening Then
            rows.Add(New LedgerLine With {.VouType = "OPEN", .Narration = "OLD BALANCE", .Dr = If(led.Opening > 0, led.Opening, 0D),
                                          .Cr = If(led.Opening < 0, -led.Opening, 0D), .VouDate = DateTime.MinValue})
        End If
        rows.AddRange(led.Lines)
        For Each r As LedgerLine In rows
            dr += r.Dr : cr += r.Cr
            Dim s As String = "   " & If(r.VouDate = DateTime.MinValue, "", r.VouDate.ToString("dd/MM/yyyy"))
            s = s.PadRight(16)
            Dim narration As String = r.Narration
            If r.ChqNo.Length > 1 Then narration &= " CHQ NO. " & r.ChqNo
            Dim sp As String() = Split3(narration)
            s &= sp(0)
            s = s.PadRight(79) & " "
            If r.VouType = "OPEN" Then s &= "    " Else s &= r.Prefix & "/" & r.VouNo
            s = s.PadRight(89)
            s &= If(r.Dr > 0, F(r.Dr).PadLeft(12), New String(" "c, 17))
            s &= If(r.Cr > 0, F(r.Cr).PadLeft(12), New String(" "c, 12))
            _sw.WriteLine(s) : _ln += 1
            If sp(1).Length > 2 Then
                _sw.WriteLine(("   ".PadRight(16) & sp(1)).PadRight(76)) : _ln += 1
            End If
            If sp(2).Length > 0 Then
                _sw.WriteLine(New String(" "c, 16) & sp(2)) : _ln += 1
            End If
            _sw.WriteLine("") : _ln += 1
            If _ln > 63 Then
                _sw.WriteLine(ChrW(12).ToString())
                _ln = 1
                Header(led)
            End If
        Next
        _sw.WriteLine("")
        Dim ptotal As String = "                                    TOTAL" & "                                               " & F(dr).PadLeft(12) & "     " & F(cr).PadLeft(12)
        _sw.WriteLine(New String("-"c, 132))
        _sw.WriteLine(ptotal)
        _sw.WriteLine(New String("-"c, 132))
        _sw.WriteLine("")
        Dim b As Decimal = dr - cr
        If b > 0 Then
            _sw.WriteLine("                                    BALANCE " & "                                           " & F(Math.Abs(b)).PadLeft(12) & " Dr")
        Else
            _sw.WriteLine("                                    BALANCE " & "                                                          " & F(Math.Abs(b)).PadLeft(12) & " Cr")
        End If
        _sw.WriteLine(ChrW(12).ToString())
        Return True
    End Function

    ''' <summary>Sends the file to the dot-matrix printer through printfile.bat (as before).</summary>
    Public Shared Sub SendToPrinter(ByVal file As String, ByVal owner As IWin32Window)
        Try
            Dim p As New Global.System.Diagnostics.Process()
            p.StartInfo.FileName = "printfile.bat"
            p.StartInfo.Arguments = file
            p.StartInfo.UseShellExecute = False
            p.StartInfo.RedirectStandardOutput = True
            p.Start()
        Catch ex As Exception
            MessageBox.Show(owner, file & " was written, but printfile.bat could not be started: " & ex.Message, "DOS Print",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
End Class
