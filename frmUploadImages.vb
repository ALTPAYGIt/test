Imports System
Imports System.Text
Imports System.IO

Public Class frmUploadImages

    Private _objBLLDigiArchive As New BLLDigiArchive()
    Private _objBLLForms As New BLLForms()
    Private _selectedPath As String = ""

    Private Sub frmUploadImages_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblStatus.Text = "Select Form Type and Source Folder"
        Me.FillListBoxes()
    End Sub

    Private Sub btnSource_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSource.Click
        If dlgFolder.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me._selectedPath = dlgFolder.SelectedPath
            lblSource.Text = Me._selectedPath
        End If
    End Sub

    Private Sub btnUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpload.Click
        Try
            If Me._selectedPath <> "" Then
                lblStatus.Text = "Uploading..."
                grdReport.Rows.Clear()
                Dim formType As String = cboFormType.Text.ToUpperInvariant().Replace(" ", "")
                Dim selectedDirectory As New DirectoryInfo(Me._selectedPath)
                Dim subFolders As DirectoryInfo() = selectedDirectory.GetDirectories()
                lblStatus.Text = "Uploading... (" + CStr(subFolders.Length) + " sub-folders found) "
                For Each subFolder As DirectoryInfo In subFolders
                    Dim fileDirectory As New DirectoryInfo(subFolder.FullName)
                    Dim fileImages As FileInfo() = fileDirectory.GetFiles("*.jpg")
                    Dim imagesIndex(fileImages.Length) As Integer
                    Dim imagesData(fileImages.Length) As Image
                    Dim imageCounter As Integer = 0
                    For Each fileImage As FileInfo In fileImages
                        If fileImage.Name.Contains("(") Then
                            imagesIndex(imageCounter) = CInt(fileImage.Name.Split("(")(1).Split(")")(0))
                        Else
                            imagesIndex(imageCounter) = 0
                        End If
                        imagesData(imageCounter) = Image.FromFile(fileImage.FullName, True)
                        imageCounter = imageCounter + 1
                    Next
                    Dim result As Integer = Me._objBLLDigiArchive.UploadImages(formType, CInt(subFolder.Name), imagesIndex, imagesData)
                    Dim status As String = "Unknown error occured!"
                    If result = -1 Then
                        status = "File Number already exists!"
                    ElseIf result = 1 Then
                        status = "Images uploaded successfully!"
                    Else
                        status = "Unknown error occured!"
                    End If
                    grdReport.Rows.Add(New String() {subFolder.Name, CStr(fileImages.Length), status})
                Next
                lblStatus.Text = "Uploading completed!"
                grdReport.AutoResizeColumns()
            Else
                MsgBox.Show("Select a folder!", MsgBoxType.Error)
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmUploadImages.btnUpload_Click")
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As System.Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        FormHelper.CloseForm(sender, e)
    End Sub

    Private Sub FillListBoxes()
        Try
            cboFormType.ValueMember = "FORM_ID"
            cboFormType.DisplayMember = "FORM_NAME"
            cboFormType.DataSource = Me._objBLLForms.GetAll()
        Catch
        End Try
    End Sub

End Class