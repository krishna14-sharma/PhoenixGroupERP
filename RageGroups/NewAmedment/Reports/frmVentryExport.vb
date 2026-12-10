Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' Export the voucher entries (VENTRY) of a period to an Excel workbook (.xlsx), leaving out chosen account
''' groups (STAFF, FARM STAFF, STAFF HO ... are ticked by default). Needs no Excel and no extra DLL.
''' Rows are read and written one by one (streamed), so big periods do not fill the memory; a sheet holds
''' up to 1,000,000 rows, more go to the next sheet. The export runs in the background and can be cancelled.
''' </summary>
Public Class frmVentryExport
    Inherits ThemedForm

    Private ReadOnly dtFrom As New DateTimePicker()
    Private ReadOnly dtTo As New DateTimePicker()
    Private ReadOnly lstGroups As New CheckedListBox()
    Private ReadOnly txtFind As New TextBox()
    Private ReadOnly chkWholeVoucher As New CheckBox()
    Private ReadOnly chkNoBankRec As New CheckBox()
    Private ReadOnly chkPosted As New CheckBox()
    Private ReadOnly btnExport As New Button()
    Private ReadOnly btnClose As New Button()
    Private ReadOnly btnStaff As New Button()
    Private ReadOnly btnNone As New Button()
    Private ReadOnly lblStatus As New Label()
    Private ReadOnly lblCount As New Label()

    Private ReadOnly _allGroups As New List(Of String)
    Private ReadOnly _excluded As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private _suppress As Boolean
    Private _busy As Boolean
    Private _cancel As Boolean

    Public Sub New()
        Text = "Export Vouchers to Excel"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(760, 600)
        MinimumSize = New Size(700, 520)
        BuildUi()
    End Sub

    ' ======================================================================== layout
    Private Sub BuildUi()
        Dim pnlTop As New Panel With {.Dock = DockStyle.Top, .Height = 118}
        Dim l1 As New Label With {.Text = "From:", .AutoSize = True, .Location = New Point(12, 16)}
        dtFrom.Format = DateTimePickerFormat.Custom : dtFrom.CustomFormat = "dd/MM/yyyy"
        dtFrom.Location = New Point(60, 12) : dtFrom.Width = 120
        Dim l2 As New Label With {.Text = "To:", .AutoSize = True, .Location = New Point(196, 16)}
        dtTo.Format = DateTimePickerFormat.Custom : dtTo.CustomFormat = "dd/MM/yyyy"
        dtTo.Location = New Point(224, 12) : dtTo.Width = 120

        chkNoBankRec.Text = "Leave out bank reconciliation entries (BANKREC)"
        chkNoBankRec.Checked = True : chkNoBankRec.AutoSize = True : chkNoBankRec.Location = New Point(12, 48)
        chkPosted.Text = "Only entries that are in the books (leave out Pay mode '-')"
        chkPosted.Checked = True : chkPosted.AutoSize = True : chkPosted.Location = New Point(12, 70)
        chkWholeVoucher.Text = "Leave out the WHOLE voucher if any line is of a left-out group (also drops the bank side)"
        chkWholeVoucher.AutoSize = True : chkWholeVoucher.Location = New Point(12, 92)
        pnlTop.Controls.AddRange(New Control() {l1, dtFrom, l2, dtTo, chkNoBankRec, chkPosted, chkWholeVoucher})

        Dim pnlMid As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(12, 4, 12, 4)}
        Dim pnlHead As New Panel With {.Dock = DockStyle.Top, .Height = 34}
        Dim l3 As New Label With {.Text = "Groups to LEAVE OUT (tick):", .AutoSize = True, .Location = New Point(0, 9),
                                  .Font = New Font(Font, FontStyle.Bold)}
        txtFind.Location = New Point(200, 5) : txtFind.Width = 170
        btnStaff.Text = "Tick STAFF groups" : btnStaff.Location = New Point(380, 3) : btnStaff.Size = New Size(130, 27)
        btnNone.Text = "Untick all" : btnNone.Location = New Point(516, 3) : btnNone.Size = New Size(90, 27)
        pnlHead.Controls.AddRange(New Control() {l3, txtFind, btnStaff, btnNone})
        lstGroups.Dock = DockStyle.Fill
        lstGroups.CheckOnClick = True
        lstGroups.IntegralHeight = False
        lblCount.Dock = DockStyle.Bottom : lblCount.Height = 22 : lblCount.TextAlign = ContentAlignment.MiddleLeft
        pnlMid.Controls.Add(lstGroups) : pnlMid.Controls.Add(lblCount) : pnlMid.Controls.Add(pnlHead)

        Dim pnlBottom As New Panel With {.Dock = DockStyle.Bottom, .Height = 76}
        lblStatus.AutoSize = False : lblStatus.Location = New Point(12, 8) : lblStatus.Size = New Size(720, 22)
        lblStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
        lblStatus.Text = "Choose the period, tick the groups to leave out, and press Export."
        btnExport.Text = "&Export to Excel" : btnExport.Size = New Size(150, 32)
        btnClose.Text = "&Close" : btnClose.Size = New Size(100, 32)
        btnExport.Anchor = AnchorStyles.Right Or AnchorStyles.Top : btnClose.Anchor = AnchorStyles.Right Or AnchorStyles.Top
        pnlBottom.Controls.AddRange(New Control() {lblStatus, btnExport, btnClose})
        AddHandler pnlBottom.Resize, Sub(s, e)
                                         btnClose.Location = New Point(pnlBottom.Width - btnClose.Width - 12, 36)
                                         btnExport.Location = New Point(btnClose.Left - btnExport.Width - 8, 36)
                                     End Sub

        Controls.Add(pnlMid) : Controls.Add(pnlBottom) : Controls.Add(pnlTop)
        AcceptButton = btnExport

        AddHandler Load, AddressOf Form_Load
        AddHandler FormClosing, AddressOf Form_Closing
        AddHandler btnExport.Click, AddressOf Export_Click
        AddHandler btnClose.Click, Sub(s, e) Close()
        AddHandler btnStaff.Click, Sub(s, e) TickStaff()
        AddHandler btnNone.Click, Sub(s, e)
                                      _excluded.Clear()
                                      FillList()
                                  End Sub
        AddHandler txtFind.TextChanged, Sub(s, e) FillList()
        AddHandler lstGroups.ItemCheck, AddressOf Groups_ItemCheck
    End Sub

    ' ======================================================================== load
    Private Sub Form_Load(ByVal sender As Object, ByVal e As EventArgs)
        Text = "Export Vouchers to Excel  [" & GMod.Cmpname & "]  " & GMod.Session
        Dim sStart As Date = If(GMod.SessionStartDate > Date.MinValue, GMod.SessionStartDate.Date, New Date(Date.Today.Year - If(Date.Today.Month < 4, 1, 0), 4, 1))
        Dim sEnd As Date = If(GMod.SessionEndDate > Date.MinValue, GMod.SessionEndDate.Date, sStart.AddYears(1).AddDays(-1))
        dtFrom.Value = sStart
        dtTo.Value = If(Date.Today > sEnd, sEnd, If(Date.Today < sStart, sStart, Date.Today))
        Try
            Using cn As New SqlConnection(GMod.Connstr)
                cn.Open()
                Using cmd As New SqlCommand("select distinct ltrim(rtrim(group_name)) from " & GMod.ACC_HEAD &
                                            " where isnull(group_name,'') <> '' order by 1", cn)
                    Using rd As SqlDataReader = cmd.ExecuteReader()
                        While rd.Read()
                            _allGroups.Add(rd.GetString(0))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(Me, "Could not read the groups: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
        ' last choice, else every STAFF group
        Dim saved As String = ReadSetting("ExcludedGroups", Nothing)
        If saved Is Nothing Then
            TickStaff()
        Else
            For Each g As String In saved.Split("|"c)
                If g.Trim() <> "" Then _excluded.Add(g.Trim())
            Next
            FillList()
        End If
    End Sub

    Private Sub TickStaff()
        For Each g As String In _allGroups
            If g.IndexOf("STAFF", StringComparison.OrdinalIgnoreCase) >= 0 Then _excluded.Add(g)
        Next
        FillList()
    End Sub

    Private Sub FillList()
        Dim f As String = txtFind.Text.Trim()
        _suppress = True
        lstGroups.BeginUpdate()
        Try
            lstGroups.Items.Clear()
            ' ticked groups first, so the choice is easy to see
            For Each g As String In _allGroups.OrderBy(Function(x) If(_excluded.Contains(x), 0, 1)).ThenBy(Function(x) x)
                If f <> "" AndAlso g.IndexOf(f, StringComparison.OrdinalIgnoreCase) < 0 Then Continue For
                lstGroups.Items.Add(g, _excluded.Contains(g))
            Next
        Finally
            lstGroups.EndUpdate()
            _suppress = False
        End Try
        UpdateCount()
    End Sub

    Private Sub Groups_ItemCheck(ByVal sender As Object, ByVal e As ItemCheckEventArgs)
        If _suppress Then Return
        Dim g As String = lstGroups.Items(e.Index).ToString()
        If e.NewValue = CheckState.Checked Then _excluded.Add(g) Else _excluded.Remove(g)
        BeginInvoke(New Action(AddressOf UpdateCount))
    End Sub

    Private Sub UpdateCount()
        Dim ex As List(Of String) = _excluded.OrderBy(Function(x) x).ToList()
        lblCount.Text = If(ex.Count = 0, "No group is left out.", ex.Count.ToString() & " group(s) left out: " & String.Join(", ", ex.ToArray()))
    End Sub

    ' ======================================================================== export
    Private Sub Export_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _busy Then
            _cancel = True
            lblStatus.Text = "Stopping..."
            Return
        End If
        If dtTo.Value.Date < dtFrom.Value.Date Then
            MessageBox.Show(Me, "'To' date is before 'From' date.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim path As String
        Using dlg As New SaveFileDialog()
            dlg.Filter = "Excel workbook (*.xlsx)|*.xlsx"
            dlg.FileName = "Vouchers " & GMod.Cmpid & " " & dtFrom.Value.ToString("dd-MM-yyyy") & " to " & dtTo.Value.ToString("dd-MM-yyyy") & ".xlsx"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            path = dlg.FileName
        End Using
        WriteSetting("ExcludedGroups", String.Join("|", _excluded.ToArray()))

        Dim sql As String = BuildSql()
        Dim fromD As Date = dtFrom.Value.Date, nextD As Date = dtTo.Value.Date.AddDays(1)
        Dim groups As List(Of String) = _excluded.ToList()
        Dim title As String = GMod.Cmpname & "  -  Vouchers from " & fromD.ToString("dd/MM/yyyy") & " to " & dtTo.Value.ToString("dd/MM/yyyy") &
                              If(groups.Count > 0, "   (left out: " & String.Join(", ", groups.OrderBy(Function(x) x).ToArray()) & ")", "")

        _busy = True : _cancel = False
        btnExport.Text = "&Stop" : btnClose.Enabled = False
        Cursor = Cursors.WaitCursor
        Dim rows As Long = 0
        Dim err As Exception = Nothing
        Dim worker As New Global.System.Threading.Thread(
            Sub()
                Try
                    rows = RunExport(path, sql, fromD, nextD, groups, title)
                Catch ex As Exception
                    err = ex
                End Try
                Try
                    BeginInvoke(New Action(Sub() Finished(path, rows, err)))
                Catch
                End Try
            End Sub)
        worker.IsBackground = True
        worker.Start()
    End Sub

    Private Sub Finished(ByVal path As String, ByVal rows As Long, ByVal err As Exception)
        _busy = False
        btnExport.Text = "&Export to Excel" : btnClose.Enabled = True
        Cursor = Cursors.Default
        If _cancel Then
            Try
                If Global.System.IO.File.Exists(path) Then Global.System.IO.File.Delete(path)
            Catch
            End Try
            lblStatus.Text = "Stopped. No file was saved."
            Return
        End If
        If err IsNot Nothing Then
            lblStatus.Text = "Export failed."
            MessageBox.Show(Me, "Export failed:" & vbCrLf & err.Message & vbCrLf & "(Is the file open in Excel? Close it and try again.)",
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        lblStatus.Text = rows.ToString("N0") & " entries saved to " & path
        If MessageBox.Show(Me, rows.ToString("N0") & " entries exported to" & vbCrLf & path & vbCrLf & vbCrLf & "Open it in Excel now?",
                           Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
            Try
                Global.System.Diagnostics.Process.Start(path)
            Catch ex As Exception
                MessageBox.Show(Me, "Could not open the file: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    Private Sub Progress(ByVal n As Long)
        Try
            BeginInvoke(New Action(Sub() lblStatus.Text = "Exporting... " & n.ToString("N0") & " entries   (press Stop to cancel)"))
        Catch
        End Try
    End Sub

    Private Sub Form_Closing(ByVal sender As Object, ByVal e As FormClosingEventArgs)
        If _busy Then
            e.Cancel = True
            MessageBox.Show(Me, "The export is still running. Press Stop first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ======================================================================== query
    ''' <summary>The group of a line: the account's current group in the master, else the group saved on the entry.</summary>
    Private Const GroupOf As String = "ltrim(rtrim(isnull(nullif(h.group_name,''), v.Group_name)))"

    Private Function BuildSql() As String
        Dim inList As New List(Of String)
        For i As Integer = 0 To _excluded.Count - 1
            inList.Add("@g" & i.ToString())
        Next
        Dim common As String = " v.Vou_date >= @from and v.Vou_date < @next" &
                               If(chkNoBankRec.Checked, " and v.vou_type <> 'BANKREC'", "") &
                               If(chkPosted.Checked, " and isnull(v.Pay_mode,'') <> '-'", "")
        Dim sql As String =
            "select v.Vou_date, v.Vou_type, v.Vou_no, v.Acc_head_code, isnull(nullif(h.account_head_name,''), v.Acc_head) acname, " & GroupOf & " grp, " &
            "       isnull(v.dramt,0) dramt, isnull(v.cramt,0) cramt, isnull(cast(v.Cheque_no as nvarchar(60)),'') chq, " &
            "       isnull(cast(v.Narration as nvarchar(max)),'') narr, isnull(cast(v.Pay_mode as nvarchar(30)),'') pmode, isnull(cast(v.Uname as nvarchar(60)),'') uname " &
            "  from " & GMod.VENTRY & " v left join " & GMod.ACC_HEAD & " h on h.account_code = v.Acc_head_code " &
            " where" & common
        If inList.Count > 0 Then
            Dim lst As String = String.Join(",", inList.ToArray())
            If chkWholeVoucher.Checked Then
                sql &= " and not exists (select 1 from " & GMod.VENTRY & " v2 left join " & GMod.ACC_HEAD & " h2 on h2.account_code = v2.Acc_head_code " &
                       "  where v2.vou_type = v.vou_type and v2.vou_no = v.vou_no and v2.Vou_date >= @from and v2.Vou_date < @next " &
                       "    and ltrim(rtrim(isnull(nullif(h2.group_name,''), v2.Group_name))) in (" & lst & "))"
            Else
                sql &= " and " & GroupOf & " not in (" & lst & ")"
            End If
        End If
        sql &= " order by v.Vou_date, v.Entry_id"
        Return sql
    End Function

    ''' <summary>Reads the entries and writes the workbook. Runs on the background thread.</summary>
    Private Function RunExport(ByVal path As String, ByVal sql As String, ByVal fromD As Date, ByVal nextD As Date,
                               ByVal groups As List(Of String), ByVal title As String) As Long
        Dim n As Long = 0
        Using cn As New SqlConnection(GMod.Connstr)
            cn.Open()
            Using cmd As New SqlCommand(sql, cn)
                cmd.CommandTimeout = 0
                cmd.Parameters.Add("@from", SqlDbType.DateTime).Value = fromD
                cmd.Parameters.Add("@next", SqlDbType.DateTime).Value = nextD
                For i As Integer = 0 To groups.Count - 1
                    cmd.Parameters.Add("@g" & i.ToString(), SqlDbType.NVarChar, 200).Value = groups(i)
                Next
                Using rd As SqlDataReader = cmd.ExecuteReader(CommandBehavior.SequentialAccess)
                    Using xw As New XlsxStreamWriter(path, title)
                        While rd.Read()
                            If _cancel Then Exit While
                            Dim vd As Object = rd.GetValue(0)
                            Dim vt As String = Convert.ToString(rd.GetValue(1))
                            Dim vn As String = Convert.ToString(rd.GetValue(2))
                            Dim code As String = Convert.ToString(rd.GetValue(3))
                            Dim nm As String = Convert.ToString(rd.GetValue(4))
                            Dim grp As String = Convert.ToString(rd.GetValue(5))
                            Dim dr As Decimal = Convert.ToDecimal(rd.GetValue(6))
                            Dim cr As Decimal = Convert.ToDecimal(rd.GetValue(7))
                            Dim chq As String = Convert.ToString(rd.GetValue(8))
                            Dim narr As String = Convert.ToString(rd.GetValue(9))
                            Dim pm As String = Convert.ToString(rd.GetValue(10))
                            Dim un As String = Convert.ToString(rd.GetValue(11))
                            xw.WriteRow(If(TypeOf vd Is Date, CType(DirectCast(vd, Date), Date?), Nothing), vt.Trim(), vn.Trim(), code.Trim(), nm.Trim(), grp.Trim(),
                                        dr, cr, If(chq.Trim() = "-" OrElse chq.Trim() = "0", "", chq.Trim()), narr.Trim(), pm.Trim(), un.Trim())
                            n += 1
                            If n Mod 2000 = 0 Then Progress(n)
                        End While
                        If Not _cancel Then xw.Finish()
                    End Using
                End Using
            End Using
        End Using
        Return n
    End Function

    ' ======================================================================== settings (remembers the left-out groups)
    Private Shared ReadOnly Property SettingsFile As String
        Get
            Return Global.System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PhoenixGroupERP",
                                                 "VentryExport_" & If(GMod.Cmpid, "") & ".ini")
        End Get
    End Property

    Private Shared Function ReadSetting(ByVal key As String, ByVal def As String) As String
        Try
            If Global.System.IO.File.Exists(SettingsFile) Then
                For Each ln As String In Global.System.IO.File.ReadAllLines(SettingsFile)
                    If ln.StartsWith(key & "=", StringComparison.OrdinalIgnoreCase) Then Return ln.Substring(key.Length + 1)
                Next
            End If
        Catch
        End Try
        Return def
    End Function

    Private Shared Sub WriteSetting(ByVal key As String, ByVal value As String)
        Try
            Dim lines As New List(Of String)
            If Global.System.IO.File.Exists(SettingsFile) Then lines.AddRange(Global.System.IO.File.ReadAllLines(SettingsFile))
            lines.RemoveAll(Function(l) l.StartsWith(key & "=", StringComparison.OrdinalIgnoreCase))
            lines.Add(key & "=" & value)
            Global.System.IO.Directory.CreateDirectory(Global.System.IO.Path.GetDirectoryName(SettingsFile))
            Global.System.IO.File.WriteAllLines(SettingsFile, lines.ToArray())
        Catch
        End Try
    End Sub

    ' ======================================================================== streaming .xlsx writer
    ''' <summary>
    ''' Writes an .xlsx file row by row: the sheet XML is deflated straight into the zip (sizes in a data
    ''' descriptor), so nothing large is kept in memory. A new sheet starts every 1,000,000 rows.
    ''' </summary>
    Private NotInheritable Class XlsxStreamWriter
        Implements IDisposable

        Private Const RowsPerSheet As Integer = 1000000
        Private Shared ReadOnly Inv As Global.System.Globalization.CultureInfo = Global.System.Globalization.CultureInfo.InvariantCulture
        Private Shared ReadOnly Heads As String() = {"Date", "Vou Type", "Vou No", "Account Code", "Account Name", "Group", "Debit", "Credit",
                                                     "Cheque No", "Narration", "Pay Mode", "Entered By"}
        Private Shared ReadOnly Widths As Double() = {11, 16, 9, 13, 38, 22, 15, 15, 12, 70, 9, 12}

        Private ReadOnly _fs As Global.System.IO.FileStream
        Private ReadOnly _entries As New List(Of ZipEntry)
        Private ReadOnly _title As String
        Private _sheetCount As Integer
        Private _rowInSheet As Integer
        Private _sheet As Global.System.IO.StreamWriter
        Private _sheetEntry As ZipEntry
        Private _crcStream As CrcCountStream
        Private _deflate As Global.System.IO.Compression.DeflateStream
        Private _done As Boolean

        Private Class ZipEntry
            Public Name As String
            Public Offset As Long
            Public Crc As UInteger
            Public CSize As Long
            Public USize As Long
        End Class

        Public Sub New(ByVal path As String, ByVal title As String)
            _title = title
            _fs = New Global.System.IO.FileStream(path, Global.System.IO.FileMode.Create, Global.System.IO.FileAccess.Write, Global.System.IO.FileShare.None, 1 << 16)
        End Sub

        ' ---------- rows
        Public Sub WriteRow(ByVal d As Date?, ByVal vt As String, ByVal vn As String, ByVal code As String, ByVal name As String, ByVal grp As String,
                            ByVal dr As Decimal, ByVal cr As Decimal, ByVal chq As String, ByVal narr As String, ByVal pm As String, ByVal un As String)
            If _sheet Is Nothing OrElse _rowInSheet >= RowsPerSheet + 2 Then StartSheet()
            _rowInSheet += 1
            Dim r As String = _rowInSheet.ToString(Inv)
            Dim w As Global.System.IO.StreamWriter = _sheet
            w.Write("<row r=""") : w.Write(r) : w.Write(""">")
            If d.HasValue Then w.Write("<c r=""A" & r & """ s=""2""><v>" & d.Value.ToOADate().ToString("R", Inv) & "</v></c>")
            Str(w, "B", r, vt)
            Dim no As Long
            If Long.TryParse(vn, Global.System.Globalization.NumberStyles.Integer, Inv, no) Then
                w.Write("<c r=""C" & r & """ s=""4""><v>" & no.ToString(Inv) & "</v></c>")
            Else
                Str(w, "C", r, vn)
            End If
            Str(w, "D", r, code) : Str(w, "E", r, name) : Str(w, "F", r, grp)
            If dr <> 0D Then w.Write("<c r=""G" & r & """ s=""3""><v>" & dr.ToString(Inv) & "</v></c>")
            If cr <> 0D Then w.Write("<c r=""H" & r & """ s=""3""><v>" & cr.ToString(Inv) & "</v></c>")
            Str(w, "I", r, chq) : Str(w, "J", r, narr) : Str(w, "K", r, pm) : Str(w, "L", r, un)
            w.Write("</row>")
        End Sub

        Private Shared Sub Str(ByVal w As Global.System.IO.StreamWriter, ByVal col As String, ByVal r As String, ByVal s As String)
            If String.IsNullOrEmpty(s) Then Return
            w.Write("<c r=""") : w.Write(col) : w.Write(r) : w.Write(""" t=""inlineStr""><is><t xml:space=""preserve"">")
            w.Write(X(s))
            w.Write("</t></is></c>")
        End Sub

        Private Shared Function X(ByVal s As String) As String
            Dim sb As Global.System.Text.StringBuilder = Nothing
            For i As Integer = 0 To s.Length - 1
                Dim c As Char = s(i)
                Dim rep As String = Nothing
                Select Case c
                    Case "&"c : rep = "&amp;"
                    Case "<"c : rep = "&lt;"
                    Case ">"c : rep = "&gt;"
                    Case """"c : rep = "&quot;"
                    Case Else
                        If AscW(c) < 32 AndAlso c <> ChrW(9) AndAlso c <> ChrW(10) AndAlso c <> ChrW(13) Then rep = " "
                End Select
                If rep IsNot Nothing AndAlso sb Is Nothing Then sb = New Global.System.Text.StringBuilder(s.Substring(0, i))
                If sb IsNot Nothing Then
                    If rep IsNot Nothing Then sb.Append(rep) Else sb.Append(c)
                End If
            Next
            Return If(sb Is Nothing, s, sb.ToString())
        End Function

        ' ---------- sheets
        Private Sub StartSheet()
            EndSheet()
            _sheetCount += 1
            _sheetEntry = BeginEntry("xl/worksheets/sheet" & _sheetCount.ToString(Inv) & ".xml")
            _sheet = New Global.System.IO.StreamWriter(_crcStream, New Global.System.Text.UTF8Encoding(False), 1 << 16)
            Dim w As Global.System.IO.StreamWriter = _sheet
            w.Write("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
            w.Write("<worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">")
            w.Write("<sheetViews><sheetView workbookViewId=""0""" & If(_sheetCount = 1, " tabSelected=""1""", "") & ">")
            w.Write("<pane ySplit=""2"" topLeftCell=""A3"" activePane=""bottomLeft"" state=""frozen""/></sheetView></sheetViews>")
            w.Write("<sheetFormatPr defaultRowHeight=""15""/><cols>")
            For i As Integer = 0 To Widths.Length - 1
                w.Write("<col min=""" & (i + 1).ToString(Inv) & """ max=""" & (i + 1).ToString(Inv) & """ width=""" & Widths(i).ToString(Inv) & """ customWidth=""1""/>")
            Next
            w.Write("</cols><sheetData>")
            w.Write("<row r=""1"">") : Str(w, "A", "1", _title) : w.Write("</row>")
            w.Write("<row r=""2"">")
            Dim cols As String = "ABCDEFGHIJKL"
            For i As Integer = 0 To Heads.Length - 1
                w.Write("<c r=""" & cols(i) & "2"" s=""1"" t=""inlineStr""><is><t>" & Heads(i) & "</t></is></c>")
            Next
            w.Write("</row>")
            _rowInSheet = 2
        End Sub

        Private Sub EndSheet()
            If _sheet Is Nothing Then Return
            Dim last As Integer = Math.Max(_rowInSheet, 2)
            _sheet.Write("</sheetData><autoFilter ref=""A2:L" & last.ToString(Inv) & """/>")
            _sheet.Write("<pageMargins left=""0.3"" right=""0.3"" top=""0.4"" bottom=""0.4"" header=""0.2"" footer=""0.2""/>")
            _sheet.Write("<pageSetup orientation=""landscape""/></worksheet>")
            _sheet.Flush()
            _sheet = Nothing
            EndEntry(_sheetEntry)
        End Sub

        Public Sub Finish()
            If _sheet Is Nothing Then StartSheet()
            EndSheet()
            Dim n As Integer = _sheetCount
            Dim ct As New Global.System.Text.StringBuilder()
            ct.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">")
            ct.Append("<Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/><Default Extension=""xml"" ContentType=""application/xml""/>")
            ct.Append("<Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>")
            ct.Append("<Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>")
            For i As Integer = 1 To n
                ct.Append("<Override PartName=""/xl/worksheets/sheet" & i.ToString(Inv) & ".xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>")
            Next
            ct.Append("</Types>")
            WholeEntry("[Content_Types].xml", ct.ToString())
            WholeEntry("_rels/.rels", "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
                       "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/></Relationships>")
            Dim wb As New Global.System.Text.StringBuilder()
            wb.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""><sheets>")
            For i As Integer = 1 To n
                wb.Append("<sheet name=""" & If(n = 1, "Vouchers", "Vouchers " & i.ToString(Inv)) & """ sheetId=""" & i.ToString(Inv) & """ r:id=""rId" & i.ToString(Inv) & """/>")
            Next
            wb.Append("</sheets><definedNames>")
            For i As Integer = 1 To n
                Dim nm As String = If(n = 1, "Vouchers", "Vouchers " & i.ToString(Inv))
                wb.Append("<definedName name=""_xlnm._FilterDatabase"" localSheetId=""" & (i - 1).ToString(Inv) & """ hidden=""1"">'" & nm & "'!$A$2:$L$2</definedName>")
                wb.Append("<definedName name=""_xlnm.Print_Titles"" localSheetId=""" & (i - 1).ToString(Inv) & """>'" & nm & "'!$2:$2</definedName>")
            Next
            wb.Append("</definedNames></workbook>")
            WholeEntry("xl/workbook.xml", wb.ToString())
            Dim rels As New Global.System.Text.StringBuilder()
            rels.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">")
            For i As Integer = 1 To n
                rels.Append("<Relationship Id=""rId" & i.ToString(Inv) & """ Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet" & i.ToString(Inv) & ".xml""/>")
            Next
            rels.Append("<Relationship Id=""rId" & (n + 1).ToString(Inv) & """ Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/></Relationships>")
            WholeEntry("xl/_rels/workbook.xml.rels", rels.ToString())
            WholeEntry("xl/styles.xml",
                "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">" &
                "<numFmts count=""2""><numFmt numFmtId=""164"" formatCode=""dd/mm/yyyy""/><numFmt numFmtId=""165"" formatCode=""#,##0.00""/></numFmts>" &
                "<fonts count=""2""><font><sz val=""10""/><name val=""Arial""/></font><font><b/><sz val=""10""/><name val=""Arial""/></font></fonts>" &
                "<fills count=""3""><fill><patternFill patternType=""none""/></fill><fill><patternFill patternType=""gray125""/></fill>" &
                "<fill><patternFill patternType=""solid""><fgColor rgb=""FFD9E1F2""/><bgColor indexed=""64""/></patternFill></fill></fills>" &
                "<borders count=""1""><border><left/><right/><top/><bottom/><diagonal/></border></borders>" &
                "<cellStyleXfs count=""1""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0""/></cellStyleXfs>" &
                "<cellXfs count=""5""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0""/>" &
                "<xf numFmtId=""0"" fontId=""1"" fillId=""2"" borderId=""0"" xfId=""0"" applyFont=""1"" applyFill=""1""/>" &
                "<xf numFmtId=""164"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1""/>" &
                "<xf numFmtId=""165"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1""/>" &
                "<xf numFmtId=""1"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1"" applyAlignment=""1""><alignment horizontal=""left""/></xf>" &
                "</cellXfs><cellStyles count=""1""><cellStyle name=""Normal"" xfId=""0"" builtinId=""0""/></cellStyles></styleSheet>")
            WriteCentralDirectory()
            _done = True
        End Sub

        ' ---------- zip (deflate, data descriptors)
        Private Function BeginEntry(ByVal name As String) As ZipEntry
            Dim e As New ZipEntry With {.Name = name, .Offset = _fs.Position}
            Dim nb As Byte() = Global.System.Text.Encoding.ASCII.GetBytes(name)
            Dim bw As New Global.System.IO.BinaryWriter(_fs)
            bw.Write(&H4034B50UI) : bw.Write(CUShort(20)) : bw.Write(CUShort(8)) : bw.Write(CUShort(8))
            bw.Write(DosTime) : bw.Write(DosDate) : bw.Write(0UI) : bw.Write(0UI) : bw.Write(0UI)
            bw.Write(CUShort(nb.Length)) : bw.Write(CUShort(0)) : bw.Write(nb)
            bw.Flush()
            _crcStream = New CrcCountStream(_fs)
            _deflate = New Global.System.IO.Compression.DeflateStream(_crcStream.Inner, Global.System.IO.Compression.CompressionMode.Compress, True)
            _crcStream.AttachDeflate(_deflate)
            Return e
        End Function

        Private Sub EndEntry(ByVal e As ZipEntry)
            Dim startData As Long = e.Offset + 30 + e.Name.Length
            _crcStream.Close()                 ' flushes and closes the deflate stream (the file stays open)
            e.Crc = _crcStream.Crc
            e.USize = _crcStream.Count
            e.CSize = _fs.Position - startData
            Dim bw As New Global.System.IO.BinaryWriter(_fs)
            bw.Write(&H8074B50UI) : bw.Write(e.Crc) : bw.Write(CUInt(e.CSize)) : bw.Write(CUInt(e.USize))
            bw.Flush()
            _entries.Add(e)
            _deflate = Nothing : _crcStream = Nothing
        End Sub

        Private Sub WholeEntry(ByVal name As String, ByVal text As String)
            Dim e As ZipEntry = BeginEntry(name)
            Dim b As Byte() = New Global.System.Text.UTF8Encoding(False).GetBytes(text)
            _crcStream.Write(b, 0, b.Length)
            EndEntry(e)
        End Sub

        Private Sub WriteCentralDirectory()
            Dim cdStart As Long = _fs.Position
            Dim bw As New Global.System.IO.BinaryWriter(_fs)
            For Each e As ZipEntry In _entries
                Dim nb As Byte() = Global.System.Text.Encoding.ASCII.GetBytes(e.Name)
                bw.Write(&H2014B50UI) : bw.Write(CUShort(20)) : bw.Write(CUShort(20)) : bw.Write(CUShort(8)) : bw.Write(CUShort(8))
                bw.Write(DosTime) : bw.Write(DosDate) : bw.Write(e.Crc) : bw.Write(CUInt(e.CSize)) : bw.Write(CUInt(e.USize))
                bw.Write(CUShort(nb.Length)) : bw.Write(CUShort(0)) : bw.Write(CUShort(0)) : bw.Write(CUShort(0)) : bw.Write(CUShort(0))
                bw.Write(0UI) : bw.Write(CUInt(e.Offset)) : bw.Write(nb)
            Next
            Dim cdSize As Long = _fs.Position - cdStart
            bw.Write(&H6054B50UI) : bw.Write(CUShort(0)) : bw.Write(CUShort(0)) : bw.Write(CUShort(_entries.Count)) : bw.Write(CUShort(_entries.Count))
            bw.Write(CUInt(cdSize)) : bw.Write(CUInt(cdStart)) : bw.Write(CUShort(0))
            bw.Flush()
        End Sub

        Private Shared ReadOnly Property DosTime As UShort
            Get
                Dim n As Date = Date.Now
                Return CUShort((n.Hour << 11) Or (n.Minute << 5) Or (n.Second \ 2))
            End Get
        End Property

        Private Shared ReadOnly Property DosDate As UShort
            Get
                Dim n As Date = Date.Now
                Return CUShort(((n.Year - 1980) << 9) Or (n.Month << 5) Or n.Day)
            End Get
        End Property

        Public Sub Dispose() Implements IDisposable.Dispose
            Try
                If Not _done AndAlso _sheet IsNot Nothing Then _sheet.Flush()
            Catch
            End Try
            _fs.Dispose()
        End Sub

        ''' <summary>Counts and CRCs the uncompressed bytes written to the deflate stream.</summary>
        Private NotInheritable Class CrcCountStream
            Inherits Global.System.IO.Stream

            Private Shared _table As UInteger()
            Private ReadOnly _file As Global.System.IO.Stream
            Private _deflate As Global.System.IO.Compression.DeflateStream
            Private _crc As UInteger = &HFFFFFFFFUI
            Public Count As Long

            Public Sub New(ByVal file As Global.System.IO.Stream)
                _file = file
                If _table Is Nothing Then
                    Dim t(255) As UInteger
                    For n As UInteger = 0 To 255UI
                        Dim c As UInteger = n
                        For k As Integer = 0 To 7
                            If (c And 1UI) <> 0 Then c = &HEDB88320UI Xor (c >> 1) Else c = c >> 1
                        Next
                        t(CInt(n)) = c
                    Next
                    _table = t
                End If
            End Sub

            ''' <summary>The file stream the deflated bytes go to.</summary>
            Public ReadOnly Property Inner As Global.System.IO.Stream
                Get
                    Return _file
                End Get
            End Property

            Public Sub AttachDeflate(ByVal d As Global.System.IO.Compression.DeflateStream)
                _deflate = d
            End Sub

            Public ReadOnly Property Crc As UInteger
                Get
                    Return _crc Xor &HFFFFFFFFUI
                End Get
            End Property

            Public Sub Update(ByVal buffer As Byte(), ByVal offset As Integer, ByVal count As Integer)
                Dim c As UInteger = _crc
                For i As Integer = offset To offset + count - 1
                    c = _table(CInt((c Xor buffer(i)) And &HFFUI)) Xor (c >> 8)
                Next
                _crc = c
                Me.Count += count
            End Sub

            Public Overrides Sub Close()
                If _deflate IsNot Nothing Then _deflate.Dispose()
                _deflate = Nothing
                _file.Flush()
            End Sub

            Public Overrides ReadOnly Property CanRead As Boolean
                Get
                    Return False
                End Get
            End Property
            Public Overrides ReadOnly Property CanSeek As Boolean
                Get
                    Return False
                End Get
            End Property
            Public Overrides ReadOnly Property CanWrite As Boolean
                Get
                    Return True
                End Get
            End Property
            Public Overrides ReadOnly Property Length As Long
                Get
                    Return Count
                End Get
            End Property
            Public Overrides Property Position As Long
                Get
                    Return Count
                End Get
                Set(ByVal value As Long)
                    Throw New NotSupportedException()
                End Set
            End Property
            Public Overrides Sub Flush()
                If _deflate IsNot Nothing Then _deflate.Flush()
            End Sub
            Public Overrides Function Read(ByVal buffer As Byte(), ByVal offset As Integer, ByVal count As Integer) As Integer
                Throw New NotSupportedException()
            End Function
            Public Overrides Function Seek(ByVal offset As Long, ByVal origin As Global.System.IO.SeekOrigin) As Long
                Throw New NotSupportedException()
            End Function
            Public Overrides Sub SetLength(ByVal value As Long)
                Throw New NotSupportedException()
            End Sub
            Public Overrides Sub Write(ByVal buffer As Byte(), ByVal offset As Integer, ByVal count As Integer)
                Update(buffer, offset, count)
                _deflate.Write(buffer, offset, count)
            End Sub
        End Class
    End Class
End Class
