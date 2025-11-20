Imports System
Imports System.Text

Public Class frmManageGroups

    Private _objBLLGroups As New BLLGroups()
    Private _objBLLSecurity As New BLLSecurity()
    Private _recordId As Integer = 0

    Private Sub frmManageGroups_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblMode.Text = AppConstants.AddMode
        FormHelper.DecorateNewButton(Me.imgNew)
        FormHelper.DecorateMasterButton(Me.imgMaster)
        Utility.FillListBox(lstGroupRights, Me._objBLLSecurity.GetAllModules(), "MODULE_ID", "MODULE_NAME")
    End Sub

    Private Sub imgNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgNew.Click
        Me._recordId = 0
        Me.ClearForm()
    End Sub

    Private Sub imgMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgMaster.Click
        Me._recordId = FormHelper.OpenMasterForm(Me.Text, Me._objBLLGroups.GetQuery(), "SEC_GROUP", "GROUP_ID", New String() {"GROUP_NAME"}, New String() {"Group Name"})
        If Me._recordId > 0 Then
            Me.LoadData()
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If FormHelper.ValidateForm(Me) = True Then
                Dim groupRights As String = ""
                For counterL As Integer = 0 To lstGroupRights.Items.Count - 1
                    If lstGroupRights.GetItemChecked(counterL) = True Then
                        groupRights = groupRights + lstGroupRights.Items.Item(counterL).ToString().Substring(0, 2) + AppConstants.Seperator
                    End If
                Next
                If Me._recordId = 0 Then
                    Dim result As Integer = Me._objBLLGroups.Insert(txtGroupName.Text, groupRights)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                        Me.imgNew_Click(Me, Nothing)
                    End If
                Else
                    Dim result As Integer = Me._objBLLGroups.Update(Me._recordId, txtGroupName.Text, groupRights)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                    End If
                End If
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageGroups.btnSave_Click")
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As System.Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        FormHelper.CloseForm(sender, e)
    End Sub

    Private Sub ClearForm()
        Try
            lblMode.Text = AppConstants.AddMode
            txtGroupName.Text = ""
            For counterL As Integer = 0 To lstGroupRights.Items.Count - 1
                lstGroupRights.SetItemChecked(counterL, False)
            Next
            txtGroupName.Select()
        Catch
        End Try
    End Sub

    Private Sub LoadData()
        Try
            lblMode.Text = AppConstants.EditMode
            Dim record As DataRow = Me._objBLLGroups.GetById(Me._recordId).Rows(0)
            Dim rights As DataTable = Me._objBLLGroups.GetRights(Me._recordId)
            txtGroupName.Text = Utility.GetSafeString(record("GROUP_NAME"))
            For counter As Integer = 0 To rights.Rows.Count - 1
                For counterL As Integer = 0 To lstGroupRights.Items.Count - 1
                    If lstGroupRights.Items.Item(counterL).ToString().StartsWith(Utility.GetSafeString(rights.Rows(counter)("MODULE_ID")) + " - ") = True Then
                        lstGroupRights.SetItemChecked(counterL, True)
                        Exit For
                    End If
                Next
            Next
            txtGroupName.Select()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageGroups.LoadData")
        End Try
    End Sub

End Class