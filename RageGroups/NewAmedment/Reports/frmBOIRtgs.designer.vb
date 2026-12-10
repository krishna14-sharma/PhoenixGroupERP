<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBOIRtgs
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
        Me.lblBankCaption = New System.Windows.Forms.Label()
        Me.cmbBank = New System.Windows.Forms.ComboBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.pnlLeft = New System.Windows.Forms.Panel()
        Me.lblVouchers = New System.Windows.Forms.Label()
        Me.dgVouchers = New System.Windows.Forms.DataGridView()
        Me.btnShow = New System.Windows.Forms.Button()
        Me.grpSlip = New System.Windows.Forms.GroupBox()
        Me.lblRemitter = New System.Windows.Forms.Label()
        Me.txtRemitter = New System.Windows.Forms.TextBox()
        Me.lblRemitterAc = New System.Windows.Forms.Label()
        Me.txtRemitterAc = New System.Windows.Forms.TextBox()
        Me.lblOurBranch = New System.Windows.Forms.Label()
        Me.txtOurBranch = New System.Windows.Forms.TextBox()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.txtFrom = New System.Windows.Forms.TextBox()
        Me.lblRemAddress = New System.Windows.Forms.Label()
        Me.txtRemAddress = New System.Windows.Forms.TextBox()
        Me.lblMobile = New System.Windows.Forms.Label()
        Me.txtMobile = New System.Windows.Forms.TextBox()
        Me.lblSignatory = New System.Windows.Forms.Label()
        Me.txtSignatory = New System.Windows.Forms.TextBox()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.lblParty = New System.Windows.Forms.Label()
        Me.cmbParty = New System.Windows.Forms.ComboBox()
        Me.lblPartyBank = New System.Windows.Forms.Label()
        Me.cmbPartyBank = New System.Windows.Forms.ComboBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblBenAc = New System.Windows.Forms.Label()
        Me.txtBenAc = New System.Windows.Forms.TextBox()
        Me.lblIfsc = New System.Windows.Forms.Label()
        Me.txtIfsc = New System.Windows.Forms.TextBox()
        Me.lblBenBank = New System.Windows.Forms.Label()
        Me.txtBenBank = New System.Windows.Forms.TextBox()
        Me.lblBenBranch = New System.Windows.Forms.Label()
        Me.txtBenBranch = New System.Windows.Forms.TextBox()
        Me.lblChqNo = New System.Windows.Forms.Label()
        Me.txtChqNo = New System.Windows.Forms.TextBox()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.lblWords = New System.Windows.Forms.Label()
        Me.txtWords = New System.Windows.Forms.TextBox()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.lblOffX = New System.Windows.Forms.Label()
        Me.nudOffsetX = New System.Windows.Forms.NumericUpDown()
        Me.lblOffY = New System.Windows.Forms.Label()
        Me.nudOffsetY = New System.Windows.Forms.NumericUpDown()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnPreview = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.picPreview = New System.Windows.Forms.PictureBox()
        Me.pnlTop.SuspendLayout()
        Me.pnlLeft.SuspendLayout()
        CType(Me.dgVouchers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpSlip.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        CType(Me.nudOffsetX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudOffsetY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picPreview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.Controls.Add(Me.lblBankCaption)
        Me.pnlTop.Controls.Add(Me.cmbBank)
        Me.pnlTop.Controls.Add(Me.lblSearch)
        Me.pnlTop.Controls.Add(Me.txtSearch)
        Me.pnlTop.Controls.Add(Me.btnRefresh)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlTop.Size = New System.Drawing.Size(1280, 46)
        Me.pnlTop.TabIndex = 0
        '
        'lblBankCaption
        '
        Me.lblBankCaption.AutoSize = True
        Me.lblBankCaption.Location = New System.Drawing.Point(12, 15)
        Me.lblBankCaption.Name = "lblBankCaption"
        Me.lblBankCaption.Size = New System.Drawing.Size(105, 13)
        Me.lblBankCaption.TabIndex = 0
        Me.lblBankCaption.Text = "Bank Account (BOI):"
        '
        'cmbBank
        '
        Me.cmbBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBank.FormattingEnabled = True
        Me.cmbBank.Location = New System.Drawing.Point(140, 11)
        Me.cmbBank.Name = "cmbBank"
        Me.cmbBank.Size = New System.Drawing.Size(320, 21)
        Me.cmbBank.TabIndex = 1
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(480, 15)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(44, 13)
        Me.lblSearch.TabIndex = 2
        Me.lblSearch.Text = "Search:"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(532, 11)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(220, 20)
        Me.txtSearch.TabIndex = 2
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(762, 9)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 28)
        Me.btnRefresh.TabIndex = 3
        Me.btnRefresh.Text = "&Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'pnlLeft
        '
        Me.pnlLeft.AutoScroll = True
        Me.pnlLeft.Controls.Add(Me.lblVouchers)
        Me.pnlLeft.Controls.Add(Me.dgVouchers)
        Me.pnlLeft.Controls.Add(Me.btnShow)
        Me.pnlLeft.Controls.Add(Me.grpSlip)
        Me.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlLeft.Location = New System.Drawing.Point(0, 46)
        Me.pnlLeft.Name = "pnlLeft"
        Me.pnlLeft.Size = New System.Drawing.Size(500, 653)
        Me.pnlLeft.TabIndex = 1
        '
        'lblVouchers
        '
        Me.lblVouchers.AutoSize = True
        Me.lblVouchers.Location = New System.Drawing.Point(10, 6)
        Me.lblVouchers.Name = "lblVouchers"
        Me.lblVouchers.Size = New System.Drawing.Size(223, 13)
        Me.lblVouchers.TabIndex = 0
        Me.lblVouchers.Text = "Bank vouchers (double-click or Enter to load):"
        '
        'dgVouchers
        '
        Me.dgVouchers.AllowUserToAddRows = False
        Me.dgVouchers.AllowUserToDeleteRows = False
        Me.dgVouchers.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgVouchers.Location = New System.Drawing.Point(10, 26)
        Me.dgVouchers.MultiSelect = False
        Me.dgVouchers.Name = "dgVouchers"
        Me.dgVouchers.ReadOnly = True
        Me.dgVouchers.RowHeadersVisible = False
        Me.dgVouchers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgVouchers.Size = New System.Drawing.Size(460, 170)
        Me.dgVouchers.TabIndex = 0
        '
        'btnShow
        '
        Me.btnShow.Location = New System.Drawing.Point(370, 200)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(100, 28)
        Me.btnShow.TabIndex = 1
        Me.btnShow.Text = "&Show"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'grpSlip
        '
        Me.grpSlip.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpSlip.Controls.Add(Me.lblRemitter)
        Me.grpSlip.Controls.Add(Me.txtRemitter)
        Me.grpSlip.Controls.Add(Me.lblRemitterAc)
        Me.grpSlip.Controls.Add(Me.txtRemitterAc)
        Me.grpSlip.Controls.Add(Me.lblOurBranch)
        Me.grpSlip.Controls.Add(Me.txtOurBranch)
        Me.grpSlip.Controls.Add(Me.lblFrom)
        Me.grpSlip.Controls.Add(Me.txtFrom)
        Me.grpSlip.Controls.Add(Me.lblRemAddress)
        Me.grpSlip.Controls.Add(Me.txtRemAddress)
        Me.grpSlip.Controls.Add(Me.lblMobile)
        Me.grpSlip.Controls.Add(Me.txtMobile)
        Me.grpSlip.Controls.Add(Me.lblSignatory)
        Me.grpSlip.Controls.Add(Me.txtSignatory)
        Me.grpSlip.Controls.Add(Me.lblDate)
        Me.grpSlip.Controls.Add(Me.dtpDate)
        Me.grpSlip.Controls.Add(Me.lblParty)
        Me.grpSlip.Controls.Add(Me.cmbParty)
        Me.grpSlip.Controls.Add(Me.lblPartyBank)
        Me.grpSlip.Controls.Add(Me.cmbPartyBank)
        Me.grpSlip.Controls.Add(Me.lblName)
        Me.grpSlip.Controls.Add(Me.txtName)
        Me.grpSlip.Controls.Add(Me.lblBenAc)
        Me.grpSlip.Controls.Add(Me.txtBenAc)
        Me.grpSlip.Controls.Add(Me.lblIfsc)
        Me.grpSlip.Controls.Add(Me.txtIfsc)
        Me.grpSlip.Controls.Add(Me.lblBenBank)
        Me.grpSlip.Controls.Add(Me.txtBenBank)
        Me.grpSlip.Controls.Add(Me.lblBenBranch)
        Me.grpSlip.Controls.Add(Me.txtBenBranch)
        Me.grpSlip.Controls.Add(Me.lblChqNo)
        Me.grpSlip.Controls.Add(Me.txtChqNo)
        Me.grpSlip.Controls.Add(Me.lblAmount)
        Me.grpSlip.Controls.Add(Me.txtAmount)
        Me.grpSlip.Controls.Add(Me.lblWords)
        Me.grpSlip.Controls.Add(Me.txtWords)
        Me.grpSlip.Location = New System.Drawing.Point(10, 232)
        Me.grpSlip.Name = "grpSlip"
        Me.grpSlip.Size = New System.Drawing.Size(460, 559)
        Me.grpSlip.TabIndex = 2
        Me.grpSlip.TabStop = False
        Me.grpSlip.Text = "Slip details (you can edit before printing)"
        '
        'lblRemitter
        '
        Me.lblRemitter.Location = New System.Drawing.Point(10, 24)
        Me.lblRemitter.Name = "lblRemitter"
        Me.lblRemitter.Size = New System.Drawing.Size(150, 20)
        Me.lblRemitter.TabIndex = 0
        Me.lblRemitter.Text = "Applicant (our A/c title):"
        Me.lblRemitter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtRemitter
        '
        Me.txtRemitter.Location = New System.Drawing.Point(165, 22)
        Me.txtRemitter.Name = "txtRemitter"
        Me.txtRemitter.Size = New System.Drawing.Size(282, 20)
        Me.txtRemitter.TabIndex = 0
        '
        'lblRemitterAc
        '
        Me.lblRemitterAc.Location = New System.Drawing.Point(10, 51)
        Me.lblRemitterAc.Name = "lblRemitterAc"
        Me.lblRemitterAc.Size = New System.Drawing.Size(150, 20)
        Me.lblRemitterAc.TabIndex = 1
        Me.lblRemitterAc.Text = "Our BOI A/c No.:"
        Me.lblRemitterAc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtRemitterAc
        '
        Me.txtRemitterAc.Location = New System.Drawing.Point(165, 49)
        Me.txtRemitterAc.Name = "txtRemitterAc"
        Me.txtRemitterAc.Size = New System.Drawing.Size(282, 20)
        Me.txtRemitterAc.TabIndex = 1
        '
        'lblOurBranch
        '
        Me.lblOurBranch.Location = New System.Drawing.Point(10, 78)
        Me.lblOurBranch.Name = "lblOurBranch"
        Me.lblOurBranch.Size = New System.Drawing.Size(150, 20)
        Me.lblOurBranch.TabIndex = 2
        Me.lblOurBranch.Text = "Our BOI Branch:"
        Me.lblOurBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtOurBranch
        '
        Me.txtOurBranch.Location = New System.Drawing.Point(165, 76)
        Me.txtOurBranch.Name = "txtOurBranch"
        Me.txtOurBranch.Size = New System.Drawing.Size(282, 20)
        Me.txtOurBranch.TabIndex = 2
        '
        'lblFrom
        '
        Me.lblFrom.Location = New System.Drawing.Point(10, 105)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(150, 20)
        Me.lblFrom.TabIndex = 3
        Me.lblFrom.Text = "From (counterfoil):"
        Me.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtFrom
        '
        Me.txtFrom.Location = New System.Drawing.Point(165, 103)
        Me.txtFrom.Name = "txtFrom"
        Me.txtFrom.Size = New System.Drawing.Size(282, 20)
        Me.txtFrom.TabIndex = 3
        '
        'lblRemAddress
        '
        Me.lblRemAddress.Location = New System.Drawing.Point(10, 132)
        Me.lblRemAddress.Name = "lblRemAddress"
        Me.lblRemAddress.Size = New System.Drawing.Size(150, 20)
        Me.lblRemAddress.TabIndex = 4
        Me.lblRemAddress.Text = "Our Address:"
        Me.lblRemAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtRemAddress
        '
        Me.txtRemAddress.Location = New System.Drawing.Point(165, 130)
        Me.txtRemAddress.Multiline = True
        Me.txtRemAddress.Name = "txtRemAddress"
        Me.txtRemAddress.Size = New System.Drawing.Size(282, 44)
        Me.txtRemAddress.TabIndex = 4
        '
        'lblMobile
        '
        Me.lblMobile.Location = New System.Drawing.Point(10, 179)
        Me.lblMobile.Name = "lblMobile"
        Me.lblMobile.Size = New System.Drawing.Size(150, 20)
        Me.lblMobile.TabIndex = 5
        Me.lblMobile.Text = "Tel/Mob. No.:"
        Me.lblMobile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtMobile
        '
        Me.txtMobile.Location = New System.Drawing.Point(165, 177)
        Me.txtMobile.MaxLength = 15
        Me.txtMobile.Name = "txtMobile"
        Me.txtMobile.Size = New System.Drawing.Size(282, 20)
        Me.txtMobile.TabIndex = 5
        '
        'lblSignatory
        '
        Me.lblSignatory.Location = New System.Drawing.Point(10, 206)
        Me.lblSignatory.Name = "lblSignatory"
        Me.lblSignatory.Size = New System.Drawing.Size(150, 20)
        Me.lblSignatory.TabIndex = 6
        Me.lblSignatory.Text = "Signatory:"
        Me.lblSignatory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtSignatory
        '
        Me.txtSignatory.Location = New System.Drawing.Point(165, 204)
        Me.txtSignatory.Name = "txtSignatory"
        Me.txtSignatory.Size = New System.Drawing.Size(282, 20)
        Me.txtSignatory.TabIndex = 6
        '
        'lblDate
        '
        Me.lblDate.Location = New System.Drawing.Point(10, 233)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(150, 20)
        Me.lblDate.TabIndex = 7
        Me.lblDate.Text = "Date:"
        Me.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(165, 231)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(282, 20)
        Me.dtpDate.TabIndex = 7
        '
        'lblParty
        '
        Me.lblParty.Location = New System.Drawing.Point(10, 260)
        Me.lblParty.Name = "lblParty"
        Me.lblParty.Size = New System.Drawing.Size(150, 20)
        Me.lblParty.TabIndex = 8
        Me.lblParty.Text = "Beneficiary Party:"
        Me.lblParty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbParty
        '
        Me.cmbParty.FormattingEnabled = True
        Me.cmbParty.Location = New System.Drawing.Point(165, 258)
        Me.cmbParty.Name = "cmbParty"
        Me.cmbParty.Size = New System.Drawing.Size(282, 21)
        Me.cmbParty.TabIndex = 8
        '
        'lblPartyBank
        '
        Me.lblPartyBank.Location = New System.Drawing.Point(10, 287)
        Me.lblPartyBank.Name = "lblPartyBank"
        Me.lblPartyBank.Size = New System.Drawing.Size(150, 20)
        Me.lblPartyBank.TabIndex = 9
        Me.lblPartyBank.Text = "Party Bank A/c:"
        Me.lblPartyBank.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbPartyBank
        '
        Me.cmbPartyBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPartyBank.FormattingEnabled = True
        Me.cmbPartyBank.Location = New System.Drawing.Point(165, 285)
        Me.cmbPartyBank.Name = "cmbPartyBank"
        Me.cmbPartyBank.Size = New System.Drawing.Size(282, 21)
        Me.cmbPartyBank.TabIndex = 9
        '
        'lblName
        '
        Me.lblName.Location = New System.Drawing.Point(10, 314)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(150, 20)
        Me.lblName.TabIndex = 10
        Me.lblName.Text = "Beneficiary Name:"
        Me.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(165, 312)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(282, 20)
        Me.txtName.TabIndex = 10
        '
        'lblBenAc
        '
        Me.lblBenAc.Location = New System.Drawing.Point(10, 341)
        Me.lblBenAc.Name = "lblBenAc"
        Me.lblBenAc.Size = New System.Drawing.Size(150, 20)
        Me.lblBenAc.TabIndex = 11
        Me.lblBenAc.Text = "Beneficiary A/c No.:"
        Me.lblBenAc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtBenAc
        '
        Me.txtBenAc.Location = New System.Drawing.Point(165, 339)
        Me.txtBenAc.Name = "txtBenAc"
        Me.txtBenAc.Size = New System.Drawing.Size(282, 20)
        Me.txtBenAc.TabIndex = 11
        '
        'lblIfsc
        '
        Me.lblIfsc.Location = New System.Drawing.Point(10, 368)
        Me.lblIfsc.Name = "lblIfsc"
        Me.lblIfsc.Size = New System.Drawing.Size(150, 20)
        Me.lblIfsc.TabIndex = 12
        Me.lblIfsc.Text = "IFSC Code:"
        Me.lblIfsc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtIfsc
        '
        Me.txtIfsc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtIfsc.Location = New System.Drawing.Point(165, 366)
        Me.txtIfsc.MaxLength = 11
        Me.txtIfsc.Name = "txtIfsc"
        Me.txtIfsc.Size = New System.Drawing.Size(282, 20)
        Me.txtIfsc.TabIndex = 12
        '
        'lblBenBank
        '
        Me.lblBenBank.Location = New System.Drawing.Point(10, 395)
        Me.lblBenBank.Name = "lblBenBank"
        Me.lblBenBank.Size = New System.Drawing.Size(150, 20)
        Me.lblBenBank.TabIndex = 13
        Me.lblBenBank.Text = "Bank:"
        Me.lblBenBank.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtBenBank
        '
        Me.txtBenBank.Location = New System.Drawing.Point(165, 393)
        Me.txtBenBank.Name = "txtBenBank"
        Me.txtBenBank.Size = New System.Drawing.Size(282, 20)
        Me.txtBenBank.TabIndex = 13
        '
        'lblBenBranch
        '
        Me.lblBenBranch.Location = New System.Drawing.Point(10, 422)
        Me.lblBenBranch.Name = "lblBenBranch"
        Me.lblBenBranch.Size = New System.Drawing.Size(150, 20)
        Me.lblBenBranch.TabIndex = 14
        Me.lblBenBranch.Text = "Branch:"
        Me.lblBenBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtBenBranch
        '
        Me.txtBenBranch.Location = New System.Drawing.Point(165, 420)
        Me.txtBenBranch.Name = "txtBenBranch"
        Me.txtBenBranch.Size = New System.Drawing.Size(282, 20)
        Me.txtBenBranch.TabIndex = 14
        '
        'lblChqNo
        '
        Me.lblChqNo.Location = New System.Drawing.Point(10, 449)
        Me.lblChqNo.Name = "lblChqNo"
        Me.lblChqNo.Size = New System.Drawing.Size(150, 20)
        Me.lblChqNo.TabIndex = 15
        Me.lblChqNo.Text = "Cheque No.:"
        Me.lblChqNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtChqNo
        '
        Me.txtChqNo.Location = New System.Drawing.Point(165, 447)
        Me.txtChqNo.Name = "txtChqNo"
        Me.txtChqNo.Size = New System.Drawing.Size(282, 20)
        Me.txtChqNo.TabIndex = 15
        '
        'lblAmount
        '
        Me.lblAmount.Location = New System.Drawing.Point(10, 476)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(150, 20)
        Me.lblAmount.TabIndex = 16
        Me.lblAmount.Text = "Amount Rs.:"
        Me.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtAmount
        '
        Me.txtAmount.Location = New System.Drawing.Point(165, 474)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(282, 20)
        Me.txtAmount.TabIndex = 16
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblWords
        '
        Me.lblWords.Location = New System.Drawing.Point(10, 503)
        Me.lblWords.Name = "lblWords"
        Me.lblWords.Size = New System.Drawing.Size(150, 20)
        Me.lblWords.TabIndex = 17
        Me.lblWords.Text = "Rupees (in words):"
        Me.lblWords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtWords
        '
        Me.txtWords.Location = New System.Drawing.Point(165, 501)
        Me.txtWords.Multiline = True
        Me.txtWords.Name = "txtWords"
        Me.txtWords.Size = New System.Drawing.Size(282, 44)
        Me.txtWords.TabIndex = 17
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.Add(Me.lblOffX)
        Me.pnlBottom.Controls.Add(Me.nudOffsetX)
        Me.pnlBottom.Controls.Add(Me.lblOffY)
        Me.pnlBottom.Controls.Add(Me.nudOffsetY)
        Me.pnlBottom.Controls.Add(Me.lblStatus)
        Me.pnlBottom.Controls.Add(Me.btnPreview)
        Me.pnlBottom.Controls.Add(Me.btnPrint)
        Me.pnlBottom.Controls.Add(Me.btnClose)
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 699)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(1280, 50)
        Me.pnlBottom.TabIndex = 2
        '
        'lblOffX
        '
        Me.lblOffX.AutoSize = True
        Me.lblOffX.Location = New System.Drawing.Point(10, 17)
        Me.lblOffX.Name = "lblOffX"
        Me.lblOffX.Size = New System.Drawing.Size(104, 13)
        Me.lblOffX.TabIndex = 0
        Me.lblOffX.Text = "Printer offset X (mm):"
        '
        'nudOffsetX
        '
        Me.nudOffsetX.DecimalPlaces = 1
        Me.nudOffsetX.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.nudOffsetX.Location = New System.Drawing.Point(132, 14)
        Me.nudOffsetX.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.nudOffsetX.Minimum = New Decimal(New Integer() {60, 0, 0, -2147483648})
        Me.nudOffsetX.Name = "nudOffsetX"
        Me.nudOffsetX.Size = New System.Drawing.Size(64, 20)
        Me.nudOffsetX.TabIndex = 0
        '
        'lblOffY
        '
        Me.lblOffY.AutoSize = True
        Me.lblOffY.Location = New System.Drawing.Point(240, 17)
        Me.lblOffY.Name = "lblOffY"
        Me.lblOffY.Size = New System.Drawing.Size(42, 13)
        Me.lblOffY.TabIndex = 1
        Me.lblOffY.Text = "Y (mm):"
        '
        'nudOffsetY
        '
        Me.nudOffsetY.DecimalPlaces = 1
        Me.nudOffsetY.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.nudOffsetY.Location = New System.Drawing.Point(290, 14)
        Me.nudOffsetY.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.nudOffsetY.Minimum = New Decimal(New Integer() {60, 0, 0, -2147483648})
        Me.nudOffsetY.Name = "nudOffsetY"
        Me.nudOffsetY.Size = New System.Drawing.Size(64, 20)
        Me.nudOffsetY.TabIndex = 1
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.Location = New System.Drawing.Point(380, 17)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(550, 20)
        Me.lblStatus.TabIndex = 2
        Me.lblStatus.Text = "Pick a voucher and press Show."
        '
        'btnPreview
        '
        Me.btnPreview.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPreview.Location = New System.Drawing.Point(940, 10)
        Me.btnPreview.Name = "btnPreview"
        Me.btnPreview.Size = New System.Drawing.Size(104, 30)
        Me.btnPreview.TabIndex = 3
        Me.btnPreview.Text = "Preview"
        Me.btnPreview.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Location = New System.Drawing.Point(1050, 10)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(104, 30)
        Me.btnPrint.TabIndex = 4
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Location = New System.Drawing.Point(1160, 10)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(104, 30)
        Me.btnClose.TabIndex = 5
        Me.btnClose.Text = "&Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'picPreview
        '
        Me.picPreview.BackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.picPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picPreview.Location = New System.Drawing.Point(500, 46)
        Me.picPreview.Name = "picPreview"
        Me.picPreview.Size = New System.Drawing.Size(780, 653)
        Me.picPreview.TabIndex = 0
        Me.picPreview.TabStop = False
        '
        'frmBOIRtgs
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(1280, 749)
        Me.Controls.Add(Me.picPreview)
        Me.Controls.Add(Me.pnlLeft)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.pnlTop)
        Me.MinimumSize = New System.Drawing.Size(1000, 700)
        Me.Name = "frmBOIRtgs"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Bank of India RTGS / Star Insta Remit"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlLeft.ResumeLayout(False)
        Me.pnlLeft.PerformLayout()
        CType(Me.dgVouchers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpSlip.ResumeLayout(False)
        Me.grpSlip.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        CType(Me.nudOffsetX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudOffsetY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picPreview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblBankCaption As System.Windows.Forms.Label
    Friend WithEvents cmbBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblSearch As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents lblVouchers As System.Windows.Forms.Label
    Friend WithEvents dgVouchers As System.Windows.Forms.DataGridView
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents grpSlip As System.Windows.Forms.GroupBox
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents lblOffX As System.Windows.Forms.Label
    Friend WithEvents nudOffsetX As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblOffY As System.Windows.Forms.Label
    Friend WithEvents nudOffsetY As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnPreview As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents picPreview As System.Windows.Forms.PictureBox
    Friend WithEvents lblRemitter As System.Windows.Forms.Label
    Friend WithEvents txtRemitter As System.Windows.Forms.TextBox
    Friend WithEvents lblRemitterAc As System.Windows.Forms.Label
    Friend WithEvents txtRemitterAc As System.Windows.Forms.TextBox
    Friend WithEvents lblOurBranch As System.Windows.Forms.Label
    Friend WithEvents txtOurBranch As System.Windows.Forms.TextBox
    Friend WithEvents lblFrom As System.Windows.Forms.Label
    Friend WithEvents txtFrom As System.Windows.Forms.TextBox
    Friend WithEvents lblRemAddress As System.Windows.Forms.Label
    Friend WithEvents txtRemAddress As System.Windows.Forms.TextBox
    Friend WithEvents lblMobile As System.Windows.Forms.Label
    Friend WithEvents txtMobile As System.Windows.Forms.TextBox
    Friend WithEvents lblSignatory As System.Windows.Forms.Label
    Friend WithEvents txtSignatory As System.Windows.Forms.TextBox
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblParty As System.Windows.Forms.Label
    Friend WithEvents cmbParty As System.Windows.Forms.ComboBox
    Friend WithEvents lblPartyBank As System.Windows.Forms.Label
    Friend WithEvents cmbPartyBank As System.Windows.Forms.ComboBox
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblBenAc As System.Windows.Forms.Label
    Friend WithEvents txtBenAc As System.Windows.Forms.TextBox
    Friend WithEvents lblIfsc As System.Windows.Forms.Label
    Friend WithEvents txtIfsc As System.Windows.Forms.TextBox
    Friend WithEvents lblBenBank As System.Windows.Forms.Label
    Friend WithEvents txtBenBank As System.Windows.Forms.TextBox
    Friend WithEvents lblBenBranch As System.Windows.Forms.Label
    Friend WithEvents txtBenBranch As System.Windows.Forms.TextBox
    Friend WithEvents lblChqNo As System.Windows.Forms.Label
    Friend WithEvents txtChqNo As System.Windows.Forms.TextBox
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblWords As System.Windows.Forms.Label
    Friend WithEvents txtWords As System.Windows.Forms.TextBox
End Class
