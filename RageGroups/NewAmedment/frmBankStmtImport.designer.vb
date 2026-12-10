<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBankStmtImport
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
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblFile = New System.Windows.Forms.Label()
        Me.txtFile = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.nudHeader = New System.Windows.Forms.NumericUpDown()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.cmbDate = New System.Windows.Forms.ComboBox()
        Me.lblCheque = New System.Windows.Forms.Label()
        Me.cmbCheque = New System.Windows.Forms.ComboBox()
        Me.lblDesc = New System.Windows.Forms.Label()
        Me.cmbDesc = New System.Windows.Forms.ComboBox()
        Me.lblBalance = New System.Windows.Forms.Label()
        Me.cmbBalance = New System.Windows.Forms.ComboBox()
        Me.lblWithdrawal = New System.Windows.Forms.Label()
        Me.cmbWithdrawal = New System.Windows.Forms.ComboBox()
        Me.lblDeposit = New System.Windows.Forms.Label()
        Me.cmbDeposit = New System.Windows.Forms.ComboBox()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.cmbAmount = New System.Windows.Forms.ComboBox()
        Me.lblDrCr = New System.Windows.Forms.Label()
        Me.cmbDrCr = New System.Windows.Forms.ComboBox()
        Me.dg = New System.Windows.Forms.DataGridView()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.lblSummary = New System.Windows.Forms.Label()
        Me.chkProblems = New System.Windows.Forms.CheckBox()
        Me.btnCopy = New System.Windows.Forms.Button()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.pnlTop.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        CType(Me.dg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudHeader, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblFile, Me.txtFile, Me.btnBrowse, Me.lblHeader, Me.nudHeader, Me.lblDate, Me.cmbDate, Me.lblCheque, Me.cmbCheque, Me.lblDesc, Me.cmbDesc, Me.lblBalance, Me.cmbBalance, Me.lblWithdrawal, Me.cmbWithdrawal, Me.lblDeposit, Me.cmbDeposit, Me.lblAmount, Me.cmbAmount, Me.lblDrCr, Me.cmbDrCr})
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Size = New System.Drawing.Size(1180, 112)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.TabIndex = 0
        '
        'lblFile
        '
        Me.lblFile.AutoSize = True
        Me.lblFile.Location = New System.Drawing.Point(10, 14)
        Me.lblFile.Name = "lblFile"
        Me.lblFile.Text = "Statement file:"
        '
        'txtFile
        '
        Me.txtFile.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtFile.ReadOnly = True
        Me.txtFile.Location = New System.Drawing.Point(110, 10)
        Me.txtFile.Size = New System.Drawing.Size(840, 24)
        Me.txtFile.Name = "txtFile"
        Me.txtFile.TabIndex = 1
        '
        'btnBrowse
        '
        Me.btnBrowse.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBrowse.Location = New System.Drawing.Point(960, 8)
        Me.btnBrowse.Size = New System.Drawing.Size(110, 28)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.TabIndex = 2
        Me.btnBrowse.Text = "&Browse..."
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'lblHeader
        '
        Me.lblHeader.AutoSize = True
        Me.lblHeader.Location = New System.Drawing.Point(10, 48)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Text = "Caption row:"
        '
        'nudHeader
        '
        Me.nudHeader.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudHeader.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudHeader.Location = New System.Drawing.Point(110, 45)
        Me.nudHeader.Size = New System.Drawing.Size(60, 24)
        Me.nudHeader.Name = "nudHeader"
        Me.nudHeader.TabIndex = 3
        '
        'lblDate
        '
        Me.lblDate.AutoSize = False
        Me.lblDate.Location = New System.Drawing.Point(180, 48)
        Me.lblDate.Size = New System.Drawing.Size(80, 20)
        Me.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Text = "Date:"
        '
        'cmbDate
        '
        Me.cmbDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDate.FormattingEnabled = True
        Me.cmbDate.DropDownWidth = 260
        Me.cmbDate.Location = New System.Drawing.Point(264, 46)
        Me.cmbDate.Size = New System.Drawing.Size(150, 24)
        Me.cmbDate.Name = "cmbDate"
        Me.cmbDate.TabIndex = 4
        '
        'lblCheque
        '
        Me.lblCheque.AutoSize = False
        Me.lblCheque.Location = New System.Drawing.Point(430, 48)
        Me.lblCheque.Size = New System.Drawing.Size(80, 20)
        Me.lblCheque.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblCheque.Name = "lblCheque"
        Me.lblCheque.Text = "Cheque / Ref:"
        '
        'cmbCheque
        '
        Me.cmbCheque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCheque.FormattingEnabled = True
        Me.cmbCheque.DropDownWidth = 260
        Me.cmbCheque.Location = New System.Drawing.Point(514, 46)
        Me.cmbCheque.Size = New System.Drawing.Size(150, 24)
        Me.cmbCheque.Name = "cmbCheque"
        Me.cmbCheque.TabIndex = 5
        '
        'lblDesc
        '
        Me.lblDesc.AutoSize = False
        Me.lblDesc.Location = New System.Drawing.Point(680, 48)
        Me.lblDesc.Size = New System.Drawing.Size(80, 20)
        Me.lblDesc.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblDesc.Name = "lblDesc"
        Me.lblDesc.Text = "Description:"
        '
        'cmbDesc
        '
        Me.cmbDesc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDesc.FormattingEnabled = True
        Me.cmbDesc.DropDownWidth = 260
        Me.cmbDesc.Location = New System.Drawing.Point(764, 46)
        Me.cmbDesc.Size = New System.Drawing.Size(150, 24)
        Me.cmbDesc.Name = "cmbDesc"
        Me.cmbDesc.TabIndex = 6
        '
        'lblBalance
        '
        Me.lblBalance.AutoSize = False
        Me.lblBalance.Location = New System.Drawing.Point(930, 48)
        Me.lblBalance.Size = New System.Drawing.Size(80, 20)
        Me.lblBalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Text = "Balance:"
        '
        'cmbBalance
        '
        Me.cmbBalance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBalance.FormattingEnabled = True
        Me.cmbBalance.DropDownWidth = 260
        Me.cmbBalance.Location = New System.Drawing.Point(1014, 46)
        Me.cmbBalance.Size = New System.Drawing.Size(150, 24)
        Me.cmbBalance.Name = "cmbBalance"
        Me.cmbBalance.TabIndex = 7
        '
        'lblWithdrawal
        '
        Me.lblWithdrawal.AutoSize = False
        Me.lblWithdrawal.Location = New System.Drawing.Point(180, 80)
        Me.lblWithdrawal.Size = New System.Drawing.Size(80, 20)
        Me.lblWithdrawal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblWithdrawal.Name = "lblWithdrawal"
        Me.lblWithdrawal.Text = "Withdrawal:"
        '
        'cmbWithdrawal
        '
        Me.cmbWithdrawal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbWithdrawal.FormattingEnabled = True
        Me.cmbWithdrawal.DropDownWidth = 260
        Me.cmbWithdrawal.Location = New System.Drawing.Point(264, 78)
        Me.cmbWithdrawal.Size = New System.Drawing.Size(150, 24)
        Me.cmbWithdrawal.Name = "cmbWithdrawal"
        Me.cmbWithdrawal.TabIndex = 8
        '
        'lblDeposit
        '
        Me.lblDeposit.AutoSize = False
        Me.lblDeposit.Location = New System.Drawing.Point(430, 80)
        Me.lblDeposit.Size = New System.Drawing.Size(80, 20)
        Me.lblDeposit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblDeposit.Name = "lblDeposit"
        Me.lblDeposit.Text = "Deposit:"
        '
        'cmbDeposit
        '
        Me.cmbDeposit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDeposit.FormattingEnabled = True
        Me.cmbDeposit.DropDownWidth = 260
        Me.cmbDeposit.Location = New System.Drawing.Point(514, 78)
        Me.cmbDeposit.Size = New System.Drawing.Size(150, 24)
        Me.cmbDeposit.Name = "cmbDeposit"
        Me.cmbDeposit.TabIndex = 9
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = False
        Me.lblAmount.Location = New System.Drawing.Point(680, 80)
        Me.lblAmount.Size = New System.Drawing.Size(80, 20)
        Me.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Text = "or Amount:"
        '
        'cmbAmount
        '
        Me.cmbAmount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAmount.FormattingEnabled = True
        Me.cmbAmount.DropDownWidth = 260
        Me.cmbAmount.Location = New System.Drawing.Point(764, 78)
        Me.cmbAmount.Size = New System.Drawing.Size(150, 24)
        Me.cmbAmount.Name = "cmbAmount"
        Me.cmbAmount.TabIndex = 10
        '
        'lblDrCr
        '
        Me.lblDrCr.AutoSize = False
        Me.lblDrCr.Location = New System.Drawing.Point(930, 80)
        Me.lblDrCr.Size = New System.Drawing.Size(80, 20)
        Me.lblDrCr.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblDrCr.Name = "lblDrCr"
        Me.lblDrCr.Text = "with Dr/Cr:"
        '
        'cmbDrCr
        '
        Me.cmbDrCr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDrCr.FormattingEnabled = True
        Me.cmbDrCr.DropDownWidth = 260
        Me.cmbDrCr.Location = New System.Drawing.Point(1014, 78)
        Me.cmbDrCr.Size = New System.Drawing.Size(150, 24)
        Me.cmbDrCr.Name = "cmbDrCr"
        Me.cmbDrCr.TabIndex = 11
        '
        'dg
        '
        Me.dg.AllowUserToAddRows = False
        Me.dg.AllowUserToDeleteRows = False
        Me.dg.ReadOnly = True
        Me.dg.RowHeadersVisible = False
        Me.dg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dg.Location = New System.Drawing.Point(0, 112)
        Me.dg.Size = New System.Drawing.Size(1180, 480)
        Me.dg.Name = "dg"
        Me.dg.TabIndex = 12
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblSummary, Me.chkProblems, Me.btnCopy, Me.btnApply, Me.btnCancel})
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 592)
        Me.pnlBottom.Size = New System.Drawing.Size(1180, 80)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.TabIndex = 13
        '
        'lblSummary
        '
        Me.lblSummary.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSummary.AutoEllipsis = True
        Me.lblSummary.Location = New System.Drawing.Point(10, 8)
        Me.lblSummary.Size = New System.Drawing.Size(1160, 22)
        Me.lblSummary.Name = "lblSummary"
        '
        'chkProblems
        '
        Me.chkProblems.AutoSize = True
        Me.chkProblems.Location = New System.Drawing.Point(12, 44)
        Me.chkProblems.Name = "chkProblems"
        Me.chkProblems.TabIndex = 14
        Me.chkProblems.Text = "Show only lines not found in books"
        Me.chkProblems.UseVisualStyleBackColor = True
        '
        'btnCopy
        '
        Me.btnCopy.Location = New System.Drawing.Point(300, 40)
        Me.btnCopy.Size = New System.Drawing.Size(190, 28)
        Me.btnCopy.Name = "btnCopy"
        Me.btnCopy.TabIndex = 15
        Me.btnCopy.Text = "&Copy not-in-books list"
        Me.btnCopy.UseVisualStyleBackColor = True
        '
        'btnApply
        '
        Me.btnApply.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnApply.Location = New System.Drawing.Point(830, 40)
        Me.btnApply.Size = New System.Drawing.Size(220, 28)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.TabIndex = 16
        Me.btnApply.Text = "&Apply bank dates"
        Me.btnApply.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Location = New System.Drawing.Point(1060, 40)
        Me.btnCancel.Size = New System.Drawing.Size(110, 28)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.TabIndex = 17
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'frmBankStmtImport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 672)
        Me.Controls.Add(Me.dg)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.pnlTop)
        Me.MinimumSize = New System.Drawing.Size(1000, 560)
        Me.Name = "frmBankStmtImport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Upload bank statement"
        Me.CancelButton = Me.btnCancel
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        CType(Me.dg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudHeader, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblFile As System.Windows.Forms.Label
    Friend WithEvents txtFile As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents lblHeader As System.Windows.Forms.Label
    Friend WithEvents nudHeader As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents cmbDate As System.Windows.Forms.ComboBox
    Friend WithEvents lblCheque As System.Windows.Forms.Label
    Friend WithEvents cmbCheque As System.Windows.Forms.ComboBox
    Friend WithEvents lblDesc As System.Windows.Forms.Label
    Friend WithEvents cmbDesc As System.Windows.Forms.ComboBox
    Friend WithEvents lblBalance As System.Windows.Forms.Label
    Friend WithEvents cmbBalance As System.Windows.Forms.ComboBox
    Friend WithEvents lblWithdrawal As System.Windows.Forms.Label
    Friend WithEvents cmbWithdrawal As System.Windows.Forms.ComboBox
    Friend WithEvents lblDeposit As System.Windows.Forms.Label
    Friend WithEvents cmbDeposit As System.Windows.Forms.ComboBox
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents cmbAmount As System.Windows.Forms.ComboBox
    Friend WithEvents lblDrCr As System.Windows.Forms.Label
    Friend WithEvents cmbDrCr As System.Windows.Forms.ComboBox
    Friend WithEvents dg As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents lblSummary As System.Windows.Forms.Label
    Friend WithEvents chkProblems As System.Windows.Forms.CheckBox
    Friend WithEvents btnCopy As System.Windows.Forms.Button
    Friend WithEvents btnApply As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
End Class
