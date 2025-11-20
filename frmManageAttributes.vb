Imports System
Imports System.Text

Public Class frmManageAttributes

    Private _objBLLForms As New BLLForms()
    Private _formData As DataRow = Nothing
    Private _formAttributes As DataTable = Nothing
    Private _updateMode As Boolean = False

    Public Sub New(ByVal formData As DataRow)
        Me.InitializeComponent()
        Me._formData = formData
        Me._formAttributes = Me._objBLLForms.GetAttributes(Utility.GetSafeInteger(Me._formData("FORM_ID")))
        If Me._formAttributes.Rows.Count > 0 Then Me._updateMode = True
    End Sub

    Private Sub frmManageAttributes_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Me._updateMode = True Then btnSave.Visible = False
            For counter As Integer = 1 To Utility.GetSafeInteger(Me._formData("ATTRIBUTE_COUNT"))
                Dim pnlContainer As New Panel()
                pnlContainer.Name = "pnlContainer" + CStr(counter)
                pnlContainer.Size = New Size(650, 180)
                pnlMain.Controls.Add(pnlContainer)
                Dim pnlImage As New Panel()
                pnlImage.Name = "pnlImage" + CStr(counter)
                pnlImage.Padding = New Padding(0)
                pnlImage.BorderStyle = BorderStyle.FixedSingle
                pnlImage.AutoScroll = True
                pnlImage.Size = New Size(650, 140)
                pnlImage.Location = New Point(0, 30)
                pnlContainer.Controls.Add(pnlImage)
                Dim imgCoordinates As New PictureBox()
                imgCoordinates.Name = "imgCoordinates" + CStr(counter)
                imgCoordinates.BorderStyle = BorderStyle.FixedSingle
                If Me._updateMode = True Then
                    If Utility.GetSafeInteger(Me._formAttributes.Rows(counter - 1)("IMAGE_INDEX")) = 1 Then
                        imgCoordinates.AccessibleDescription = 1
                        imgCoordinates.Image = Utility.GetImageFromStream(Me._formData("PRIMARY_IMAGE"))
                    Else
                        imgCoordinates.AccessibleDescription = 2
                        imgCoordinates.Image = Utility.GetImageFromStream(Me._formData("SECONDARY_IMAGE"))
                    End If
                Else
                    imgCoordinates.AccessibleDescription = 1
                    imgCoordinates.Image = Utility.GetImageFromStream(Me._formData("PRIMARY_IMAGE"))
                End If
                imgCoordinates.SizeMode = PictureBoxSizeMode.AutoSize
                imgCoordinates.Location = New Point(0, 0)
                imgCoordinates.Cursor = Cursors.Hand
                AddHandler imgCoordinates.Click, AddressOf Me.imgCoordinates_Click
                pnlImage.Controls.Add(imgCoordinates)
                If Me._updateMode = True Then
                    Try
                        pnlImage.HorizontalScroll.Maximum = imgCoordinates.Width
                        pnlImage.VerticalScroll.Maximum = imgCoordinates.Height
                        pnlImage.HorizontalScroll.Value = Utility.GetSafeInteger(Me._formAttributes.Rows(counter - 1)("X_COORDINATE"))
                        pnlImage.VerticalScroll.Value = Utility.GetSafeInteger(Me._formAttributes.Rows(counter - 1)("Y_COORDINATE"))
                    Catch
                    End Try
                End If
                Dim lblAttributeName As New Label()
                lblAttributeName.Name = "lblAttributeName" + CStr(counter)
                lblAttributeName.Size = New Size(80, 22)
                lblAttributeName.Location = New Point(0, 0)
                lblAttributeName.Font = New Font("tahoma", 8.25F, FontStyle.Bold)
                lblAttributeName.TextAlign = ContentAlignment.MiddleRight
                lblAttributeName.Text = "Attribute " + CStr(counter) + ": "
                pnlContainer.Controls.Add(lblAttributeName)
                Dim txtAttributeName As New TextBox()
                txtAttributeName.Name = "txtAttributeName" + CStr(counter)
                txtAttributeName.Size = New Size(440, 22)
                txtAttributeName.Location = New Point(9, 0)
                txtAttributeName.Font = New Font("tahoma", 8.25F, FontStyle.Bold)
                txtAttributeName.AccessibleDescription = "Attribute Name " + CStr(counter)
                txtAttributeName.TextAlign = HorizontalAlignment.Center
                txtAttributeName.Tag = "C"
                If Me._updateMode = True Then
                    txtAttributeName.Text = Utility.GetSafeString(Me._formAttributes.Rows(counter - 1)("ATTRIBUTE_NAME"))
                    txtAttributeName.ReadOnly = True
                End If
                pnlContainer.Controls.Add(txtAttributeName)
                Dim cmbAttributeType As New ComboBox()
                cmbAttributeType.Name = "cmbAttributeType" + CStr(counter)
                cmbAttributeType.Size = New Size(100, 22)
                cmbAttributeType.Location = New Point(540, 0)
                cmbAttributeType.Font = New Font("tahoma", 8.25F)
                cmbAttributeType.AccessibleDescription = ""
                cmbAttributeType.DropDownStyle = ComboBoxStyle.DropDownList
                cmbAttributeType.Items.Add("Text")
                cmbAttributeType.Items.Add("Number")
                cmbAttributeType.Items.Add("Special")
                cmbAttributeType.Items.Add("Date")
                cmbAttributeType.Items.Add("List")
                cmbAttributeType.SelectedIndex = 0
                If Me._updateMode = True Then
                    Try
                        cmbAttributeType.Text = Utility.GetSafeString(Me._formAttributes.Rows(counter - 1)("ATTRIBUTE_TYPE"))
                    Catch
                    End Try
                End If
                AddHandler cmbAttributeType.DropDownClosed, AddressOf Me.cmbAttributeType_DropDownClosed
                pnlContainer.Controls.Add(cmbAttributeType)
            Next
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageAttributes.New")
        End Try
    End Sub

    Private Sub cmbAttributeType_DropDownClosed(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            Dim currentControl As ComboBox = CType(sender, ComboBox)
            If currentControl.Text = "Number" OrElse currentControl.Text = "List" OrElse currentControl.Text = "Special" Then
                Dim objAttribues As New frmAttributeType(currentControl.Text)
                objAttribues.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedSingle
                objAttribues.MaximizeBox = False
                objAttribues.StartPosition = FormStartPosition.CenterScreen
                objAttribues.AccessibleDescription = currentControl.AccessibleDescription
                objAttribues.Text = "Manage Attribute Type"
                If objAttribues.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                    currentControl.AccessibleDescription = objAttribues.Values
                End If
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageAttributes.cmbAttributeType_DropDownClosed")
        End Try
    End Sub

    Private Sub imgCoordinates_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            Dim currentControl As PictureBox = CType(sender, PictureBox)
            If currentControl.AccessibleDescription = 1 Then
                currentControl.AccessibleDescription = 2
                currentControl.Image = Utility.GetImageFromStream(Me._formData("SECONDARY_IMAGE"))
            Else
                currentControl.AccessibleDescription = 1
                currentControl.Image = Utility.GetImageFromStream(Me._formData("PRIMARY_IMAGE"))
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageAttributes.imgCoordinates_Click")
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If FormHelper.ValidateForm(Me) = True Then
                Dim formId As Integer = Utility.GetSafeInteger(Me._formData("FORM_ID"))
                Dim formName As String = Utility.GetSafeString(Me._formData("FORM_NAME"))
                Dim attributeCount As Integer = Utility.GetSafeInteger(Me._formData("ATTRIBUTE_COUNT"))
                Dim attributeNames(attributeCount) As String
                Dim attributeTypes(attributeCount) As String
                Dim attributeTypesX(attributeCount) As String
                Dim imageIndices(attributeCount) As Integer
                Dim xCoordinates(attributeCount) As Integer
                Dim yCoordinates(attributeCount) As Integer
                For counter As Integer = 1 To attributeCount
                    Try
                        attributeNames(counter) = CType(Me.Controls.Find("txtAttributeName" + CStr(counter), True)(0), TextBox).Text
                        attributeTypes(counter) = CType(Me.Controls.Find("cmbAttributeType" + CStr(counter), True)(0), ComboBox).SelectedItem
                        attributeTypesX(counter) = CType(Me.Controls.Find("cmbAttributeType" + CStr(counter), True)(0), ComboBox).AccessibleDescription
                        imageIndices(counter) = CType(Me.Controls.Find("imgCoordinates" + CStr(counter), True)(0), PictureBox).AccessibleDescription
                        xCoordinates(counter) = CType(Me.Controls.Find("pnlImage" + CStr(counter), True)(0), Panel).HorizontalScroll.Value
                        yCoordinates(counter) = CType(Me.Controls.Find("pnlImage" + CStr(counter), True)(0), Panel).VerticalScroll.Value
                    Catch
                        Throw New Exception()
                    End Try
                Next

                Dim result As Integer = Me._objBLLForms.UpdateAttributes(formId, formName, attributeCount, attributeNames, attributeTypes, attributeTypesX, imageIndices, xCoordinates, yCoordinates, Me._updateMode)
                If result = 0 Then
                    MsgBox.Show("Error saving record!", MsgBoxType.Error)
                Else
                    MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                    Me.Close()
                End If
            End If
        Catch ex As Exception
            MsgBox.Show("Error saving record!", MsgBoxType.Error)
            EventLogger.LogException(ex, "frmManageForms.btnSave_Click")
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class
