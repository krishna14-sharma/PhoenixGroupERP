<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTaxAudit3CD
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
        Me.tabs = New System.Windows.Forms.TabControl()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.txtCashLimit = New System.Windows.Forms.TextBox()
        Me.lblTransport = New System.Windows.Forms.Label()
        Me.txtTransportLimit = New System.Windows.Forms.TextBox()
        Me.lblLoan = New System.Windows.Forms.Label()
        Me.txtLoanLimit = New System.Windows.Forms.TextBox()
        Me.btnShow = New System.Windows.Forms.Button()
        Me.lblOpen = New System.Windows.Forms.Label()
        Me.txtOpenStock = New System.Windows.Forms.TextBox()
        Me.lblClose = New System.Windows.Forms.Label()
        Me.txtCloseStock = New System.Windows.Forms.TextBox()
        Me.lblPrevOpen = New System.Windows.Forms.Label()
        Me.txtPrevOpenStock = New System.Windows.Forms.TextBox()
        Me.lblNote = New System.Windows.Forms.Label()
        Me.tpCash = New System.Windows.Forms.TabPage()
        Me.dgCash = New System.Windows.Forms.DataGridView()
        Me.tpLoans = New System.Windows.Forms.TabPage()
        Me.dgLoans = New System.Windows.Forms.DataGridView()
        Me.tpGst = New System.Windows.Forms.TabPage()
        Me.dgGst = New System.Windows.Forms.DataGridView()
        Me.tpRatios = New System.Windows.Forms.TabPage()
        Me.dgRatios = New System.Windows.Forms.DataGridView()
        Me.tpTds = New System.Windows.Forms.TabPage()
        Me.dgTds = New System.Windows.Forms.DataGridView()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.pnlTop.SuspendLayout()
        Me.tabs.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.tpCash.SuspendLayout()
        Me.tpLoans.SuspendLayout()
        Me.tpGst.SuspendLayout()
        Me.tpRatios.SuspendLayout()
        Me.tpTds.SuspendLayout()
        CType(Me.dgCash, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgLoans, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgGst, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgRatios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgTds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblFrom, Me.dtpFrom, Me.lblTo, Me.dtpTo, Me.lblCash, Me.txtCashLimit, Me.lblTransport, Me.txtTransportLimit, Me.lblLoan, Me.txtLoanLimit, Me.btnShow, Me.lblOpen, Me.txtOpenStock, Me.lblClose, Me.txtCloseStock, Me.lblPrevOpen, Me.txtPrevOpenStock, Me.lblNote})
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Size = New System.Drawing.Size(1280, 80)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.TabIndex = 0
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(10, 15)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Text = "From:"
        '
        'dtpFrom
        '
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpFrom.Location = New System.Drawing.Point(52, 11)
        Me.dtpFrom.Size = New System.Drawing.Size(105, 24)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.TabIndex = 1
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(170, 15)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Text = "To:"
        '
        'dtpTo
        '
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTo.CustomFormat = "dd/MM/yyyy"
        Me.dtpTo.Location = New System.Drawing.Point(198, 11)
        Me.dtpTo.Size = New System.Drawing.Size(105, 24)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.TabIndex = 2
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.Location = New System.Drawing.Point(320, 15)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.Text = "Cash limit 40A(3):"
        '
        'txtCashLimit
        '
        Me.txtCashLimit.Location = New System.Drawing.Point(440, 11)
        Me.txtCashLimit.Size = New System.Drawing.Size(80, 24)
        Me.txtCashLimit.Name = "txtCashLimit"
        Me.txtCashLimit.TabIndex = 3
        Me.txtCashLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTransport
        '
        Me.lblTransport.AutoSize = True
        Me.lblTransport.Location = New System.Drawing.Point(530, 15)
        Me.lblTransport.Name = "lblTransport"
        Me.lblTransport.Text = "Transport:"
        '
        'txtTransportLimit
        '
        Me.txtTransportLimit.Location = New System.Drawing.Point(598, 11)
        Me.txtTransportLimit.Size = New System.Drawing.Size(80, 24)
        Me.txtTransportLimit.Name = "txtTransportLimit"
        Me.txtTransportLimit.TabIndex = 4
        Me.txtTransportLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblLoan
        '
        Me.lblLoan.AutoSize = True
        Me.lblLoan.Location = New System.Drawing.Point(690, 15)
        Me.lblLoan.Name = "lblLoan"
        Me.lblLoan.Text = "Loan limit 269SS/T:"
        '
        'txtLoanLimit
        '
        Me.txtLoanLimit.Location = New System.Drawing.Point(815, 11)
        Me.txtLoanLimit.Size = New System.Drawing.Size(80, 24)
        Me.txtLoanLimit.Name = "txtLoanLimit"
        Me.txtLoanLimit.TabIndex = 5
        Me.txtLoanLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnShow
        '
        Me.btnShow.Location = New System.Drawing.Point(910, 8)
        Me.btnShow.Size = New System.Drawing.Size(100, 30)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.TabIndex = 6
        Me.btnShow.Text = "&Show"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'lblOpen
        '
        Me.lblOpen.AutoSize = True
        Me.lblOpen.Location = New System.Drawing.Point(10, 51)
        Me.lblOpen.Name = "lblOpen"
        Me.lblOpen.Text = "Opening stock:"
        '
        'txtOpenStock
        '
        Me.txtOpenStock.Location = New System.Drawing.Point(100, 47)
        Me.txtOpenStock.Size = New System.Drawing.Size(110, 24)
        Me.txtOpenStock.Name = "txtOpenStock"
        Me.txtOpenStock.TabIndex = 7
        Me.txtOpenStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblClose
        '
        Me.lblClose.AutoSize = True
        Me.lblClose.Location = New System.Drawing.Point(225, 51)
        Me.lblClose.Name = "lblClose"
        Me.lblClose.Text = "Closing stock:"
        '
        'txtCloseStock
        '
        Me.txtCloseStock.Location = New System.Drawing.Point(310, 47)
        Me.txtCloseStock.Size = New System.Drawing.Size(110, 24)
        Me.txtCloseStock.Name = "txtCloseStock"
        Me.txtCloseStock.TabIndex = 8
        Me.txtCloseStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPrevOpen
        '
        Me.lblPrevOpen.AutoSize = True
        Me.lblPrevOpen.Location = New System.Drawing.Point(435, 51)
        Me.lblPrevOpen.Name = "lblPrevOpen"
        Me.lblPrevOpen.Text = "Prev. yr opening stock:"
        '
        'txtPrevOpenStock
        '
        Me.txtPrevOpenStock.Location = New System.Drawing.Point(570, 47)
        Me.txtPrevOpenStock.Size = New System.Drawing.Size(105, 24)
        Me.txtPrevOpenStock.Name = "txtPrevOpenStock"
        Me.txtPrevOpenStock.TabIndex = 9
        Me.txtPrevOpenStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblNote
        '
        Me.lblNote.AutoSize = True
        Me.lblNote.Location = New System.Drawing.Point(690, 51)
        Me.lblNote.Name = "lblNote"
        Me.lblNote.Text = "(stock: clause 40 only)"
        Me.lblNote.ForeColor = System.Drawing.Color.DimGray
        '
        'tabs
        '
        Me.tabs.Controls.AddRange(New System.Windows.Forms.Control() {Me.tpCash, Me.tpLoans, Me.tpGst, Me.tpRatios, Me.tpTds})
        Me.tabs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabs.Location = New System.Drawing.Point(0, 80)
        Me.tabs.Size = New System.Drawing.Size(1280, 580)
        Me.tabs.Name = "tabs"
        Me.tabs.TabIndex = 10
        '
        'tpCash
        '
        Me.tpCash.Controls.AddRange(New System.Windows.Forms.Control() {Me.dgCash})
        Me.tpCash.Location = New System.Drawing.Point(4, 22)
        Me.tpCash.Size = New System.Drawing.Size(1272, 554)
        Me.tpCash.Name = "tpCash"
        Me.tpCash.TabIndex = 11
        Me.tpCash.Text = "21(d) / 40A(3)  Cash payments"
        Me.tpCash.UseVisualStyleBackColor = True
        '
        'dgCash
        '
        Me.dgCash.AllowUserToAddRows = False
        Me.dgCash.AllowUserToDeleteRows = False
        Me.dgCash.AllowUserToResizeRows = False
        Me.dgCash.ReadOnly = True
        Me.dgCash.RowHeadersVisible = False
        Me.dgCash.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgCash.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgCash.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgCash.Location = New System.Drawing.Point(0, 0)
        Me.dgCash.Size = New System.Drawing.Size(1272, 554)
        Me.dgCash.Name = "dgCash"
        Me.dgCash.TabIndex = 12
        '
        'tpLoans
        '
        Me.tpLoans.Controls.AddRange(New System.Windows.Forms.Control() {Me.dgLoans})
        Me.tpLoans.Location = New System.Drawing.Point(4, 22)
        Me.tpLoans.Size = New System.Drawing.Size(1272, 554)
        Me.tpLoans.Name = "tpLoans"
        Me.tpLoans.TabIndex = 13
        Me.tpLoans.Text = "31  Loans 269SS / 269T"
        Me.tpLoans.UseVisualStyleBackColor = True
        '
        'dgLoans
        '
        Me.dgLoans.AllowUserToAddRows = False
        Me.dgLoans.AllowUserToDeleteRows = False
        Me.dgLoans.AllowUserToResizeRows = False
        Me.dgLoans.ReadOnly = True
        Me.dgLoans.RowHeadersVisible = False
        Me.dgLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgLoans.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgLoans.Location = New System.Drawing.Point(0, 0)
        Me.dgLoans.Size = New System.Drawing.Size(1272, 554)
        Me.dgLoans.Name = "dgLoans"
        Me.dgLoans.TabIndex = 14
        '
        'tpGst
        '
        Me.tpGst.Controls.AddRange(New System.Windows.Forms.Control() {Me.dgGst})
        Me.tpGst.Location = New System.Drawing.Point(4, 22)
        Me.tpGst.Size = New System.Drawing.Size(1272, 554)
        Me.tpGst.Name = "tpGst"
        Me.tpGst.TabIndex = 15
        Me.tpGst.Text = "44  GST break-up"
        Me.tpGst.UseVisualStyleBackColor = True
        '
        'dgGst
        '
        Me.dgGst.AllowUserToAddRows = False
        Me.dgGst.AllowUserToDeleteRows = False
        Me.dgGst.AllowUserToResizeRows = False
        Me.dgGst.ReadOnly = True
        Me.dgGst.RowHeadersVisible = False
        Me.dgGst.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgGst.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgGst.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgGst.Location = New System.Drawing.Point(0, 0)
        Me.dgGst.Size = New System.Drawing.Size(1272, 554)
        Me.dgGst.Name = "dgGst"
        Me.dgGst.TabIndex = 16
        '
        'tpRatios
        '
        Me.tpRatios.Controls.AddRange(New System.Windows.Forms.Control() {Me.dgRatios})
        Me.tpRatios.Location = New System.Drawing.Point(4, 22)
        Me.tpRatios.Size = New System.Drawing.Size(1272, 554)
        Me.tpRatios.Name = "tpRatios"
        Me.tpRatios.TabIndex = 17
        Me.tpRatios.Text = "40  Turnover && ratios"
        Me.tpRatios.UseVisualStyleBackColor = True
        '
        'dgRatios
        '
        Me.dgRatios.AllowUserToAddRows = False
        Me.dgRatios.AllowUserToDeleteRows = False
        Me.dgRatios.AllowUserToResizeRows = False
        Me.dgRatios.ReadOnly = True
        Me.dgRatios.RowHeadersVisible = False
        Me.dgRatios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgRatios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgRatios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgRatios.Location = New System.Drawing.Point(0, 0)
        Me.dgRatios.Size = New System.Drawing.Size(1272, 554)
        Me.dgRatios.Name = "dgRatios"
        Me.dgRatios.TabIndex = 18
        '
        'tpTds
        '
        Me.tpTds.Controls.AddRange(New System.Windows.Forms.Control() {Me.dgTds})
        Me.tpTds.Location = New System.Drawing.Point(4, 22)
        Me.tpTds.Size = New System.Drawing.Size(1272, 554)
        Me.tpTds.Name = "tpTds"
        Me.tpTds.TabIndex = 19
        Me.tpTds.Text = "34  TDS"
        Me.tpTds.UseVisualStyleBackColor = True
        '
        'dgTds
        '
        Me.dgTds.AllowUserToAddRows = False
        Me.dgTds.AllowUserToDeleteRows = False
        Me.dgTds.AllowUserToResizeRows = False
        Me.dgTds.ReadOnly = True
        Me.dgTds.RowHeadersVisible = False
        Me.dgTds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgTds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgTds.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgTds.Location = New System.Drawing.Point(0, 0)
        Me.dgTds.Size = New System.Drawing.Size(1272, 554)
        Me.dgTds.Name = "dgTds"
        Me.dgTds.TabIndex = 20
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.AddRange(New System.Windows.Forms.Control() {Me.lblStatus, Me.btnPrint, Me.btnExport, Me.btnClose})
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 660)
        Me.pnlBottom.Size = New System.Drawing.Size(1280, 50)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.TabIndex = 21
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.UseMnemonic = False
        Me.lblStatus.Location = New System.Drawing.Point(10, 8)
        Me.lblStatus.Size = New System.Drawing.Size(900, 36)
        Me.lblStatus.Name = "lblStatus"
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Location = New System.Drawing.Point(930, 10)
        Me.btnPrint.Size = New System.Drawing.Size(105, 30)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.TabIndex = 22
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.Location = New System.Drawing.Point(1045, 10)
        Me.btnExport.Size = New System.Drawing.Size(105, 30)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.TabIndex = 23
        Me.btnExport.Text = "E&xport"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Location = New System.Drawing.Point(1160, 10)
        Me.btnClose.Size = New System.Drawing.Size(110, 30)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.TabIndex = 24
        Me.btnClose.Text = "&Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'frmTaxAudit3CD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1280, 710)
        Me.Controls.Add(Me.tabs)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.pnlTop)
        Me.MinimumSize = New System.Drawing.Size(1000, 600)
        Me.Name = "frmTaxAudit3CD"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tax Audit - Form 3CD"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgCash, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgLoans, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgGst, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgRatios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgTds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.tabs.ResumeLayout(False)
        Me.tabs.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        Me.tpCash.ResumeLayout(False)
        Me.tpCash.PerformLayout()
        Me.tpLoans.ResumeLayout(False)
        Me.tpLoans.PerformLayout()
        Me.tpGst.ResumeLayout(False)
        Me.tpGst.PerformLayout()
        Me.tpRatios.ResumeLayout(False)
        Me.tpRatios.PerformLayout()
        Me.tpTds.ResumeLayout(False)
        Me.tpTds.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents tabs As System.Windows.Forms.TabControl
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents lblFrom As System.Windows.Forms.Label
    Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTo As System.Windows.Forms.Label
    Friend WithEvents dtpTo As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblCash As System.Windows.Forms.Label
    Friend WithEvents txtCashLimit As System.Windows.Forms.TextBox
    Friend WithEvents lblTransport As System.Windows.Forms.Label
    Friend WithEvents txtTransportLimit As System.Windows.Forms.TextBox
    Friend WithEvents lblLoan As System.Windows.Forms.Label
    Friend WithEvents txtLoanLimit As System.Windows.Forms.TextBox
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents lblOpen As System.Windows.Forms.Label
    Friend WithEvents txtOpenStock As System.Windows.Forms.TextBox
    Friend WithEvents lblClose As System.Windows.Forms.Label
    Friend WithEvents txtCloseStock As System.Windows.Forms.TextBox
    Friend WithEvents lblPrevOpen As System.Windows.Forms.Label
    Friend WithEvents txtPrevOpenStock As System.Windows.Forms.TextBox
    Friend WithEvents lblNote As System.Windows.Forms.Label
    Friend WithEvents tpCash As System.Windows.Forms.TabPage
    Friend WithEvents dgCash As System.Windows.Forms.DataGridView
    Friend WithEvents tpLoans As System.Windows.Forms.TabPage
    Friend WithEvents dgLoans As System.Windows.Forms.DataGridView
    Friend WithEvents tpGst As System.Windows.Forms.TabPage
    Friend WithEvents dgGst As System.Windows.Forms.DataGridView
    Friend WithEvents tpRatios As System.Windows.Forms.TabPage
    Friend WithEvents dgRatios As System.Windows.Forms.DataGridView
    Friend WithEvents tpTds As System.Windows.Forms.TabPage
    Friend WithEvents dgTds As System.Windows.Forms.DataGridView
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
End Class
