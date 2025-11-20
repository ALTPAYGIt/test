Partial Class frmMain : Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Me.pnlMenu = New System.Windows.Forms.Panel
        Me.tmrDateTime = New System.Windows.Forms.Timer(Me.components)
        Me.pnlBackground = New System.Windows.Forms.Panel
        Me.stsUserInfo = New System.Windows.Forms.StatusStrip
        Me.lblApplication = New System.Windows.Forms.ToolStripStatusLabel
        Me.lblUserInfo = New System.Windows.Forms.ToolStripStatusLabel
        Me.imgBackground = New System.Windows.Forms.PictureBox
        Me.pnlBackground.SuspendLayout()
        Me.stsUserInfo.SuspendLayout()
        CType(Me.imgBackground, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlMenu
        '
        Me.pnlMenu.BackColor = System.Drawing.SystemColors.Control
        Me.pnlMenu.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.pnlMenu.Location = New System.Drawing.Point(0, 0)
        Me.pnlMenu.Name = "pnlMenu"
        Me.pnlMenu.Size = New System.Drawing.Size(1200, 24)
        Me.pnlMenu.TabIndex = 12
        '
        'tmrDateTime
        '
        Me.tmrDateTime.Interval = 90000
        '
        'pnlBackground
        '
        Me.pnlBackground.Controls.Add(Me.stsUserInfo)
        Me.pnlBackground.Controls.Add(Me.imgBackground)
        Me.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBackground.Location = New System.Drawing.Point(0, 24)
        Me.pnlBackground.Name = "pnlBackground"
        Me.pnlBackground.Size = New System.Drawing.Size(1200, 726)
        Me.pnlBackground.TabIndex = 20
        '
        'stsUserInfo
        '
        Me.stsUserInfo.AllowMerge = False
        Me.stsUserInfo.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.stsUserInfo.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblApplication, Me.lblUserInfo})
        Me.stsUserInfo.Location = New System.Drawing.Point(0, 704)
        Me.stsUserInfo.Name = "stsUserInfo"
        Me.stsUserInfo.Size = New System.Drawing.Size(1200, 22)
        Me.stsUserInfo.TabIndex = 1
        '
        'lblApplication
        '
        Me.lblApplication.BackColor = System.Drawing.SystemColors.Control
        Me.lblApplication.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.lblApplication.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblApplication.Name = "lblApplication"
        Me.lblApplication.Overflow = System.Windows.Forms.ToolStripItemOverflow.Never
        Me.lblApplication.Padding = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.lblApplication.Size = New System.Drawing.Size(1166, 17)
        Me.lblApplication.Spring = True
        Me.lblApplication.Text = "Starting DigiArchive..."
        Me.lblApplication.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblUserInfo
        '
        Me.lblUserInfo.BackColor = System.Drawing.SystemColors.Control
        Me.lblUserInfo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblUserInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblUserInfo.Name = "lblUserInfo"
        Me.lblUserInfo.Size = New System.Drawing.Size(19, 17)
        Me.lblUserInfo.Text = "..."
        Me.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'imgBackground
        '
        Me.imgBackground.BackColor = System.Drawing.SystemColors.Control
        Me.imgBackground.Dock = System.Windows.Forms.DockStyle.Fill
        Me.imgBackground.Location = New System.Drawing.Point(0, 0)
        Me.imgBackground.Name = "imgBackground"
        Me.imgBackground.Size = New System.Drawing.Size(1200, 726)
        Me.imgBackground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgBackground.TabIndex = 0
        Me.imgBackground.TabStop = False
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1200, 750)
        Me.Controls.Add(Me.pnlBackground)
        Me.Controls.Add(Me.pnlMenu)
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "DigiArchive - Main Window"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlBackground.ResumeLayout(False)
        Me.pnlBackground.PerformLayout()
        Me.stsUserInfo.ResumeLayout(False)
        Me.stsUserInfo.PerformLayout()
        CType(Me.imgBackground, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlMenu As System.Windows.Forms.Panel
    Friend WithEvents tmrDateTime As System.Windows.Forms.Timer
    Friend WithEvents pnlBackground As System.Windows.Forms.Panel
    Friend WithEvents imgBackground As System.Windows.Forms.PictureBox
    Friend WithEvents stsUserInfo As System.Windows.Forms.StatusStrip
    Friend WithEvents lblApplication As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblUserInfo As System.Windows.Forms.ToolStripStatusLabel

End Class
