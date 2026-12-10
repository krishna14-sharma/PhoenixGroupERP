Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' Builds the bank payment narration from the bills ticked in the bill list, e.g.
'''   BEING CHQ.NO.011164 DT.07.12.26 ISSUED TO ANIL TRADING COMPANY-PUNE AGST FEED MAIZE PUR BILL NO. 54,55,56 DT. 21.05,22.05.26
''' Used by frmPaymentandChqprint (Ok button of the bill list, cheque no. / cheque date changes).
''' </summary>
Public NotInheritable Class BankNarration
    Private Sub New()
    End Sub

    Private Shared ReadOnly Inv As Global.System.Globalization.CultureInfo = Global.System.Globalization.CultureInfo.InvariantCulture

    ''' <summary>One ticked bill.</summary>
    Public Class Bill
        Public BillNo As String = ""
        Public BillDate As Date?
    End Class

    ' ------------------------------------------------------------------ reading the bill list
    ''' <summary>
    ''' The ticked bills of the bill list grid: tick in column 0, bill no. in column 1, bill date in column 2.
    ''' Sorted by bill date, then bill no.
    ''' </summary>
    Public Shared Function TickedBills(ByVal grid As DataGridView) As List(Of Bill)
        Dim list As New List(Of Bill)
        For Each row As DataGridViewRow In grid.Rows
            If row.IsNewRow OrElse Not IsTicked(row.Cells(0).Value) Then Continue For
            Dim no As String = Convert.ToString(row.Cells(1).Value).Trim()
            If no = "" Then Continue For
            list.Add(New Bill With {.BillNo = no, .BillDate = ToDate(row.Cells(2).Value)})
        Next
        Return list.OrderBy(Function(b) If(b.BillDate.HasValue, b.BillDate.Value, Date.MaxValue)) _
                   .ThenBy(Function(b) NumberOf(b.BillNo)).ThenBy(Function(b) b.BillNo).ToList()
    End Function

    Private Shared Function IsTicked(ByVal v As Object) As Boolean
        If v Is Nothing OrElse Convert.IsDBNull(v) Then Return False
        Dim s As String = v.ToString().Trim().ToUpperInvariant()
        Return s = "1" OrElse s = "TRUE" OrElse s = "-1"
    End Function

    Private Shared Function ToDate(ByVal v As Object) As Date?
        If v Is Nothing OrElse Convert.IsDBNull(v) Then Return Nothing
        If TypeOf v Is Date Then Return DirectCast(v, Date).Date
        Dim s As String = v.ToString().Trim()
        If s = "" Then Return Nothing
        Dim d As Date
        Dim formats As String() = {"dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "dd-MMM-yyyy", "d-MMM-yyyy", "dd/MMM/yyyy", "yyyy-MM-dd",
                                   "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy hh:mm:ss tt", "d/M/yyyy h:mm:ss tt", "M/d/yyyy h:mm:ss tt", "M/d/yyyy", "yyyy-MM-dd HH:mm:ss"}
        If Date.TryParseExact(s, formats, Inv, Global.System.Globalization.DateTimeStyles.AllowWhiteSpaces, d) Then Return d.Date
        If Date.TryParse(s, d) Then Return d.Date
        Return Nothing
    End Function

    Private Shared Function NumberOf(ByVal s As String) As Long
        Dim n As Long
        If Long.TryParse(s, n) Then Return n
        Return Long.MaxValue
    End Function

    ' ------------------------------------------------------------------ the narration text
    ''' <summary>"54,55,56"</summary>
    Public Shared Function BillNumbersText(ByVal bills As List(Of Bill)) As String
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim nos As New List(Of String)
        For Each b As Bill In bills
            If seen.Add(b.BillNo) Then nos.Add(b.BillNo)
        Next
        Return String.Join(",", nos.ToArray())
    End Function

    ''' <summary>
    ''' The bill dates the way they are written by hand: "21.05,22.05.26"; the year is written once per year
    ''' ("28.12.25,04.01.26"); more than four different dates become a range "01.09 TO 15.09.26".
    ''' </summary>
    Public Shared Function BillDatesText(ByVal bills As List(Of Bill)) As String
        Dim dates As List(Of Date) = bills.Where(Function(b) b.BillDate.HasValue).Select(Function(b) b.BillDate.Value).Distinct().OrderBy(Function(d) d).ToList()
        If dates.Count = 0 Then Return ""
        If dates.Count > 4 Then
            Dim a As Date = dates(0), z As Date = dates(dates.Count - 1)
            If a.Year = z.Year Then Return a.ToString("dd.MM", Inv) & " TO " & z.ToString("dd.MM.yy", Inv)
            Return a.ToString("dd.MM.yy", Inv) & " TO " & z.ToString("dd.MM.yy", Inv)
        End If
        Dim parts As New List(Of String)
        For i As Integer = 0 To dates.Count - 1
            Dim lastOfYear As Boolean = (i = dates.Count - 1) OrElse dates(i + 1).Year <> dates(i).Year
            parts.Add(dates(i).ToString(If(lastOfYear, "dd.MM.yy", "dd.MM"), Inv))
        Next
        Return String.Join(",", parts.ToArray())
    End Function

    ''' <summary>
    ''' BEING CHQ.NO.011164 DT.07.12.26 ISSUED TO ANIL TRADING COMPANY-PUNE AGST FEED MAIZE PUR BILL NO. 54,55,56 DT. 21.05,22.05.26
    ''' (without a cheque no.: BEING PAYMENT DT.07.12.26 MADE TO ...)
    ''' </summary>
    Public Shared Function Build(ByVal chqNo As String, ByVal chqDate As Date?, ByVal partyName As String, ByVal product As String,
                                 ByVal bills As List(Of Bill)) As String
        Dim sb As New Global.System.Text.StringBuilder("BEING ")
        Dim chq As String = If(chqNo, "").Trim()
        Dim dt As String = If(chqDate.HasValue, " DT." & chqDate.Value.ToString("dd.MM.yy", Inv), "")
        If chq <> "" Then
            sb.Append("CHQ.NO.").Append(chq).Append(dt).Append(" ISSUED TO ")
        Else
            sb.Append("PAYMENT").Append(dt).Append(" MADE TO ")
        End If
        sb.Append(If(partyName, "").Trim().ToUpperInvariant())
        Dim nos As String = BillNumbersText(bills)
        If nos <> "" Then
            sb.Append(" AGST ")
            Dim p As String = If(product, "").Trim().ToUpperInvariant()
            If p <> "" Then sb.Append(p).Append(" ")
            sb.Append("PUR BILL NO. ").Append(nos)
            Dim dates As String = BillDatesText(bills)
            If dates <> "" Then sb.Append(" DT. ").Append(dates)
        End If
        Return sb.ToString()
    End Function

    ' ------------------------------------------------------------------ product word ("FEED MAIZE", "MEDICINE")
    Private Shared ReadOnly ProductPattern As New Global.System.Text.RegularExpressions.Regex(
        "AGST\s*(.*?)\s*PUR\.?\s*BILL", Global.System.Text.RegularExpressions.RegexOptions.IgnoreCase)

    Private Shared ReadOnly ProductCache As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' The goods word used for this party before: taken from its last payment narration
    ''' ("... AGST FEED MAIZE PUR BILL NO ..." gives "FEED MAIZE"). Empty when there is none.
    ''' </summary>
    Public Shared Function LastProduct(ByVal partyCode As String) As String
        Dim code As String = If(partyCode, "").Trim()
        If code = "" Then Return ""
        Dim cached As String = Nothing
        If ProductCache.TryGetValue(code, cached) Then Return cached
        Dim result As String = ""
        Try
            Using cn As New SqlConnection(GMod.Connstr)
                cn.Open()
                For Each table As String In New String() {GMod.VENTRY, "dummy_VENTRY"}
                    If String.IsNullOrEmpty(table) Then Continue For
                    Dim sql As String = "select top 5 cast(Narration as varchar(1000)) from " & table &
                                        " where Acc_head_code=@a and Narration like '%AGST%PUR%BILL%' order by vou_date desc"
                    If table = "dummy_VENTRY" Then sql = sql.Replace(" where ", " where cmp_id=@c and ")
                    Using cmd As New SqlCommand(sql, cn)
                        cmd.Parameters.AddWithValue("@a", code)
                        cmd.Parameters.AddWithValue("@c", If(GMod.Cmpid, ""))
                        cmd.CommandTimeout = 30
                        Using rd As SqlDataReader = cmd.ExecuteReader()
                            While rd.Read()
                                Dim m As Global.System.Text.RegularExpressions.Match = ProductPattern.Match(Convert.ToString(rd(0)))
                                If m.Success AndAlso m.Groups(1).Value.Trim() <> "" AndAlso m.Groups(1).Value.Trim().Length <= 40 Then
                                    result = m.Groups(1).Value.Trim().ToUpperInvariant()
                                    Exit While
                                End If
                            End While
                        End Using
                    End Using
                    If result <> "" Then Exit For
                Next
            End Using
        Catch
            result = ""
        End Try
        ProductCache(code) = result
        Return result
    End Function

    ' ------------------------------------------------------------------ one call from the payment form
    Private Class Hook
        Public Grid As DataGridView
        Public ChqNo As TextBox
        Public ChqDate As DateTimePicker
        Public Party As ComboBox
        Public Code As ComboBox
        Public Narration As TextBox
        Public AutoText As String = ""
    End Class

    Private Shared ReadOnly Hooks As New Dictionary(Of TextBox, Hook)

    ''' <summary>
    ''' Writes the narration from the ticked bills. Call it from the Ok button of the bill list:
    '''   BankNarration.FillNarrationFromBills(dgBillNo, txtChqNo, dtchequedate, cmbAcHead, cmbcode, txtNarration)
    ''' After that, changing the cheque no. or cheque date updates the narration, as long as it was not edited by hand.
    ''' </summary>
    Public Shared Sub FillNarrationFromBills(ByVal grid As DataGridView, ByVal chqNo As TextBox, ByVal chqDate As DateTimePicker,
                                             ByVal party As ComboBox, ByVal partyCode As ComboBox, ByVal narration As TextBox)
        If grid Is Nothing OrElse narration Is Nothing Then Return
        Dim h As Hook = Nothing
        If Not Hooks.TryGetValue(narration, h) Then
            Dim nh As New Hook With {.Grid = grid, .ChqNo = chqNo, .ChqDate = chqDate, .Party = party, .Code = partyCode, .Narration = narration}
            h = nh
            Hooks(narration) = nh
            Dim refresh As EventHandler = Sub(s, e)
                                              If nh.AutoText <> "" AndAlso nh.Narration.Text = nh.AutoText Then Fill(nh)
                                          End Sub
            If chqNo IsNot Nothing Then AddHandler chqNo.TextChanged, refresh
            If chqDate IsNot Nothing Then AddHandler chqDate.ValueChanged, refresh
            AddHandler narration.Disposed, Sub(s, e) Hooks.Remove(narration)
        End If
        Fill(h)
    End Sub

    Private Shared Sub Fill(ByVal h As Hook)
        Try
            Dim bills As List(Of Bill) = TickedBills(h.Grid)
            If bills.Count = 0 Then Return
            Dim chq As String = If(h.ChqNo Is Nothing, "", h.ChqNo.Text)
            Dim dt As Date? = Nothing
            If h.ChqDate IsNot Nothing Then dt = h.ChqDate.Value.Date
            Dim text As String = Build(chq, dt, If(h.Party Is Nothing, "", h.Party.Text), LastProduct(If(h.Code Is Nothing, "", h.Code.Text)), bills)
            h.Narration.Text = text
            h.AutoText = text
        Catch ex As Exception
            MessageBox.Show("Could not make the narration: " & ex.Message)
        End Try
    End Sub
End Class
