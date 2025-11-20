<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageUsers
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
        Me.lblUserName = New System.Windows.Forms.Label
        Me.txtUserName = New System.Windows.Forms.TextBox
        Me.pnlBottom = New System.Windows.Forms.Panel
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.imgMaster = New System.Windows.Forms.PictureBox
        Me.imgNew = New System.Windows.Forms.PictureBox
        Me.lblMode = New System.Windows.Forms.Label
        Me.lblEmployeeId = New System.Windows.Forms.Label
        Me.lblPassword = New System.Windows.Forms.Label
        Me.txtPassword = New System.Windows.Forms.TextBox
        Me.cboEmployeeId = New System.Windows.Forms.ComboBox
        Me.cboGroupId = New System.Windows.Forms.ComboBox
        Me.lblGroupId = New System.Windows.Forms.Label
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblUserName
        '
        Me.lblUserName.AccessibleDescription = ""
        Me.lblUserName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserName.Location = New System.Drawing.Point(12, 17)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Size = New System.Drawing.Size(86, 17)
        Me.lblUserName.TabIndex = 5
        Me.lblUserName.Text = "Username"
        Me.lblUserName.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtUserName
        '
        Me.txtUserName.AccessibleDescription = "Username"
        Me.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUserName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.Location = New System.Drawing.Point(104, 15)
        Me.txtUserName.MaxLength = 30
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(177, 21)
        Me.txtUserName.TabIndex = 0
        Me.txtUserName.Tag = "C"
        '
        'pnlBottom
        '
        Me.pnlBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBottom.Location = New System.Drawing.Point(0, 186)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(402, 1)
        Me.pnlBottom.TabIndex = 13
        '
        'btnClose
        '
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Location = New System.Drawing.Point(306, 203)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(65, 30)
        Me.btnClose.TabIndex = 5
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(235, 203)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(65, 30)
        Me.btnSave.TabIndex = 4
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
        Me.lblMode.Location = New System.Drawing.Point(12, 203)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.Size = New System.Drawing.Size(173, 30)
        Me.lblMode.TabIndex = 18
        Me.lblMode.Text = "Mode"
        Me.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblEmployeeId
        '
        Me.lblEmployeeId.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployeeId.Location = New System.Drawing.Point(12, 93)
        Me.lblEmployeeId.Name = "lblEmployeeId"
        Me.lblEmployeeId.Size = New System.Drawing.Size(86, 17)
        Me.lblEmployeeId.TabIndex = 26
        Me.lblEmployeeId.Text = "Employee"
        Me.lblEmployeeId.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'lblPassword
        '
        Me.lblPassword.AccessibleDescription = ""
        Me.lblPassword.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPassword.Location = New System.Drawing.Point(12, 55)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(86, 17)
        Me.lblPassword.TabIndex = 28
        Me.lblPassword.Text = "Password"
        Me.lblPassword.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtPassword
        '
        Me.txtPassword.AccessibleDescription = "Password"
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPassword.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.Location = New System.Drawing.Point(104, 53)
        Me.txtPassword.MaxLength = 30
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(177, 21)
        Me.txtPassword.TabIndex = 1
        Me.txtPassword.Tag = "C"
        '
        'cboEmployeeId
        '
        Me.cboEmployeeId.AccessibleDescription = "Employee"
        Me.cboEmployeeId.AccessibleName = ""
        Me.cboEmployeeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEmployeeId.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.cboEmployeeId.FormattingEnabled = True
        Me.cboEmployeeId.Location = New System.Drawing.Point(104, 91)
        Me.cboEmployeeId.Name = "cboEmployeeId"
        Me.cboEmployeeId.Size = New System.Drawing.Size(177, 21)
        Me.cboEmployeeId.TabIndex = 2
        Me.cboEmployeeId.Tag = "C"
        '
        'cboGroupId
        '
        Me.cboGroupId.AccessibleDescription = "Group"
        Me.cboGroupId.AccessibleName = ""
        Me.cboGroupId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGroupId.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.cboGroupId.FormattingEnabled = True
        Me.cboGroupId.Location = New System.Drawing.Point(104, 129)
        Me.cboGroupId.Name = "cboGroupId"
        Me.cboGroupId.Size = New System.Drawing.Size(177, 21)
        Me.cboGroupId.TabIndex = 3
        Me.cboGroupId.Tag = "C"
        '
        'lblGroupId
        '
        Me.lblGroupId.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGroupId.Location = New System.Drawing.Point(12, 131)
        Me.lblGroupId.Name = "lblGroupId"
        Me.lblGroupId.Size = New System.Drawing.Size(86, 17)
        Me.lblGroupId.TabIndex = 30
        Me.lblGroupId.Text = "Group"
        Me.lblGroupId.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'frmManageUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(386, 245)
        Me.Controls.Add(Me.cboGroupId)
        Me.Controls.Add(Me.lblGroupId)
        Me.Controls.Add(Me.cboEmployeeId)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblEmployeeId)
        Me.Controls.Add(Me.lblMode)
        Me.Controls.Add(Me.imgNew)
        Me.Controls.Add(Me.imgMaster)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.lblUserName)
        Me.Controls.Add(Me.txtUserName)
        Me.Name = "frmManageUsers"
        Me.Text = "frmManageUsers"
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblUserName As System.Windows.Forms.Label
    Friend WithEvents txtUserName As System.Windows.Forms.TextBox
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents imgMaster As System.Windows.Forms.PictureBox
    Friend WithEvents imgNew As System.Windows.Forms.PictureBox
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblEmployeeId As System.Windows.Forms.Label
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents cboEmployeeId As System.Windows.Forms.ComboBox
    Friend WithEvents cboGroupId As System.Windows.Forms.ComboBox
    Friend WithEvents lblGroupId As System.Windows.Forms.Label
End Class
