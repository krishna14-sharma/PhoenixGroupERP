Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' CUSTOMER AGEING OUTSTANDING  (as on a date)   0-45 / 46-90 / above 90 days
''' Everything comes from VENTRY (+ the opening balance in the account master):
'''   customers  = accounts of group CUSTOMER (same rule as the Customer Trial: BANKREC and Pay_mode '-' left out)
'''   balance    = opening + Dr - Cr up to the as-on date
'''   ageing     = FIFO: receipts / credits clear the oldest debits first, so the balance is made of the
'''                latest debits. Each unpaid debit is aged from its voucher date to the as-on date.
'''                The opening balance counts as a debit on the first day of the year.
'''   Cr balance = shown as Advance, not aged.
''' Double-click a customer to see the bills that make up the balance. No designer file.
''' </summary>
Public Class frmCustomerAgeing
    Inherits Form

    Private ReadOnly dtAsOn As New DateTimePicker()
    Private ReadOnly chkArea As New CheckBox()
    Private ReadOnly cmbArea As New ComboBox()
    Private ReadOnly numD1 As New NumericUpDown()
    Private ReadOnly numD2 As New NumericUpDown()
    Private ReadOnly chkOnlyDr As New CheckBox()
    Private ReadOnly txtFind As New TextBox()
    Private ReadOnly btnShow As New Button()
    Private ReadOnly btnExcel As New Button()
    Private ReadOnly btnClose As New Button()
    Private ReadOnly grid As New DataGridView()
    Private ReadOnly lblStatus As New Label()

    Private Shared ReadOnly INR As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    Public Class CustRow
        Public Code As String = ""
        Public Name As String = ""
        Public Balance As Double        ' + Dr / - Cr
        Public B1 As Double             ' 0 - d1
        Public B2 As Double             ' d1+1 - d2
        Public B3 As Double             ' above d2
        Public LastSale As Date?
        Public LastReceipt As Date?
        Public ReadOnly Property Outstanding As Double
            Get
                Return If(Balance > 0, Balance, 0)
            End Get
        End Property
        Public ReadOnly Property Advance As Double
            Get
                Return If(Balance < 0, -Balance, 0)
            End Get
        End Property
    End Class

    Private _rows As New List(Of CustRow)
    Private _asOn As Date
    Private _d1 As Integer = 45, _d2 As Integer = 90

    Public Sub New()
        Text = "Customer Ageing Outstanding"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1250, 680)
        MinimumSize = New Size(900, 450)
        Font = New Font("Segoe UI", 9.0!)
        KeyPreview = True

        Dim top As New Panel() With {.Dock = DockStyle.Top, .Height = 46}
        Dim x As Integer = 10
        Dim add = Sub(c As Control, w As Integer)
                      c.Location = New Point(x, 12) : c.Width = w
                      top.Controls.Add(c) : x += w + 6
                  End Sub
        add(New Label() With {.Text = "As on", .TextAlign = ContentAlignment.MiddleRight, .Height = 23}, 45)
        dtAsOn.Format = DateTimePickerFormat.Custom : dtAsOn.CustomFormat = "dd/MM/yyyy"
        add(dtAsOn, 105)
        chkArea.Text = "Area" : chkArea.Height = 23 : add(chkArea, 55)
        cmbArea.DropDownStyle = ComboBoxStyle.DropDownList : cmbArea.Enabled = False
        add(cmbArea, 160)
        add(New Label() With {.Text = "Days", .TextAlign = ContentAlignment.MiddleRight, .Height = 23}, 40)
        numD1.Minimum = 1 : numD1.Maximum = 3650 : numD1.Value = 45 : add(numD1, 55)
        numD2.Minimum = 2 : numD2.Maximum = 3650 : numD2.Value = 90 : add(numD2, 55)
        chkOnlyDr.Text = "Only Dr balance" : chkOnlyDr.Checked = True : chkOnlyDr.Height = 23 : add(chkOnlyDr, 115)
        btnShow.Text = "&Show" : add(btnShow, 75)
        add(New Label() With {.Text = "Find", .TextAlign = ContentAlignment.MiddleRight, .Height = 23}, 35)
        add(txtFind, 140)
        btnExcel.Text = "&Excel" : add(btnExcel, 75)
        btnClose.Text = "&Close" : add(btnClose, 75)

        SetupGrid(grid)
        lblStatus.Dock = DockStyle.Bottom
        lblStatus.Height = 24
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        lblStatus.Text = "  Choose the as-on date and press Show.   Double-click a customer to see the pending bills."
        Controls.Add(grid)
        Controls.Add(lblStatus)
        Controls.Add(top)

        Try
            dtAsOn.Value = If(GMod.SessionEndDate < Date.Today, GMod.SessionEndDate, Date.Today)
        Catch
            dtAsOn.Value = Date.Today
        End Try
        Try
            GMod.DataSetRet("select * from Area", "AgeArea")
            cmbArea.DataSource = GMod.ds.Tables("AgeArea")
            cmbArea.DisplayMember = "Areaname"
            cmbArea.ValueMember = "prefix"
        Catch
            chkArea.Enabled = False
        End Try

        AddHandler chkArea.CheckedChanged, Sub(s, e) cmbArea.Enabled = chkArea.Checked
        AddHandler btnShow.Click, Sub(s, e) LoadData()
        AddHandler btnExcel.Click, Sub(s, e) ExportExcel()
        AddHandler btnClose.Click, Sub(s, e) Close()
        AddHandler txtFind.TextChanged, Sub(s, e) FillGrid()
        AddHandler chkOnlyDr.CheckedChanged, Sub(s, e) FillGrid()
        AddHandler grid.CellDoubleClick, Sub(s, e) ShowBills(e.RowIndex)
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
        g.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252)
        g.DefaultCellStyle.FormatProvider = INR
    End Sub

    ' ============================================================ common SQL pieces
    Private ReadOnly Property AreaCode As String
        Get
            If Not chkArea.Checked OrElse cmbArea.SelectedValue Is Nothing Then Return ""
            Return Convert.ToString(cmbArea.SelectedValue).Trim()
        End Get
    End Property

    ''' <summary>Customer entries up to the as-on date - same rule as the Customer Trial.</summary>
    Private Shared Function EntryWhere(ByVal area As String) As String
        Return " Vou_date < @next and vou_type <> 'BANKREC' and Group_name = 'CUSTOMER' and Pay_mode <> '-' and cmp_id = @cmp " &
               If(area <> "", " and left(Acc_head_code, " & area.Length & ") = @area ", "")
    End Function

    Private Shared Sub AddParams(ByVal cmd As SqlCommand, ByVal asOn As Date, ByVal area As String)
        cmd.CommandTimeout = 300
        cmd.Parameters.Add("@next", SqlDbType.DateTime).Value = asOn.Date.AddDays(1)
        cmd.Parameters.Add("@cmp", SqlDbType.VarChar, 50).Value = Convert.ToString(GMod.Cmpid)
        If area <> "" Then cmd.Parameters.Add("@area", SqlDbType.VarChar, 20).Value = area
    End Sub

    Private Shared Function OpeningDate() As Date
        Try
            Return GMod.SessionStartDate.Date
        Catch
            Return New Date(Date.Today.Year - If(Date.Today.Month < 4, 1, 0), 4, 1)
        End Try
    End Function

    ' ============================================================ load
    Private Sub LoadData()
        If numD2.Value <= numD1.Value Then
            MessageBox.Show("The second day limit must be more than the first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        _asOn = dtAsOn.Value.Date
        _d1 = CInt(numD1.Value) : _d2 = CInt(numD2.Value)
        Cursor = Cursors.WaitCursor
        lblStatus.Text = "  Reading VENTRY ..." : lblStatus.Refresh()
        Try
            _rows = ReadAgeing(_asOn, AreaCode, _d1, _d2)
            FillGrid()
        Catch ex As Exception
            MessageBox.Show("Could not read the data:" & Environment.NewLine & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblStatus.Text = "  " & ex.Message
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Public Shared Function ReadAgeing(ByVal asOn As Date, ByVal area As String, ByVal d1 As Integer, ByVal d2 As Integer) As List(Of CustRow)
        Dim rows As New List(Of CustRow)
        Dim byCode As New Dictionary(Of String, CustRow)(StringComparer.OrdinalIgnoreCase)
        Dim debits As New Dictionary(Of String, List(Of KeyValuePair(Of Date, Double)))(StringComparer.OrdinalIgnoreCase)
        Dim w As String = EntryWhere(area)

        Using cn As New SqlConnection(GMod.Connstr)
            cn.Open()
            ' 1. balance of every customer: opening + Dr - Cr, last sale / last receipt
            Dim sql1 As String =
                "select q.account_code, max(q.account_head_name), " &
                "       max(isnull(q.opening_dr,0)) - max(isnull(q.opening_cr,0)) + isnull(max(p.dr),0) - isnull(max(p.cr),0), " &
                "       max(p.lastdr), max(p.lastcr) " &
                "from " & GMod.ACC_HEAD & " q left join (" &
                "   select Acc_head_code, sum(isnull(dramt,0)) dr, sum(isnull(cramt,0)) cr, " &
                "          max(case when isnull(dramt,0) > 0 then Vou_date end) lastdr, max(case when isnull(cramt,0) > 0 then Vou_date end) lastcr " &
                "   from " & GMod.VENTRY & " where " & w & " group by Acc_head_code) p on p.Acc_head_code = q.account_code " &
                "where q.Group_name = 'CUSTOMER' and q.cmp_id = @cmp " &
                If(area <> "", " and left(q.account_code, " & area.Length & ") = @area ", "") &
                "group by q.account_code"
            Using cmd As New SqlCommand(sql1, cn)
                AddParams(cmd, asOn, area)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim r As New CustRow()
                        r.Code = S(rd(0)) : r.Name = S(rd(1))
                        r.Balance = Math.Round(Convert.ToDouble(rd(2), CultureInfo.InvariantCulture), 2)
                        If Not Convert.IsDBNull(rd(3)) Then r.LastSale = Convert.ToDateTime(rd(3))
                        If Not Convert.IsDBNull(rd(4)) Then r.LastReceipt = Convert.ToDateTime(rd(4))
                        If Math.Abs(r.Balance) < 0.005 Then Continue While
                        rows.Add(r)
                        byCode(r.Code) = r
                    End While
                End Using
            End Using

            ' 2. debits per customer per day, newest first (only what is needed for the ageing)
            Dim sql2 As String =
                "select Acc_head_code, cast(Vou_date as date) d, sum(isnull(dramt,0)) amt from " & GMod.VENTRY &
                " where " & w & " and isnull(dramt,0) > 0 group by Acc_head_code, cast(Vou_date as date) " &
                " order by Acc_head_code, cast(Vou_date as date) desc"
            Using cmd As New SqlCommand(sql2, cn)
                AddParams(cmd, asOn, area)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim code As String = S(rd(0))
                        If Not byCode.ContainsKey(code) Then Continue While
                        Dim lst As List(Of KeyValuePair(Of Date, Double)) = Nothing
                        If Not debits.TryGetValue(code, lst) Then
                            lst = New List(Of KeyValuePair(Of Date, Double))
                            debits(code) = lst
                        End If
                        lst.Add(New KeyValuePair(Of Date, Double)(Convert.ToDateTime(rd(1)), Convert.ToDouble(rd(2), CultureInfo.InvariantCulture)))
                    End While
                End Using
            End Using
        End Using

        ' 3. FIFO: the balance is made of the newest debits
        Dim od As Date = OpeningDate()
        For Each r In rows
            Dim lst As List(Of KeyValuePair(Of Date, Double)) = Nothing
            debits.TryGetValue(r.Code, lst)
            Age(r, lst, asOn, od, d1, d2)
        Next
        Return rows
    End Function

    ''' <summary>FIFO: spreads a Dr balance over the newest debits (newest first); what is left is the opening.</summary>
    Public Shared Sub Age(ByVal r As CustRow, ByVal debitsNewestFirst As List(Of KeyValuePair(Of Date, Double)),
                          ByVal asOn As Date, ByVal openingDay As Date, ByVal d1 As Integer, ByVal d2 As Integer)
        r.B1 = 0 : r.B2 = 0 : r.B3 = 0
        If r.Balance <= 0 Then Exit Sub
        Dim remain As Double = r.Balance
        If debitsNewestFirst IsNot Nothing Then
            For Each kv In debitsNewestFirst
                If remain <= 0.005 Then Exit For
                Dim take As Double = Math.Min(remain, kv.Value)
                AddToBucket(r, (asOn - kv.Key).Days, take, d1, d2)
                remain -= take
            Next
        End If
        If remain > 0.005 Then AddToBucket(r, (asOn - openingDay).Days, remain, d1, d2)   ' opening balance
        r.B1 = Math.Round(r.B1, 2) : r.B2 = Math.Round(r.B2, 2) : r.B3 = Math.Round(r.B3, 2)
    End Sub

    Private Shared Sub AddToBucket(ByVal r As CustRow, ByVal days As Integer, ByVal amt As Double, ByVal d1 As Integer, ByVal d2 As Integer)
        If days <= d1 Then
            r.B1 += amt
        ElseIf days <= d2 Then
            r.B2 += amt
        Else
            r.B3 += amt
        End If
    End Sub

    Private Shared Function S(ByVal o As Object) As String
        If o Is Nothing OrElse Convert.IsDBNull(o) Then Return ""
        Return Convert.ToString(o, CultureInfo.InvariantCulture).Trim()
    End Function

    ' ============================================================ grid
    Private Function VisibleRows() As List(Of CustRow)
        Dim f As String = txtFind.Text.Trim()
        Return _rows.Where(Function(r) (Not chkOnlyDr.Checked OrElse r.Balance > 0) AndAlso
                                       (f = "" OrElse r.Name.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                                      r.Code.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0)) _
                    .OrderBy(Function(r) r.Name).ThenBy(Function(r) r.Code).ToList()
    End Function

    Private Function BucketNames() As String()
        Return New String() {"0 - " & _d1 & " DAYS", (_d1 + 1) & " - " & _d2 & " DAYS", "ABOVE " & _d2 & " DAYS"}
    End Function

    Private Sub FillGrid()
        Dim list = VisibleRows()
        Dim bn = BucketNames()
        Dim dt As New DataTable()
        dt.Columns.Add("S.NO.", GetType(String))
        dt.Columns.Add("CODE", GetType(String))
        dt.Columns.Add("CUSTOMER", GetType(String))
        dt.Columns.Add("OUTSTANDING", GetType(Double))
        dt.Columns.Add(bn(0), GetType(Double))
        dt.Columns.Add(bn(1), GetType(Double))
        dt.Columns.Add(bn(2), GetType(Double))
        dt.Columns.Add("ADVANCE (CR)", GetType(Double))
        dt.Columns.Add("LAST SALE", GetType(Date))
        dt.Columns.Add("LAST RECEIPT", GetType(Date))
        Dim n As Integer = 0
        For Each r In list
            n += 1
            dt.Rows.Add(n.ToString(), r.Code, r.Name, r.Outstanding, r.B1, r.B2, r.B3, r.Advance,
                        If(r.LastSale.HasValue, CObj(r.LastSale.Value), DBNull.Value),
                        If(r.LastReceipt.HasValue, CObj(r.LastReceipt.Value), DBNull.Value))
        Next
        If list.Count > 0 Then
            dt.Rows.Add("", "", "TOTAL", list.Sum(Function(r) r.Outstanding), list.Sum(Function(r) r.B1), list.Sum(Function(r) r.B2),
                        list.Sum(Function(r) r.B3), list.Sum(Function(r) r.Advance), DBNull.Value, DBNull.Value)
        End If
        grid.DataSource = dt
        For Each c As DataGridViewColumn In grid.Columns
            c.SortMode = DataGridViewColumnSortMode.NotSortable
            If c.ValueType Is GetType(Double) Then
                c.DefaultCellStyle.Format = "N2"
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                c.Width = 130
            ElseIf c.ValueType Is GetType(Date) Then
                c.DefaultCellStyle.Format = "dd/MM/yyyy"
                c.Width = 90
            End If
        Next
        grid.Columns("S.NO.").Width = 50
        grid.Columns("CODE").Width = 85
        grid.Columns("CUSTOMER").Width = 280
        grid.Columns(bn(2)).DefaultCellStyle.ForeColor = Color.Maroon
        If list.Count > 0 Then
            Dim last = grid.Rows(grid.Rows.Count - 1)
            last.DefaultCellStyle.Font = New Font(grid.Font, FontStyle.Bold)
            last.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205)
        End If
        Dim tot As Double = list.Sum(Function(r) r.Outstanding)
        lblStatus.Text = String.Format(INR, "  As on {0:dd/MM/yyyy}   {1} customers   Outstanding: {2:N2}    {3}: {4:N2}    {5}: {6:N2}    {7}: {8:N2}    Advance: {9:N2}",
                                       _asOn, list.Count, tot, bn(0), list.Sum(Function(r) r.B1), bn(1), list.Sum(Function(r) r.B2),
                                       bn(2), list.Sum(Function(r) r.B3), list.Sum(Function(r) r.Advance))
    End Sub

    ' ============================================================ pending bills of one customer
    Private Sub ShowBills(ByVal rowIndex As Integer)
        If rowIndex < 0 Then Exit Sub
        Dim code As String = Convert.ToString(grid.Rows(rowIndex).Cells("CODE").Value)
        If code = "" Then Exit Sub
        Dim r = _rows.FirstOrDefault(Function(x) x.Code = code)
        If r Is Nothing Then Exit Sub

        Dim dt As New DataTable()
        dt.Columns.Add("DATE", GetType(Date))
        dt.Columns.Add("VOU TYPE", GetType(String))
        dt.Columns.Add("VOU NO", GetType(String))
        dt.Columns.Add("NARRATION", GetType(String))
        dt.Columns.Add("BILL AMOUNT", GetType(Double))
        dt.Columns.Add("PENDING", GetType(Double))
        dt.Columns.Add("DAYS", GetType(Integer))
        dt.Columns.Add("BUCKET", GetType(String))
        Dim bn = BucketNames()
        Try
            If r.Balance > 0 Then
                Dim remain As Double = r.Balance
                Using cn As New SqlConnection(GMod.Connstr)
                    cn.Open()
                    Using cmd As New SqlCommand("select Vou_date, vou_type, vou_no, isnull(Narration,''), isnull(dramt,0) from " & GMod.VENTRY &
                                                " where " & EntryWhere("") & " and Acc_head_code = @code and isnull(dramt,0) > 0 " &
                                                " order by cast(Vou_date as date) desc, vou_no desc", cn)
                        AddParams(cmd, _asOn, "")
                        cmd.Parameters.Add("@code", SqlDbType.VarChar, 50).Value = code
                        Using rd = cmd.ExecuteReader()
                            While rd.Read() AndAlso remain > 0.005
                                Dim d As Date = Convert.ToDateTime(rd(0)).Date
                                Dim amt As Double = Convert.ToDouble(rd(4), CultureInfo.InvariantCulture)
                                Dim take As Double = Math.Min(remain, amt)
                                Dim days As Integer = (_asOn - d).Days
                                dt.Rows.Add(d, S(rd(1)), S(rd(2)), S(rd(3)), amt, Math.Round(take, 2), days,
                                            If(days <= _d1, bn(0), If(days <= _d2, bn(1), bn(2))))
                                remain -= take
                            End While
                        End Using
                    End Using
                End Using
                If remain > 0.005 Then
                    Dim days As Integer = (_asOn - OpeningDate()).Days
                    dt.Rows.Add(OpeningDate(), "OPENING", "", "Opening balance", DBNull.Value, Math.Round(remain, 2), days,
                                If(days <= _d1, bn(0), If(days <= _d2, bn(1), bn(2))))
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        Dim f As New Form() With {.Text = r.Name & " (" & r.Code & ")  -  outstanding " & r.Outstanding.ToString("N2", INR) & "  as on " & _asOn.ToString("dd/MM/yyyy"),
                                  .Size = New Size(1000, 520), .StartPosition = FormStartPosition.CenterParent, .Font = Font, .KeyPreview = True}
        Dim dg As New DataGridView()
        SetupGrid(dg)
        f.Controls.Add(dg)
        If r.Balance <= 0 Then
            Dim l As New Label() With {.Dock = DockStyle.Top, .Height = 30, .TextAlign = ContentAlignment.MiddleCenter,
                                       .Text = "No outstanding - advance (Cr) of " & r.Advance.ToString("N2", INR)}
            f.Controls.Add(l)
        End If
        dg.DataSource = dt
        AddHandler f.Shown, Sub()
                                For Each c As DataGridViewColumn In dg.Columns
                                    If c.ValueType Is GetType(Double) Then
                                        c.DefaultCellStyle.Format = "N2"
                                        c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                                    ElseIf c.ValueType Is GetType(Date) Then
                                        c.DefaultCellStyle.Format = "dd/MM/yyyy"
                                    End If
                                Next
                                dg.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells)
                                If dg.Columns.Contains("NARRATION") Then dg.Columns("NARRATION").Width = Math.Min(dg.Columns("NARRATION").Width, 380)
                            End Sub
        AddHandler f.KeyDown, Sub(s, e)
                                  If e.KeyCode = Keys.Escape Then f.Close()
                              End Sub
        f.ShowDialog(Me)
    End Sub

    ' ============================================================ excel
    Private Sub ExportExcel()
        If _rows.Count = 0 Then
            MessageBox.Show("Press Show first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Using dlg As New SaveFileDialog()
            dlg.Filter = "Excel workbook (*.xlsx)|*.xlsx"
            dlg.FileName = "CUSTOMER_AGEING_" & _asOn.ToString("ddMMyy") & ".xlsx"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            Try
                SaveWorkbook(dlg.FileName, VisibleRows(), _asOn, BucketNames(), If(chkArea.Checked, cmbArea.Text, ""))
                If MessageBox.Show("Saved." & Environment.NewLine & dlg.FileName & Environment.NewLine & Environment.NewLine & "Open it now?",
                                   Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    System.Diagnostics.Process.Start(dlg.FileName)
                End If
            Catch ex As Exception
                MessageBox.Show("Could not save:" & Environment.NewLine & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Public Shared Sub SaveWorkbook(ByVal path As String, ByVal list As List(Of CustRow), ByVal asOn As Date, ByVal bn As String(), ByVal areaName As String)
        Dim x As New frmPurchaseTrial.MiniXlsx()       ' small xlsx writer kept in frmPurchaseTrial.vb
        Dim s = x.AddSheet("CUSTOMER AGEING", New Double() {7, 11, 38, 16, 16, 16, 16, 15, 12, 13})
        s.Row(New Object() {Nothing, Nothing, "CUSTOMER AGEING OUTSTANDING  -  AS ON " & asOn.ToString("dd/MM/yyyy")}, frmPurchaseTrial.MiniXlsx.Bold)
        s.Row(New Object() {Nothing, Nothing, If(areaName <> "", "Area: " & areaName, "All areas")}, frmPurchaseTrial.MiniXlsx.Normal)
        s.Row(New Object() {"S.NO.", "CODE", "CUSTOMER", "OUTSTANDING", bn(0), bn(1), bn(2), "ADVANCE (CR)", "LAST SALE", "LAST RECEIPT"}, frmPurchaseTrial.MiniXlsx.Header)
        Dim n As Integer = 0
        For Each r In list
            n += 1
            s.Row(New Object() {n, r.Code, r.Name, r.Outstanding, r.B1, r.B2, r.B3, r.Advance,
                                If(r.LastSale.HasValue, r.LastSale.Value.ToString("dd/MM/yyyy"), ""),
                                If(r.LastReceipt.HasValue, r.LastReceipt.Value.ToString("dd/MM/yyyy"), "")}, frmPurchaseTrial.MiniXlsx.Normal)
        Next
        s.Row(New Object() {Nothing, Nothing, "TOTAL", list.Sum(Function(r) r.Outstanding), list.Sum(Function(r) r.B1), list.Sum(Function(r) r.B2),
                            list.Sum(Function(r) r.B3), list.Sum(Function(r) r.Advance), Nothing, Nothing}, frmPurchaseTrial.MiniXlsx.Total)
        x.Save(path)
    End Sub
End Class
