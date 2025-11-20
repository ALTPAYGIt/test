Imports System
Imports System.Text

Public Class frmManageEmployees

    Private _objBLLEmployees As New BLLEmployees()
    Private _recordId As Integer = 0

    Private Sub frmManageEmployees_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblMode.Text = AppConstants.AddMode
        FormHelper.DecorateNewButton(Me.imgNew)
        FormHelper.DecorateMasterButton(Me.imgMaster)
    End Sub

    Private Sub imgNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgNew.Click
        Me._recordId = 0
        Me.ClearForm()
    End Sub

    Private Sub imgMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imgMaster.Click
        Me._recordId = FormHelper.OpenMasterForm(Me.Text, Me._objBLLEmployees.GetQuery(), "MGT_EMPLOYEE", "EMPLOYEE_ID", New String() {"EMPLOYEE_NAME", "NIC_NUMBER", "CONTACT_NUMBER", "EMAIL_ADDRESS"}, New String() {"Employee Name", "NIC Number", "Contact Number", "Email Address"})
        If Me._recordId > 0 Then
            Me.LoadData()
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If FormHelper.ValidateForm(Me) = True Then
                Dim genderCode As String = "M"
                If rdoGenderCodeF.Checked = True Then genderCode = "F"
                If Me._recordId = 0 Then
                    Dim result As Integer = Me._objBLLEmployees.Insert(txtEmployeeName.Text, txtNICNumber.Text, txtContactNumber.Text, txtEmailAddress.Text, txtDateOfBirth.Text, genderCode)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                        Me.imgNew_Click(Me, Nothing)
                    End If
                Else
                    Dim result As Integer = Me._objBLLEmployees.Update(Me._recordId, txtEmployeeName.Text, txtNICNumber.Text, txtContactNumber.Text, txtEmailAddress.Text, txtDateOfBirth.Text, genderCode)
                    If result = 0 Then
                        MsgBox.Show("Error saving record!", MsgBoxType.Error)
                    Else
                        MsgBox.Show("Record saved successfully!", MsgBoxType.Information)
                    End If
                End If
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageEmployees.btnSave_Click")
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As System.Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        FormHelper.CloseForm(sender, e)
    End Sub

    Private Sub ClearForm()
        txtEmployeeName.Text = ""
        txtNICNumber.Text = ""
        txtContactNumber.Text = ""
        txtEmailAddress.Text = ""
        txtDateOfBirth.Text = ""
        rdoGenderCodeM.Checked = True
        lblMode.Text = AppConstants.AddMode
        txtEmployeeName.Select()
    End Sub

    Private Sub LoadData()
        Try
            lblMode.Text = AppConstants.EditMode
            Dim record As DataRow = Me._objBLLEmployees.GetById(Me._recordId).Rows(0)
            txtEmployeeName.Text = Utility.GetSafeString(record("EMPLOYEE_NAME"))
            txtNICNumber.Text = Utility.GetSafeString(record("NIC_NUMBER"))
            txtContactNumber.Text = Utility.GetSafeString(record("CONTACT_NUMBER"))
            txtEmailAddress.Text = Utility.GetSafeString(record("EMAIL_ADDRESS"))
            txtDateOfBirth.Text = Utility.GetSafeString(record("DATE_OF_BIRTH"))
            If Utility.GetSafeString(record("GENDER_CODE")) = "M" Then
                rdoGenderCodeM.Checked = True
            Else
                rdoGenderCodeF.Checked = True
            End If
            txtEmployeeName.Select()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmManageEmployees.LoadData")
        End Try
    End Sub

End Class