Option Strict On
Option Explicit On

Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Gets back the narration typed on a purchase-type voucher, for Modify.
''' The save keeps it inside the voucher narration of VENTRY, e.g.
'''   BILL NO 329 DT.22/Sep/2026 ITEM 100 No @1310,#typed narration Veh.no-... Inw. No.-L/542 Inw Date ... #PO.No/M796Stock No-13#
''' </summary>
Public NotInheritable Class PurchaseNarration
    Private Sub New()
    End Sub

    ''' <summary>The narration saved on the voucher in VENTRY ("" when not found). The party line (Pay_mode '-') is preferred.</summary>
    Public Shared Function Read(ByVal vouType As String, ByVal vouNo As String) As String
        Try
            Using cn As New SqlConnection(GMod.Connstr)
                cn.Open()
                Using cmd As New SqlCommand("select top 1 cast(Narration as nvarchar(max)) from " & GMod.VENTRY &
                                            " where vou_type = @t and vou_no = @n and isnull(cast(Narration as nvarchar(max)),'') <> '' " &
                                            " order by case when Pay_mode = '-' then 0 else 1 end, Entry_id", cn)
                    cmd.Parameters.Add("@t", SqlDbType.VarChar, 100).Value = If(vouType, "").Trim()
                    cmd.Parameters.Add("@n", SqlDbType.VarChar, 50).Value = If(vouNo, "").Trim()
                    Dim o As Object = cmd.ExecuteScalar()
                    Return If(o Is Nothing OrElse Convert.IsDBNull(o), "", Convert.ToString(o))
                End Using
            End Using
        Catch
            Return ""
        End Try
    End Function

    ''' <summary>
    ''' The typed narration of a purchase: the text after the first "#", up to the "Veh.no-" / " Inw. No.-" details
    ''' (or the next "#") that the save adds after it.
    ''' </summary>
    Public Shared Function AfterFirstHash(ByVal full As String) As String
        If String.IsNullOrEmpty(full) Then Return ""
        Dim i As Integer = full.IndexOf("#"c)
        If i < 0 Then Return ""
        Dim rest As String = full.Substring(i + 1)
        Dim cut As Integer = rest.Length
        For Each marker As String In New String() {"Veh.no-", " Inw. No.-", "Inw. No.-", "#"}
            Dim k As Integer = rest.IndexOf(marker, StringComparison.OrdinalIgnoreCase)
            If k >= 0 AndAlso k < cut Then cut = k
        Next
        Return rest.Substring(0, cut).Trim()
    End Function

    ''' <summary>The text before the first "#" (narration saved as  typed#product#...).</summary>
    Public Shared Function BeforeFirstHash(ByVal full As String) As String
        If String.IsNullOrEmpty(full) Then Return ""
        Dim i As Integer = full.IndexOf("#"c)
        Return If(i < 0, full, full.Substring(0, i)).Trim()
    End Function
End Class
