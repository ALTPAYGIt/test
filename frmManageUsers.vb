Imports System
Imports System.Text

Public Class frmManageUsers

    Private _objBLLUsers As New BLLUsers()
    Private _objBLLEmployess As New BLLEmployees()
    Private _objBLLGroups As New BLLGroups()
    Private _recordId As Integer = 0

    Private Sub frmManageUsers_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblMode.Text = AppConstants.AddMode
        FormHelper.DecorateNewButton(Me.imgNew)
        FormHelper.DecorateMasterButton(Me.imgMaster)
        Me.FillListBoxes()
        Me.ClearForm()
    End Sub

    Private Sub imgNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgNew.Click
        Me._recordId = 0
        Me.ClearForm()
    End Sub

    Private Sub imgMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgMaster.Click
        Me._recordId = FormHelper.OpenMasterForm(Me.Text, Me._objBLLUsers.GetQuery(), "SEC_USER", "USER_ID", New String() {"USER_NAME", "EMPLOYEE_NAME", "GROUP_NAME"}, New String() {"User Name", "Employee Name", "Group Name"})
        If Me._recordId > 0 Then
            Me.LoadData()
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If FormHelper.ValidateForm(Me) = True Then
                If Me._recordId = 0 Then
                    Dim result As Integer = Me._objBLLUsers.Insert(txtUserName.Text, txtPassword.Text, cboEmployeeId.SelectedValue, cboGroupId.SelectedValue)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                        Me.imgNew_Click(Me, Nothing)
                    End If
                Else
                    Dim result As Integer = Me._objBLLUsers.Update(Me._recordId, txtUserName.Text, txtPassword.Text, cboEmployeeId.SelectedValue, cboGroupId.SelectedValue)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                    End If
                End If
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageUsers.btnSave_Click")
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
            cboEmployeeId.ValueMember = "EMPLOYEE_ID"
            cboEmployeeId.DisplayMember = "EMPLOYEE_NAME"
            cboEmployeeId.DataSource = Me._objBLLEmployess.GetAll()
            cboGroupId.ValueMember = "GROUP_ID"
            cboGroupId.DisplayMember = "GROUP_NAME"
            cboGroupId.DataSource = Me._objBLLGroups.GetAll()
        Catch
        End Try
    End Sub

    Private Sub ClearForm()
        txtUserName.Text = ""
        txtPassword.Text = ""
        cboEmployeeId.SelectedIndex = -1
        cboGroupId.SelectedIndex = -1
        lblMode.Text = AppConstants.AddMode
        txtUserName.Select()
    End Sub

    Private Sub LoadData()
        Try
            lblMode.Text = AppConstants.EditMode
            Dim record As DataRow = Me._objBLLUsers.GetById(Me._recordId).Rows(0)
            txtUserName.Text = Utility.GetSafeString(record("USER_NAME"))
            txtPassword.Text = Utility.CryptText(Utility.GetSafeString(record("USER_PASSWORD")))
            cboEmployeeId.SelectedValue = Utility.GetSafeInteger(record("EMPLOYEE_ID"))
            cboGroupId.SelectedValue = Utility.GetSafeInteger(record("GROUP_ID"))
            txtUserName.Select()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageUsers.LoadData")
        End Try
    End Sub

    Private Sub cboEmployeeId_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboEmployeeId.SelectedIndexChanged

    End Sub
End Class