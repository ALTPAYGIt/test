Imports System
Imports System.Text
Imports System.IO

Public Class frmDataApproval

    Private _objBLLDigiArchive As New BLLDigiArchive()
    Private _objBLLForms As New BLLForms()
    Private _fillingCombos As Boolean = False
    Private _formAttributes As DataTable = Nothing
    Private _currentFiles As DataTable = Nothing
    Private _currentFileData As DataRow = Nothing
    Private _currentFileImages As DataTable = Nothing

    Private Sub frmDataApproval_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me._fillingCombos = True
        Me.FillListBoxes()
        Me._fillingCombos = False
        lstFiles.SelectionMode = SelectionMode.One
        lstFiles.Enabled = False
    End Sub

    Private Sub cboForm_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboForm.SelectedIndexChanged
        Try
            If Me._fillingCombos = True Then Return
            Me._currentFiles = Me._objBLLDigiArchive.GetFilesForEntry(cboForm.Text.ToUpperInvariant().Replace(" ", ""), "4")
            Utility.FillListBox(lstFiles, Me._currentFiles, "FILE_ID", "FILE_ID")
            Me.CreateControls()
            pnlMain.Enabled = False
            btnApproval.Enabled = False
            btnPrevious.Enabled = False
            If lstFiles.Items.Count > 0 Then lstFiles.SelectedIndex = 0
        Catch
        End Try
    End Sub

    Private Sub lstFiles_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstFiles.SelectedIndexChanged
        Try
            pnlMain.Enabled = True
            btnApproval.Enabled = True
            btnPrevious.Enabled = True
            Me._currentFileData = Me._objBLLDigiArchive.GetFileData(cboForm.Text.ToUpperInvariant().Replace(" ", ""), lstFiles.SelectedItem.ToString()).Rows(0)
            Me._currentFileImages = Me._objBLLDigiArchive.GetFileImages(cboForm.Text.ToUpperInvariant().Replace(" ", ""), lstFiles.SelectedItem.ToString())
            Me.PopulateControls()
        Catch
        End Try
    End Sub

    Private Sub btnPrevious_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
        Try
            If lstFiles.SelectedIndex <> 0 Then lstFiles.SelectedIndex = lstFiles.SelectedIndex - 1
        Catch
        End Try
    End Sub

    Private Sub btnApprove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnApproval.Click
        Try
            If FormHelper.ValidateForm(Me) = True Then
                Dim names(Me._formAttributes.Rows.Count) As String
                Dim values(Me._formAttributes.Rows.Count) As String
                For counter As Integer = 0 To Me._formAttributes.Rows.Count - 1
                    names(counter) = Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_NAME")).ToUpperInvariant().Replace(" ", "")
                    If Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_TYPE")).ToLower() = "number" Then
                        values(counter) = CType(Me.Controls.Find("cnt" + names(counter), True)(0), NumericUpDown).Value.ToString()
                    ElseIf Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_TYPE")).ToLower() = "date" Then
                        values(counter) = CType(Me.Controls.Find("cnt" + names(counter), True)(0), DateTimePicker).Value.ToString()
                    Else
                        values(counter) = Me.Controls.Find("cnt" + names(counter), True)(0).Text
                    End If
                Next
                Dim result As Integer = Me._objBLLDigiArchive.ApproveData(cboForm.Text.ToUpperInvariant().Replace(" ", ""), lstFiles.SelectedItem.ToString(), names, values)
                If result = 0 Then
                    MsgBox.Show("Error saving record!", MsgBoxType.Error)
                Else
                    MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                    If lstFiles.SelectedIndex < lstFiles.Items.Count - 1 Then lstFiles.SelectedIndex = lstFiles.SelectedIndex + 1
                End If
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmDataApproval.btnApprove_Click")
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As System.Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        FormHelper.CloseForm(sender, e)
    End Sub

    Private Sub cntAttribute_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            Dim txtAttribute As Control = CType(sender, Control)
            Dim attributeProps() As String = txtAttribute.Parent.Tag.ToString().Split(AppConstants.Seperator)
            imgView.Image = Utility.GetImageFromStream(Me._currentFileImages.Rows(CInt(attributeProps(0)) - 1)("IMAGE_DATA"))
            If CInt(attributeProps(1)) < pnlView.HorizontalScroll.Maximum Then
                pnlView.HorizontalScroll.Value = CInt(attributeProps(1))
            Else
                pnlView.HorizontalScroll.Value = pnlView.HorizontalScroll.Maximum
            End If
            If CInt(attributeProps(2)) < pnlView.HorizontalScroll.Maximum Then
                pnlView.VerticalScroll.Value = CInt(attributeProps(2))
            Else
                pnlView.VerticalScroll.Value = pnlView.VerticalScroll.Maximum
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmDataApproval.txtAttribute_Enter")
        End Try
    End Sub

    Private Sub FillListBoxes()
        Try
            cboForm.ValueMember = "FORM_ID"
            cboForm.DisplayMember = "FORM_NAME"
            cboForm.DataSource = Me._objBLLForms.GetAll()
            cboForm.SelectedIndex = -1
        Catch
        End Try
    End Sub

    Private Sub CreateControls()
        Me._formAttributes = Me._objBLLForms.GetAttributes(cboForm.SelectedValue)
        Try
            pnlMain.Controls.Clear()
            Dim spacing As Integer = 60 - (4 * Me._formAttributes.Rows.Count)
            For counter As Integer = 0 To Me._formAttributes.Rows.Count - 1
                Dim name As String = Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_NAME"))
                Dim type As String = Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_TYPE"))
                Dim typeX As String = Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_TYPEX"))
                Dim pnlContainer As New FlowLayoutPanel()
                pnlContainer.Name = "pnl" + name.Replace(" ", "")
                pnlContainer.Dock = DockStyle.Bottom
                pnlContainer.Size = New Size(420, spacing)
                pnlContainer.Tag = Utility.GetSafeString(Me._formAttributes.Rows(counter)("IMAGE_INDEX")) + AppConstants.Seperator + Utility.GetSafeString(Me._formAttributes.Rows(counter)("X_COORDINATE")) + AppConstants.Seperator + Utility.GetSafeString(Me._formAttributes.Rows(counter)("Y_COORDINATE"))
                pnlMain.Controls.Add(pnlContainer)
                Dim lblAttribute As New Label()
                lblAttribute.Name = "lbl" + name.Replace(" ", "")
                lblAttribute.AutoSize = False
                lblAttribute.Size = New Size(100, 21)
                lblAttribute.TextAlign = ContentAlignment.BottomRight
                lblAttribute.Font = New Font("tahoma", 8.25F)
                lblAttribute.Text = name
                pnlContainer.Controls.Add(lblAttribute)
                If type = "List" Then
                    Dim lstAttribute As New ComboBox()
                    lstAttribute.Name = "cnt" + name.Replace(" ", "")
                    lstAttribute.Size = New Size(120, 21)
                    lstAttribute.Font = New Font("Tahoma", 8.25F)
                    lstAttribute.AccessibleDescription = name
                    lstAttribute.TabIndex = counter + 1
                    lstAttribute.DropDownStyle = ComboBoxStyle.DropDownList
                    For countList As Integer = 0 To typeX.Split(",").Length - 1
                        lstAttribute.Items.Add(typeX.Split(",")(countList))
                    Next
                    lstAttribute.SelectedIndex = 0
                    AddHandler lstAttribute.Enter, AddressOf Me.cntAttribute_Enter
                    pnlContainer.Controls.Add(lstAttribute)
                ElseIf type = "Number" Then
                    Dim numAttribute As New NumericUpDown()
                    numAttribute.Name = "cnt" + name.Replace(" ", "")
                    numAttribute.Size = New Size(80, 21)
                    numAttribute.Font = New Font("Tahoma", 8.25F)
                    numAttribute.Minimum = typeX.Split(",")(0)
                    numAttribute.Maximum = typeX.Split(",")(1)
                    numAttribute.AccessibleDescription = name
                    numAttribute.Tag = "C"
                    numAttribute.TabIndex = counter + 1
                    AddHandler numAttribute.Enter, AddressOf Me.cntAttribute_Enter
                    pnlContainer.Controls.Add(numAttribute)
                ElseIf type = "Special" Then
                    Dim txtAttribute As New MaskedTextBox()
                    txtAttribute.Name = "cnt" + name.Replace(" ", "")
                    txtAttribute.Size = New Size(100, 21)
                    txtAttribute.Font = New Font("Tahoma", 8.25F)
                    txtAttribute.AccessibleDescription = name
                    txtAttribute.Tag = "C"
                    txtAttribute.TabIndex = counter + 1
                    If typeX = "Phone" Then
                        txtAttribute.Mask = "####-#######"
                    ElseIf typeX = "NIC" Then
                        txtAttribute.Mask = "###-##-######"
                    ElseIf typeX = "CNIC" Then
                        txtAttribute.Mask = "#####-#######-#"
                    End If
                    AddHandler txtAttribute.Enter, AddressOf Me.cntAttribute_Enter
                    pnlContainer.Controls.Add(txtAttribute)
                ElseIf type = "Date" Then
                    Dim dtpAttribute As New DateTimePicker()
                    dtpAttribute.Name = "cnt" + name.Replace(" ", "")
                    dtpAttribute.Size = New Size(80, 21)
                    dtpAttribute.Font = New Font("Tahoma", 8.25F)
                    dtpAttribute.AccessibleDescription = name
                    dtpAttribute.Tag = "C"
                    dtpAttribute.Format = DateTimePickerFormat.Custom
                    dtpAttribute.CustomFormat = "dd-MM-yyyy"
                    dtpAttribute.TabIndex = counter + 1
                    AddHandler dtpAttribute.Enter, AddressOf Me.cntAttribute_Enter
                    pnlContainer.Controls.Add(dtpAttribute)
                Else
                    Dim txtAttribute As New TextBox()
                    txtAttribute.Name = "cnt" + name.Replace(" ", "")
                    txtAttribute.Size = New Size(300, 21)
                    txtAttribute.Font = New Font("Tahoma", 8.25F)
                    txtAttribute.MaxLength = 200
                    txtAttribute.AccessibleDescription = name
                    txtAttribute.Tag = "C"
                    txtAttribute.TabIndex = counter + 1
                    AddHandler txtAttribute.Enter, AddressOf Me.cntAttribute_Enter
                    pnlContainer.Controls.Add(txtAttribute)
                End If
            Next
        Catch ex As Exception
            EventLogger.LogException(ex, "frmDataApproval.CreateControls")
        End Try
    End Sub

    Private Sub PopulateControls()
        Try
            For counter As Integer = 0 To Me._formAttributes.Rows.Count - 1
                Dim name As String = Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_NAME")).Replace(" ", "")
                If Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_TYPE")).ToLower() = "number" Then
                    CType(Me.Controls.Find("cnt" + name, True)(0), NumericUpDown).Value = Utility.GetSafeInteger(Me._currentFileData("DATA_" + name.ToUpperInvariant()))
                ElseIf Utility.GetSafeString(Me._formAttributes.Rows(counter)("ATTRIBUTE_TYPE")).ToLower() = "date" Then
                    CType(Me.Controls.Find("cnt" + name, True)(0), DateTimePicker).Value = CDate(Utility.GetSafeString(Me._currentFileData("DATA_" + name.ToUpperInvariant())))
                Else
                    Me.Controls.Find("cnt" + name, True)(0).Text = Utility.GetSafeString(Me._currentFileData("DATA_" + name.ToUpperInvariant()))
                End If
            Next
            Me.Controls.Find("cnt" + Utility.GetSafeString(Me._formAttributes.Rows(0)("ATTRIBUTE_NAME")).Replace(" ", ""), True)(0).Select()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmDataApproval.PopulateControls")
        End Try
    End Sub

End Class