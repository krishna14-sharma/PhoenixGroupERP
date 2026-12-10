Option Strict On
Option Explicit On
Option Infer On

Imports System.Data
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Linq

''' <summary>One transaction line of a bank statement.</summary>
Public Class StatementLine
    Public RowNo As Integer
    Public TxnDate As DateTime
    Public ChequeNo As String = ""
    Public Description As String = ""
    Public Withdrawal As Decimal
    Public Deposit As Decimal
    Public Balance As Decimal
    Public HasBalance As Boolean
    ' filled by the matcher
    Public Status As String = ""
    Public StatusKind As Integer          ' 0 not in books, 1 matched, 2 already reconciled, 3 cleared earlier
    Public BookRow As DataRow
End Class

''' <summary>Which raw column holds what (-1 = not present).</summary>
Public Class StatementMap
    Public HeaderRow As Integer = -1
    Public DateCol As Integer = -1
    Public ChequeCol As Integer = -1
    Public DescCol As Integer = -1
    Public WithdrawalCol As Integer = -1
    Public DepositCol As Integer = -1
    Public AmountCol As Integer = -1
    Public DrCrCol As Integer = -1
    Public BalanceCol As Integer = -1

    Public ReadOnly Property IsUsable As Boolean
        Get
            Return HeaderRow >= 0 AndAlso DateCol >= 0 AndAlso (WithdrawalCol >= 0 OrElse DepositCol >= 0 OrElse AmountCol >= 0)
        End Get
    End Property
End Class

