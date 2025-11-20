<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUploadImages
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.pnlBottom = New System.Windows.Forms.Panel
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnUpload = New System.Windows.Forms.Button
        Me.lblStatus = New System.Windows.Forms.Label
        Me.cboFormType = New System.Windows.Forms.ComboBox
        Me.lblFormType = New System.Windows.Forms.Label
        Me.btnSource = New System.Windows.Forms.Button
        Me.grdReport = New System.Windows.Forms.DataGridView
        Me.colFileNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.colImageCount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dlgFolder = New System.Windows.Forms.FolderBrowserDialog
        Me.lblSource = New System.Windows.Forms.Label
        CType(Me.grdReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlBottom
        '
        Me.pnlBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBottom.Location = New System.Drawing.Point(0, 240)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(500, 1)
        Me.pnlBottom.TabIndex = 13
        '
        'btnClose
        '
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Location = New System.Drawing.Point(406, 257)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(65, 30)
        Me.btnClose.TabIndex = 5
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnUpload
        '
        Me.btnUpload.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpload.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpload.Location = New System.Drawing.Point(376, 12)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(90, 21)
        Me.btnUpload.TabIndex = 4
        Me.btnUpload.Text = "Upload Files"
        Me.btnUpload.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(12, 257)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(383, 30)
        Me.lblStatus.TabIndex = 18
        Me.lblStatus.Text = "Status"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cboFormType
        '
        Me.cboFormType.AccessibleDescription = "Form Type"
        Me.cboFormType.AccessibleName = ""
        Me.cboFormType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFormType.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFormType.FormattingEnabled = True
        Me.cboFormType.Location = New System.Drawing.Point(82, 12)
        Me.cboFormType.Name = "cboFormType"
        Me.cboFormType.Size = New System.Drawing.Size(177, 21)
        Me.cboFormType.TabIndex = 3
        Me.cboFormType.Tag = "C"
        '
        'lblFormType
        '
        Me.lblFormType.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFormType.Location = New System.Drawing.Point(12, 14)
        Me.lblFormType.Name = "lblFormType"
        Me.lblFormType.Size = New System.Drawing.Size(64, 17)
        Me.lblFormType.TabIndex = 30
        Me.lblFormType.Text = "Form Type"
        Me.lblFormType.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'btnSource
        '
        Me.btnSource.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSource.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSource.Location = New System.Drawing.Point(267, 12)
        Me.btnSource.Name = "btnSource"
        Me.btnSource.Size = New System.Drawing.Size(100, 21)
        Me.btnSource.TabIndex = 31
        Me.btnSource.Text = "Source Folder"
        Me.btnSource.UseVisualStyleBackColor = True
        '
        'grdReport
        '
        Me.grdReport.AllowUserToAddRows = False
        Me.grdReport.AllowUserToDeleteRows = False
        Me.grdReport.AllowUserToOrderColumns = True
        Me.grdReport.AllowUserToResizeRows = False
        Me.grdReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grdReport.BackgroundColor = System.Drawing.Color.DarkGray
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdReport.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.grdReport.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colFileNo, Me.colImageCount, Me.colStatus})
        Me.grdReport.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.grdReport.EnableHeadersVisualStyles = False
        Me.grdReport.Location = New System.Drawing.Point(9, 67)
        Me.grdReport.MultiSelect = False
        Me.grdReport.Name = "grdReport"
        Me.grdReport.ReadOnly = True
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Transparent
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdReport.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.grdReport.RowHeadersWidth = 22
        Me.grdReport.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdReport.RowsDefaultCellStyle = DataGridViewCellStyle6
        Me.grdReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdReport.Size = New System.Drawing.Size(462, 162)
        Me.grdReport.TabIndex = 32
        '
        'colFileNo
        '
        Me.colFileNo.HeaderText = "File No"
        Me.colFileNo.Name = "colFileNo"
        Me.colFileNo.ReadOnly = True
        '
        'colImageCount
        '
        Me.colImageCount.HeaderText = "Image Count"
        Me.colImageCount.Name = "colImageCount"
        Me.colImageCount.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.HeaderText = "Upload Status"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'dlgFolder
        '
        Me.dlgFolder.ShowNewFolderButton = False
        '
        'lblSource
        '
        Me.lblSource.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSource.Location = New System.Drawing.Point(12, 36)
        Me.lblSource.Name = "lblSource"
        Me.lblSource.Size = New System.Drawing.Size(355, 17)
        Me.lblSource.TabIndex = 33
        Me.lblSource.Text = "..."
        Me.lblSource.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'frmUploadImages
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(483, 300)
        Me.Controls.Add(Me.lblSource)
        Me.Controls.Add(Me.grdReport)
        Me.Controls.Add(Me.btnSource)
        Me.Controls.Add(Me.cboFormType)
        Me.Controls.Add(Me.lblFormType)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnUpload)
        Me.Controls.Add(Me.pnlBottom)
        Me.Name = "frmUploadImages"
        Me.Text = "frmUploadImages"
        CType(Me.grdReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnUpload As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cboFormType As System.Windows.Forms.ComboBox
    Friend WithEvents lblFormType As System.Windows.Forms.Label
    Friend WithEvents btnSource As System.Windows.Forms.Button
    Friend WithEvents grdReport As System.Windows.Forms.DataGridView
    Friend WithEvents colFileNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colImageCount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dlgFolder As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents lblSource As System.Windows.Forms.Label
End Class
