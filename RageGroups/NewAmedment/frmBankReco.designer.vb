<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBankReco
    Inherits ThemedForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblBankAcc = New System.Windows.Forms.Label()
        Me.cmbBank = New System.Windows.Forms.ComboBox()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.chkPrevYear = New System.Windows.Forms.CheckBox()
        Me.lblShow = New System.Windows.Forms.Label()
        Me.cmbShow = New System.Windows.Forms.ComboBox()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblBankDate = New System.Windows.Forms.Label()
        Me.dtpBankDate = New System.Windows.Forms.DateTimePicker()
        Me.btnSetDate = New System.Windows.Forms.Button()
        Me.btnClearDate = New System.Windows.Forms.Button()
        Me.btnMarkOld = New System.Windows.Forms.Button()
        Me.btnImport = New System.Windows.Forms.Button()
        Me.dg = New System.Windows.Forms.DataGridView()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.lblBooksCap = New System.Windows.Forms.Label()
        Me.lblBooks = New System.Windows.Forms.Label()
        Me.lblUnpresentedCap = New System.Windows.Forms.Label()
        Me.lblUnpresented = New System.Windows.Forms.Label()
        Me.lblUnclearedCap = New System.Windows.Forms.Label()
        Me.lblUncleared = New System.Windows.Forms.Label()
        Me.lblBankOnlyCap = New System.Windows.Forms.Label()
        Me.lblBankOnly = New System.Windows.Forms.Label()
        Me.lblBankCap = New System.Windows.Forms.Label()
        Me.lblBank = New System.Windows.Forms.Label()
        Me.lblStatementCap = New System.Windows.Forms.Label()
        Me.txtStatement = New System.Windows.Forms.TextBox()
        Me.lblDiffCap = New System.Windows.Forms.Label()
        Me.lblDiff = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnRemoveStmt = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.pnlTop.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        CType(Me.dg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblBankAcc, Me.cmbBank, Me.lblFrom, Me.dtpFrom, Me.lblTo, Me.dtpTo, Me.chkPrevYear, Me.lblShow, Me.cmbShow, Me.btnLoad, Me.lblSearch, Me.txtSearch, Me.lblBankDate, Me.dtpBankDate, Me.btnSetDate, Me.btnClearDate, Me.btnMarkOld, Me.btnImport})
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Size = New System.Drawing.Size(1280, 82)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.TabIndex = 0
        '
        'lblBankAcc
        '
        Me.lblBankAcc.AutoSize = True
        Me.lblBankAcc.Location = New System.Drawing.Point(10, 14)
        Me.lblBankAcc.Name = "lblBankAcc"
        Me.lblBankAcc.Text = "Bank Account:"
        '
        'cmbBank
        '
        Me.cmbBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBank.FormattingEnabled = True
        Me.cmbBank.Location = New System.Drawing.Point(100, 10)
        Me.cmbBank.Size = New System.Drawing.Size(260, 24)
        Me.cmbBank.Name = "cmbBank"
        Me.cmbBank.TabIndex = 1
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(372, 14)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Text = "From:"
        '
        'dtpFrom
        '
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpFrom.Location = New System.Drawing.Point(412, 10)
        Me.dtpFrom.Size = New System.Drawing.Size(110, 24)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.TabIndex = 2
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(532, 14)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Text = "As on:"
        '
        'dtpTo
        '
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTo.CustomFormat = "dd/MM/yyyy"
        Me.dtpTo.Location = New System.Drawing.Point(578, 10)
        Me.dtpTo.Size = New System.Drawing.Size(110, 24)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.TabIndex = 3
        '
        'chkPrevYear
        '
        Me.chkPrevYear.AutoSize = True
        Me.chkPrevYear.Checked = True
        Me.chkPrevYear.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkPrevYear.Location = New System.Drawing.Point(800, 13)
        Me.chkPrevYear.Name = "chkPrevYear"
        Me.chkPrevYear.TabIndex = 4
        Me.chkPrevYear.Text = "Include last year's pending"
        Me.chkPrevYear.UseVisualStyleBackColor = True
        '
        'lblShow
        '
        Me.lblShow.AutoSize = True
        Me.lblShow.Location = New System.Drawing.Point(985, 14)
        Me.lblShow.Name = "lblShow"
        Me.lblShow.Text = "Show:"
        '
        'cmbShow
        '
        Me.cmbShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShow.FormattingEnabled = True
        Me.cmbShow.Location = New System.Drawing.Point(1027, 10)
        Me.cmbShow.Size = New System.Drawing.Size(150, 24)
        Me.cmbShow.Name = "cmbShow"
        Me.cmbShow.TabIndex = 5
        '
        'btnLoad
        '
        Me.btnLoad.Location = New System.Drawing.Point(698, 8)
        Me.btnLoad.Size = New System.Drawing.Size(90, 28)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.TabIndex = 6
        Me.btnLoad.Text = "Sh&ow"
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(10, 52)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Text = "Search:"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(100, 48)
        Me.txtSearch.Size = New System.Drawing.Size(260, 24)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.TabIndex = 7
        '
        'lblBankDate
        '
        Me.lblBankDate.AutoSize = True
        Me.lblBankDate.Location = New System.Drawing.Point(372, 52)
        Me.lblBankDate.Name = "lblBankDate"
        Me.lblBankDate.Text = "Bank date:"
        '
        'dtpBankDate
        '
        Me.dtpBankDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBankDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpBankDate.Location = New System.Drawing.Point(440, 48)
        Me.dtpBankDate.Size = New System.Drawing.Size(110, 24)
        Me.dtpBankDate.Name = "dtpBankDate"
        Me.dtpBankDate.TabIndex = 8
        '
        'btnSetDate
        '
        Me.btnSetDate.Location = New System.Drawing.Point(560, 46)
        Me.btnSetDate.Size = New System.Drawing.Size(100, 28)
        Me.btnSetDate.Name = "btnSetDate"
        Me.btnSetDate.TabIndex = 9
        Me.btnSetDate.Text = "Put &date"
        Me.btnSetDate.UseVisualStyleBackColor = True
        '
        'btnClearDate
        '
        Me.btnClearDate.Location = New System.Drawing.Point(666, 46)
        Me.btnClearDate.Size = New System.Drawing.Size(110, 28)
        Me.btnClearDate.Name = "btnClearDate"
        Me.btnClearDate.TabIndex = 10
        Me.btnClearDate.Text = "&Remove date"
        Me.btnClearDate.UseVisualStyleBackColor = True
        '
        'btnMarkOld
        '
        Me.btnMarkOld.Location = New System.Drawing.Point(782, 46)
        Me.btnMarkOld.Size = New System.Drawing.Size(170, 28)
        Me.btnMarkOld.Name = "btnMarkOld"
        Me.btnMarkOld.TabIndex = 11
        Me.btnMarkOld.Text = "&Mark old as cleared..."
        Me.btnMarkOld.UseVisualStyleBackColor = True
        '
        'btnImport
        '
        Me.btnImport.Location = New System.Drawing.Point(958, 46)
        Me.btnImport.Size = New System.Drawing.Size(210, 28)
        Me.btnImport.Name = "btnImport"
        Me.btnImport.TabIndex = 12
        Me.btnImport.Text = "&Upload bank statement..."
        Me.btnImport.UseVisualStyleBackColor = True
        '
        'dg
        '
        Me.dg.AllowUserToAddRows = False
        Me.dg.AllowUserToDeleteRows = False
        Me.dg.RowHeadersVisible = False
        Me.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dg.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystrokeOrF2
        Me.dg.Location = New System.Drawing.Point(0, 82)
        Me.dg.Size = New System.Drawing.Size(1280, 500)
        Me.dg.Name = "dg"
        Me.dg.TabIndex = 13
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblBooksCap, Me.lblBooks, Me.lblUnpresentedCap, Me.lblUnpresented, Me.lblUnclearedCap, Me.lblUncleared, Me.lblBankOnlyCap, Me.lblBankOnly, Me.lblBankCap, Me.lblBank, Me.lblStatementCap, Me.txtStatement, Me.lblDiffCap, Me.lblDiff, Me.lblStatus, Me.btnSave, Me.btnRemoveStmt, Me.btnPrint, Me.btnClose})
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 582)
        Me.pnlBottom.Size = New System.Drawing.Size(1280, 150)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.TabIndex = 14
        '
        'lblBooksCap
        '
        Me.lblBooksCap.AutoSize = False
        Me.lblBooksCap.Location = New System.Drawing.Point(12, 8)
        Me.lblBooksCap.Size = New System.Drawing.Size(250, 20)
        Me.lblBooksCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblBooksCap.Name = "lblBooksCap"
        Me.lblBooksCap.Text = "Balance as per Books"
        '
        'lblBooks
        '
        Me.lblBooks.AutoSize = False
        Me.lblBooks.Location = New System.Drawing.Point(265, 8)
        Me.lblBooks.Size = New System.Drawing.Size(170, 20)
        Me.lblBooks.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblBooks.Name = "lblBooks"
        Me.lblBooks.Text = "0.00"
        '
        'lblUnpresentedCap
        '
        Me.lblUnpresentedCap.AutoSize = False
        Me.lblUnpresentedCap.Location = New System.Drawing.Point(12, 30)
        Me.lblUnpresentedCap.Size = New System.Drawing.Size(250, 20)
        Me.lblUnpresentedCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblUnpresentedCap.Name = "lblUnpresentedCap"
        Me.lblUnpresentedCap.Text = "Add: Cheques issued, not presented"
        '
        'lblUnpresented
        '
        Me.lblUnpresented.AutoSize = False
        Me.lblUnpresented.Location = New System.Drawing.Point(265, 30)
        Me.lblUnpresented.Size = New System.Drawing.Size(170, 20)
        Me.lblUnpresented.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblUnpresented.Name = "lblUnpresented"
        Me.lblUnpresented.Text = "0.00"
        '
        'lblUnclearedCap
        '
        Me.lblUnclearedCap.AutoSize = False
        Me.lblUnclearedCap.Location = New System.Drawing.Point(12, 52)
        Me.lblUnclearedCap.Size = New System.Drawing.Size(250, 20)
        Me.lblUnclearedCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblUnclearedCap.Name = "lblUnclearedCap"
        Me.lblUnclearedCap.Text = "Less: Deposited, not cleared"
        '
        'lblUncleared
        '
        Me.lblUncleared.AutoSize = False
        Me.lblUncleared.Location = New System.Drawing.Point(265, 52)
        Me.lblUncleared.Size = New System.Drawing.Size(170, 20)
        Me.lblUncleared.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblUncleared.Name = "lblUncleared"
        Me.lblUncleared.Text = "0.00"
        '
        'lblBankOnlyCap
        '
        Me.lblBankOnlyCap.AutoSize = False
        Me.lblBankOnlyCap.Location = New System.Drawing.Point(12, 74)
        Me.lblBankOnlyCap.Size = New System.Drawing.Size(250, 20)
        Me.lblBankOnlyCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblBankOnlyCap.Name = "lblBankOnlyCap"
        Me.lblBankOnlyCap.Text = "Add/(Less): In bank, not in books"
        '
        'lblBankOnly
        '
        Me.lblBankOnly.AutoSize = False
        Me.lblBankOnly.Location = New System.Drawing.Point(265, 74)
        Me.lblBankOnly.Size = New System.Drawing.Size(170, 20)
        Me.lblBankOnly.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblBankOnly.Name = "lblBankOnly"
        Me.lblBankOnly.Text = "0.00"
        '
        'lblBankCap
        '
        Me.lblBankCap.AutoSize = False
        Me.lblBankCap.Location = New System.Drawing.Point(12, 100)
        Me.lblBankCap.Size = New System.Drawing.Size(250, 20)
        Me.lblBankCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblBankCap.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblBankCap.Name = "lblBankCap"
        Me.lblBankCap.Text = "Balance as per Bank"
        '
        'lblBank
        '
        Me.lblBank.AutoSize = False
        Me.lblBank.Location = New System.Drawing.Point(265, 100)
        Me.lblBank.Size = New System.Drawing.Size(170, 20)
        Me.lblBank.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblBank.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblBank.Name = "lblBank"
        Me.lblBank.Text = "0.00"
        '
        'lblStatementCap
        '
        Me.lblStatementCap.AutoSize = False
        Me.lblStatementCap.Location = New System.Drawing.Point(480, 12)
        Me.lblStatementCap.Size = New System.Drawing.Size(250, 20)
        Me.lblStatementCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblStatementCap.Name = "lblStatementCap"
        Me.lblStatementCap.Text = "Closing balance as per bank statement:"
        '
        'txtStatement
        '
        Me.txtStatement.Location = New System.Drawing.Point(735, 8)
        Me.txtStatement.Size = New System.Drawing.Size(150, 24)
        Me.txtStatement.Name = "txtStatement"
        Me.txtStatement.TabIndex = 15
        Me.txtStatement.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblDiffCap
        '
        Me.lblDiffCap.AutoSize = False
        Me.lblDiffCap.Location = New System.Drawing.Point(480, 44)
        Me.lblDiffCap.Size = New System.Drawing.Size(250, 20)
        Me.lblDiffCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblDiffCap.Name = "lblDiffCap"
        Me.lblDiffCap.Text = "Difference:"
        '
        'lblDiff
        '
        Me.lblDiff.AutoSize = False
        Me.lblDiff.Location = New System.Drawing.Point(735, 44)
        Me.lblDiff.Size = New System.Drawing.Size(240, 20)
        Me.lblDiff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblDiff.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblDiff.Name = "lblDiff"
        Me.lblDiff.Text = "-"
        '
        'lblStatus
        '
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.Location = New System.Drawing.Point(480, 118)
        Me.lblStatus.Size = New System.Drawing.Size(780, 22)
        Me.lblStatus.Name = "lblStatus"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Location = New System.Drawing.Point(1050, 10)
        Me.btnSave.Size = New System.Drawing.Size(100, 28)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.TabIndex = 16
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Location = New System.Drawing.Point(1160, 48)
        Me.btnPrint.Size = New System.Drawing.Size(100, 28)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.TabIndex = 17
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'btnRemoveStmt
        '
        Me.btnRemoveStmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRemoveStmt.Location = New System.Drawing.Point(1050, 84)
        Me.btnRemoveStmt.Size = New System.Drawing.Size(210, 28)
        Me.btnRemoveStmt.Name = "btnRemoveStmt"
        Me.btnRemoveStmt.TabIndex = 18
        Me.btnRemoveStmt.Text = "Remove &statement..."
        Me.btnRemoveStmt.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Location = New System.Drawing.Point(1160, 10)
        Me.btnClose.Size = New System.Drawing.Size(100, 28)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.TabIndex = 19
        Me.btnClose.Text = "&Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'frmBankReco
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1280, 732)
        Me.Controls.Add(Me.dg)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.pnlTop)
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(1100, 600)
        Me.Name = "frmBankReco"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Bank Reconciliation"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.CancelButton = Me.btnClose
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        CType(Me.dg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblBankAcc As System.Windows.Forms.Label
    Friend WithEvents cmbBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblFrom As System.Windows.Forms.Label
    Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents dtpTo As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkPrevYear As System.Windows.Forms.CheckBox
    Friend WithEvents lblShow As System.Windows.Forms.Label
    Friend WithEvents cmbShow As System.Windows.Forms.ComboBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents lblSearch As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents lblBankDate As System.Windows.Forms.Label
    Friend WithEvents dtpBankDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSetDate As System.Windows.Forms.Button
    Friend WithEvents btnClearDate As System.Windows.Forms.Button
    Friend WithEvents btnMarkOld As System.Windows.Forms.Button
    Friend WithEvents btnImport As System.Windows.Forms.Button
    Friend WithEvents dg As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents lblBooksCap As System.Windows.Forms.Label
    Friend WithEvents lblBooks As System.Windows.Forms.Label
    Friend WithEvents lblUnpresentedCap As System.Windows.Forms.Label
    Friend WithEvents lblUnpresented As System.Windows.Forms.Label
    Friend WithEvents lblUnclearedCap As System.Windows.Forms.Label
    Friend WithEvents lblUncleared As System.Windows.Forms.Label
    Friend WithEvents lblBankOnlyCap As System.Windows.Forms.Label
    Friend WithEvents lblBankOnly As System.Windows.Forms.Label
    Friend WithEvents lblBankCap As System.Windows.Forms.Label
    Friend WithEvents lblBank As System.Windows.Forms.Label
    Friend WithEvents lblStatementCap As System.Windows.Forms.Label
    Friend WithEvents txtStatement As System.Windows.Forms.TextBox
    Friend WithEvents lblDiffCap As System.Windows.Forms.Label
    Friend WithEvents lblDiff As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnRemoveStmt As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
End Class