''' <summary>
''' Reads a bank statement downloaded from net banking: Excel (.xls / .xlsx), the HTML "xls" many banks
''' produce, or CSV / tab-separated text. Every cell comes back as text in a plain grid; the header row and
''' the columns are then found by their captions (Txn Date, Cheque No, Withdrawal, Deposit, Balance ...).
''' </summary>
Public NotInheritable Class BankStatementReader

    Private Sub New()
    End Sub

    ' ------------------------------------------------------------------ reading

    Public Shared Function ReadRaw(ByVal path As String) As DataTable
        Dim head As Byte() = New Byte(7) {}
        Using fs As New Global.System.IO.FileStream(path, Global.System.IO.FileMode.Open, Global.System.IO.FileAccess.Read, Global.System.IO.FileShare.ReadWrite)
            fs.Read(head, 0, head.Length)
        End Using
        Dim ext As String = Global.System.IO.Path.GetExtension(path).ToLowerInvariant()
        If ext = ".pdf" OrElse (head(0) = &H25 AndAlso head(1) = &H50) Then
            Throw New ApplicationException("PDF statements cannot be read. Download the statement from net banking as Excel or CSV and upload that.")
        End If
        If head(0) = &HD0 AndAlso head(1) = &HCF Then Return ReadExcel(path, False)       ' real .xls
        If head(0) = &H50 AndAlso head(1) = &H4B Then Return ReadExcel(path, True)        ' .xlsx (zip)
        Dim text As String = ReadAllText(path)
        If Regex.IsMatch(text, "<\s*(table|tr|html)\b", RegexOptions.IgnoreCase) Then Return ReadHtml(text)
        Return ReadDelimited(text)
    End Function

    Private Shared Function ReadAllText(ByVal path As String) As String
        Dim bytes As Byte() = Global.System.IO.File.ReadAllBytes(path)
        Try
            Return New Global.System.Text.UTF8Encoding(False, True).GetString(bytes).TrimStart(ChrW(&HFEFF))
        Catch
            Return Global.System.Text.Encoding.Default.GetString(bytes)
        End Try
    End Function

    Private Shared Function ReadExcel(ByVal path As String, ByVal xlsx As Boolean) As DataTable
        Dim providers As String() = If(xlsx,
            New String() {"Microsoft.ACE.OLEDB.12.0", "Microsoft.ACE.OLEDB.16.0"},
            New String() {"Microsoft.ACE.OLEDB.12.0", "Microsoft.ACE.OLEDB.16.0", "Microsoft.Jet.OLEDB.4.0"})
        Dim props As String = If(xlsx, "Excel 12.0 Xml;HDR=NO;IMEX=1", "Excel 8.0;HDR=NO;IMEX=1")
        Dim lastError As Exception = Nothing
        For Each prov As String In providers
            Try
                Using cn As New Global.System.Data.OleDb.OleDbConnection("Provider=" & prov & ";Data Source=" & path & ";Extended Properties=""" & props & """")
                    cn.Open()
                    Dim sheets As DataTable = cn.GetOleDbSchemaTable(Global.System.Data.OleDb.OleDbSchemaGuid.Tables, Nothing)
                    Dim best As DataTable = Nothing
                    For Each s As DataRow In sheets.Rows
                        Dim name As String = s("TABLE_NAME").ToString()
                        If Not name.TrimEnd("'"c).EndsWith("$") Then Continue For      ' skip named ranges
                        Dim t As New DataTable()
                        Using da As New Global.System.Data.OleDb.OleDbDataAdapter("select * from [" & name.Trim("'"c) & "]", cn)
                            da.Fill(t)
                        End Using
                        If best Is Nothing OrElse t.Rows.Count > best.Rows.Count Then best = t   ' the statement is the biggest sheet
                    Next
                    If best Is Nothing Then Throw New ApplicationException("The workbook has no sheets.")
                    Return ToText(best)
                End Using
            Catch ex As InvalidOperationException
                lastError = ex                     ' provider not installed - try the next one
            Catch ex As Exception
                lastError = ex
                If Not ex.Message.ToLowerInvariant().Contains("provider") Then Exit For
            End Try
        Next
        If lastError IsNot Nothing AndAlso lastError.Message.ToLowerInvariant().Contains("provider") Then
            Throw New ApplicationException("This PC cannot read Excel files (Microsoft Access Database Engine is not installed)." &
                                           Environment.NewLine & "Open the statement in Excel, save it as CSV, and upload the CSV.")
        End If
        Throw New ApplicationException("Could not read the Excel file: " & If(lastError IsNot Nothing, lastError.Message, "unknown error"))
    End Function

    ''' <summary>Grid of strings; real date cells become yyyy-MM-dd so they are never mis-read.</summary>
    Private Shared Function ToText(ByVal t As DataTable) As DataTable
        Dim r As DataTable = NewGrid(t.Columns.Count)
        For Each row As DataRow In t.Rows
            Dim vals(t.Columns.Count - 1) As Object
            For c As Integer = 0 To t.Columns.Count - 1
                Dim v As Object = row(c)
                If v Is Nothing OrElse IsDBNull(v) Then
                    vals(c) = ""
                ElseIf TypeOf v Is DateTime Then
                    vals(c) = DirectCast(v, DateTime).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                ElseIf TypeOf v Is Double Then
                    vals(c) = DirectCast(v, Double).ToString(CultureInfo.InvariantCulture)
                Else
                    vals(c) = v.ToString().Trim()
                End If
            Next
            r.Rows.Add(vals)
        Next
        Return r
    End Function

    Private Shared Function NewGrid(ByVal cols As Integer) As DataTable
        Dim t As New DataTable()
        For c As Integer = 0 To Math.Max(1, cols) - 1
            t.Columns.Add("C" & c.ToString(), GetType(String))
        Next
        Return t
    End Function

    Private Shared Function ReadHtml(ByVal html As String) As DataTable
        Dim rows As New List(Of List(Of String))
        For Each tr As Match In Regex.Matches(html, "<tr[^>]*>(.*?)</tr>", RegexOptions.IgnoreCase Or RegexOptions.Singleline)
            Dim cells As New List(Of String)
            For Each td As Match In Regex.Matches(tr.Groups(1).Value, "<t[dh]([^>]*)>(.*?)</t[dh]>", RegexOptions.IgnoreCase Or RegexOptions.Singleline)
                Dim txt As String = Regex.Replace(td.Groups(2).Value, "<br\s*/?>", " ", RegexOptions.IgnoreCase)
                txt = Regex.Replace(txt, "<[^>]+>", "")
                txt = Global.System.Net.WebUtility.HtmlDecode(txt).Replace(ChrW(160), " "c)
                cells.Add(Regex.Replace(txt, "\s+", " ").Trim())
                Dim span As Match = Regex.Match(td.Groups(1).Value, "colspan\s*=\s*[""']?(\d+)", RegexOptions.IgnoreCase)
                If span.Success Then
                    For k As Integer = 2 To Math.Min(20, Integer.Parse(span.Groups(1).Value))
                        cells.Add("")
                    Next
                End If
            Next
            If cells.Count > 0 Then rows.Add(cells)
        Next
        Return FromLists(rows)
    End Function

    Private Shared Function ReadDelimited(ByVal text As String) As DataTable
        Dim lines As String() = text.Replace(ChrW(13) & ChrW(10), ChrW(10)).Replace(ChrW(13), ChrW(10)).Split(ChrW(10))
        Dim cands As Char() = {","c, ChrW(9), ";"c, "|"c}
        Dim delim As Char = ","c
        Dim bestScore As Integer = -1
        For Each d As Char In cands
            Dim score As Integer = lines.Take(60).Sum(Function(l) l.Count(Function(ch) ch = d))
            If score > bestScore Then bestScore = score : delim = d
        Next
        Dim rows As New List(Of List(Of String))
        For Each line As String In lines
            If line.Trim() = "" Then Continue For
            rows.Add(SplitLine(line, delim))
        Next
        Return FromLists(rows)
    End Function

    Private Shared Function SplitLine(ByVal line As String, ByVal delim As Char) As List(Of String)
        Dim res As New List(Of String)
        Dim sb As New Global.System.Text.StringBuilder()
        Dim inQ As Boolean = False
        Dim i As Integer = 0
        While i < line.Length
            Dim ch As Char = line(i)
            If inQ Then
                If ch = """"c Then
                    If i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                        sb.Append(""""c) : i += 1
                    Else
                        inQ = False
                    End If
                Else
                    sb.Append(ch)
                End If
            ElseIf ch = """"c Then
                inQ = True
            ElseIf ch = delim Then
                res.Add(sb.ToString().Trim()) : sb.Length = 0
            Else
                sb.Append(ch)
            End If
            i += 1
        End While
        res.Add(sb.ToString().Trim())
        Return res
    End Function

    Private Shared Function FromLists(ByVal rows As List(Of List(Of String))) As DataTable
        Dim n As Integer = If(rows.Count = 0, 1, rows.Max(Function(r) r.Count))
        Dim t As DataTable = NewGrid(n)
        For Each r As List(Of String) In rows
            Dim vals(n - 1) As Object
            For c As Integer = 0 To n - 1
                vals(c) = If(c < r.Count, r(c), "")
            Next
            t.Rows.Add(vals)
        Next
        Return t
    End Function

    ' ------------------------------------------------------------------ header detection

    Private Shared Function Norm(ByVal s As String) As String
        Return Regex.Replace(If(s, "").ToLowerInvariant().Replace(".", " ").Replace("_", " "), "\s+", " ").Trim()
    End Function

    ''' <summary>Finds the caption row and the meaning of each column.</summary>
    Public Shared Function Detect(ByVal raw As DataTable) As StatementMap
        Dim bestMap As New StatementMap()
        Dim bestScore As Integer = 0
        For r As Integer = 0 To Math.Min(raw.Rows.Count, 80) - 1
            Dim m As New StatementMap() With {.HeaderRow = r}
            Dim valueDateCol As Integer = -1
            For c As Integer = 0 To raw.Columns.Count - 1
                Dim h As String = Norm(raw.Rows(r)(c).ToString())
                If h = "" OrElse h.Length > 40 Then Continue For
                If h.Contains("balance") Then
                    If m.BalanceCol < 0 Then m.BalanceCol = c
                ElseIf h.Contains("value") AndAlso h.Contains("date") Then
                    valueDateCol = c
                ElseIf h.Contains("date") Then
                    If m.DateCol < 0 Then m.DateCol = c
                ElseIf IsDrCrHeader(h) Then
                    If m.DrCrCol < 0 Then m.DrCrCol = c
                ElseIf h.Contains("withdraw") OrElse h.Contains("debit") OrElse h = "dr" OrElse h.StartsWith("dr ") OrElse h.Contains("paid out") Then
                    If m.WithdrawalCol < 0 Then m.WithdrawalCol = c
                ElseIf h.Contains("deposit") OrElse h.Contains("credit") OrElse h = "cr" OrElse h.StartsWith("cr ") OrElse h.Contains("paid in") Then
                    If m.DepositCol < 0 Then m.DepositCol = c
                ElseIf h.Contains("amount") Then
                    If m.AmountCol < 0 Then m.AmountCol = c
                ElseIf h.Contains("chq") OrElse h.Contains("cheque") OrElse h.Contains("check") OrElse h.Contains("ref") OrElse h.Contains("instrument") Then
                    If m.ChequeCol < 0 Then m.ChequeCol = c
                ElseIf h.Contains("description") OrElse h.Contains("narration") OrElse h.Contains("particular") OrElse h.Contains("remark") OrElse h.Contains("details") Then
                    If m.DescCol < 0 Then m.DescCol = c
                End If
            Next
            If m.DateCol < 0 Then m.DateCol = valueDateCol
            If m.WithdrawalCol >= 0 OrElse m.DepositCol >= 0 Then m.AmountCol = -1
            Dim score As Integer = If(m.DateCol >= 0, 3, 0) + If(m.WithdrawalCol >= 0, 2, 0) + If(m.DepositCol >= 0, 2, 0) +
                                   If(m.AmountCol >= 0, 2, 0) + If(m.ChequeCol >= 0, 1, 0) + If(m.DescCol >= 0, 1, 0) + If(m.BalanceCol >= 0, 1, 0)
            If m.IsUsable AndAlso score > bestScore Then bestScore = score : bestMap = m
        Next
        Return bestMap
    End Function

    ''' <summary>"Debit / Credit", "Dr/Cr", "Cr / Dr", "D/C", "Type", "Txn Type" - the column that says D or C.</summary>
    Private Shared Function IsDrCrHeader(ByVal h As String) As Boolean
        If h.Contains("debit") AndAlso h.Contains("credit") Then Return True
        If Regex.IsMatch(h, "^(dr|cr|d|c)\s*/\s*(dr|cr|d|c)$") Then Return True
        Return h = "type" OrElse h.Contains("txn type") OrElse h.Contains("transaction type") OrElse h = "dr cr" OrElse h = "cr dr"
    End Function

    ' ------------------------------------------------------------------ parsing

    ''' <summary>
    ''' True when numeric dates in the column are month-first (4/1/2024 = 1 April), e.g. an Excel file read on a
    ''' PC with US date settings. Decided by any value above 12; Indian day-first is the default.
    ''' </summary>
    Private Shared Function MonthFirst(ByVal raw As DataTable, ByVal m As StatementMap) As Boolean
        Dim dayFirstSeen As Boolean = False, monthFirstSeen As Boolean = False
        Dim dmy As New List(Of DateTime), mdy As New List(Of DateTime)
        For r As Integer = m.HeaderRow + 1 To raw.Rows.Count - 1
            Dim mt As Match = Regex.Match(Cell(raw.Rows(r), m.DateCol), "^(\d{1,2})[/.\-](\d{1,2})[/.\-](\d{2,4})")
            If Not mt.Success Then Continue For
            Dim a As Integer = Integer.Parse(mt.Groups(1).Value), b As Integer = Integer.Parse(mt.Groups(2).Value)
            Dim y As Integer = Integer.Parse(mt.Groups(3).Value)
            If y < 100 Then y += 2000
            If a > 12 Then dayFirstSeen = True
            If b > 12 Then monthFirstSeen = True
            If a >= 1 AndAlso a <= 12 AndAlso b >= 1 AndAlso b <= 12 AndAlso y > 1990 AndAlso y < 2100 Then
                dmy.Add(New DateTime(y, b, a))
                mdy.Add(New DateTime(y, a, b))
            End If
        Next
        If dayFirstSeen <> monthFirstSeen Then Return monthFirstSeen
        ' no day above 12 anywhere: a statement runs in date order, so take the reading with the smaller jumps
        Return Jumps(mdy) < Jumps(dmy)
    End Function

    Private Shared Function Jumps(ByVal ds As List(Of DateTime)) As Double
        Dim total As Double = 0
        For i As Integer = 1 To ds.Count - 1
            total += Math.Abs((ds(i) - ds(i - 1)).TotalDays)
        Next
        Return total
    End Function

    Public Shared Function Parse(ByVal raw As DataTable, ByVal m As StatementMap) As List(Of StatementLine)
        Dim list As New List(Of StatementLine)
        If Not m.IsUsable Then Return list
        Dim mdy As Boolean = MonthFirst(raw, m)
        For r As Integer = m.HeaderRow + 1 To raw.Rows.Count - 1
            Dim row As DataRow = raw.Rows(r)
            Dim d As DateTime
            If Not TryDate(Cell(row, m.DateCol), d, mdy) Then Continue For      ' opening / closing / total lines
            Dim ln As New StatementLine() With {.RowNo = r + 1, .TxnDate = d.Date,
                                                .ChequeNo = Cell(row, m.ChequeCol), .Description = Cell(row, m.DescCol)}
            If m.WithdrawalCol >= 0 OrElse m.DepositCol >= 0 Then
                ln.Withdrawal = Math.Abs(Amount(Cell(row, m.WithdrawalCol)))
                ln.Deposit = Math.Abs(Amount(Cell(row, m.DepositCol)))
            Else
                Dim a As Decimal = Amount(Cell(row, m.AmountCol))
                Dim t As String = (Cell(row, m.DrCrCol) & " " & Cell(row, m.AmountCol)).ToUpperInvariant()
                If Regex.IsMatch(t, "\b(DR|D|DEBIT|WITHDRAWAL)\b") OrElse (m.DrCrCol < 0 AndAlso a < 0) Then
                    ln.Withdrawal = Math.Abs(a)
                Else
                    ln.Deposit = Math.Abs(a)
                End If
            End If
            If m.BalanceCol >= 0 AndAlso Cell(row, m.BalanceCol) <> "" Then
                ln.Balance = BalanceValue(Cell(row, m.BalanceCol))
                ln.HasBalance = True
            End If
            If ln.Withdrawal = 0 AndAlso ln.Deposit = 0 Then Continue For
            list.Add(ln)
        Next
        Return list
    End Function

    Private Shared Function Cell(ByVal row As DataRow, ByVal c As Integer) As String
        If c < 0 OrElse c >= row.Table.Columns.Count Then Return ""
        Return row(c).ToString().Trim()
    End Function

    Private Shared ReadOnly DateFormats As String() = {
        "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yy", "d/M/yy", "dd-MM-yy", "dd.MM.yy",
        "dd-MMM-yyyy", "d-MMM-yyyy", "dd-MMM-yy", "d-MMM-yy", "dd MMM yyyy", "d MMM yyyy", "dd MMM yy", "dd/MMM/yyyy", "dd/MMM/yy",
        "dd MMMM yyyy", "d MMMM yyyy", "MMM dd, yyyy", "yyyy/MM/dd", "yyyyMMdd"}

    Public Shared Function TryDate(ByVal s As String, ByRef d As DateTime, Optional ByVal monthFirst As Boolean = False) As Boolean
        s = If(s, "").Trim()
        If s = "" Then Return False
        ' drop a time part: "03/11/2026 10:15:22", "2026-11-03 00:00:00"
        Dim sp As Integer = s.IndexOf(" "c)
        Dim first As String = If(sp > 0 AndAlso Regex.IsMatch(s.Substring(sp + 1), "^\d{1,2}:\d{2}"), s.Substring(0, sp), s)
        If monthFirst Then
            Dim mt As Match = Regex.Match(first, "^(\d{1,2})([/.\-])(\d{1,2})\2(\d{2,4})$")
            If mt.Success Then first = mt.Groups(3).Value & mt.Groups(2).Value & mt.Groups(1).Value & mt.Groups(2).Value & mt.Groups(4).Value
        End If
        If DateTime.TryParseExact(first, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, d) Then Return d.Year > 1990
        Dim n As Double
        If Double.TryParse(first, NumberStyles.Float, CultureInfo.InvariantCulture, n) AndAlso n > 30000 AndAlso n < 70000 Then
            d = DateTime.FromOADate(n) : Return True                      ' Excel serial date
        End If
        Return False
    End Function

    ''' <summary>"1,25,000.00", "125000.00 Cr", "(500.00)", "-", "Rs. 1,000" ...</summary>
    Public Shared Function Amount(ByVal s As String) As Decimal
        s = If(s, "").Trim()
        If s = "" OrElse s = "-" Then Return 0
        Dim neg As Boolean = s.StartsWith("(") AndAlso s.EndsWith(")")
        Dim clean As String = Regex.Replace(s, "[^0-9.\-]", "")
        If clean.StartsWith("-") Then neg = True
        clean = clean.Replace("-", "")
        Dim d As Decimal
        If Not Decimal.TryParse(clean, NumberStyles.Number, CultureInfo.InvariantCulture, d) Then Return 0
        Return If(neg, -d, d)
    End Function

    ''' <summary>Balance in our terms: money in the bank is positive, overdraft ("Dr", or minus) negative.</summary>
    Public Shared Function BalanceValue(ByVal s As String) As Decimal
        Dim a As Decimal = Amount(s)
        Dim u As String = s.ToUpperInvariant()
        If Regex.IsMatch(u, "\bDR\b|DR$") Then Return -Math.Abs(a)
        If Regex.IsMatch(u, "\bCR\b|CR$") Then Return Math.Abs(a)
        Return a
    End Function

    ' ------------------------------------------------------------------ matching

    Private Shared Function Digits(ByVal s As String) As String
        Return Regex.Replace(If(s, ""), "\D", "").TrimStart("0"c)
    End Function

    ''' <summary>
    ''' Matches statement lines to bank-book rows (columns Vou_date, Cheque_no, Deposit, Withdrawal, Bank_date).
    ''' Same direction and same amount always; then, in order: the cheque number (in the cheque column or the
    ''' description), else the nearest voucher date from 45 days before to 10 days after the bank date.
    ''' Rows without a bank date are preferred. Returns the lines with Status / BookRow filled.
    ''' </summary>
    Public Shared Sub Match(ByVal lines As List(Of StatementLine), ByVal book As DataTable)
        Dim used As New HashSet(Of DataRow)
        Dim rows As List(Of DataRow) = book.Rows.Cast(Of DataRow)().ToList()
        For Each ln As StatementLine In lines.OrderBy(Function(x) x.TxnDate).ThenBy(Function(x) x.RowNo)
            Dim isOut As Boolean = ln.Withdrawal > 0
            Dim amt As Decimal = If(isOut, ln.Withdrawal, ln.Deposit)
            Dim cands As List(Of DataRow) = rows.Where(Function(r) Not used.Contains(r) AndAlso
                                                           ToDec(r(If(isOut, "Withdrawal", "Deposit"))) = amt).ToList()
            Dim stmtChq As String = Digits(ln.ChequeNo)
            Dim desc As String = " " & Regex.Replace(If(ln.Description, ""), "\D", " ") & " "
            Dim chequeHit = Function(r As DataRow) As Boolean
                                Dim bc As String = Digits(r("Cheque_no").ToString())
                                If bc.Length < 3 Then Return False
                                If stmtChq <> "" AndAlso stmtChq = bc Then Return True
                                Return bc.Length >= 5 AndAlso Regex.IsMatch(desc, "\s0*" & bc & "\s")
                            End Function
            Dim pick As DataRow = Nothing
            Dim how As String = ""
            Dim byCheque = cands.Where(chequeHit).OrderBy(Function(r) Preference(r, ln.TxnDate)).ToList()
            If byCheque.Count > 0 Then
                pick = byCheque(0) : how = "cheque no."
            Else
                Dim lo As DateTime = ln.TxnDate.AddDays(-45), hi As DateTime = ln.TxnDate.AddDays(10)
                Dim near = cands.Where(Function(r) CDate(r("Vou_date")).Date >= lo AndAlso CDate(r("Vou_date")).Date <= hi) _
                                .OrderBy(Function(r) Preference(r, ln.TxnDate)) _
                                .ThenBy(Function(r) Math.Abs((CDate(r("Vou_date")).Date - ln.TxnDate).TotalDays)) _
                                .ThenBy(Function(r) CDate(r("Vou_date"))).ToList()
                If near.Count > 0 Then pick = near(0) : how = "amount + date"
            End If

            If pick Is Nothing Then
                ln.Status = "Not in books" : ln.StatusKind = 0
                Continue For
            End If
            used.Add(pick)
            ln.BookRow = pick
            If IsDBNull(pick("Bank_date")) Then
                ln.Status = "Matched (" & how & ")" : ln.StatusKind = 1
            ElseIf CDate(pick("Bank_date")).Date = ln.TxnDate Then
                ln.Status = "Already reconciled" : ln.StatusKind = 2
            Else
                ln.Status = "Has bank date " & CDate(pick("Bank_date")).ToString("dd/MM/yyyy") & " - will change" : ln.StatusKind = 3
            End If
        Next
    End Sub

    ''' <summary>Statement balance at the end of the given day (Nothing if the statement has no balance column).</summary>
    Public Shared Function BalanceOn(ByVal lines As List(Of StatementLine), ByVal asOn As DateTime) As Decimal?
        Dim withBal = lines.Where(Function(l) l.HasBalance AndAlso l.TxnDate <= asOn).ToList()
        If withBal.Count = 0 Then Return Nothing
        Dim ascending As Boolean = lines.First().TxnDate <= lines.Last().TxnDate
        Dim lastDay As DateTime = withBal.Max(Function(l) l.TxnDate)
        Dim sameDay = withBal.Where(Function(l) l.TxnDate = lastDay).OrderBy(Function(l) l.RowNo).ToList()
        Return If(ascending, sameDay.Last(), sameDay.First()).Balance
    End Function

    ' 0 = already has exactly this bank date (re-uploading the same statement keeps its matches),
    ' 1 = no bank date yet, 2 = has another date
    Private Shared Function Preference(ByVal r As DataRow, ByVal bankDate As DateTime) As Integer
        If IsDBNull(r("Bank_date")) Then Return 1
        Return If(CDate(r("Bank_date")).Date = bankDate.Date, 0, 2)
    End Function

    Private Shared Function ToDec(ByVal o As Object) As Decimal
        If o Is Nothing OrElse IsDBNull(o) Then Return 0
        Dim d As Decimal
        Decimal.TryParse(o.ToString(), d)
        Return d
    End Function

End Class
