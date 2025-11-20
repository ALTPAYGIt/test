<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageEmployees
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
        Me.lblEmployeeName = New System.Windows.Forms.Label
        Me.txtEmployeeName = New System.Windows.Forms.TextBox
        Me.lblNICNumber = New System.Windows.Forms.Label
        Me.pnlBottom = New System.Windows.Forms.Panel
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.imgMaster = New System.Windows.Forms.PictureBox
        Me.imgNew = New System.Windows.Forms.PictureBox
        Me.lblMode = New System.Windows.Forms.Label
        Me.txtContactNumber = New System.Windows.Forms.MaskedTextBox
        Me.txtNICNumber = New System.Windows.Forms.MaskedTextBox
        Me.rdoGenderCodeM = New System.Windows.Forms.RadioButton
        Me.rdoGenderCodeF = New System.Windows.Forms.RadioButton
        Me.txtDateOfBirth = New System.Windows.Forms.MaskedTextBox
        Me.lblContactNumber = New System.Windows.Forms.Label
        Me.lblDateOfBirth = New System.Windows.Forms.Label
        Me.lblEmailAddress = New System.Windows.Forms.Label
        Me.txtEmailAddress = New System.Windows.Forms.TextBox
        Me.lblGenderCode = New System.Windows.Forms.Label
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblEmployeeName
        '
        Me.lblEmployeeName.AccessibleDescription = ""
        Me.lblEmployeeName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployeeName.Location = New System.Drawing.Point(12, 17)
        Me.lblEmployeeName.Name = "lblEmployeeName"
        Me.lblEmployeeName.Size = New System.Drawing.Size(86, 17)
        Me.lblEmployeeName.TabIndex = 5
        Me.lblEmployeeName.Text = "Employee Name"
        Me.lblEmployeeName.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtEmployeeName
        '
        Me.txtEmployeeName.AccessibleDescription = "Employee Name"
        Me.txtEmployeeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmployeeName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmployeeName.Location = New System.Drawing.Point(104, 15)
        Me.txtEmployeeName.MaxLength = 30
        Me.txtEmployeeName.Name = "txtEmployeeName"
        Me.txtEmployeeName.Size = New System.Drawing.Size(177, 21)
        Me.txtEmployeeName.TabIndex = 0
        Me.txtEmployeeName.Tag = "C"
        '
        'lblNICNumber
        '
        Me.lblNICNumber.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNICNumber.Location = New System.Drawing.Point(12, 52)
        Me.lblNICNumber.Name = "lblNICNumber"
        Me.lblNICNumber.Size = New System.Drawing.Size(86, 17)
        Me.lblNICNumber.TabIndex = 8
        Me.lblNICNumber.Text = "NIC Number"
        Me.lblNICNumber.TextAlign = System.Drawing.ContentAlignment.BottomLeft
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
        'txtContactNumber
        '
        Me.txtContactNumber.AccessibleDescription = "Contact Number"
        Me.txtContactNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtContactNumber.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContactNumber.Location = New System.Drawing.Point(104, 86)
        Me.txtContactNumber.Mask = "000-000-0000"
        Me.txtContactNumber.Name = "txtContactNumber"
        Me.txtContactNumber.Size = New System.Drawing.Size(177, 21)
        Me.txtContactNumber.TabIndex = 2
        Me.txtContactNumber.Tag = "C"
        '
        'txtNICNumber
        '
        Me.txtNICNumber.AccessibleDescription = "NIC Number"
        Me.txtNICNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNICNumber.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNICNumber.Location = New System.Drawing.Point(104, 51)
        Me.txtNICNumber.Mask = "00000-0000000-0"
        Me.txtNICNumber.Name = "txtNICNumber"
        Me.txtNICNumber.Size = New System.Drawing.Size(177, 21)
        Me.txtNICNumber.TabIndex = 1
        Me.txtNICNumber.Tag = "C"
        '
        'rdoGenderCodeM
        '
        Me.rdoGenderCodeM.AutoSize = True
        Me.rdoGenderCodeM.Checked = True
        Me.rdoGenderCodeM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdoGenderCodeM.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoGenderCodeM.Location = New System.Drawing.Point(103, 198)
        Me.rdoGenderCodeM.Name = "rdoGenderCodeM"
        Me.rdoGenderCodeM.Size = New System.Drawing.Size(46, 17)
        Me.rdoGenderCodeM.TabIndex = 22
        Me.rdoGenderCodeM.TabStop = True
        Me.rdoGenderCodeM.Text = "Male"
        Me.rdoGenderCodeM.UseVisualStyleBackColor = True
        '
        'rdoGenderCodeF
        '
        Me.rdoGenderCodeF.AutoSize = True
        Me.rdoGenderCodeF.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdoGenderCodeF.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoGenderCodeF.Location = New System.Drawing.Point(156, 198)
        Me.rdoGenderCodeF.Name = "rdoGenderCodeF"
        Me.rdoGenderCodeF.Size = New System.Drawing.Size(58, 17)
        Me.rdoGenderCodeF.TabIndex = 23
        Me.rdoGenderCodeF.Text = "Female"
        Me.rdoGenderCodeF.UseVisualStyleBackColor = True
        '
        'txtDateOfBirth
        '
        Me.txtDateOfBirth.AccessibleDescription = "Date Of Birth"
        Me.txtDateOfBirth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDateOfBirth.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDateOfBirth.Location = New System.Drawing.Point(103, 157)
        Me.txtDateOfBirth.Mask = "00/00/0000"
        Me.txtDateOfBirth.Name = "txtDateOfBirth"
        Me.txtDateOfBirth.Size = New System.Drawing.Size(177, 21)
        Me.txtDateOfBirth.TabIndex = 4
        Me.txtDateOfBirth.Tag = "C"
        '
        'lblContactNumber
        '
        Me.lblContactNumber.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblContactNumber.Location = New System.Drawing.Point(12, 87)
        Me.lblContactNumber.Name = "lblContactNumber"
        Me.lblContactNumber.Size = New System.Drawing.Size(86, 17)
        Me.lblContactNumber.TabIndex = 25
        Me.lblContactNumber.Text = "Contact Number"
        Me.lblContactNumber.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'lblDateOfBirth
        '
        Me.lblDateOfBirth.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateOfBirth.Location = New System.Drawing.Point(11, 157)
        Me.lblDateOfBirth.Name = "lblDateOfBirth"
        Me.lblDateOfBirth.Size = New System.Drawing.Size(86, 17)
        Me.lblDateOfBirth.TabIndex = 26
        Me.lblDateOfBirth.Text = "Date Of Birth"
        Me.lblDateOfBirth.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'lblEmailAddress
        '
        Me.lblEmailAddress.AccessibleDescription = ""
        Me.lblEmailAddress.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmailAddress.Location = New System.Drawing.Point(11, 122)
        Me.lblEmailAddress.Name = "lblEmailAddress"
        Me.lblEmailAddress.Size = New System.Drawing.Size(86, 17)
        Me.lblEmailAddress.TabIndex = 28
        Me.lblEmailAddress.Text = "Email Address"
        Me.lblEmailAddress.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtEmailAddress
        '
        Me.txtEmailAddress.AccessibleDescription = "Email Address"
        Me.txtEmailAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmailAddress.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmailAddress.Location = New System.Drawing.Point(103, 121)
        Me.txtEmailAddress.MaxLength = 30
        Me.txtEmailAddress.Name = "txtEmailAddress"
        Me.txtEmailAddress.Size = New System.Drawing.Size(177, 21)
        Me.txtEmailAddress.TabIndex = 3
        Me.txtEmailAddress.Tag = "C"
        '
        'lblGenderCode
        '
        Me.lblGenderCode.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGenderCode.Location = New System.Drawing.Point(12, 197)
        Me.lblGenderCode.Name = "lblGenderCode"
        Me.lblGenderCode.Size = New System.Drawing.Size(86, 17)
        Me.lblGenderCode.TabIndex = 29
        Me.lblGenderCode.Text = "Gender Code"
        Me.lblGenderCode.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'frmManageEmployees
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(386, 304)
        Me.Controls.Add(Me.lblGenderCode)
        Me.Controls.Add(Me.lblEmailAddress)
        Me.Controls.Add(Me.txtEmailAddress)
        Me.Controls.Add(Me.lblDateOfBirth)
        Me.Controls.Add(Me.lblContactNumber)
        Me.Controls.Add(Me.txtDateOfBirth)
        Me.Controls.Add(Me.rdoGenderCodeF)
        Me.Controls.Add(Me.rdoGenderCodeM)
        Me.Controls.Add(Me.txtNICNumber)
        Me.Controls.Add(Me.txtContactNumber)
        Me.Controls.Add(Me.lblMode)
        Me.Controls.Add(Me.imgNew)
        Me.Controls.Add(Me.imgMaster)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.lblNICNumber)
        Me.Controls.Add(Me.lblEmployeeName)
        Me.Controls.Add(Me.txtEmployeeName)
        Me.Name = "frmManageEmployees"
        Me.Text = "frmManageEmployees"
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblEmployeeName As System.Windows.Forms.Label
    Friend WithEvents txtEmployeeName As System.Windows.Forms.TextBox
    Friend WithEvents lblNICNumber As System.Windows.Forms.Label
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents imgMaster As System.Windows.Forms.PictureBox
    Friend WithEvents imgNew As System.Windows.Forms.PictureBox
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents txtContactNumber As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtNICNumber As System.Windows.Forms.MaskedTextBox
    Friend WithEvents rdoGenderCodeM As System.Windows.Forms.RadioButton
    Friend WithEvents rdoGenderCodeF As System.Windows.Forms.RadioButton
    Friend WithEvents txtDateOfBirth As System.Windows.Forms.MaskedTextBox
    Friend WithEvents lblContactNumber As System.Windows.Forms.Label
    Friend WithEvents lblDateOfBirth As System.Windows.Forms.Label
    Friend WithEvents lblEmailAddress As System.Windows.Forms.Label
    Friend WithEvents txtEmailAddress As System.Windows.Forms.TextBox
    Friend WithEvents lblGenderCode As System.Windows.Forms.Label
End Class
