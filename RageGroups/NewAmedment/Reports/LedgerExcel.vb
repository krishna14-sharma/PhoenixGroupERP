Option Strict On
Option Explicit On
Option Infer On

Imports System.Linq

' =====================================================================================================
' Ledger -> Excel workbook (.xlsx), written directly (no Excel / Interop / extra DLL needed).
'   - one sheet per ledger: heading, Sr / Date / Narration / Vou Type / Vou No / Chq No / Debit / Credit / Balance
'   - real numbers and dates, Balance and totals as formulas (change an amount and the balance follows)
'   - header row frozen and repeated on every printed page, Legal landscape page setup
'   - several ledgers: a "Summary" sheet first, with a link to every ledger sheet
' =====================================================================================================
Friend NotInheritable Class LedgerExcel
    Private Sub New()
    End Sub

    ' styles (index into cellXfs of styles.xml)
    Private Const SText As Integer = 0, SBold As Integer = 1, STitle As Integer = 2, SHead As Integer = 3, SDate As Integer = 4,
                  SAmt As Integer = 5, SBal As Integer = 6, STotAmt As Integer = 7, STotBal As Integer = 8, STotText As Integer = 9,
                  SCloseText As Integer = 10, SCloseAmt As Integer = 11, SCloseBal As Integer = 12, SHeadR As Integer = 13, SGray As Integer = 14,
                  SLink As Integer = 15, SNumLeft As Integer = 16, SNumCenter As Integer = 17

    Private Shared ReadOnly Inv As Global.System.Globalization.CultureInfo = Global.System.Globalization.CultureInfo.InvariantCulture

    ' ------------------------------------------------------------------ worksheet model
    Private Class XCell
        Public Kind As Char          ' "s" text, "n" number, "f" formula
        Public Text As String
        Public Num As Double
        Public Style As Integer
    End Class

    Private Class XSheet
        Public Name As String = "Sheet1"
        Public ReadOnly Cells As New SortedDictionary(Of Integer, SortedDictionary(Of Integer, XCell))
        Public ReadOnly Widths As New List(Of Double)
        Public ReadOnly Merges As New List(Of String)
        Public ReadOnly Links As New List(Of String())   ' {cellRef, location}
        Public FreezeRows As Integer
        Public TitleRow As Integer

        Private Function RowOf(ByVal r As Integer) As SortedDictionary(Of Integer, XCell)
            Dim row As SortedDictionary(Of Integer, XCell) = Nothing
            If Not Cells.TryGetValue(r, row) Then row = New SortedDictionary(Of Integer, XCell) : Cells(r) = row
            Return row
        End Function

        Public Sub Txt(ByVal r As Integer, ByVal c As Integer, ByVal s As String, Optional ByVal style As Integer = SText)
            RowOf(r)(c) = New XCell With {.Kind = "s"c, .Text = If(s, ""), .Style = style}
        End Sub

        Public Sub Num(ByVal r As Integer, ByVal c As Integer, ByVal v As Double, Optional ByVal style As Integer = SText)
            RowOf(r)(c) = New XCell With {.Kind = "n"c, .Num = v, .Style = style}
        End Sub

        ''' <summary>A formula with its current value (Excel shows the value at once and recalculates on open).</summary>
        Public Sub Fx(ByVal r As Integer, ByVal c As Integer, ByVal formula As String, ByVal value As Double, Optional ByVal style As Integer = SText)
            RowOf(r)(c) = New XCell With {.Kind = "f"c, .Text = formula, .Num = value, .Style = style}
        End Sub
    End Class

    Private Shared Function Col(ByVal c As Integer) As String
        Dim s As String = ""
        Dim n As Integer = c
        While n > 0
            Dim m As Integer = (n - 1) Mod 26
            s = ChrW(65 + m) & s
            n = (n - m - 1) \ 26
        End While
        Return s
    End Function

    Private Shared Function Ref(ByVal r As Integer, ByVal c As Integer) As String
        Return Col(c) & r.ToString(Inv)
    End Function

    ' ------------------------------------------------------------------ public entry points
    ''' <summary>Saves one or more ledgers as an .xlsx workbook (a Summary sheet is added when there are several).</summary>
    Public Shared Sub Save(ByVal path As String, ByVal ledgers As IList(Of LedgerData), ByVal company As String, ByVal showBalance As Boolean)
        Dim sheets As New List(Of XSheet)
        Dim used As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim names As New List(Of String)
        For Each led As LedgerData In ledgers
            names.Add(SheetName(led.Code, used))
        Next
        If ledgers.Count > 1 Then
            used.Add("Summary")
            sheets.Add(SummarySheet(ledgers, names, company))
        End If
        For i As Integer = 0 To ledgers.Count - 1
            sheets.Add(LedgerSheet(ledgers(i), names(i), company, showBalance))
        Next
        WritePackage(path, sheets)
    End Sub

    Private Shared Function SheetName(ByVal code As String, ByVal used As HashSet(Of String)) As String
        Dim s As String = If(code, "").Trim().TrimStart("*"c)
        For Each ch As Char In New Char() {":"c, "\"c, "/"c, "?"c, "*"c, "["c, "]"c, "'"c}
            s = s.Replace(ch, "-"c)
        Next
        If s = "" Then s = "Ledger"
        If s.Length > 28 Then s = s.Substring(0, 28)
        Dim name As String = s
        Dim n As Integer = 2
        While used.Contains(name) OrElse String.Equals(name, "Summary", StringComparison.OrdinalIgnoreCase)
            name = s & "_" & n.ToString(Inv) : n += 1
        End While
        used.Add(name)
        Return name
    End Function

    ' ------------------------------------------------------------------ one ledger sheet
    Private Shared Function LedgerSheet(ByVal led As LedgerData, ByVal name As String, ByVal company As String, ByVal showBalance As Boolean) As XSheet
        Dim sh As New XSheet With {.Name = name}
        Const CSr As Integer = 1, CDt As Integer = 2, CNarr As Integer = 3, CTyp As Integer = 4, CNo As Integer = 5, CChq As Integer = 6,
              CDr As Integer = 7, CCr As Integer = 8, CBal As Integer = 9
        Dim lastCol As Integer = If(showBalance, CBal, CCr)
        sh.Widths.AddRange(New Double() {6, 11.5, 70, 12, 9, 11, 15, 15})
        If showBalance Then sh.Widths.Add(18)

        sh.Txt(1, 1, company.ToUpperInvariant(), STitle) : sh.Merges.Add("A1:" & Ref(1, lastCol))
        sh.Txt(2, 1, "Ledger Account :  " & led.Code & "  " & led.Name, SBold) : sh.Merges.Add("A2:" & Ref(2, lastCol))
        sh.Txt(3, 1, "Session :  " & LedgerSource.SessionText() & "      Period :  " & led.FromDate.ToString("dd/MM/yyyy") & "  to  " & led.ToDate.ToString("dd/MM/yyyy") &
                     If(led.WithOpening, "", "   (without opening)"), SGray)
        sh.Merges.Add("A3:" & Ref(3, lastCol))

        Const hr As Integer = 5
        Dim heads As String() = {"Sr", "Date", "Narration", "Vou Type", "Vou No", "Chq No", "Debit", "Credit", "Balance"}
        For c As Integer = 1 To lastCol
            sh.Txt(hr, c, heads(c - 1), If(c >= CDr, SHeadR, SHead))
        Next
        sh.FreezeRows = hr : sh.TitleRow = hr

        Dim r As Integer = hr + 1
        Dim first As Integer = r
        Dim bal As Double = 0
        If led.WithOpening Then
            Dim o As Double = CDbl(led.Opening)
            sh.Txt(r, CNarr, "Opening Balance", SBold)
            If o > 0 Then sh.Num(r, CDr, o, STotAmt)
            If o < 0 Then sh.Num(r, CCr, -o, STotAmt)
            bal = o
            If showBalance Then sh.Fx(r, CBal, "N(" & Ref(r, CDr) & ")-N(" & Ref(r, CCr) & ")", bal, STotBal)
            r += 1
        End If
        Dim sr As Integer = 0
        For Each l As LedgerLine In led.Lines
            sr += 1
            sh.Num(r, CSr, sr, SNumCenter)
            sh.Num(r, CDt, l.VouDate.ToOADate(), SDate)
            sh.Txt(r, CNarr, l.Narration)
            sh.Txt(r, CTyp, l.VouType)
            Dim vn As Double
            If Double.TryParse(l.VouNo, Global.System.Globalization.NumberStyles.Integer, Inv, vn) Then sh.Num(r, CNo, vn, SNumLeft) Else sh.Txt(r, CNo, l.VouNo)
            sh.Txt(r, CChq, l.ChqNo)
            If l.Dr <> 0 Then sh.Num(r, CDr, CDbl(l.Dr), SAmt)
            If l.Cr <> 0 Then sh.Num(r, CCr, CDbl(l.Cr), SAmt)
            bal += CDbl(l.Dr) - CDbl(l.Cr)
            If showBalance Then
                Dim prev As String = If(r = first, "0", Ref(r - 1, CBal))
                sh.Fx(r, CBal, prev & "+N(" & Ref(r, CDr) & ")-N(" & Ref(r, CCr) & ")", bal, SBal)
            End If
            r += 1
        Next
        Dim last As Integer = r - 1
        ' TOTAL
        Dim totDr As Double = CDbl(led.TotalDr), totCr As Double = CDbl(led.TotalCr)
        For c As Integer = 1 To lastCol
            sh.Txt(r, c, "", STotText)
        Next
        sh.Txt(r, CNarr, "TOTAL", STotText)
        If last >= first Then
            sh.Fx(r, CDr, "SUM(" & Ref(first, CDr) & ":" & Ref(last, CDr) & ")", totDr, STotAmt)
            sh.Fx(r, CCr, "SUM(" & Ref(first, CCr) & ":" & Ref(last, CCr) & ")", totCr, STotAmt)
        Else
            sh.Num(r, CDr, 0, STotAmt) : sh.Num(r, CCr, 0, STotAmt)
        End If
        Dim totRow As Integer = r
        r += 1
        ' CLOSING BALANCE (Dr balance under Debit, Cr balance under Credit, as in the printed ledger)
        Dim cl As Double = CDbl(led.Closing)
        For c As Integer = 1 To lastCol
            sh.Txt(r, c, "", SCloseText)
        Next
        sh.Txt(r, CNarr, "CLOSING BALANCE", SCloseText)
        Dim d As String = Ref(totRow, CDr) & "-" & Ref(totRow, CCr)
        sh.Fx(r, CDr, "IF(" & d & ">0," & d & ",0)", If(cl > 0, cl, 0), SCloseAmt)
        sh.Fx(r, CCr, "IF(" & d & "<0,-(" & d & "),0)", If(cl < 0, -cl, 0), SCloseAmt)
        If showBalance Then sh.Fx(r, CBal, d, cl, SCloseBal)
        Return sh
    End Function

    ' ------------------------------------------------------------------ summary sheet (several ledgers)
    Private Shared Function SummarySheet(ByVal ledgers As IList(Of LedgerData), ByVal names As List(Of String), ByVal company As String) As XSheet
        Dim sh As New XSheet With {.Name = "Summary"}
        sh.Widths.AddRange(New Double() {14, 48, 18, 16, 16, 18})
        sh.Txt(1, 1, company.ToUpperInvariant(), STitle) : sh.Merges.Add("A1:F1")
        sh.Txt(2, 1, "Ledger summary", SBold) : sh.Merges.Add("A2:F2")
        If ledgers.Count > 0 Then
            sh.Txt(3, 1, "Session :  " & LedgerSource.SessionText() & "      Period :  " & ledgers(0).FromDate.ToString("dd/MM/yyyy") & "  to  " & ledgers(0).ToDate.ToString("dd/MM/yyyy") &
                         "      (click a code to open its sheet)", SGray)
            sh.Merges.Add("A3:F3")
        End If
        Dim heads As String() = {"Code", "Account", "Opening", "Debit", "Credit", "Closing"}
        For c As Integer = 1 To 6
            sh.Txt(5, c, heads(c - 1), If(c >= 3, SHeadR, SHead))
        Next
        sh.FreezeRows = 5 : sh.TitleRow = 5
        Dim r As Integer = 6
        For i As Integer = 0 To ledgers.Count - 1
            Dim led As LedgerData = ledgers(i)
            sh.Txt(r, 1, led.Code, SLink)
            sh.Links.Add(New String() {Ref(r, 1), "'" & names(i) & "'!A1"})
            sh.Txt(r, 2, led.Name)
            sh.Num(r, 3, If(led.WithOpening, CDbl(led.Opening), 0), SBal)
            sh.Num(r, 4, CDbl(led.DebitTotal), SAmt)
            sh.Num(r, 5, CDbl(led.CreditTotal), SAmt)
            sh.Fx(r, 6, Ref(r, 3) & "+" & Ref(r, 4) & "-" & Ref(r, 5), CDbl(led.Closing), SBal)
            r += 1
        Next
        For c As Integer = 1 To 6
            sh.Txt(r, c, "", STotText)
        Next
        sh.Txt(r, 2, "TOTAL  (" & ledgers.Count.ToString(Inv) & " ledgers)", STotText)
        For c As Integer = 3 To 6
            Dim v As Double = 0
            For Each led As LedgerData In ledgers
                v += If(c = 3, If(led.WithOpening, CDbl(led.Opening), 0), If(c = 4, CDbl(led.DebitTotal), If(c = 5, CDbl(led.CreditTotal), CDbl(led.Closing))))
            Next
            sh.Fx(r, c, "SUM(" & Ref(6, c) & ":" & Ref(r - 1, c) & ")", v, If(c = 3 OrElse c = 6, STotBal, STotAmt))
        Next
        Return sh
    End Function

    ' ------------------------------------------------------------------ XML parts
    Private Shared Function X(ByVal s As String) As String
        Dim sb As New Global.System.Text.StringBuilder(s.Length + 8)
        For Each ch As Char In s
            Select Case ch
                Case "&"c : sb.Append("&amp;")
                Case "<"c : sb.Append("&lt;")
                Case ">"c : sb.Append("&gt;")
                Case """"c : sb.Append("&quot;")
                Case Else
                    Dim c As Integer = AscW(ch)
                    If c < 32 AndAlso c <> 9 AndAlso c <> 10 AndAlso c <> 13 Then sb.Append(" "c) Else sb.Append(ch)
            End Select
        Next
        Return sb.ToString()
    End Function

    Private Shared Function N(ByVal v As Double) As String
        Return v.ToString("R", Inv)
    End Function

    Private Shared Function SheetXml(ByVal sh As XSheet) As String
        Dim sb As New Global.System.Text.StringBuilder()
        sb.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
        sb.Append("<worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">")
        sb.Append("<sheetPr><pageSetUpPr fitToPage=""1""/></sheetPr>")
        sb.Append("<sheetViews><sheetView workbookViewId=""0""")
        If sh.Name = "Summary" Then sb.Append(" tabSelected=""1""")
        sb.Append(">")
        If sh.FreezeRows > 0 Then
            sb.Append("<pane ySplit=""" & sh.FreezeRows.ToString(Inv) & """ topLeftCell=""A" & (sh.FreezeRows + 1).ToString(Inv) & """ activePane=""bottomLeft"" state=""frozen""/>")
        End If
        sb.Append("</sheetView></sheetViews>")
        sb.Append("<sheetFormatPr defaultRowHeight=""15""/>")
        If sh.Widths.Count > 0 Then
            sb.Append("<cols>")
            For i As Integer = 0 To sh.Widths.Count - 1
                sb.Append("<col min=""" & (i + 1).ToString(Inv) & """ max=""" & (i + 1).ToString(Inv) & """ width=""" & N(sh.Widths(i)) & """ customWidth=""1""/>")
            Next
            sb.Append("</cols>")
        End If
        sb.Append("<sheetData>")
        For Each kv In sh.Cells
            sb.Append("<row r=""" & kv.Key.ToString(Inv) & """")
            If kv.Key = 1 Then sb.Append(" ht=""21"" customHeight=""1""")
            sb.Append(">")
            For Each cv In kv.Value
                Dim c As XCell = cv.Value
                Dim rf As String = Ref(kv.Key, cv.Key)
                Dim st As String = If(c.Style <> 0, " s=""" & c.Style.ToString(Inv) & """", "")
                Select Case c.Kind
                    Case "s"c
                        If c.Text = "" Then
                            sb.Append("<c r=""" & rf & """" & st & "/>")
                        Else
                            sb.Append("<c r=""" & rf & """" & st & " t=""inlineStr""><is><t xml:space=""preserve"">" & X(c.Text) & "</t></is></c>")
                        End If
                    Case "n"c
                        sb.Append("<c r=""" & rf & """" & st & "><v>" & N(c.Num) & "</v></c>")
                    Case Else
                        sb.Append("<c r=""" & rf & """" & st & "><f>" & X(c.Text) & "</f><v>" & N(c.Num) & "</v></c>")
                End Select
            Next
            sb.Append("</row>")
        Next
        sb.Append("</sheetData>")
        If sh.Merges.Count > 0 Then
            sb.Append("<mergeCells count=""" & sh.Merges.Count.ToString(Inv) & """>")
            For Each m As String In sh.Merges
                sb.Append("<mergeCell ref=""" & m & """/>")
            Next
            sb.Append("</mergeCells>")
        End If
        If sh.Links.Count > 0 Then
            sb.Append("<hyperlinks>")
            For Each l As String() In sh.Links
                sb.Append("<hyperlink ref=""" & l(0) & """ location=""" & X(l(1)) & """ display=""" & X(l(1)) & """/>")
            Next
            sb.Append("</hyperlinks>")
        End If
        sb.Append("<printOptions horizontalCentered=""1""/>")
        sb.Append("<pageMargins left=""0.4"" right=""0.4"" top=""0.5"" bottom=""0.5"" header=""0.3"" footer=""0.3""/>")
        ' paperSize 5 = Legal, landscape, fit all columns on the page width
        sb.Append("<pageSetup paperSize=""5"" orientation=""landscape"" fitToWidth=""1"" fitToHeight=""0""/>")
        sb.Append("<headerFooter><oddFooter>&amp;L&amp;8&amp;A&amp;R&amp;8Page &amp;P of &amp;N</oddFooter></headerFooter>")
        sb.Append("</worksheet>")
        Return sb.ToString()
    End Function

    Private Shared Function StylesXml() As String
        Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
            "<styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">" &
            "<numFmts count=""3"">" &
            "<numFmt numFmtId=""164"" formatCode=""dd/mm/yyyy""/>" &
            "<numFmt numFmtId=""165"" formatCode=""#,##0.00""/>" &
            "<numFmt numFmtId=""166"" formatCode=""#,##0.00&quot; Dr&quot;;#,##0.00&quot; Cr&quot;;0.00""/>" &
            "</numFmts>" &
            "<fonts count=""5"">" &
            "<font><sz val=""10""/><name val=""Arial""/></font>" &
            "<font><b/><sz val=""10""/><name val=""Arial""/></font>" &
            "<font><b/><sz val=""14""/><name val=""Arial""/></font>" &
            "<font><sz val=""9""/><color rgb=""FF595959""/><name val=""Arial""/></font>" &
            "<font><u/><sz val=""10""/><color rgb=""FF0563C1""/><name val=""Arial""/></font>" &
            "</fonts>" &
            "<fills count=""4"">" &
            "<fill><patternFill patternType=""none""/></fill>" &
            "<fill><patternFill patternType=""gray125""/></fill>" &
            "<fill><patternFill patternType=""solid""><fgColor rgb=""FFD9E1F2""/><bgColor indexed=""64""/></patternFill></fill>" &
            "<fill><patternFill patternType=""solid""><fgColor rgb=""FFFFF2CC""/><bgColor indexed=""64""/></patternFill></fill>" &
            "</fills>" &
            "<borders count=""2"">" &
            "<border><left/><right/><top/><bottom/><diagonal/></border>" &
            "<border><left/><right/><top style=""thin""><color auto=""1""/></top><bottom style=""thin""><color auto=""1""/></bottom><diagonal/></border>" &
            "</borders>" &
            "<cellStyleXfs count=""1""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0""/></cellStyleXfs>" &
            "<cellXfs count=""18"">" &
            "<xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0""/>" &
            "<xf numFmtId=""0"" fontId=""1"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1""/>" &
            "<xf numFmtId=""0"" fontId=""2"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1"" applyAlignment=""1""><alignment horizontal=""center""/></xf>" &
            "<xf numFmtId=""0"" fontId=""1"" fillId=""2"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1""/>" &
            "<xf numFmtId=""164"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1"" applyAlignment=""1""><alignment horizontal=""left""/></xf>" &
            "<xf numFmtId=""165"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1""/>" &
            "<xf numFmtId=""166"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1""/>" &
            "<xf numFmtId=""165"" fontId=""1"" fillId=""0"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyBorder=""1""/>" &
            "<xf numFmtId=""166"" fontId=""1"" fillId=""0"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyBorder=""1""/>" &
            "<xf numFmtId=""0"" fontId=""1"" fillId=""0"" borderId=""1"" xfId=""0"" applyFont=""1"" applyBorder=""1""/>" &
            "<xf numFmtId=""0"" fontId=""1"" fillId=""3"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1""/>" &
            "<xf numFmtId=""165"" fontId=""1"" fillId=""3"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1""/>" &
            "<xf numFmtId=""166"" fontId=""1"" fillId=""3"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1""/>" &
            "<xf numFmtId=""0"" fontId=""1"" fillId=""2"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""right""/></xf>" &
            "<xf numFmtId=""0"" fontId=""3"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1""/>" &
            "<xf numFmtId=""0"" fontId=""4"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1""/>" &
            "<xf numFmtId=""1"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1"" applyAlignment=""1""><alignment horizontal=""left""/></xf>" &
            "<xf numFmtId=""1"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1"" applyAlignment=""1""><alignment horizontal=""center""/></xf>" &
            "</cellXfs>" &
            "<cellStyles count=""1""><cellStyle name=""Normal"" xfId=""0"" builtinId=""0""/></cellStyles>" &
            "</styleSheet>"
    End Function

    Private Shared Sub WritePackage(ByVal path As String, ByVal sheets As List(Of XSheet))
        Dim parts As New List(Of KeyValuePair(Of String, String))
        Dim ct As New Global.System.Text.StringBuilder()
        ct.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">")
        ct.Append("<Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/><Default Extension=""xml"" ContentType=""application/xml""/>")
        ct.Append("<Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>")
        ct.Append("<Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>")
        For i As Integer = 1 To sheets.Count
            ct.Append("<Override PartName=""/xl/worksheets/sheet" & i.ToString(Inv) & ".xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>")
        Next
        ct.Append("</Types>")
        parts.Add(New KeyValuePair(Of String, String)("[Content_Types].xml", ct.ToString()))
        parts.Add(New KeyValuePair(Of String, String)("_rels/.rels",
            "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
            "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/></Relationships>"))

        Dim wb As New Global.System.Text.StringBuilder()
        wb.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">")
        wb.Append("<bookViews><workbookView/></bookViews><sheets>")
        For i As Integer = 0 To sheets.Count - 1
            wb.Append("<sheet name=""" & X(sheets(i).Name) & """ sheetId=""" & (i + 1).ToString(Inv) & """ r:id=""rId" & (i + 1).ToString(Inv) & """/>")
        Next
        wb.Append("</sheets><definedNames>")
        For i As Integer = 0 To sheets.Count - 1
            If sheets(i).TitleRow > 0 Then
                Dim tr As String = sheets(i).TitleRow.ToString(Inv)
                wb.Append("<definedName name=""_xlnm.Print_Titles"" localSheetId=""" & i.ToString(Inv) & """>'" & X(sheets(i).Name) & "'!$" & tr & ":$" & tr & "</definedName>")
            End If
        Next
        wb.Append("</definedNames><calcPr calcId=""191029"" fullCalcOnLoad=""1""/></workbook>")
        parts.Add(New KeyValuePair(Of String, String)("xl/workbook.xml", wb.ToString()))

        Dim rels As New Global.System.Text.StringBuilder()
        rels.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">")
        For i As Integer = 1 To sheets.Count
            rels.Append("<Relationship Id=""rId" & i.ToString(Inv) & """ Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet" & i.ToString(Inv) & ".xml""/>")
        Next
        rels.Append("<Relationship Id=""rId" & (sheets.Count + 1).ToString(Inv) & """ Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/></Relationships>")
        parts.Add(New KeyValuePair(Of String, String)("xl/_rels/workbook.xml.rels", rels.ToString()))
        parts.Add(New KeyValuePair(Of String, String)("xl/styles.xml", StylesXml()))
        For i As Integer = 0 To sheets.Count - 1
            parts.Add(New KeyValuePair(Of String, String)("xl/worksheets/sheet" & (i + 1).ToString(Inv) & ".xml", SheetXml(sheets(i))))
        Next
        MiniZip.Write(path, parts)
    End Sub
End Class

''' <summary>Writes a zip file (deflate) - enough for an .xlsx package. Uses only System.dll.</summary>
Friend NotInheritable Class MiniZip
    Private Sub New()
    End Sub

    Private Shared _crc As UInteger()

    Private Shared Function Crc32(ByVal data As Byte()) As UInteger
        If _crc Is Nothing Then
            Dim t(255) As UInteger
            For n As UInteger = 0 To 255UI
                Dim c As UInteger = n
                For k As Integer = 0 To 7
                    If (c And 1UI) <> 0 Then c = &HEDB88320UI Xor (c >> 1) Else c = c >> 1
                Next
                t(CInt(n)) = c
            Next
            _crc = t
        End If
        Dim crc As UInteger = &HFFFFFFFFUI
        For Each b As Byte In data
            crc = _crc(CInt((crc Xor b) And &HFFUI)) Xor (crc >> 8)
        Next
        Return crc Xor &HFFFFFFFFUI
    End Function

    Public Shared Sub Write(ByVal path As String, ByVal entries As IEnumerable(Of KeyValuePair(Of String, String)))
        Dim utf8 As New Global.System.Text.UTF8Encoding(False)
        Dim now As DateTime = DateTime.Now
        Dim dosTime As UShort = CUShort((now.Hour << 11) Or (now.Minute << 5) Or (now.Second \ 2))
        Dim dosDate As UShort = CUShort(((now.Year - 1980) << 9) Or (now.Month << 5) Or now.Day)
        Using fs As New Global.System.IO.FileStream(path, Global.System.IO.FileMode.Create, Global.System.IO.FileAccess.Write)
            Using bw As New Global.System.IO.BinaryWriter(fs)
                Dim central As New Global.System.IO.MemoryStream()
                Dim cw As New Global.System.IO.BinaryWriter(central)
                Dim count As Integer = 0
                For Each e In entries
                    Dim name As Byte() = utf8.GetBytes(e.Key)
                    Dim raw As Byte() = utf8.GetBytes(e.Value)
                    Dim comp As Byte()
                    Using ms As New Global.System.IO.MemoryStream()
                        Using ds As New Global.System.IO.Compression.DeflateStream(ms, Global.System.IO.Compression.CompressionMode.Compress, True)
                            ds.Write(raw, 0, raw.Length)
                        End Using
                        comp = ms.ToArray()
                    End Using
                    Dim crc As UInteger = Crc32(raw)
                    Dim offset As UInteger = CUInt(fs.Position)
                    ' local header
                    bw.Write(&H4034B50UI) : bw.Write(CUShort(20)) : bw.Write(CUShort(0)) : bw.Write(CUShort(8))
                    bw.Write(dosTime) : bw.Write(dosDate) : bw.Write(crc) : bw.Write(CUInt(comp.Length)) : bw.Write(CUInt(raw.Length))
                    bw.Write(CUShort(name.Length)) : bw.Write(CUShort(0)) : bw.Write(name) : bw.Write(comp)
                    ' central directory record
                    cw.Write(&H2014B50UI) : cw.Write(CUShort(20)) : cw.Write(CUShort(20)) : cw.Write(CUShort(0)) : cw.Write(CUShort(8))
                    cw.Write(dosTime) : cw.Write(dosDate) : cw.Write(crc) : cw.Write(CUInt(comp.Length)) : cw.Write(CUInt(raw.Length))
                    cw.Write(CUShort(name.Length)) : cw.Write(CUShort(0)) : cw.Write(CUShort(0)) : cw.Write(CUShort(0)) : cw.Write(CUShort(0))
                    cw.Write(0UI) : cw.Write(offset) : cw.Write(name)
                    count += 1
                Next
                cw.Flush()
                Dim cdOffset As UInteger = CUInt(fs.Position)
                Dim cd As Byte() = central.ToArray()
                bw.Write(cd)
                bw.Write(&H6054B50UI) : bw.Write(CUShort(0)) : bw.Write(CUShort(0)) : bw.Write(CUShort(count)) : bw.Write(CUShort(count))
                bw.Write(CUInt(cd.Length)) : bw.Write(cdOffset) : bw.Write(CUShort(0))
            End Using
        End Using
    End Sub
End Class
