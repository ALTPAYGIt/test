<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageForms
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblFormName = New System.Windows.Forms.Label
        Me.txtFormName = New System.Windows.Forms.TextBox
        Me.imgPrimary = New System.Windows.Forms.PictureBox
        Me.imgSecondary = New System.Windows.Forms.PictureBox
        Me.dlgOpenFile = New System.Windows.Forms.OpenFileDialog
        Me.lblAttributes = New System.Windows.Forms.Label
        Me.txtAttributes = New System.Windows.Forms.NumericUpDown
        Me.lblPrimary = New System.Windows.Forms.Label
        Me.lblSecondary = New System.Windows.Forms.Label
        Me.pnlBottom = New System.Windows.Forms.Panel
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.txtPrimaryIndex = New System.Windows.Forms.NumericUpDown
        Me.txtSecondaryIndex = New System.Windows.Forms.NumericUpDown
        Me.imgMaster = New System.Windows.Forms.PictureBox
        Me.imgNew = New System.Windows.Forms.PictureBox
        Me.lblMode = New System.Windows.Forms.Label
        Me.btnAttributes = New System.Windows.Forms.Button
        CType(Me.imgPrimary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgSecondary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAttributes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPrimaryIndex, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSecondaryIndex, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblFormName
        '
        Me.lblFormName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFormName.Location = New System.Drawing.Point(12, 15)
        Me.lblFormName.Name = "lblFormName"
        Me.lblFormName.Size = New System.Drawing.Size(76, 17)
        Me.lblFormName.TabIndex = 5
        Me.lblFormName.Text = "Form Name"
        Me.lblFormName.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtFormName
        '
        Me.txtFormName.AccessibleDescription = "Form Name"
        Me.txtFormName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFormName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFormName.Location = New System.Drawing.Point(90, 13)
        Me.txtFormName.MaxLength = 30
        Me.txtFormName.Name = "txtFormName"
        Me.txtFormName.Size = New System.Drawing.Size(210, 21)
        Me.txtFormName.TabIndex = 0
        Me.txtFormName.Tag = "C"
        '
        'imgPrimary
        '
        Me.imgPrimary.AccessibleDescription = "Primary Image"
        Me.imgPrimary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imgPrimary.Cursor = System.Windows.Forms.Cursors.Hand
        Me.imgPrimary.Location = New System.Drawing.Point(15, 87)
        Me.imgPrimary.Name = "imgPrimary"
        Me.imgPrimary.Size = New System.Drawing.Size(170, 114)
        Me.imgPrimary.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgPrimary.TabIndex = 6
        Me.imgPrimary.TabStop = False
        Me.imgPrimary.Tag = "C"
        '
        'imgSecondary
        '
        Me.imgSecondary.AccessibleDescription = "Secondary Image"
        Me.imgSecondary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imgSecondary.Cursor = System.Windows.Forms.Cursors.Hand
        Me.imgSecondary.Location = New System.Drawing.Point(201, 87)
        Me.imgSecondary.Name = "imgSecondary"
        Me.imgSecondary.Size = New System.Drawing.Size(170, 114)
        Me.imgSecondary.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.imgSecondary.TabIndex = 7
        Me.imgSecondary.TabStop = False
        Me.imgSecondary.Tag = "C"
        '
        'dlgOpenFile
        '
        Me.dlgOpenFile.Filter = "All Files|*.*|Bitmaps|*.bmp|GIFs|*.gif|JPEGs|*.jpg"
        Me.dlgOpenFile.FilterIndex = 4
        Me.dlgOpenFile.Title = "Select Image"
        '
        'lblAttributes
        '
        Me.lblAttributes.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAttributes.Location = New System.Drawing.Point(12, 47)
        Me.lblAttributes.Name = "lblAttributes"
        Me.lblAttributes.Size = New System.Drawing.Size(76, 17)
        Me.lblAttributes.TabIndex = 8
        Me.lblAttributes.Text = "Attributres"
        Me.lblAttributes.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtAttributes
        '
        Me.txtAttributes.AccessibleDescription = "Attributes"
        Me.txtAttributes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAttributes.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAttributes.Location = New System.Drawing.Point(90, 45)
        Me.txtAttributes.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        Me.txtAttributes.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.txtAttributes.Name = "txtAttributes"
        Me.txtAttributes.Size = New System.Drawing.Size(51, 21)
        Me.txtAttributes.TabIndex = 1
        Me.txtAttributes.Tag = "C"
        Me.txtAttributes.Value = New Decimal(New Integer() {4, 0, 0, 0})
        '
        'lblPrimary
        '
        Me.lblPrimary.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrimary.Location = New System.Drawing.Point(15, 206)
        Me.lblPrimary.Name = "lblPrimary"
        Me.lblPrimary.Size = New System.Drawing.Size(110, 17)
        Me.lblPrimary.TabIndex = 9
        Me.lblPrimary.Text = "Primary Image"
        Me.lblPrimary.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'lblSecondary
        '
        Me.lblSecondary.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSecondary.Location = New System.Drawing.Point(208, 206)
        Me.lblSecondary.Name = "lblSecondary"
        Me.lblSecondary.Size = New System.Drawing.Size(110, 17)
        Me.lblSecondary.TabIndex = 10
        Me.lblSecondary.Text = "Secondary Image"
        Me.lblSecondary.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'pnlBottom
        '
        Me.pnlBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBottom.Location = New System.Drawing.Point(0, 246)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(402, 1)
        Me.pnlBottom.TabIndex = 13
        '
        'btnClose
        '
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Location = New System.Drawing.Point(306, 263)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(65, 30)
        Me.btnClose.TabIndex = 6
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(235, 263)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(65, 30)
        Me.btnSave.TabIndex = 5
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'txtPrimaryIndex
        '
        Me.txtPrimaryIndex.AccessibleDescription = "Primary Index"
        Me.txtPrimaryIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrimaryIndex.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrimaryIndex.Location = New System.Drawing.Point(127, 206)
        Me.txtPrimaryIndex.Maximum = New Decimal(New Integer() {9, 0, 0, 0})
        Me.txtPrimaryIndex.Name = "txtPrimaryIndex"
        Me.txtPrimaryIndex.Size = New System.Drawing.Size(38, 21)
        Me.txtPrimaryIndex.TabIndex = 3
        Me.txtPrimaryIndex.Tag = "C"
        '
        'txtSecondaryIndex
        '
        Me.txtSecondaryIndex.AccessibleDescription = "Secondary Index"
        Me.txtSecondaryIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSecondaryIndex.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSecondaryIndex.Location = New System.Drawing.Point(320, 206)
        Me.txtSecondaryIndex.Maximum = New Decimal(New Integer() {9, 0, 0, 0})
        Me.txtSecondaryIndex.Name = "txtSecondaryIndex"
        Me.txtSecondaryIndex.Size = New System.Drawing.Size(38, 21)
        Me.txtSecondaryIndex.TabIndex = 4
        Me.txtSecondaryIndex.Tag = "C"
        Me.txtSecondaryIndex.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'imgMaster
        '
        Me.imgMaster.Location = New System.Drawing.Point(344, 14)
        Me.imgMaster.Name = "imgMaster"
        Me.imgMaster.Size = New System.Drawing.Size(22, 22)
        Me.imgMaster.TabIndex = 16
        Me.imgMaster.TabStop = False
        '
        'imgNew
        '
        Me.imgNew.Location = New System.Drawing.Point(316, 14)
        Me.imgNew.Name = "imgNew"
        Me.imgNew.Size = New System.Drawing.Size(22, 22)
        Me.imgNew.TabIndex = 17
        Me.imgNew.TabStop = False
        '
        'lblMode
        '
        Me.lblMode.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMode.Location = New System.Drawing.Point(12, 263)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.Size = New System.Drawing.Size(173, 30)
        Me.lblMode.TabIndex = 18
        Me.lblMode.Text = "Mode"
        Me.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnAttributes
        '
        Me.btnAttributes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAttributes.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAttributes.Location = New System.Drawing.Point(153, 45)
        Me.btnAttributes.Name = "btnAttributes"
        Me.btnAttributes.Size = New System.Drawing.Size(147, 22)
        Me.btnAttributes.TabIndex = 2
        Me.btnAttributes.Text = "Manage Attributes"
        Me.btnAttributes.UseVisualStyleBackColor = True
        '
        'frmManageForms
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(386, 304)
        Me.Controls.Add(Me.btnAttributes)
        Me.Controls.Add(Me.lblMode)
        Me.Controls.Add(Me.imgNew)
        Me.Controls.Add(Me.imgMaster)
        Me.Controls.Add(Me.txtSecondaryIndex)
        Me.Controls.Add(Me.txtPrimaryIndex)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.lblSecondary)
        Me.Controls.Add(Me.lblPrimary)
        Me.Controls.Add(Me.txtAttributes)
        Me.Controls.Add(Me.lblAttributes)
        Me.Controls.Add(Me.imgSecondary)
        Me.Controls.Add(Me.imgPrimary)
        Me.Controls.Add(Me.lblFormName)
        Me.Controls.Add(Me.txtFormName)
        Me.Name = "frmManageForms"
        Me.Text = "frmManageForms"
        CType(Me.imgPrimary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgSecondary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAttributes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPrimaryIndex, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSecondaryIndex, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblFormName As System.Windows.Forms.Label
    Friend WithEvents txtFormName As System.Windows.Forms.TextBox
    Friend WithEvents imgPrimary As System.Windows.Forms.PictureBox
    Friend WithEvents imgSecondary As System.Windows.Forms.PictureBox
    Friend WithEvents dlgOpenFile As System.Windows.Forms.OpenFileDialog
    Friend WithEvents lblAttributes As System.Windows.Forms.Label
    Friend WithEvents txtAttributes As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblPrimary As System.Windows.Forms.Label
    Friend WithEvents lblSecondary As System.Windows.Forms.Label
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents txtPrimaryIndex As System.Windows.Forms.NumericUpDown
    Friend WithEvents txtSecondaryIndex As System.Windows.Forms.NumericUpDown
    Friend WithEvents imgMaster As System.Windows.Forms.PictureBox
    Friend WithEvents imgNew As System.Windows.Forms.PictureBox
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents btnAttributes As System.Windows.Forms.Button
End Class
