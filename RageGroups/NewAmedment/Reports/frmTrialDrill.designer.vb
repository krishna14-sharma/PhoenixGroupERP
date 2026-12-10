<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrialDrill
    Inherits ThemedForm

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlOptions = New System.Windows.Forms.Panel()
        Me.pnlNav = New System.Windows.Forms.Panel()
        Me.dg = New System.Windows.Forms.DataGridView()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.lblAsOn = New System.Windows.Forms.Label()
        Me.dtpAsOn = New System.Windows.Forms.DateTimePicker()
        Me.pnlType = New System.Windows.Forms.Panel()
        Me.lblGroup = New System.Windows.Forms.Label()
        Me.cmbGroup = New System.Windows.Forms.ComboBox()
        Me.chkAllGroups = New System.Windows.Forms.CheckBox()
        Me.chkArea = New System.Windows.Forms.CheckBox()
        Me.cmbArea = New System.Windows.Forms.ComboBox()
        Me.btnShow = New System.Windows.Forms.Button()
        Me.pnlOpening = New System.Windows.Forms.Panel()
        Me.pnlDrCr = New System.Windows.Forms.Panel()
        Me.pnlOrder = New System.Windows.Forms.Panel()
        Me.pnlFormat = New System.Windows.Forms.Panel()
        Me.pnlView = New System.Windows.Forms.Panel()
        Me.rdGeneral = New System.Windows.Forms.RadioButton()
        Me.rdParty = New System.Windows.Forms.RadioButton()
        Me.rdCustomer = New System.Windows.Forms.RadioButton()
        Me.rdInternal = New System.Windows.Forms.RadioButton()
        Me.rdWithOpening = New System.Windows.Forms.RadioButton()
        Me.rdWithoutOpening = New System.Windows.Forms.RadioButton()
        Me.rdBoth = New System.Windows.Forms.RadioButton()
        Me.rdDr = New System.Windows.Forms.RadioButton()
        Me.rdCr = New System.Windows.Forms.RadioButton()
        Me.rdByName = New System.Windows.Forms.RadioButton()
        Me.rdByCode = New System.Windows.Forms.RadioButton()
        Me.rdAdvance = New System.Windows.Forms.RadioButton()
        Me.rdGeneralFmt = New System.Windows.Forms.RadioButton()
        Me.rdAccounts = New System.Windows.Forms.RadioButton()
        Me.rdGroups = New System.Windows.Forms.RadioButton()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.lblLedgerFrom = New System.Windows.Forms.Label()
        Me.dtpLedgerFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblPath = New System.Windows.Forms.Label()
        Me.lblTotals = New System.Windows.Forms.Label()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnDos = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.pnlOptions.SuspendLayout()
        Me.pnlNav.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.pnlType.SuspendLayout()
        Me.pnlOpening.SuspendLayout()
        Me.pnlDrCr.SuspendLayout()
        Me.pnlOrder.SuspendLayout()
        Me.pnlFormat.SuspendLayout()
        Me.pnlView.SuspendLayout()
        CType(Me.dg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlOptions
        '
        Me.pnlOptions.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblAsOn, Me.dtpAsOn, Me.pnlType, Me.lblGroup, Me.cmbGroup, Me.chkAllGroups, Me.chkArea, Me.cmbArea, Me.btnShow, Me.pnlOpening, Me.pnlDrCr, Me.pnlOrder, Me.pnlFormat, Me.pnlView})
        Me.pnlOptions.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlOptions.Location = New System.Drawing.Point(0, 0)
        Me.pnlOptions.Size = New System.Drawing.Size(1280, 82)
        Me.pnlOptions.Name = "pnlOptions"
        Me.pnlOptions.TabIndex = 0
        '
        'lblAsOn
        '
        Me.lblAsOn.AutoSize = True
        Me.lblAsOn.Location = New System.Drawing.Point(10, 15)
        Me.lblAsOn.Name = "lblAsOn"
        Me.lblAsOn.Text = "Trial as on:"
        '
        'dtpAsOn
        '
        Me.dtpAsOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpAsOn.CustomFormat = "dd/MM/yyyy"
        Me.dtpAsOn.Location = New System.Drawing.Point(85, 11)
        Me.dtpAsOn.Size = New System.Drawing.Size(110, 24)
        Me.dtpAsOn.Name = "dtpAsOn"
        Me.dtpAsOn.TabIndex = 1
        '
        'dtpAsOn
        '
        Me.dtpAsOn.Size = New System.Drawing.Size(105, 24)
        '
        'pnlType
        '
        Me.pnlType.Controls.AddRange(New System.Windows.Forms.Control() {Me.rdGeneral, Me.rdParty, Me.rdCustomer, Me.rdInternal})
        Me.pnlType.Location = New System.Drawing.Point(198, 9)
        Me.pnlType.Size = New System.Drawing.Size(340, 28)
        Me.pnlType.Name = "pnlType"
        Me.pnlType.TabIndex = 2
        '
        'rdGeneral
        '
        Me.rdGeneral.AutoSize = False
        Me.rdGeneral.Location = New System.Drawing.Point(0, 3)
        Me.rdGeneral.Size = New System.Drawing.Size(76, 22)
        Me.rdGeneral.Checked = True
        Me.rdGeneral.TabStop = True
        Me.rdGeneral.Name = "rdGeneral"
        Me.rdGeneral.TabIndex = 3
        Me.rdGeneral.Text = "General"
        Me.rdGeneral.UseVisualStyleBackColor = True
        '
        'rdParty
        '
        Me.rdParty.AutoSize = False
        Me.rdParty.Location = New System.Drawing.Point(78, 3)
        Me.rdParty.Size = New System.Drawing.Size(60, 22)
        Me.rdParty.Name = "rdParty"
        Me.rdParty.TabIndex = 4
        Me.rdParty.Text = "Party"
        Me.rdParty.UseVisualStyleBackColor = True
        '
        'rdCustomer
        '
        Me.rdCustomer.AutoSize = False
        Me.rdCustomer.Location = New System.Drawing.Point(140, 3)
        Me.rdCustomer.Size = New System.Drawing.Size(88, 22)
        Me.rdCustomer.Name = "rdCustomer"
        Me.rdCustomer.TabIndex = 5
        Me.rdCustomer.Text = "Customer"
        Me.rdCustomer.UseVisualStyleBackColor = True
        '
        'rdInternal
        '
        Me.rdInternal.AutoSize = False
        Me.rdInternal.Location = New System.Drawing.Point(230, 3)
        Me.rdInternal.Size = New System.Drawing.Size(108, 22)
        Me.rdInternal.Name = "rdInternal"
        Me.rdInternal.TabIndex = 6
        Me.rdInternal.Text = "Internal Party"
        Me.rdInternal.UseVisualStyleBackColor = True
        '
        'lblGroup
        '
        Me.lblGroup.AutoSize = True
        Me.lblGroup.Location = New System.Drawing.Point(545, 15)
        Me.lblGroup.Name = "lblGroup"
        Me.lblGroup.Text = "Group:"
        '
        'cmbGroup
        '
        Me.cmbGroup.FormattingEnabled = True
        Me.cmbGroup.Location = New System.Drawing.Point(590, 11)
        Me.cmbGroup.Size = New System.Drawing.Size(190, 24)
        Me.cmbGroup.Name = "cmbGroup"
        Me.cmbGroup.TabIndex = 7
        '
        'chkAllGroups
        '
        Me.chkAllGroups.AutoSize = True
        Me.chkAllGroups.Location = New System.Drawing.Point(790, 14)
        Me.chkAllGroups.Name = "chkAllGroups"
        Me.chkAllGroups.TabIndex = 8
        Me.chkAllGroups.Text = "All groups"
        Me.chkAllGroups.UseVisualStyleBackColor = True
        '
        'chkArea
        '
        Me.chkArea.AutoSize = True
        Me.chkArea.Location = New System.Drawing.Point(882, 14)
        Me.chkArea.Name = "chkArea"
        Me.chkArea.TabIndex = 9
        Me.chkArea.Text = "Area:"
        Me.chkArea.UseVisualStyleBackColor = True
        '
        'cmbArea
        '
        Me.cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbArea.FormattingEnabled = True
        Me.cmbArea.Location = New System.Drawing.Point(937, 11)
        Me.cmbArea.Size = New System.Drawing.Size(118, 24)
        Me.cmbArea.Name = "cmbArea"
        Me.cmbArea.TabIndex = 10
        '
        'btnShow
        '
        Me.btnShow.Location = New System.Drawing.Point(1062, 8)
        Me.btnShow.Size = New System.Drawing.Size(90, 30)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.TabIndex = 11
        Me.btnShow.Text = "&Show"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'pnlOpening
        '
        Me.pnlOpening.Controls.AddRange(New System.Windows.Forms.Control() {Me.rdWithOpening, Me.rdWithoutOpening})
        Me.pnlOpening.Location = New System.Drawing.Point(8, 46)
        Me.pnlOpening.Size = New System.Drawing.Size(230, 28)
        Me.pnlOpening.Name = "pnlOpening"
        Me.pnlOpening.TabIndex = 12
        '
        'rdWithOpening
        '
        Me.rdWithOpening.AutoSize = False
        Me.rdWithOpening.Location = New System.Drawing.Point(0, 3)
        Me.rdWithOpening.Size = New System.Drawing.Size(108, 22)
        Me.rdWithOpening.Checked = True
        Me.rdWithOpening.TabStop = True
        Me.rdWithOpening.Name = "rdWithOpening"
        Me.rdWithOpening.TabIndex = 13
        Me.rdWithOpening.Text = "With opening"
        Me.rdWithOpening.UseVisualStyleBackColor = True
        '
        'rdWithoutOpening
        '
        Me.rdWithoutOpening.AutoSize = False
        Me.rdWithoutOpening.Location = New System.Drawing.Point(110, 3)
        Me.rdWithoutOpening.Size = New System.Drawing.Size(118, 22)
        Me.rdWithoutOpening.Name = "rdWithoutOpening"
        Me.rdWithoutOpening.TabIndex = 14
        Me.rdWithoutOpening.Text = "Without opening"
        Me.rdWithoutOpening.UseVisualStyleBackColor = True
        '
        'pnlDrCr
        '
        Me.pnlDrCr.Controls.AddRange(New System.Windows.Forms.Control() {Me.rdBoth, Me.rdDr, Me.rdCr})
        Me.pnlDrCr.Location = New System.Drawing.Point(246, 46)
        Me.pnlDrCr.Size = New System.Drawing.Size(170, 28)
        Me.pnlDrCr.Name = "pnlDrCr"
        Me.pnlDrCr.TabIndex = 15
        '
        'rdBoth
        '
        Me.rdBoth.AutoSize = False
        Me.rdBoth.Location = New System.Drawing.Point(0, 3)
        Me.rdBoth.Size = New System.Drawing.Size(73, 22)
        Me.rdBoth.Checked = True
        Me.rdBoth.TabStop = True
        Me.rdBoth.Name = "rdBoth"
        Me.rdBoth.TabIndex = 16
        Me.rdBoth.Text = "Dr && Cr"
        Me.rdBoth.UseVisualStyleBackColor = True
        '
        'rdDr
        '
        Me.rdDr.AutoSize = False
        Me.rdDr.Location = New System.Drawing.Point(75, 3)
        Me.rdDr.Size = New System.Drawing.Size(43, 22)
        Me.rdDr.Name = "rdDr"
        Me.rdDr.TabIndex = 17
        Me.rdDr.Text = "Dr"
        Me.rdDr.UseVisualStyleBackColor = True
        '
        'rdCr
        '
        Me.rdCr.AutoSize = False
        Me.rdCr.Location = New System.Drawing.Point(120, 3)
        Me.rdCr.Size = New System.Drawing.Size(45, 22)
        Me.rdCr.Name = "rdCr"
        Me.rdCr.TabIndex = 18
        Me.rdCr.Text = "Cr"
        Me.rdCr.UseVisualStyleBackColor = True
        '
        'pnlOrder
        '
        Me.pnlOrder.Controls.AddRange(New System.Windows.Forms.Control() {Me.rdByName, Me.rdByCode})
        Me.pnlOrder.Location = New System.Drawing.Point(424, 46)
        Me.pnlOrder.Size = New System.Drawing.Size(170, 28)
        Me.pnlOrder.Name = "pnlOrder"
        Me.pnlOrder.TabIndex = 19
        '
        'rdByName
        '
        Me.rdByName.AutoSize = False
        Me.rdByName.Location = New System.Drawing.Point(0, 3)
        Me.rdByName.Size = New System.Drawing.Size(83, 22)
        Me.rdByName.Checked = True
        Me.rdByName.TabStop = True
        Me.rdByName.Name = "rdByName"
        Me.rdByName.TabIndex = 20
        Me.rdByName.Text = "By name"
        Me.rdByName.UseVisualStyleBackColor = True
        '
        'rdByCode
        '
        Me.rdByCode.AutoSize = False
        Me.rdByCode.Location = New System.Drawing.Point(85, 3)
        Me.rdByCode.Size = New System.Drawing.Size(83, 22)
        Me.rdByCode.Name = "rdByCode"
        Me.rdByCode.TabIndex = 21
        Me.rdByCode.Text = "By code"
        Me.rdByCode.UseVisualStyleBackColor = True
        '
        'pnlFormat
        '
        Me.pnlFormat.Controls.AddRange(New System.Windows.Forms.Control() {Me.rdAdvance, Me.rdGeneralFmt})
        Me.pnlFormat.Location = New System.Drawing.Point(602, 46)
        Me.pnlFormat.Size = New System.Drawing.Size(260, 28)
        Me.pnlFormat.Name = "pnlFormat"
        Me.pnlFormat.TabIndex = 22
        '
        'rdAdvance
        '
        Me.rdAdvance.AutoSize = False
        Me.rdAdvance.Location = New System.Drawing.Point(0, 3)
        Me.rdAdvance.Size = New System.Drawing.Size(128, 22)
        Me.rdAdvance.Checked = True
        Me.rdAdvance.TabStop = True
        Me.rdAdvance.Name = "rdAdvance"
        Me.rdAdvance.TabIndex = 23
        Me.rdAdvance.Text = "Advance format"
        Me.rdAdvance.UseVisualStyleBackColor = True
        '
        'rdGeneralFmt
        '
        Me.rdGeneralFmt.AutoSize = False
        Me.rdGeneralFmt.Location = New System.Drawing.Point(130, 3)
        Me.rdGeneralFmt.Size = New System.Drawing.Size(128, 22)
        Me.rdGeneralFmt.Name = "rdGeneralFmt"
        Me.rdGeneralFmt.TabIndex = 24
        Me.rdGeneralFmt.Text = "General format"
        Me.rdGeneralFmt.UseVisualStyleBackColor = True
        '
        'pnlView
        '
        Me.pnlView.Controls.AddRange(New System.Windows.Forms.Control() {Me.rdAccounts, Me.rdGroups})
        Me.pnlView.Location = New System.Drawing.Point(870, 46)
        Me.pnlView.Size = New System.Drawing.Size(230, 28)
        Me.pnlView.Name = "pnlView"
        Me.pnlView.TabIndex = 25
        '
        'rdAccounts
        '
        Me.rdAccounts.AutoSize = False
        Me.rdAccounts.Location = New System.Drawing.Point(0, 3)
        Me.rdAccounts.Size = New System.Drawing.Size(93, 22)
        Me.rdAccounts.Checked = True
        Me.rdAccounts.TabStop = True
        Me.rdAccounts.Name = "rdAccounts"
        Me.rdAccounts.TabIndex = 26
        Me.rdAccounts.Text = "Accounts"
        Me.rdAccounts.UseVisualStyleBackColor = True
        '
        'rdGroups
        '
        Me.rdGroups.AutoSize = False
        Me.rdGroups.Location = New System.Drawing.Point(95, 3)
        Me.rdGroups.Size = New System.Drawing.Size(133, 22)
        Me.rdGroups.Name = "rdGroups"
        Me.rdGroups.TabIndex = 27
        Me.rdGroups.Text = "Group summary"
        Me.rdGroups.UseVisualStyleBackColor = True
        '
        'pnlNav
        '
        Me.pnlNav.Controls.AddRange(New System.Windows.Forms.Control() {Me.btnBack, Me.lblLedgerFrom, Me.dtpLedgerFrom, Me.lblSearch, Me.txtSearch, Me.lblPath})
        Me.pnlNav.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlNav.Location = New System.Drawing.Point(0, 82)
        Me.pnlNav.Size = New System.Drawing.Size(1280, 40)
        Me.pnlNav.Name = "pnlNav"
        Me.pnlNav.TabIndex = 28
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(8, 5)
        Me.btnBack.Size = New System.Drawing.Size(90, 30)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.TabIndex = 29
        Me.btnBack.Text = "< &Back"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'lblPath
        '
        Me.lblPath.AutoSize = True
        Me.lblPath.Location = New System.Drawing.Point(108, 10)
        Me.lblPath.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPath.Name = "lblPath"
        Me.lblPath.Text = "Trial Balance"
        '
        'lblPath
        '
        Me.lblPath.AutoSize = False
        Me.lblPath.AutoEllipsis = True
        Me.lblPath.Location = New System.Drawing.Point(108, 8)
        Me.lblPath.Size = New System.Drawing.Size(640, 24)
        '
        'lblLedgerFrom
        '
        Me.lblLedgerFrom.AutoSize = True
        Me.lblLedgerFrom.Location = New System.Drawing.Point(800, 12)
        Me.lblLedgerFrom.Name = "lblLedgerFrom"
        Me.lblLedgerFrom.Text = "Ledger from:"
        '
        'dtpLedgerFrom
        '
        Me.dtpLedgerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpLedgerFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpLedgerFrom.Location = New System.Drawing.Point(878, 8)
        Me.dtpLedgerFrom.Size = New System.Drawing.Size(110, 24)
        Me.dtpLedgerFrom.Name = "dtpLedgerFrom"
        Me.dtpLedgerFrom.TabIndex = 30
        Me.lblLedgerFrom.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpLedgerFrom.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(1030, 12)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Text = "Search:"
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.Location = New System.Drawing.Point(1082, 8)
        Me.txtSearch.Size = New System.Drawing.Size(190, 24)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.TabIndex = 31
        Me.lblSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'dg
        '
        Me.dg.AllowUserToAddRows = False
        Me.dg.AllowUserToDeleteRows = False
        Me.dg.AllowUserToResizeRows = False
        Me.dg.ReadOnly = True
        Me.dg.RowHeadersVisible = False
        Me.dg.MultiSelect = False
        Me.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dg.StandardTab = True
        Me.dg.Location = New System.Drawing.Point(0, 122)
        Me.dg.Size = New System.Drawing.Size(1280, 540)
        Me.dg.Name = "dg"
        Me.dg.TabIndex = 32
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblTotals, Me.btnPrint, Me.btnDos, Me.btnExport, Me.btnClose})
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 662)
        Me.pnlBottom.Size = New System.Drawing.Size(1280, 48)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.TabIndex = 33
        '
        'lblTotals
        '
        Me.lblTotals.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotals.AutoEllipsis = True
        Me.lblTotals.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTotals.Location = New System.Drawing.Point(10, 14)
        Me.lblTotals.Size = New System.Drawing.Size(800, 22)
        Me.lblTotals.Name = "lblTotals"
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Location = New System.Drawing.Point(830, 9)
        Me.btnPrint.Size = New System.Drawing.Size(100, 30)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.TabIndex = 34
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'btnDos
        '
        Me.btnDos.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDos.Location = New System.Drawing.Point(936, 9)
        Me.btnDos.Size = New System.Drawing.Size(105, 30)
        Me.btnDos.Name = "btnDos"
        Me.btnDos.TabIndex = 35
        Me.btnDos.Text = "&DOS Print"
        Me.btnDos.UseVisualStyleBackColor = True
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.Location = New System.Drawing.Point(1047, 9)
        Me.btnExport.Size = New System.Drawing.Size(105, 30)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.TabIndex = 36
        Me.btnExport.Text = "E&xport"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Location = New System.Drawing.Point(1158, 9)
        Me.btnClose.Size = New System.Drawing.Size(110, 30)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.TabIndex = 37
        Me.btnClose.Text = "&Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'frmTrialDrill
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1280, 710)
        Me.Controls.Add(Me.dg)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.pnlNav)
        Me.Controls.Add(Me.pnlOptions)
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(1100, 600)
        Me.Name = "frmTrialDrill"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Trial Balance (drill down)"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlOptions.ResumeLayout(False)
        Me.pnlOptions.PerformLayout()
        Me.pnlNav.ResumeLayout(False)
        Me.pnlNav.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        Me.pnlType.ResumeLayout(False)
        Me.pnlType.PerformLayout()
        Me.pnlOpening.ResumeLayout(False)
        Me.pnlOpening.PerformLayout()
        Me.pnlDrCr.ResumeLayout(False)
        Me.pnlDrCr.PerformLayout()
        Me.pnlOrder.ResumeLayout(False)
        Me.pnlOrder.PerformLayout()
        Me.pnlFormat.ResumeLayout(False)
        Me.pnlFormat.PerformLayout()
        Me.pnlView.ResumeLayout(False)
        Me.pnlView.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlOptions As System.Windows.Forms.Panel
    Friend WithEvents pnlNav As System.Windows.Forms.Panel
    Friend WithEvents dg As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents lblAsOn As System.Windows.Forms.Label
    Friend WithEvents dtpAsOn As System.Windows.Forms.DateTimePicker
    Friend WithEvents pnlType As System.Windows.Forms.Panel
    Friend WithEvents lblGroup As System.Windows.Forms.Label
    Friend WithEvents cmbGroup As System.Windows.Forms.ComboBox
    Friend WithEvents chkAllGroups As System.Windows.Forms.CheckBox
    Friend WithEvents chkArea As System.Windows.Forms.CheckBox
    Friend WithEvents cmbArea As System.Windows.Forms.ComboBox
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents pnlOpening As System.Windows.Forms.Panel
    Friend WithEvents pnlDrCr As System.Windows.Forms.Panel
    Friend WithEvents pnlOrder As System.Windows.Forms.Panel
    Friend WithEvents pnlFormat As System.Windows.Forms.Panel
    Friend WithEvents pnlView As System.Windows.Forms.Panel
    Friend WithEvents rdGeneral As System.Windows.Forms.RadioButton
    Friend WithEvents rdParty As System.Windows.Forms.RadioButton
    Friend WithEvents rdCustomer As System.Windows.Forms.RadioButton
    Friend WithEvents rdInternal As System.Windows.Forms.RadioButton
    Friend WithEvents rdWithOpening As System.Windows.Forms.RadioButton
    Friend WithEvents rdWithoutOpening As System.Windows.Forms.RadioButton
    Friend WithEvents rdBoth As System.Windows.Forms.RadioButton
    Friend WithEvents rdDr As System.Windows.Forms.RadioButton
    Friend WithEvents rdCr As System.Windows.Forms.RadioButton
    Friend WithEvents rdByName As System.Windows.Forms.RadioButton
    Friend WithEvents rdByCode As System.Windows.Forms.RadioButton
    Friend WithEvents rdAdvance As System.Windows.Forms.RadioButton
    Friend WithEvents rdGeneralFmt As System.Windows.Forms.RadioButton
    Friend WithEvents rdAccounts As System.Windows.Forms.RadioButton
    Friend WithEvents rdGroups As System.Windows.Forms.RadioButton
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents lblLedgerFrom As System.Windows.Forms.Label
    Friend WithEvents dtpLedgerFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSearch As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents lblPath As System.Windows.Forms.Label
    Friend WithEvents lblTotals As System.Windows.Forms.Label
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents btnDos As System.Windows.Forms.Button
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
End Class
