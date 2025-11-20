Imports System
Imports System.Text

Public Class frmAttributeType

    Private _objBLLForms As New BLLForms()
    Private _formData As String = Nothing
    Private _numMinimum As New NumericUpDown()
    Private _numMaximum As New NumericUpDown()
    Private _cmbSpecial As New ComboBox()
    Private _txtList As New TextBox()

    Public ReadOnly Property Values() As String
        Get
            If Me._formData = "Number" Then
                Return CStr(_numMinimum.Value) + "," + CStr(_numMaximum.Value)
            ElseIf Me._formData = "Special" Then
                Return _cmbSpecial.SelectedItem
            ElseIf Me._formData = "List" Then
                Return Me._txtList.Text.Trim().Replace(vbCrLf, ",")
            Else
                Return ""
            End If
        End Get
    End Property

    Public Sub New(ByVal formData As String)
        Me.InitializeComponent()
        Me._formData = formData
    End Sub

    Private Sub frmAttributeType_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblHeading.Text = Me._formData
        If Me._formData = "Number" Then
            Dim lblMinimum As New Label()
            lblMinimum.Name = "lblMinimum"
            lblMinimum.Size = New Size(120, 50)
            lblMinimum.Location = New Point(10, 50)
            lblMinimum.Font = New Font("tahoma", 8.25F, FontStyle.Bold)
            lblMinimum.TextAlign = ContentAlignment.TopLeft
            lblMinimum.Text = "Minimum Value: "
            Me.Controls.Add(lblMinimum)
            _numMinimum.Name = "numMinimum"
            _numMinimum.Size = New Size(100, 22)
            _numMinimum.Location = New Point(130, 50)
            _numMinimum.Font = New Font("Tahoma", 8.25F)
            _numMinimum.Maximum = 9999999
            Me.Controls.Add(_numMinimum)

            Dim lblMaximum As New Label()
            lblMaximum.Name = "lblMaximum"
            lblMaximum.Size = New Size(120, 50)
            lblMaximum.Location = New Point(10, 100)
            lblMaximum.Font = New Font("tahoma", 8.25F, FontStyle.Bold)
            lblMaximum.TextAlign = ContentAlignment.TopLeft
            lblMaximum.Text = "Maximum Value: "
            Me.Controls.Add(lblMaximum)
            _numMaximum.Name = "txtMaximum"
            _numMaximum.Size = New Size(100, 22)
            _numMaximum.Location = New Point(130, 100)
            _numMaximum.Font = New Font("Tahoma", 8.25F)
            _numMaximum.Maximum = 9999999
            _numMaximum.Value = 1000
            Me.Controls.Add(_numMaximum)

            If Me.AccessibleDescription <> "" Then
                _numMinimum.Value = Me.AccessibleDescription.Split(",")(0)
                _numMaximum.Value = Me.AccessibleDescription.Split(",")(1)
            End If
        ElseIf Me._formData = "List" Then
            Dim lblList As New Label()
            lblList.Name = "lblList"
            lblList.Size = New Size(80, 50)
            lblList.Location = New Point(10, 50)
            lblList.Font = New Font("tahoma", 8.25F, FontStyle.Bold)
            lblList.TextAlign = ContentAlignment.TopLeft
            lblList.Text = "Enter List Values: "
            Me.Controls.Add(lblList)

            _txtList.Name = "txtList"
            _txtList.Size = New Size(170, 90)
            _txtList.Location = New Point(90, 50)
            _txtList.Font = New Font("tahoma", 8.25F, FontStyle.Bold)
            _txtList.TextAlign = HorizontalAlignment.Left
            _txtList.Multiline = True
            Me.Controls.Add(_txtList)

            If Me.AccessibleDescription <> "" Then
                _txtList.Text = Me.AccessibleDescription.Replace(",", vbCrLf)
            End If
        ElseIf Me._formData = "Special" Then
            Dim lblSpecial As New Label()
            lblSpecial.Name = "lblSpecial"
            lblSpecial.Size = New Size(100, 50)
            lblSpecial.Location = New Point(10, 70)
            lblSpecial.Font = New Font("tahoma", 8.25F, FontStyle.Bold)
            lblSpecial.TextAlign = ContentAlignment.TopLeft
            lblSpecial.Text = "Select Special Type: "
            Me.Controls.Add(lblSpecial)

            _cmbSpecial.Name = "cmbSpecial"
            _cmbSpecial.Size = New Size(120, 22)
            _cmbSpecial.Location = New Point(110, 70)
            _cmbSpecial.Font = New Font("tahoma", 8.25F)
            _cmbSpecial.DropDownStyle = ComboBoxStyle.DropDownList
            _cmbSpecial.Items.Add("CNIC")
            _cmbSpecial.Items.Add("NIC")
            _cmbSpecial.Items.Add("Phone")
            _cmbSpecial.SelectedIndex = 0
            Me.Controls.Add(_cmbSpecial)

            If Me.AccessibleDescription <> "" Then
                _cmbSpecial.SelectedItem = Me.AccessibleDescription
            End If
        End If
    End Sub

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click

        If Me._formData = "Number" Then
            If _numMinimum.Value > _numMaximum.Value OrElse _numMinimum.Value = _numMaximum.Value Then
                MsgBox.Show("Invalid minimum or maximum value", MsgBoxType.Error)
                _numMinimum.Focus()
            Else
                Me.DialogResult = Windows.Forms.DialogResult.OK
            End If
        ElseIf Me._formData = "List" Then
            If _txtList.Text = "" Then
                MsgBox.Show("Enter list values", MsgBoxType.Error)
                _txtList.Focus()
            Else
                Me.DialogResult = Windows.Forms.DialogResult.OK
            End If
        ElseIf Me._formData = "Special" Then
            Me.DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub

End Class