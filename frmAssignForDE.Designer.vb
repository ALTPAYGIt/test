<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAssignForDE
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
        Me.btnClose = New System.Windows.Forms.Button
        Me.dlgFolder = New System.Windows.Forms.FolderBrowserDialog
        Me.lstFiles = New System.Windows.Forms.ListBox
        Me.lstAssigned = New System.Windows.Forms.ListBox
        Me.btnAssignAll = New System.Windows.Forms.Button
        Me.btnAssignSel = New System.Windows.Forms.Button
        Me.btnDeassignAll = New System.Windows.Forms.Button
        Me.btnDeassignSel = New System.Windows.Forms.Button
        Me.cboUser = New System.Windows.Forms.ComboBox
        Me.lblUser = New System.Windows.Forms.Label
        Me.cboForm = New System.Windows.Forms.ComboBox
        Me.lblForm = New System.Windows.Forms.Label
        Me.btnAssign = New System.Windows.Forms.Button
        Me.pnlBottom = New System.Windows.Forms.Panel
        Me.SuspendLayout()
        '
        'btnClose
        '
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Location = New System.Drawing.Point(306, 263)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(65, 30)
        Me.btnClose.TabIndex = 5
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'dlgFolder
        '
        Me.dlgFolder.ShowNewFolderButton = False
        '
        'lstFiles
        '
        Me.lstFiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lstFiles.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.lstFiles.FormattingEnabled = True
        Me.lstFiles.Location = New System.Drawing.Point(12, 51)
        Me.lstFiles.Name = "lstFiles"
        Me.lstFiles.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.lstFiles.Size = New System.Drawing.Size(147, 184)
        Me.lstFiles.TabIndex = 6
        '
        'lstAssigned
        '
        Me.lstAssigned.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lstAssigned.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.lstAssigned.FormattingEnabled = True
        Me.lstAssigned.Location = New System.Drawing.Point(227, 51)
        Me.lstAssigned.Name = "lstAssigned"
        Me.lstAssigned.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.lstAssigned.Size = New System.Drawing.Size(147, 184)
        Me.lstAssigned.TabIndex = 7
        '
        'btnAssignAll
        '
        Me.btnAssignAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAssignAll.Font = New System.Drawing.Font("Webdings", 11.0!)
        Me.btnAssignAll.Location = New System.Drawing.Point(177, 71)
        Me.btnAssignAll.Name = "btnAssignAll"
        Me.btnAssignAll.Size = New System.Drawing.Size(32, 30)
        Me.btnAssignAll.TabIndex = 8
        Me.btnAssignAll.Text = "8"
        Me.btnAssignAll.UseVisualStyleBackColor = True
        '
        'btnAssignSel
        '
        Me.btnAssignSel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAssignSel.Font = New System.Drawing.Font("Webdings", 11.0!)
        Me.btnAssignSel.Location = New System.Drawing.Point(177, 109)
        Me.btnAssignSel.Name = "btnAssignSel"
        Me.btnAssignSel.Size = New System.Drawing.Size(32, 30)
        Me.btnAssignSel.TabIndex = 9
        Me.btnAssignSel.Text = "4"
        Me.btnAssignSel.UseVisualStyleBackColor = True
        '
        'btnDeassignAll
        '
        Me.btnDeassignAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDeassignAll.Font = New System.Drawing.Font("Webdings", 11.0!)
        Me.btnDeassignAll.Location = New System.Drawing.Point(177, 185)
        Me.btnDeassignAll.Name = "btnDeassignAll"
        Me.btnDeassignAll.Size = New System.Drawing.Size(32, 30)
        Me.btnDeassignAll.TabIndex = 11
        Me.btnDeassignAll.Text = "7"
        Me.btnDeassignAll.UseVisualStyleBackColor = True
        '
        'btnDeassignSel
        '
        Me.btnDeassignSel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDeassignSel.Font = New System.Drawing.Font("Webdings", 11.0!)
        Me.btnDeassignSel.Location = New System.Drawing.Point(177, 147)
        Me.btnDeassignSel.Name = "btnDeassignSel"
        Me.btnDeassignSel.Size = New System.Drawing.Size(32, 30)
        Me.btnDeassignSel.TabIndex = 10
        Me.btnDeassignSel.Text = "3"
        Me.btnDeassignSel.UseVisualStyleBackColor = True
        '
        'cboUser
        '
        Me.cboUser.AccessibleDescription = "User"
        Me.cboUser.AccessibleName = ""
        Me.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUser.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboUser.FormattingEnabled = True
        Me.cboUser.Location = New System.Drawing.Point(260, 14)
        Me.cboUser.Name = "cboUser"
        Me.cboUser.Size = New System.Drawing.Size(114, 21)
        Me.cboUser.TabIndex = 31
        Me.cboUser.Tag = "C"
        '
        'lblUser
        '
        Me.lblUser.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.Location = New System.Drawing.Point(224, 16)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(34, 17)
        Me.lblUser.TabIndex = 32
        Me.lblUser.Text = "User"
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'cboForm
        '
        Me.cboForm.AccessibleDescription = "Form"
        Me.cboForm.AccessibleName = ""
        Me.cboForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboForm.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboForm.FormattingEnabled = True
        Me.cboForm.Location = New System.Drawing.Point(45, 14)
        Me.cboForm.Name = "cboForm"
        Me.cboForm.Size = New System.Drawing.Size(114, 21)
        Me.cboForm.TabIndex = 33
        Me.cboForm.Tag = "C"
        '
        'lblForm
        '
        Me.lblForm.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblForm.Location = New System.Drawing.Point(9, 16)
        Me.lblForm.Name = "lblForm"
        Me.lblForm.Size = New System.Drawing.Size(34, 17)
        Me.lblForm.TabIndex = 34
        Me.lblForm.Text = "Form"
        Me.lblForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'btnAssign
        '
        Me.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAssign.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAssign.Location = New System.Drawing.Point(235, 263)
        Me.btnAssign.Name = "btnAssign"
        Me.btnAssign.Size = New System.Drawing.Size(65, 30)
        Me.btnAssign.TabIndex = 35
        Me.btnAssign.Text = "Assign"
        Me.btnAssign.UseVisualStyleBackColor = True
        '
        'pnlBottom
        '
        Me.pnlBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBottom.Location = New System.Drawing.Point(-8, 248)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(402, 1)
        Me.pnlBottom.TabIndex = 36
        '
        'frmAssignForDE
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(386, 304)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.btnAssign)
        Me.Controls.Add(Me.cboForm)
        Me.Controls.Add(Me.lblForm)
        Me.Controls.Add(Me.cboUser)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.btnDeassignAll)
        Me.Controls.Add(Me.btnDeassignSel)
        Me.Controls.Add(Me.btnAssignSel)
        Me.Controls.Add(Me.btnAssignAll)
        Me.Controls.Add(Me.lstAssigned)
        Me.Controls.Add(Me.lstFiles)
        Me.Controls.Add(Me.btnClose)
        Me.Name = "frmAssignForDE"
        Me.Text = "frmAssignForDE"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents dlgFolder As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents lstFiles As System.Windows.Forms.ListBox
    Friend WithEvents lstAssigned As System.Windows.Forms.ListBox
    Friend WithEvents btnAssignAll As System.Windows.Forms.Button
    Friend WithEvents btnAssignSel As System.Windows.Forms.Button
    Friend WithEvents btnDeassignAll As System.Windows.Forms.Button
    Friend WithEvents btnDeassignSel As System.Windows.Forms.Button
    Friend WithEvents cboUser As System.Windows.Forms.ComboBox
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents cboForm As System.Windows.Forms.ComboBox
    Friend WithEvents lblForm As System.Windows.Forms.Label
    Friend WithEvents btnAssign As System.Windows.Forms.Button
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
End Class
