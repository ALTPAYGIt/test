Imports System
Imports System.Text
Imports System.IO

Public Class frmAssignForDE

    Private _objBLLDigiArchive As New BLLDigiArchive()
    Private _objBLLForms As New BLLForms()
    Private _objBLLUsers As New BLLUsers()
    Private _fillingCombos As Boolean = False
    Private _currentFiles As DataTable = Nothing

    Private Sub frmAssignForDE_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me._fillingCombos = True
        Me.FillListBoxes()
        Me._fillingCombos = False
    End Sub

    Private Sub cboForm_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboForm.SelectedIndexChanged
        Try
            If Me._fillingCombos = True Then Return
            Me._currentFiles = Me._objBLLDigiArchive.GetFiles(cboForm.Text.ToUpperInvariant().Replace(" ", ""), "1")
            Utility.FillListBox(lstFiles, Me._currentFiles, "FILE_ID", "FILE_ID")
            lstAssigned.Items.Clear()
        Catch
        End Try
    End Sub

    Private Sub btnAssign_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAssign.Click
        Try
            If cboUser.SelectedIndex < 0 Then
                MsgBox.Show("Select a user!", MsgBoxType.Error)
            ElseIf lstAssigned.Items.Count < 1 Then
                MsgBox.Show("Assign 1 or more files!", MsgBoxType.Error)
            Else
                Dim fileIds As String = ""
                For counter As Integer = 0 To lstAssigned.Items.Count - 1
                    fileIds = fileIds + "," + lstAssigned.Items.Item(counter).ToString()
                Next
                Dim result As Integer = Me._objBLLDigiArchive.AssignForDE(cboForm.Text.ToUpperInvariant().Replace(" ", ""), cboUser.SelectedValue, fileIds.Substring(1))
                If result = 0 Then
                    MsgBox.Show("Error assigning files!", MsgBoxType.Error)
                Else
                    MsgBox.Show("Files assigned successfully!", MsgBoxType.Information)
                    cboUser.SelectedIndex = -1
                    cboForm.SelectedIndex = -1
                End If
            End If
        Catch
        End Try
    End Sub

    Private Sub btnAssignAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAssignAll.Click
        Try
            For counter As Integer = 0 To lstFiles.Items.Count - 1
                lstFiles.SetSelected(counter, True)
            Next
            Me.btnAssignSel_Click(btnAssignSel, e)
        Catch
        End Try
    End Sub

    Private Sub btnAssignSel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAssignSel.Click
        Try
            For Each item As Object In lstFiles.SelectedItems
                lstAssigned.Items.Add(item)                
            Next
            For counter As Integer = lstFiles.SelectedItems.Count - 1 To 0 Step -1
                lstFiles.Items.RemoveAt(lstFiles.Items.IndexOf(lstFiles.SelectedItems.Item(counter)))
            Next
        Catch
        End Try
    End Sub

    Private Sub btnDeassignSel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeassignSel.Click
        Try
            For Each item As Object In lstAssigned.SelectedItems
                lstFiles.Items.Add(item)
            Next
            For counter As Integer = lstAssigned.SelectedItems.Count - 1 To 0 Step -1
                lstAssigned.Items.RemoveAt(lstAssigned.Items.IndexOf(lstAssigned.SelectedItems.Item(counter)))
            Next
        Catch
        End Try
    End Sub

    Private Sub btnDeassignAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeassignAll.Click
        Try
            For counter As Integer = 0 To lstAssigned.Items.Count - 1
                lstAssigned.SetSelected(counter, True)
            Next
            Me.btnDeassignSel_Click(btnDeassignSel, e)
        Catch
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
            cboForm.ValueMember = "FORM_ID"
            cboForm.DisplayMember = "FORM_NAME"
            cboForm.DataSource = Me._objBLLForms.GetAll()
            cboForm.SelectedIndex = -1
            cboUser.ValueMember = "USER_ID"
            cboUser.DisplayMember = "USER_NAME"
            cboUser.DataSource = Me._objBLLUsers.GetAll()
            cboUser.SelectedIndex = -1
        Catch
        End Try
    End Sub

End Class