Option Strict On
Option Explicit On

Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

''' <summary>
''' Shows the balance of the selected account on an entry form, e.g.
'''     Balance : 1,23,456.00 Cr     After this voucher : 98,456.00 Cr
''' Balance = opening (ACC_HEAD) + all saved entries (VENTRY, BANKREC left out).
''' "After this voucher" also counts the lines already added to the grid and the amount being typed.
''' One line in the form's Load is enough:
'''     PartyBalance.Attach(Me, New Point(130, 90), cmbcode, txtDramt, txtCrmat, dgPayment, 1, 2, 3, ...)
''' </summary>
Public NotInheritable Class PartyBalance
    Private ReadOnly lbl As Label
    Private ReadOnly codeBox As ComboBox
    Private ReadOnly drBox As TextBox
    Private ReadOnly crBox As TextBox
    Private ReadOnly grid As DataGridView
    Private ReadOnly codeCol As Integer
    Private ReadOnly drCol As Integer
    Private ReadOnly crCol As Integer
    Private ReadOnly editingRow As Func(Of Integer)
    Private ReadOnly modifyVoucher As Func(Of String())
    Private ReadOnly timer As New System.Windows.Forms.Timer()

    Private cachedCode As String = Nothing
    Private cachedKey As String = Nothing
    Private cachedBal As Double = 0
    Private Shared lastError As String = ""
    Private Shared ReadOnly IndianCulture As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    ''' <param name="host">The form (or panel) the label goes on.</param>
    ''' <param name="location">Where the label goes.</param>
    ''' <param name="codeCombo">The account-code combo (cmbcode).</param>
    ''' <param name="drText">Dr amount box, or Nothing.</param>
    ''' <param name="crText">Cr amount box, or Nothing.</param>
    ''' <param name="linesGrid">Grid of lines already added, or Nothing.</param>
    ''' <param name="editingRowIndex">Row being edited in the grid (-1 when adding a new line), or Nothing.</param>
    ''' <param name="voucherBeingModified">{vou_type, vou_no} while modifying (its saved lines are left out, they are in the grid), else Nothing.</param>
    Public Shared Function Attach(ByVal host As Control, ByVal location As Point, ByVal codeCombo As ComboBox,
                                  ByVal drText As TextBox, ByVal crText As TextBox,
                                  ByVal linesGrid As DataGridView, ByVal gridCodeCol As Integer, ByVal gridDrCol As Integer, ByVal gridCrCol As Integer,
                                  Optional ByVal editingRowIndex As Func(Of Integer) = Nothing,
                                  Optional ByVal voucherBeingModified As Func(Of String()) = Nothing) As PartyBalance
        Return New PartyBalance(host, location, codeCombo, drText, crText, linesGrid, gridCodeCol, gridDrCol, gridCrCol, editingRowIndex, voucherBeingModified)
    End Function

    Private Sub New(ByVal host As Control, ByVal location As Point, ByVal codeCombo As ComboBox,
                    ByVal drText As TextBox, ByVal crText As TextBox,
                    ByVal linesGrid As DataGridView, ByVal gridCodeCol As Integer, ByVal gridDrCol As Integer, ByVal gridCrCol As Integer,
                    ByVal editingRowIndex As Func(Of Integer), ByVal voucherBeingModified As Func(Of String()))
        codeBox = codeCombo : drBox = drText : crBox = crText : grid = linesGrid
        codeCol = gridCodeCol : drCol = gridDrCol : crCol = gridCrCol
        editingRow = editingRowIndex : modifyVoucher = voucherBeingModified

        lbl = New Label()
        lbl.AutoSize = True
        lbl.Location = location
        lbl.Font = New Font("Microsoft Sans Serif", 9.75!, FontStyle.Bold)
        lbl.BackColor = Color.Transparent
        lbl.Text = ""
        host.Controls.Add(lbl)
        lbl.BringToFront()

        ' wait until typing stops before asking the database
        timer.Interval = 300
        AddHandler timer.Tick, Sub(s, e)
                                   timer.Stop()
                                   Refresh(True)
                               End Sub

        AddHandler codeBox.SelectedIndexChanged, Sub(s, e) Restart()
        AddHandler codeBox.TextChanged, Sub(s, e) Restart()
        If drBox IsNot Nothing Then AddHandler drBox.TextChanged, Sub(s, e) Refresh(False)
        If crBox IsNot Nothing Then AddHandler crBox.TextChanged, Sub(s, e) Refresh(False)
        If grid IsNot Nothing Then
            AddHandler grid.RowsAdded, Sub(s, e) Refresh(False)
            AddHandler grid.RowsRemoved, Sub(s, e) Refresh(False)
            AddHandler grid.CellValueChanged, Sub(s, e) Refresh(False)
        End If
        AddHandler host.Disposed, Sub(s, e) timer.Dispose()
        Restart()   ' show the balance of the account already selected
    End Sub

    Private Sub Restart()
        timer.Stop()
        timer.Start()
    End Sub

    ''' <summary>Reads the balance again (call after the voucher is saved).</summary>
    Public Sub Reload()
        cachedKey = Nothing
        Refresh(True)
    End Sub

    Private Sub Refresh(ByVal fromDb As Boolean)
        Dim code As String = If(codeBox.Text, "").Trim()
        If code = "" OrElse code = "-" Then
            lbl.Text = ""
            Exit Sub
        End If

        Dim mv As String() = If(modifyVoucher Is Nothing, Nothing, modifyVoucher())
        Dim key As String = code & "|" & If(mv Is Nothing, "", String.Join("|", mv))
        If key <> cachedKey Then
            If Not fromDb Then
                Restart()
                Exit Sub
            End If
            Dim bal As Double
            If Not ReadBalance(code, mv, bal) Then
                ' say why instead of staying blank
                lbl.ForeColor = Color.Red
                lbl.Text = "Balance not read: " & lastError
                cachedKey = Nothing
                Exit Sub
            End If
            cachedCode = code : cachedKey = key : cachedBal = bal
        End If

        ' lines already in the grid for this account, plus the amount being typed
        Dim pending As Double = 0
        Dim editIdx As Integer = If(editingRow Is Nothing, -1, editingRow())
        If grid IsNot Nothing Then
            For r As Integer = 0 To grid.Rows.Count - 1
                If grid.Rows(r).IsNewRow OrElse r = editIdx Then Continue For
                If String.Equals(CellText(r, codeCol), code, StringComparison.OrdinalIgnoreCase) Then
                    pending += ToNum(CellText(r, drCol)) - ToNum(CellText(r, crCol))
                End If
            Next
        End If
        If drBox IsNot Nothing Then pending += ToNum(drBox.Text)
        If crBox IsNot Nothing Then pending -= ToNum(crBox.Text)

        Dim t As String = "Balance : " & Fmt(cachedBal)
        If Math.Abs(pending) >= 0.005 Then t &= "    After : " & Fmt(cachedBal + pending)
        lbl.Text = t
        lbl.ForeColor = If(cachedBal + pending < 0, Color.Maroon, Color.DarkGreen)
    End Sub

    Private Function CellText(ByVal r As Integer, ByVal c As Integer) As String
        If c < 0 OrElse c >= grid.Columns.Count Then Return ""
        Dim v As Object = grid(c, r).Value
        Return If(v Is Nothing OrElse Convert.IsDBNull(v), "", Convert.ToString(v).Trim())
    End Function

    Private Shared Function ToNum(ByVal s As String) As Double
        Dim d As Double
        If Double.TryParse(If(s, "").Replace(",", "").Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, d) Then Return d
        Return 0
    End Function

    ''' <summary>1,23,456.00 Dr / Cr</summary>
    Public Shared Function Fmt(ByVal bal As Double) As String
        If Math.Abs(bal) < 0.005 Then Return "0.00"
        Return Math.Abs(bal).ToString("N2", IndianCulture) & If(bal > 0, " Dr", " Cr")
    End Function

    ''' <summary>Dr is +, Cr is -. Returns False if it could not be read.</summary>
    Public Shared Function ReadBalance(ByVal code As String, ByVal leaveOut As String(), ByRef bal As Double) As Boolean
        Dim sql As String =
            "select isnull((select sum(isnull(opening_dr,0) - isnull(opening_cr,0)) from " & GMod.ACC_HEAD &
            "               where account_code = @c and cmp_id = @cmp), 0) " &
            "     + isnull((select sum(isnull(dramt,0) - isnull(cramt,0)) from " & GMod.VENTRY &
            "               where Acc_head_code = @c and cmp_id = @cmp and vou_type <> 'BANKREC'" &
            If(leaveOut IsNot Nothing AndAlso leaveOut.Length >= 2, " and not (vou_type = @lt and vou_no = @ln)", "") & "), 0)"
        Try
            Using cn As New SqlConnection(GMod.Connstr)
                cn.Open()
                Using cmd As New SqlCommand(sql, cn)
                    cmd.CommandTimeout = 15
                    cmd.Parameters.Add("@c", SqlDbType.VarChar, 50).Value = code
                    cmd.Parameters.Add("@cmp", SqlDbType.VarChar, 50).Value = Convert.ToString(GMod.Cmpid)
                    If leaveOut IsNot Nothing AndAlso leaveOut.Length >= 2 Then
                        cmd.Parameters.Add("@lt", SqlDbType.VarChar, 100).Value = If(leaveOut(0), "").Trim()
                        cmd.Parameters.Add("@ln", SqlDbType.VarChar, 50).Value = If(leaveOut(1), "").Trim()
                    End If
                    bal = Convert.ToDouble(cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
                    Return True
                End Using
            End Using
        Catch ex As Exception
            lastError = ex.Message
            Return False
        End Try
    End Function
End Class
