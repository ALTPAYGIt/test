<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageGroups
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
        Me.lblGroupName = New System.Windows.Forms.Label
        Me.txtGroupName = New System.Windows.Forms.TextBox
        Me.lblGroupRights = New System.Windows.Forms.Label
        Me.pnlBottom = New System.Windows.Forms.Panel
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.imgMaster = New System.Windows.Forms.PictureBox
        Me.imgNew = New System.Windows.Forms.PictureBox
        Me.lblMode = New System.Windows.Forms.Label
        Me.lstGroupRights = New System.Windows.Forms.CheckedListBox
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblGroupName
        '
        Me.lblGroupName.AccessibleDescription = ""
        Me.lblGroupName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGroupName.Location = New System.Drawing.Point(12, 17)
        Me.lblGroupName.Name = "lblGroupName"
        Me.lblGroupName.Size = New System.Drawing.Size(86, 17)
        Me.lblGroupName.TabIndex = 5
        Me.lblGroupName.Text = "Group Name"
        Me.lblGroupName.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtGroupName
        '
        Me.txtGroupName.AccessibleDescription = "Group Name"
        Me.txtGroupName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGroupName.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGroupName.Location = New System.Drawing.Point(104, 15)
        Me.txtGroupName.MaxLength = 30
        Me.txtGroupName.Name = "txtGroupName"
        Me.txtGroupName.Size = New System.Drawing.Size(177, 21)
        Me.txtGroupName.TabIndex = 0
        Me.txtGroupName.Tag = "C"
        '
        'lblGroupRights
        '
        Me.lblGroupRights.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGroupRights.Location = New System.Drawing.Point(12, 50)
        Me.lblGroupRights.Name = "lblGroupRights"
        Me.lblGroupRights.Size = New System.Drawing.Size(86, 17)
        Me.lblGroupRights.TabIndex = 8
        Me.lblGroupRights.Text = "Group Rights"
        Me.lblGroupRights.TextAlign = System.Drawing.ContentAlignment.BottomLeft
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
        Me.btnClose.TabIndex = 3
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
        Me.btnSave.TabIndex = 2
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
        'lstGroupRights
        '
        Me.lstGroupRights.AccessibleDescription = "Group Rights"
        Me.lstGroupRights.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lstGroupRights.CheckOnClick = True
        Me.lstGroupRights.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstGroupRights.FormattingEnabled = True
        Me.lstGroupRights.Location = New System.Drawing.Point(104, 50)
        Me.lstGroupRights.Name = "lstGroupRights"
        Me.lstGroupRights.Size = New System.Drawing.Size(262, 178)
        Me.lstGroupRights.TabIndex = 1
        '
        'frmManageGroups
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(386, 304)
        Me.Controls.Add(Me.lstGroupRights)
        Me.Controls.Add(Me.lblMode)
        Me.Controls.Add(Me.imgNew)
        Me.Controls.Add(Me.imgMaster)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.lblGroupRights)
        Me.Controls.Add(Me.lblGroupName)
        Me.Controls.Add(Me.txtGroupName)
        Me.Name = "frmManageGroups"
        Me.Text = "frmManageGroups"
        CType(Me.imgMaster, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgNew, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblGroupName As System.Windows.Forms.Label
    Friend WithEvents txtGroupName As System.Windows.Forms.TextBox
    Friend WithEvents lblGroupRights As System.Windows.Forms.Label
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents imgMaster As System.Windows.Forms.PictureBox
    Friend WithEvents imgNew As System.Windows.Forms.PictureBox
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lstGroupRights As System.Windows.Forms.CheckedListBox
End Class
