<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataApproval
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
        Me.cboForm = New System.Windows.Forms.ComboBox
        Me.lblForm = New System.Windows.Forms.Label
        Me.btnApproval = New System.Windows.Forms.Button
        Me.pnlBottom = New System.Windows.Forms.Panel
        Me.imgView = New System.Windows.Forms.PictureBox
        Me.btnPrevious = New System.Windows.Forms.Button
        Me.pnlMain = New System.Windows.Forms.Panel
        Me.pnlView = New System.Windows.Forms.Panel
        CType(Me.imgView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlView.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnClose
        '
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Location = New System.Drawing.Point(759, 421)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(65, 30)
        Me.btnClose.TabIndex = 4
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
        Me.lstFiles.Size = New System.Drawing.Size(147, 327)
        Me.lstFiles.TabIndex = 6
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
        Me.cboForm.TabIndex = 0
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
        'btnApproval
        '
        Me.btnApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApproval.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnApproval.Location = New System.Drawing.Point(639, 421)
        Me.btnApproval.Name = "btnApproval"
        Me.btnApproval.Size = New System.Drawing.Size(114, 30)
        Me.btnApproval.TabIndex = 2
        Me.btnApproval.Text = "Approve && Next"
        Me.btnApproval.UseVisualStyleBackColor = True
        '
        'pnlBottom
        '
        Me.pnlBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBottom.Location = New System.Drawing.Point(-8, 402)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(847, 1)
        Me.pnlBottom.TabIndex = 36
        '
        'imgView
        '
        Me.imgView.Location = New System.Drawing.Point(0, 0)
        Me.imgView.Name = "imgView"
        Me.imgView.Size = New System.Drawing.Size(650, 400)
        Me.imgView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgView.TabIndex = 37
        Me.imgView.TabStop = False
        '
        'btnPrevious
        '
        Me.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrevious.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrevious.Location = New System.Drawing.Point(556, 421)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(77, 30)
        Me.btnPrevious.TabIndex = 3
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = True
        '
        'pnlMain
        '
        Me.pnlMain.Location = New System.Drawing.Point(174, 166)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Padding = New System.Windows.Forms.Padding(4, 16, 4, 16)
        Me.pnlMain.Size = New System.Drawing.Size(650, 212)
        Me.pnlMain.TabIndex = 1
        '
        'pnlView
        '
        Me.pnlView.AutoScroll = True
        Me.pnlView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlView.Controls.Add(Me.imgView)
        Me.pnlView.Location = New System.Drawing.Point(174, 14)
        Me.pnlView.Name = "pnlView"
        Me.pnlView.Size = New System.Drawing.Size(650, 140)
        Me.pnlView.TabIndex = 38
        '
        'frmDataApproval
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(834, 467)
        Me.Controls.Add(Me.pnlView)
        Me.Controls.Add(Me.pnlMain)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.btnApproval)
        Me.Controls.Add(Me.cboForm)
        Me.Controls.Add(Me.lblForm)
        Me.Controls.Add(Me.lstFiles)
        Me.Controls.Add(Me.btnClose)
        Me.Name = "frmDataApproval"
        Me.Text = "frmDataApproval"
        CType(Me.imgView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlView.ResumeLayout(False)
        Me.pnlView.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents dlgFolder As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents lstFiles As System.Windows.Forms.ListBox
    Friend WithEvents cboForm As System.Windows.Forms.ComboBox
    Friend WithEvents lblForm As System.Windows.Forms.Label
    Friend WithEvents btnApproval As System.Windows.Forms.Button
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents imgView As System.Windows.Forms.PictureBox
    Friend WithEvents btnPrevious As System.Windows.Forms.Button
    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents pnlView As System.Windows.Forms.Panel
End Class
