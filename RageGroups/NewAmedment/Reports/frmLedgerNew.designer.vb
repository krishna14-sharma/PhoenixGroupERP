<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLedgerNew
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
        Me.pnlInfo = New System.Windows.Forms.Panel()
        Me.pnlSelect = New System.Windows.Forms.Panel()
        Me.dg = New System.Windows.Forms.DataGridView()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.pnlType = New System.Windows.Forms.Panel()
        Me.chkArea = New System.Windows.Forms.CheckBox()
        Me.cmbAreaName = New System.Windows.Forms.ComboBox()
        Me.cmbAreaCode = New System.Windows.Forms.ComboBox()
        Me.chkOnGroup = New System.Windows.Forms.CheckBox()
        Me.chkWithOpening = New System.Windows.Forms.CheckBox()
        Me.chkShowBalance = New System.Windows.Forms.CheckBox()
        Me.chkSelect = New System.Windows.Forms.CheckBox()
        Me.lblPaper = New System.Windows.Forms.Label()
        Me.cmbPaper = New System.Windows.Forms.ComboBox()
        Me.lblGroup = New System.Windows.Forms.Label()
        Me.cmbGroup = New System.Windows.Forms.ComboBox()
        Me.lblSubGroup = New System.Windows.Forms.Label()
        Me.cmbSubGroup = New System.Windows.Forms.ComboBox()
        Me.lblAccount = New System.Windows.Forms.Label()
        Me.cmbAccName = New System.Windows.Forms.ComboBox()
        Me.cmbAccCode = New System.Windows.Forms.ComboBox()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.btnShow = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnDos = New System.Windows.Forms.Button()
        Me.btnExcel = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.rdParty = New System.Windows.Forms.RadioButton()
        Me.rdInternal = New System.Windows.Forms.RadioButton()
        Me.rdCustomer = New System.Windows.Forms.RadioButton()
        Me.rdGeneral = New System.Windows.Forms.RadioButton()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.lblHead = New System.Windows.Forms.Label()
        Me.lblSelTitle = New System.Windows.Forms.Label()
        Me.txtSelFind = New System.Windows.Forms.TextBox()
        Me.chkSelAll = New System.Windows.Forms.CheckBox()
        Me.lblSelCount = New System.Windows.Forms.Label()
        Me.chkList = New System.Windows.Forms.CheckedListBox()
        Me.lblStartPage = New System.Windows.Forms.Label()
        Me.nudStartPage = New System.Windows.Forms.NumericUpDown()
        Me.btnPrintAll = New System.Windows.Forms.Button()
        Me.btnExcelAll = New System.Windows.Forms.Button()
        Me.btnPdfAll = New System.Windows.Forms.Button()
        Me.btnDosAll = New System.Windows.Forms.Button()
        Me.lblTotals = New System.Windows.Forms.Label()
        Me.pnlOptions.SuspendLayout()
        Me.pnlInfo.SuspendLayout()
        Me.pnlSelect.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.pnlType.SuspendLayout()
        CType(Me.dg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudStartPage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlOptions
        '
        Me.pnlOptions.Controls.AddRange(New System.Windows.Forms.Control() {Me.pnlType, Me.chkArea, Me.cmbAreaName, Me.cmbAreaCode, Me.chkOnGroup, Me.chkWithOpening, Me.chkShowBalance, Me.chkSelect, Me.lblPaper, Me.cmbPaper, Me.lblGroup, Me.cmbGroup, Me.lblSubGroup, Me.cmbSubGroup, Me.lblAccount, Me.cmbAccName, Me.cmbAccCode, Me.lblFrom, Me.dtpFrom, Me.lblTo, Me.dtpTo, Me.btnShow, Me.btnPrint, Me.btnDos, Me.btnExcel, Me.btnExport, Me.btnReset, Me.btnClose, Me.lblSearch, Me.txtSearch})
        Me.pnlOptions.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlOptions.Location = New System.Drawing.Point(0, 0)
        Me.pnlOptions.Size = New System.Drawing.Size(1280, 114)
        Me.pnlOptions.Name = "pnlOptions"
        Me.pnlOptions.TabIndex = 0
        '
        'pnlType
        '
        Me.pnlType.Controls.AddRange(New System.Windows.Forms.Control() {Me.rdParty, Me.rdInternal, Me.rdCustomer, Me.rdGeneral})
        Me.pnlType.Location = New System.Drawing.Point(6, 6)
        Me.pnlType.Size = New System.Drawing.Size(350, 28)
        Me.pnlType.Name = "pnlType"
        Me.pnlType.TabIndex = 1
        '
        'rdParty
        '
        Me.rdParty.AutoSize = False
        Me.rdParty.Location = New System.Drawing.Point(0, 3)
        Me.rdParty.Size = New System.Drawing.Size(62, 22)
        Me.rdParty.Name = "rdParty"
        Me.rdParty.TabIndex = 2
        Me.rdParty.Text = "Party"
        Me.rdParty.UseVisualStyleBackColor = True
        '
        'rdInternal
        '
        Me.rdInternal.AutoSize = False
        Me.rdInternal.Location = New System.Drawing.Point(64, 3)
        Me.rdInternal.Size = New System.Drawing.Size(112, 22)
        Me.rdInternal.Name = "rdInternal"
        Me.rdInternal.TabIndex = 3
        Me.rdInternal.Text = "Internal Party"
        Me.rdInternal.UseVisualStyleBackColor = True
        '
        'rdCustomer
        '
        Me.rdCustomer.AutoSize = False
        Me.rdCustomer.Location = New System.Drawing.Point(178, 3)
        Me.rdCustomer.Size = New System.Drawing.Size(88, 22)
        Me.rdCustomer.Name = "rdCustomer"
        Me.rdCustomer.TabIndex = 4
        Me.rdCustomer.Text = "Customer"
        Me.rdCustomer.UseVisualStyleBackColor = True
        '
        'rdGeneral
        '
        Me.rdGeneral.AutoSize = False
        Me.rdGeneral.Location = New System.Drawing.Point(268, 3)
        Me.rdGeneral.Size = New System.Drawing.Size(80, 22)
        Me.rdGeneral.Checked = True
        Me.rdGeneral.TabStop = True
        Me.rdGeneral.Name = "rdGeneral"
        Me.rdGeneral.TabIndex = 5
        Me.rdGeneral.Text = "General"
        Me.rdGeneral.UseVisualStyleBackColor = True
        '
        'chkArea
        '
        Me.chkArea.AutoSize = True
        Me.chkArea.Location = New System.Drawing.Point(366, 10)
        Me.chkArea.Name = "chkArea"
        Me.chkArea.TabIndex = 6
        Me.chkArea.Text = "Area wise:"
        Me.chkArea.UseVisualStyleBackColor = True
        '
        'cmbAreaName
        '
        Me.cmbAreaName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAreaName.DropDownHeight = 320
        Me.cmbAreaName.IntegralHeight = False
        Me.cmbAreaName.FormattingEnabled = True
        Me.cmbAreaName.Location = New System.Drawing.Point(452, 7)
        Me.cmbAreaName.Size = New System.Drawing.Size(150, 24)
        Me.cmbAreaName.Name = "cmbAreaName"
        Me.cmbAreaName.TabIndex = 7
        '
        'cmbAreaCode
        '
        Me.cmbAreaCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAreaCode.DropDownHeight = 320
        Me.cmbAreaCode.IntegralHeight = False
        Me.cmbAreaCode.FormattingEnabled = True
        Me.cmbAreaCode.Location = New System.Drawing.Point(606, 7)
        Me.cmbAreaCode.Size = New System.Drawing.Size(60, 24)
        Me.cmbAreaCode.Name = "cmbAreaCode"
        Me.cmbAreaCode.TabIndex = 8
        '
        'chkOnGroup
        '
        Me.chkOnGroup.AutoSize = True
        Me.chkOnGroup.Location = New System.Drawing.Point(676, 10)
        Me.chkOnGroup.Name = "chkOnGroup"
        Me.chkOnGroup.TabIndex = 9
        Me.chkOnGroup.Text = "On group"
        Me.chkOnGroup.UseVisualStyleBackColor = True
        '
        'chkWithOpening
        '
        Me.chkWithOpening.AutoSize = True
        Me.chkWithOpening.Location = New System.Drawing.Point(762, 10)
        Me.chkWithOpening.Checked = True
        Me.chkWithOpening.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkWithOpening.Name = "chkWithOpening"
        Me.chkWithOpening.TabIndex = 10
        Me.chkWithOpening.Text = "With opening"
        Me.chkWithOpening.UseVisualStyleBackColor = True
        '
        'chkSelect
        '
        Me.chkSelect.AutoSize = True
        Me.chkSelect.Location = New System.Drawing.Point(866, 10)
        Me.chkSelect.Name = "chkSelect"
        Me.chkSelect.TabIndex = 11
        Me.chkSelect.Text = "Select many"
        Me.chkSelect.UseVisualStyleBackColor = True
        '
        'lblPaper
        '
        Me.lblPaper.AutoSize = True
        Me.lblPaper.Location = New System.Drawing.Point(962, 10)
        Me.lblPaper.UseMnemonic = False
        Me.lblPaper.Name = "lblPaper"
        Me.lblPaper.Text = "Paper:"
        '
        'cmbPaper
        '
        Me.cmbPaper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPaper.DropDownHeight = 320
        Me.cmbPaper.IntegralHeight = False
        Me.cmbPaper.FormattingEnabled = True
        Me.cmbPaper.Location = New System.Drawing.Point(1008, 7)
        Me.cmbPaper.Size = New System.Drawing.Size(145, 24)
        Me.cmbPaper.Name = "cmbPaper"
        Me.cmbPaper.TabIndex = 12
        '
        'lblGroup
        '
        Me.lblGroup.AutoSize = True
        Me.lblGroup.Location = New System.Drawing.Point(8, 46)
        Me.lblGroup.UseMnemonic = False
        Me.lblGroup.Name = "lblGroup"
        Me.lblGroup.Text = "Group:"
        '
        'cmbGroup
        '
        Me.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGroup.DropDownHeight = 320
        Me.cmbGroup.IntegralHeight = False
        Me.cmbGroup.FormattingEnabled = True
        Me.cmbGroup.Location = New System.Drawing.Point(64, 42)
        Me.cmbGroup.Size = New System.Drawing.Size(215, 24)
        Me.cmbGroup.Name = "cmbGroup"
        Me.cmbGroup.TabIndex = 13
        '
        'lblSubGroup
        '
        Me.lblSubGroup.AutoSize = True
        Me.lblSubGroup.Location = New System.Drawing.Point(288, 46)
        Me.lblSubGroup.UseMnemonic = False
        Me.lblSubGroup.Name = "lblSubGroup"
        Me.lblSubGroup.Text = "Sub group:"
        '
        'cmbSubGroup
        '
        Me.cmbSubGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSubGroup.DropDownHeight = 320
        Me.cmbSubGroup.IntegralHeight = False
        Me.cmbSubGroup.FormattingEnabled = True
        Me.cmbSubGroup.Location = New System.Drawing.Point(360, 42)
        Me.cmbSubGroup.Size = New System.Drawing.Size(170, 24)
        Me.cmbSubGroup.Name = "cmbSubGroup"
        Me.cmbSubGroup.TabIndex = 14
        '
        'lblAccount
        '
        Me.lblAccount.AutoSize = True
        Me.lblAccount.Location = New System.Drawing.Point(540, 46)
        Me.lblAccount.UseMnemonic = False
        Me.lblAccount.Name = "lblAccount"
        Me.lblAccount.Text = "Account:"
        '
        'cmbAccName
        '
        Me.cmbAccName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbAccName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbAccName.DropDownHeight = 320
        Me.cmbAccName.IntegralHeight = False
        Me.cmbAccName.FormattingEnabled = True
        Me.cmbAccName.Location = New System.Drawing.Point(604, 42)
        Me.cmbAccName.Size = New System.Drawing.Size(330, 24)
        Me.cmbAccName.Name = "cmbAccName"
        Me.cmbAccName.TabIndex = 15
        '
        'cmbAccCode
        '
        Me.cmbAccCode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbAccCode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbAccCode.DropDownHeight = 320
        Me.cmbAccCode.IntegralHeight = False
        Me.cmbAccCode.FormattingEnabled = True
        Me.cmbAccCode.Location = New System.Drawing.Point(938, 42)
        Me.cmbAccCode.Size = New System.Drawing.Size(110, 24)
        Me.cmbAccCode.Name = "cmbAccCode"
        Me.cmbAccCode.TabIndex = 16
        '
        'chkShowBalance
        '
        Me.chkShowBalance.AutoSize = True
        Me.chkShowBalance.Location = New System.Drawing.Point(1058, 45)
        Me.chkShowBalance.Checked = True
        Me.chkShowBalance.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkShowBalance.Name = "chkShowBalance"
        Me.chkShowBalance.TabIndex = 17
        Me.chkShowBalance.Text = "Show balance"
        Me.chkShowBalance.UseVisualStyleBackColor = True
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(8, 82)
        Me.lblFrom.UseMnemonic = False
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Text = "From:"
        '
        'dtpFrom
        '
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpFrom.Location = New System.Drawing.Point(64, 78)
        Me.dtpFrom.Size = New System.Drawing.Size(108, 24)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.TabIndex = 18
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(178, 82)
        Me.lblTo.UseMnemonic = False
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Text = "To:"
        '
        'dtpTo
        '
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTo.CustomFormat = "dd/MM/yyyy"
        Me.dtpTo.Location = New System.Drawing.Point(204, 78)
        Me.dtpTo.Size = New System.Drawing.Size(108, 24)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.TabIndex = 19
        '
        'btnShow
        '
        Me.btnShow.Location = New System.Drawing.Point(322, 75)
        Me.btnShow.Size = New System.Drawing.Size(72, 30)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.TabIndex = 20
        Me.btnShow.Text = "&Show"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(398, 75)
        Me.btnPrint.Size = New System.Drawing.Size(72, 30)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.TabIndex = 21
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'btnDos
        '
        Me.btnDos.Location = New System.Drawing.Point(474, 75)
        Me.btnDos.Size = New System.Drawing.Size(88, 30)
        Me.btnDos.Name = "btnDos"
        Me.btnDos.TabIndex = 22
        Me.btnDos.Text = "&DOS Print"
        Me.btnDos.UseVisualStyleBackColor = True
        '
        'btnExcel
        '
        Me.btnExcel.Location = New System.Drawing.Point(566, 75)
        Me.btnExcel.Size = New System.Drawing.Size(72, 30)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.TabIndex = 23
        Me.btnExcel.Text = "E&xcel"
        Me.btnExcel.UseVisualStyleBackColor = True
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(642, 75)
        Me.btnExport.Size = New System.Drawing.Size(86, 30)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.TabIndex = 24
        Me.btnExport.Text = "PDF / &CSV"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'btnReset
        '
        Me.btnReset.Location = New System.Drawing.Point(732, 75)
        Me.btnReset.Size = New System.Drawing.Size(66, 30)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.TabIndex = 25
        Me.btnReset.Text = "&Reset"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(802, 75)
        Me.btnClose.Size = New System.Drawing.Size(66, 30)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.TabIndex = 26
        Me.btnClose.Text = "&Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(880, 82)
        Me.lblSearch.UseMnemonic = False
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Text = "Search:"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(930, 78)
        Me.txtSearch.Size = New System.Drawing.Size(150, 24)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.TabIndex = 27
        '
        'pnlInfo
        '
        Me.pnlInfo.Controls.AddRange(New System.Windows.Forms.Control() {Me.btnBack, Me.lblHead})
        Me.pnlInfo.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlInfo.Location = New System.Drawing.Point(0, 114)
        Me.pnlInfo.Size = New System.Drawing.Size(1280, 38)
        Me.pnlInfo.Name = "pnlInfo"
        Me.pnlInfo.TabIndex = 28
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(8, 4)
        Me.btnBack.Size = New System.Drawing.Size(80, 30)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.TabIndex = 29
        Me.btnBack.Text = "< &Back"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'lblHead
        '
        Me.lblHead.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblHead.AutoEllipsis = True
        Me.lblHead.UseMnemonic = False
        Me.lblHead.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblHead.Location = New System.Drawing.Point(96, 8)
        Me.lblHead.Size = New System.Drawing.Size(1170, 24)
        Me.lblHead.Name = "lblHead"
        Me.lblHead.Text = "General Ledger"
        '
        'pnlSelect
        '
        Me.pnlSelect.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblSelTitle, Me.txtSelFind, Me.chkSelAll, Me.lblSelCount, Me.chkList, Me.lblStartPage, Me.nudStartPage, Me.btnPrintAll, Me.btnExcelAll, Me.btnPdfAll, Me.btnDosAll})
        Me.pnlSelect.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlSelect.Location = New System.Drawing.Point(980, 152)
        Me.pnlSelect.Size = New System.Drawing.Size(300, 510)
        Me.pnlSelect.Name = "pnlSelect"
        Me.pnlSelect.TabIndex = 30
        '
        'lblSelTitle
        '
        Me.lblSelTitle.AutoSize = True
        Me.lblSelTitle.Location = New System.Drawing.Point(8, 6)
        Me.lblSelTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelTitle.UseMnemonic = False
        Me.lblSelTitle.Name = "lblSelTitle"
        Me.lblSelTitle.Text = "Ledgers to print"
        '
        'txtSelFind
        '
        Me.txtSelFind.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSelFind.Location = New System.Drawing.Point(8, 32)
        Me.txtSelFind.Size = New System.Drawing.Size(284, 24)
        Me.txtSelFind.Name = "txtSelFind"
        Me.txtSelFind.TabIndex = 31
        '
        'chkSelAll
        '
        Me.chkSelAll.AutoSize = True
        Me.chkSelAll.Location = New System.Drawing.Point(8, 62)
        Me.chkSelAll.Name = "chkSelAll"
        Me.chkSelAll.TabIndex = 32
        Me.chkSelAll.Text = "Select all"
        Me.chkSelAll.UseVisualStyleBackColor = True
        '
        'lblSelCount
        '
        Me.lblSelCount.AutoSize = False
        Me.lblSelCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSelCount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSelCount.Location = New System.Drawing.Point(110, 62)
        Me.lblSelCount.Size = New System.Drawing.Size(182, 20)
        Me.lblSelCount.Name = "lblSelCount"
        Me.lblSelCount.Text = "0 selected"
        '
        'chkList
        '
        Me.chkList.CheckOnClick = True
        Me.chkList.IntegralHeight = False
        Me.chkList.FormattingEnabled = True
        Me.chkList.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkList.Location = New System.Drawing.Point(8, 88)
        Me.chkList.Size = New System.Drawing.Size(284, 238)
        Me.chkList.Name = "chkList"
        Me.chkList.TabIndex = 33
        '
        'lblStartPage
        '
        Me.lblStartPage.AutoSize = True
        Me.lblStartPage.Location = New System.Drawing.Point(8, 338)
        Me.lblStartPage.UseMnemonic = False
        Me.lblStartPage.Name = "lblStartPage"
        Me.lblStartPage.Text = "DOS page no. starts after:"
        Me.lblStartPage.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'nudStartPage
        '
        Me.nudStartPage.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.nudStartPage.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.nudStartPage.Location = New System.Drawing.Point(200, 334)
        Me.nudStartPage.Size = New System.Drawing.Size(70, 24)
        Me.nudStartPage.Name = "nudStartPage"
        Me.nudStartPage.TabIndex = 34
        '
        'btnPrintAll
        '
        Me.btnPrintAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrintAll.Location = New System.Drawing.Point(8, 366)
        Me.btnPrintAll.Size = New System.Drawing.Size(284, 30)
        Me.btnPrintAll.Name = "btnPrintAll"
        Me.btnPrintAll.TabIndex = 35
        Me.btnPrintAll.Text = "&Print ALL"
        Me.btnPrintAll.UseVisualStyleBackColor = True
        '
        'btnExcelAll
        '
        Me.btnExcelAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExcelAll.Location = New System.Drawing.Point(8, 400)
        Me.btnExcelAll.Size = New System.Drawing.Size(284, 30)
        Me.btnExcelAll.Name = "btnExcelAll"
        Me.btnExcelAll.TabIndex = 36
        Me.btnExcelAll.Text = "Export &Excel (all in one file)"
        Me.btnExcelAll.UseVisualStyleBackColor = True
        '
        'btnPdfAll
        '
        Me.btnPdfAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPdfAll.Location = New System.Drawing.Point(8, 434)
        Me.btnPdfAll.Size = New System.Drawing.Size(284, 30)
        Me.btnPdfAll.Name = "btnPdfAll"
        Me.btnPdfAll.TabIndex = 37
        Me.btnPdfAll.Text = "Export PD&F (one file per ledger)"
        Me.btnPdfAll.UseVisualStyleBackColor = True
        '
        'btnDosAll
        '
        Me.btnDosAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDosAll.Location = New System.Drawing.Point(8, 468)
        Me.btnDosAll.Size = New System.Drawing.Size(284, 30)
        Me.btnDosAll.Name = "btnDosAll"
        Me.btnDosAll.TabIndex = 38
        Me.btnDosAll.Text = "DOS Print &ALL"
        Me.btnDosAll.UseVisualStyleBackColor = True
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
        Me.dg.Location = New System.Drawing.Point(0, 152)
        Me.dg.Size = New System.Drawing.Size(980, 510)
        Me.dg.Name = "dg"
        Me.dg.TabIndex = 39
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblTotals})
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 662)
        Me.pnlBottom.Size = New System.Drawing.Size(1280, 40)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.TabIndex = 40
        '
        'lblTotals
        '
        Me.lblTotals.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotals.AutoEllipsis = True
        Me.lblTotals.UseMnemonic = False
        Me.lblTotals.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblTotals.Location = New System.Drawing.Point(10, 10)
        Me.lblTotals.Size = New System.Drawing.Size(1260, 22)
        Me.lblTotals.Name = "lblTotals"
        '
        'frmLedgerNew
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1280, 702)
        Me.Controls.Add(Me.dg)
        Me.Controls.Add(Me.pnlSelect)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.pnlInfo)
        Me.Controls.Add(Me.pnlOptions)
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(1000, 560)
        Me.Name = "frmLedgerNew"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "General Ledger"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudStartPage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlOptions.ResumeLayout(False)
        Me.pnlOptions.PerformLayout()
        Me.pnlInfo.ResumeLayout(False)
        Me.pnlInfo.PerformLayout()
        Me.pnlSelect.ResumeLayout(False)
        Me.pnlSelect.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        Me.pnlType.ResumeLayout(False)
        Me.pnlType.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlOptions As System.Windows.Forms.Panel
    Friend WithEvents pnlInfo As System.Windows.Forms.Panel
    Friend WithEvents pnlSelect As System.Windows.Forms.Panel
    Friend WithEvents dg As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents pnlType As System.Windows.Forms.Panel
    Friend WithEvents chkArea As System.Windows.Forms.CheckBox
    Friend WithEvents cmbAreaName As System.Windows.Forms.ComboBox
    Friend WithEvents cmbAreaCode As System.Windows.Forms.ComboBox
    Friend WithEvents chkOnGroup As System.Windows.Forms.CheckBox
    Friend WithEvents chkWithOpening As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowBalance As System.Windows.Forms.CheckBox
    Friend WithEvents chkSelect As System.Windows.Forms.CheckBox
    Friend WithEvents lblPaper As System.Windows.Forms.Label
    Friend WithEvents cmbPaper As System.Windows.Forms.ComboBox
    Friend WithEvents lblGroup As System.Windows.Forms.Label
    Friend WithEvents cmbGroup As System.Windows.Forms.ComboBox
    Friend WithEvents lblSubGroup As System.Windows.Forms.Label
    Friend WithEvents cmbSubGroup As System.Windows.Forms.ComboBox
    Friend WithEvents lblAccount As System.Windows.Forms.Label
    Friend WithEvents cmbAccName As System.Windows.Forms.ComboBox
    Friend WithEvents cmbAccCode As System.Windows.Forms.ComboBox
    Friend WithEvents lblFrom As System.Windows.Forms.Label
    Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents dtpTo As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents btnDos As System.Windows.Forms.Button
    Friend WithEvents btnExcel As System.Windows.Forms.Button
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents lblSearch As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents rdParty As System.Windows.Forms.RadioButton
    Friend WithEvents rdInternal As System.Windows.Forms.RadioButton
    Friend WithEvents rdCustomer As System.Windows.Forms.RadioButton
    Friend WithEvents rdGeneral As System.Windows.Forms.RadioButton
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents lblHead As System.Windows.Forms.Label
    Friend WithEvents lblSelTitle As System.Windows.Forms.Label
    Friend WithEvents txtSelFind As System.Windows.Forms.TextBox
    Friend WithEvents chkSelAll As System.Windows.Forms.CheckBox
    Friend WithEvents lblSelCount As System.Windows.Forms.Label
    Friend WithEvents chkList As System.Windows.Forms.CheckedListBox
    Friend WithEvents lblStartPage As System.Windows.Forms.Label
    Friend WithEvents nudStartPage As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnPrintAll As System.Windows.Forms.Button
    Friend WithEvents btnExcelAll As System.Windows.Forms.Button
    Friend WithEvents btnPdfAll As System.Windows.Forms.Button
    Friend WithEvents btnDosAll As System.Windows.Forms.Button
    Friend WithEvents lblTotals As System.Windows.Forms.Label
End Class
