Option Strict On
Option Explicit On

Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Safe next voucher number, taken INSIDE the save transaction.
'''
''' The old nxtvno() read the number on a separate connection; when that failed (another user's save still
''' running, or a blank / non-numeric vou_no already in the table) it only showed a message and the voucher
''' was saved with a BLANK number. Here:
'''   - the number is read on the same connection and transaction as the save, with UPDLOCK + HOLDLOCK,
'''     so two users saving at the same moment wait for each other and never get the same number;
'''   - blank and non-numeric voucher numbers are ignored instead of breaking the query;
'''   - any problem raises an error, so the caller rolls back and nothing is saved without a number.
''' </summary>
Public NotInheritable Class VoucherNumber
    Private Sub New()
    End Sub

    ''' <summary>The next number for the voucher type: the highest of dummy_VENTRY (this session) and VENTRY, plus 1.</summary>
    Public Shared Function NextVouNo(ByVal conn As SqlConnection, ByVal trans As SqlTransaction, ByVal vouType As String,
                                     ByVal session As String, ByVal cmpId As String, ByVal ventryTable As String) As String
        Return NextNo(conn, trans, vouType, session, cmpId, ventryTable, True)
    End Function

    ''' <summary>For screens that save straight into VENTRY: the highest number in VENTRY, plus 1.</summary>
    Public Shared Function NextVouNo(ByVal conn As SqlConnection, ByVal trans As SqlTransaction, ByVal vouType As String,
                                     ByVal ventryTable As String) As String
        Return NextNo(conn, trans, vouType, "", "", ventryTable, False)
    End Function

    Private Shared Function NextNo(ByVal conn As SqlConnection, ByVal trans As SqlTransaction, ByVal vouType As String,
                                   ByVal session As String, ByVal cmpId As String, ByVal ventryTable As String, ByVal withDummy As Boolean) As String
        If String.IsNullOrEmpty(vouType) OrElse vouType.Trim() = "" Then Throw New ApplicationException("The voucher type is blank.")
        ' only plain numbers count:  vou_no <> '' and vou_no not like '%[^0-9]%'
        Const num As String = "case when ltrim(rtrim(isnull(vou_no,''))) <> '' and ltrim(rtrim(vou_no)) not like '%[^0-9]%' " &
                              "and len(ltrim(rtrim(vou_no))) <= 18 then cast(ltrim(rtrim(vou_no)) as numeric(18,0)) end"
        Dim sql As String =
            "select isnull(max(n), 0) + 1 from (" &
            If(withDummy, " select max(" & num & ") n from dummy_VENTRY with (updlock, holdlock) where vou_type = @t and session = @s and cmp_id = @c union all ", "") &
            " select max(" & num & ") n from " & ventryTable & " with (updlock, holdlock) where vou_type = @t) x"
        Using cmd As New SqlCommand(sql, conn, trans)
            cmd.CommandTimeout = 120
            cmd.Parameters.Add("@t", SqlDbType.VarChar, 100).Value = vouType.Trim()
            cmd.Parameters.Add("@s", SqlDbType.VarChar, 20).Value = If(session, "")
            cmd.Parameters.Add("@c", SqlDbType.VarChar, 20).Value = If(cmpId, "")
            Dim o As Object = cmd.ExecuteScalar()
            Dim no As Decimal
            If o Is Nothing OrElse Convert.IsDBNull(o) OrElse Not Decimal.TryParse(Convert.ToString(o), no) OrElse no < 1D Then
                Throw New ApplicationException("The next voucher number could not be worked out.")
            End If
            Return Decimal.Truncate(no).ToString("0")
        End Using
    End Function

    ' ------------------------------------------------------------------ for the nxtvno() of the entry screens
    Private Const NumExpr As String = "case when ltrim(rtrim(isnull(vou_no,''))) <> '' and ltrim(rtrim(vou_no)) not like '%[^0-9]%' " &
                                      "and len(ltrim(rtrim(vou_no))) <= 18 then cast(ltrim(rtrim(vou_no)) as numeric(18,0)) end"

    ''' <summary>
    ''' Next number of the voucher type in VENTRY (exact voucher type), for nxtvno() of the entry screens.
    ''' During a save (a transaction is open on GMod.SqlConn) it is read inside that transaction with a lock, so two
    ''' users saving together wait for each other and never get the same number. Otherwise (showing the next number
    ''' on the screen) it is read on its own connection. Blank and non-numeric voucher numbers are ignored.
    ''' On any problem it shows the reason and returns "" - the screen then stops the save.
    ''' </summary>
    Public Shared Function NextForForm(ByVal vouType As String) As String
        Try
            If String.IsNullOrEmpty(vouType) OrElse vouType.Trim() = "" Then Return ""
            Dim tr As SqlTransaction = ActiveTransaction(GMod.SqlConn)
            Dim sql As String = "select isnull(max(" & NumExpr & "), 0) + 1 from " & GMod.VENTRY &
                                If(tr IsNot Nothing, " with (updlock, holdlock)", "") &
                                " where vou_type = @t"
            Dim value As String = vouType.Trim()
            Dim o As Object
            If tr IsNot Nothing Then
                Using cmd As New SqlCommand(sql, GMod.SqlConn, tr)
                    cmd.CommandTimeout = 120
                    cmd.Parameters.Add("@t", SqlDbType.VarChar, 100).Value = value
                    o = cmd.ExecuteScalar()
                End Using
            Else
                Using cn As New SqlConnection(GMod.Connstr)
                    cn.Open()
                    Using cmd As New SqlCommand(sql, cn)
                        cmd.CommandTimeout = 60
                        cmd.Parameters.Add("@t", SqlDbType.VarChar, 100).Value = value
                        o = cmd.ExecuteScalar()
                    End Using
                End Using
            End If
            Dim no As Decimal
            If o Is Nothing OrElse Convert.IsDBNull(o) OrElse Not Decimal.TryParse(Convert.ToString(o), no) OrElse no < 1D Then Return ""
            Return Decimal.Truncate(no).ToString("0")
        Catch ex As Exception
            Global.System.Windows.Forms.MessageBox.Show("Could not get the next voucher number:" & Environment.NewLine & ex.Message, "Voucher number",
                Global.System.Windows.Forms.MessageBoxButtons.OK, Global.System.Windows.Forms.MessageBoxIcon.Warning)
            Return ""
        End Try
    End Function

    ''' <summary>The transaction currently open on the connection (the save in progress), or Nothing.</summary>
    Private Shared Function ActiveTransaction(ByVal conn As SqlConnection) As SqlTransaction
        Try
            If conn Is Nothing OrElse conn.State <> ConnectionState.Open Then Return Nothing
            Dim f As Global.System.Reflection.BindingFlags = Global.System.Reflection.BindingFlags.NonPublic Or Global.System.Reflection.BindingFlags.Instance
            Dim inner As Object = conn.GetType().GetProperty("InnerConnection", f).GetValue(conn, Nothing)
            If inner Is Nothing Then Return Nothing
            Dim cur As Object = inner.GetType().GetProperty("CurrentTransaction", f).GetValue(inner, Nothing)
            If cur Is Nothing Then Return Nothing
            Return TryCast(cur.GetType().GetProperty("Parent", f).GetValue(cur, Nothing), SqlTransaction)
        Catch
            Return Nothing
        End Try
    End Function
End Class
