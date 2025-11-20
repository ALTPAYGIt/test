Imports System
Imports System.Text

Public Class frmManageForms

    Private _objBLLForms As New BLLForms()
    Private _imgOpener As PictureBox = Nothing
    Private _recordId As Integer = 0
    Private _recordData As DataRow = Nothing

    Private Sub frmManageForms_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblMode.Text = AppConstants.AddMode
        btnAttributes.Visible = False
        txtFormName.Enabled = True
        txtAttributes.Enabled = True
        FormHelper.DecorateNewButton(Me.imgNew)
        FormHelper.DecorateMasterButton(Me.imgMaster)
    End Sub

    Private Sub imgPrimary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgPrimary.Click
        Me._imgOpener = imgPrimary
        dlgOpenFile.ShowDialog()
    End Sub

    Private Sub imgSecondary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgSecondary.Click
        Me._imgOpener = imgSecondary
        dlgOpenFile.ShowDialog()
    End Sub

    Private Sub dlgOpenFile_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles dlgOpenFile.FileOk
        Try
            If dlgOpenFile.FileName.Trim() <> "" Then Me._imgOpener.Image = Image.FromFile(dlgOpenFile.FileName)
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageForms.dlgOpenFile_FileOk")
        End Try
    End Sub

    Private Sub imgNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgNew.Click
        Me._recordId = 0
        Me._recordData = Nothing
        Me.ClearForm()
    End Sub

    Private Sub imgMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgMaster.Click
        Me._recordId = FormHelper.OpenMasterForm(Me.Text, Me._objBLLForms.GetQuery(), "MGT_FORM", "FORM_ID", New String() {"FORM_NAME", "ATTRIBUTE_COUNT"}, New String() {"Form Name", "Attribute Count"})
        If Me._recordId > 0 Then
            Me.LoadData()
        ElseIf Me._recordId < 0 Then
            Me.ClearForm()
        End If
    End Sub

    Private Sub btnAttributes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAttributes.Click
        If Me._recordId = 0 Then Exit Sub
        Dim objAttribues As New frmManageAttributes(Me._recordData)
        objAttribues.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedSingle
        objAttribues.MaximizeBox = False
        objAttribues.StartPosition = FormStartPosition.CenterScreen
        objAttribues.Text = "Manage " + txtFormName.Text + " Attributes"
        objAttribues.ShowDialog()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If FormHelper.ValidateForm(Me) = True Then
                If Me._recordId = 0 Then
                    Dim result As Integer = Me._objBLLForms.Insert(txtFormName.Text, txtAttributes.Value, Utility.GetStreamFromImage(imgPrimary.Image), txtPrimaryIndex.Value, Utility.GetStreamFromImage(imgSecondary.Image), txtSecondaryIndex.Value)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                        Me.imgNew_Click(Me, Nothing)
                    End If
                Else
                    Dim result As Integer = Me._objBLLForms.Update(Me._recordId, txtFormName.Text, txtAttributes.Value, Utility.GetStreamFromImage(imgPrimary.Image), txtPrimaryIndex.Value, Utility.GetStreamFromImage(imgSecondary.Image), txtSecondaryIndex.Value)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                    End If
                End If
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageForms.btnSave_Click")
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As System.Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        FormHelper.CloseForm(sender, e)
    End Sub

    Private Sub ClearForm()
        txtFormName.Text = ""
        txtAttributes.Value = 4
        txtPrimaryIndex.Value = 0
        txtSecondaryIndex.Value = 1
        imgPrimary.Image = Nothing
        imgSecondary.Image = Nothing
        lblMode.Text = AppConstants.AddMode
        btnAttributes.Visible = False
        txtFormName.Enabled = True
        txtAttributes.Enabled = True
        txtFormName.Select()
    End Sub

    Private Sub LoadData()
        Try
            lblMode.Text = AppConstants.EditMode
            btnAttributes.Visible = True
            txtFormName.Enabled = False
            txtAttributes.Enabled = False
            Dim record As DataRow = Me._objBLLForms.GetById(Me._recordId).Rows(0)
            Me._recordData = record
            txtFormName.Text = Utility.GetSafeString(record("FORM_NAME"))
            txtAttributes.Value = Utility.GetSafeInteger(record("ATTRIBUTE_COUNT"))
            txtPrimaryIndex.Value = Utility.GetSafeInteger(record("PRIMARY_INDEX"))
            txtSecondaryIndex.Value = Utility.GetSafeInteger(record("SECONDARY_INDEX"))
            imgPrimary.Image = Utility.GetImageFromStream(record("PRIMARY_IMAGE"))
            imgSecondary.Image = Utility.GetImageFromStream(record("SECONDARY_IMAGE"))
            txtFormName.Select()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageForms.LoadData")
        End Try
    End Sub

End Class