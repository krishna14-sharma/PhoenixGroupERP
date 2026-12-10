Imports System.Data
Imports System.Data.SqlClient

' Customer Trial Balance with Last Supply Date
'   With opening    : opening balance + all entries up to the TO date      -> "as on" the TO date
'   Without opening : only the entries from the From date to the TO date   -> the period
'   Area            : accounts whose code starts with the area prefix (both modes)
'   Balance         : only the net balance, in Dr or in Cr
'   Last supply date: the later of the dispatch record (PrintData / INVENTORY) and the last SALE voucher, up to the TO date
'
' Speed: everything is worked out by ONE read-only query (balances, Dr/Cr filter, last supply date and
' products, sort order) that returns the rows for the report directly - no temp table to delete, fill and
' update, no query per customer. Dates go to SQL Server as date parameters, and errors are shown.
Public Class frmCustomerTrailWithSupplyDate

    Private Sub frmCustomerTrailWithSupplyDate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Text = Me.Text & "    [" & GMod.Cmpname & "]"
        CrViewerGenralLedger.Height = Me.Height - 195
        fillArea()
        dtfrom.Enabled = Not rdwithopening.Checked
    End Sub

    Public Sub fillArea()
        Dim sqlarea As String
        sqlarea = "select * from Area"
        GMod.DataSetRet(sqlarea, "Area")

        cmbAreaCode.DataSource = GMod.ds.Tables("Area")
        cmbAreaCode.DisplayMember = "prefix"

        cmbAreaName.DataSource = GMod.ds.Tables("Area")
        cmbAreaName.DisplayMember = "Areaname"
    End Sub

    Private Shared Function P(ByVal name As String, ByVal value As Object) As SqlParameter
        If TypeOf value Is Date Then
            Dim sp As New SqlParameter(name, SqlDbType.DateTime)
            sp.Value = value
            Return sp
        End If
        Dim s As New SqlParameter(name, SqlDbType.VarChar, 100)
        s.Value = If(value, CObj(DBNull.Value))
        Return s
    End Function

    ''' <summary>The whole report in one query: account_code, account_head_name, dr, cr, SuppDate, ProductName.</summary>
    Private Function ReportSql() As String
        Dim areaV As String = "", areaA As String = ""
        If chkArea.Checked Then
            areaV = " and left(Acc_head_code,2) = @area"
            areaA = " and left(account_code,2) = @area"
        End If

        ' 1. movements of CUSTOMER accounts (up to the TO date; without opening only from the From date)
        Dim sql As String =
            "set nocount on; " &
            ";with p as (" &
            "  select Acc_head_code, max(Acc_head) acname, sum(isnull(dramt,0)) dr, sum(isnull(cramt,0)) cr from " & GMod.VENTRY &
            "   where Vou_date < @next" & If(rdwithopening.Checked, "", " and Vou_date >= @from") &
            "     and vou_type <> 'BANKREC' and Group_name = 'CUSTOMER' and Pay_mode <> '-'" & areaV &
            "   group by Acc_head_code), "

        ' 2. balances (with opening: every CUSTOMER account of the master + its opening)
        If rdwithopening.Checked Then
            sql &= " b as (" &
                   "  select isnull(q.account_code,'') account_code, isnull(q.account_head_name,'') account_head_name, " &
                   "         isnull(p.dr,0) + isnull(q.opening_dr,0) dr, isnull(p.cr,0) + isnull(q.opening_cr,0) cr " &
                   "    from " & GMod.ACC_HEAD & " q left join p on p.Acc_head_code = q.account_code " &
                   "   where q.Group_name = 'CUSTOMER'" & areaA & ") "
        Else
            sql &= " b as (" &
                   "  select p.Acc_head_code account_code, isnull(p.acname,'') account_head_name, p.dr, p.cr from p) "
        End If

        ' 3. only unequal balances, Dr / Cr choice
        Dim where As String = " where b.dr <> b.cr"
        If Dr.Checked Then
            where &= " and b.dr > b.cr"
        ElseIf Cr.Checked Then
            where &= " and b.cr > b.dr"
        End If

        ' 4. last supply date and products up to the TO date: the later of
        '      - the dispatch / stock record (PrintData hatch date for PHHA / PHOE, INVENTORY sale for PHFE) -> its products
        '      - the last SALE voucher of the customer in the books (Dr entry, not a return)              -> its voucher type
        Dim m1 As String, p1 As String
        If GMod.Cmpid = "PHHA" Or GMod.Cmpid = "PHOE" Then
            m1 = "select max(HatchDate) hd from PrintData where AccCode = b.account_code and HatchDate < @next"
            p1 = "stuff((select distinct ',' + isnull(d.ProductName,'') from PrintData d where d.AccCode = b.account_code and d.HatchDate = m1.hd " &
                 "for xml path(''), type).value('.','nvarchar(max)'),1,1,'')"
        ElseIf GMod.Cmpid = "PHFE" Then
            m1 = "select max(vou_date) hd from " & GMod.INVENTORY & " where Acc_head_code = b.account_code and vou_type = 'SALE' and vou_date < @next"
            p1 = "stuff((select distinct ',' + isnull(d.ItemName,'') from " & GMod.INVENTORY & " d where d.Acc_head_code = b.account_code " &
                 "and d.vou_type = 'SALE' and d.vou_date = m1.hd for xml path(''), type).value('.','nvarchar(max)'),1,1,'')"
        Else
            m1 = "select cast(null as datetime) hd"
            p1 = "cast(null as nvarchar(10))"
        End If
        Dim m2 As String = "select max(Vou_date) vd from " & GMod.VENTRY & " v where v.Acc_head_code = b.account_code and v.vou_type like '%SALE%' " &
                           "and v.vou_type not like '%RETURN%' and isnull(v.dramt,0) > 0 and v.Vou_date < @next"
        Dim p2 As String = "stuff((select distinct ',' + isnull(v.vou_type,'') from " & GMod.VENTRY & " v where v.Acc_head_code = b.account_code " &
                           "and v.vou_type like '%SALE%' and v.vou_type not like '%RETURN%' and isnull(v.dramt,0) > 0 and v.Vou_date = m2.vd " &
                           "for xml path(''), type).value('.','nvarchar(max)'),1,1,'')"
        Dim supply As String =
            " outer apply (" & m1 & ") m1 " &
            " outer apply (" & m2 & ") m2 " &
            " outer apply (select case when m2.vd is not null and (m1.hd is null or m2.vd > m1.hd) then 'V' when m1.hd is not null then 'P' end src) s " &
            " outer apply (select case s.src when 'P' then m1.hd when 'V' then m2.vd end sd, " &
            "                     case s.src when 'P' then " & p1 & " when 'V' then " & p2 & " end pn) x "

        Dim order As String = If(rdCode.Checked, " order by b.account_code", " order by b.account_head_name, b.account_code")

        ' only the balance: Dr or Cr
        sql &= "select b.account_code, b.account_head_name, " &
               "       cast(case when b.dr > b.cr then b.dr - b.cr else 0 end as decimal(18,2)) dr, " &
               "       cast(case when b.cr > b.dr then b.cr - b.dr else 0 end as decimal(18,2)) cr, " &
               "       x.sd SuppDate, x.pn ProductName " &
               "  from (select * from b" & where.Replace("b.", "") & ") b " & supply & order
        Return sql
    End Function

    Private Sub btnshow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnshow.Click
        If Not rdwithopening.Checked AndAlso dtfrom.Value.Date > dtTo.Value.Date Then
            MessageBox.Show("'Date From' is after the 'TO' date.", "Customer Trial", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If chkArea.Checked AndAlso cmbAreaCode.Text.Trim() = "" Then
            MessageBox.Show("Choose the area.", "Customer Trial", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim data As New DataTable("custtrial")
        Try
            Me.Cursor = Cursors.WaitCursor
            btnshow.Enabled = False
            If GMod.SqlConn.State = ConnectionState.Closed Then GMod.SqlConn.Open()
            Using cmd As New SqlCommand(ReportSql(), GMod.SqlConn)
                cmd.CommandTimeout = 3000
                cmd.Parameters.Add(P("@from", dtfrom.Value.Date))
                cmd.Parameters.Add(P("@next", dtTo.Value.Date.AddDays(1)))
                cmd.Parameters.Add(P("@area", cmbAreaCode.Text.Trim()))
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(data)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("The report could not be made:" & vbCrLf & ex.Message, "Customer Trial", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Finally
            btnshow.Enabled = True
            Me.Cursor = Cursors.Default
        End Try

        ' keep the table in the shared data set as before (other code may read "custtrial")
        If GMod.ds.Tables.Contains("custtrial") Then GMod.ds.Tables.Remove("custtrial")
        GMod.ds.Tables.Add(data)

        Dim subhead As String
        If rdwithopening.Checked Then
            subhead = "Customer Trial as on " & dtTo.Text
        Else
            subhead = "Customer Trial from " & dtfrom.Text & " to " & dtTo.Text
        End If
        If chkArea.Checked Then subhead &= "   (Area " & cmbAreaName.Text & ")"

        Dim r As New CrCustomerTrilaWithLastSupplyDate ' Crystal Report Object
        r.SetDataSource(data)
        r.SetParameterValue("cmpname", GMod.Cmpname)
        r.SetParameterValue("subhead", subhead)
        CrViewerGenralLedger.ReportSource = r
    End Sub

    Private Sub rdwithopening_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdwithopening.CheckedChanged
        ' with opening the report is "as on" the TO date; the From date is only used without opening
        dtfrom.Enabled = Not rdwithopening.Checked
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class
