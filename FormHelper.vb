Public Class FormHelper

    Public Shared Sub DecorateNewButton(ByRef imgNew As PictureBox)
        imgNew.Text = ""
        imgNew.Cursor = Cursors.Hand
        imgNew.Image = AppConstants.NewImage
        imgNew.SizeMode = PictureBoxSizeMode.StretchImage
        imgNew.Size = New Size(22, 22)
        imgNew.Location = New Point(imgNew.FindForm().Width - 66, 12)
    End Sub

    Public Shared Sub DecorateMasterButton(ByRef imgMaster As PictureBox)
        imgMaster.Text = ""
        imgMaster.Cursor = Cursors.Hand
        imgMaster.Image = AppConstants.MasterImage
        imgMaster.SizeMode = PictureBoxSizeMode.StretchImage
        imgMaster.Size = New Size(22, 22)
        imgMaster.Location = New Point(imgMaster.FindForm().Width - 42, 12)
    End Sub

    Public Shared Function OpenMasterForm(ByVal title As String, ByVal query As String, ByVal table As String, ByVal idCol As String, ByVal cols() As String, ByVal captions() As String) As Integer
        Try
            Dim objMaster As New frmMaster(query, table, idCol, cols, captions)
            objMaster.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedSingle
            objMaster.MaximizeBox = False
            objMaster.StartPosition = FormStartPosition.CenterScreen
            objMaster.Text = title
            objMaster.ShowDialog()
            Return objMaster.Result
        Catch ex As Exception
            MsgBox.Show("Error open master form", MsgBoxType.Information)
            EventLogger.LogException(ex, "FormHelper.OpenMasterForm")
            Return 0
        End Try
    End Function

    Public Shared Sub CloseForm(ByRef sender As Form, ByRef e As FormClosingEventArgs)
        Try
            e.Cancel = False
            For counter As Integer = 100 To 0 Step -20
                sender.Opacity = counter / 100
                sender.Refresh()
                Threading.Thread.Sleep(10)
            Next counter
        Catch ex As Exception
            EventLogger.LogException(ex, "FormHelper.ValidateForm")
            e.Cancel = False
        End Try
    End Sub

    Public Shared Function ValidateForm(ByRef currentForm As Control) As Boolean
        Try
            Dim currentTag As String = ""
            Dim currentMsg As String = ""
            For Each currentControl As Control In currentForm.Controls
                currentTag = Utility.GetSafeString(currentControl.Tag).Trim()
                currentMsg = Utility.GetSafeString(currentControl.AccessibleDescription).Trim()
                If currentTag = "C" Then
                    If currentMsg = "" Then currentMsg = "Unknown Validation Error!"
                    currentMsg = "Enter " + currentMsg + "!"
                    If currentControl.GetType() Is GetType(PictureBox) Then
                        If CType(currentControl, PictureBox).Image Is Nothing Then
                            MsgBox.Show(currentMsg, MsgBoxType.Error)
                            Return False
                        End If
                    ElseIf currentControl.GetType().BaseType() Is GetType(ListControl) Then
                        If Utility.GetListBoxValue(currentControl) = "0" OrElse Utility.GetListBoxValue(currentControl) = "" Then
                            MsgBox.Show(currentMsg, MsgBoxType.Error)
                            Return False
                        End If
                    ElseIf currentControl.GetType() Is GetType(MaskedTextBox) Then
                        If currentControl.Text.Length < CType(currentControl, MaskedTextBox).Mask.Length Then
                            MsgBox.Show(currentMsg, MsgBoxType.Error)
                            Return False
                        End If
                    ElseIf currentControl.Text.Trim() = "" Then
                        MsgBox.Show(currentMsg, MsgBoxType.Error)
                        Return False
                    End If
                End If
                If currentControl.HasChildren Then
                    If ValidateForm(currentControl) = False Then
                        Return False
                    End If
                End If
            Next
            Return True
        Catch ex As Exception
            EventLogger.LogException(ex, "FormHelper.ValidateForm")
            Return False
        End Try
    End Function

End Class
