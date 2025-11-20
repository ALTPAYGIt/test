Imports System
Imports System.Text
Imports System.Data
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmLogin

    Private _objBLLSecurity As New BLLSecurity()

    Private Sub frmLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Me.DesignMode Then Return
            Me.AcceptButton = Me.btnLogin
            Me.CancelButton = Me.btnExit
            imgLogin.Image = Utility.GetExternalImage("Login.gif")
            Me.ReadFromFile()
            Control.CheckForIllegalCrossThreadCalls = False
        Catch ex As Exception
            EventLogger.LogException(ex, "frmLogin.frmLogin_Load")
        End Try
    End Sub

    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        Try
            If FormHelper.ValidateForm(Me) = False Then
                Return
            End If
            If Me.LoginUser(Me.txtUsername.Text.Trim(), Me.txtPassword.Text.Trim()) = True Then
                Me.SaveToFile()
                Dim mainForm As New frmMain()
                mainForm.LoginForm = Me
                mainForm.Show()
                Me.Hide()
            Else
                MsgBox.Show("Invalid Username or Password", MsgBoxType.Error)
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmLogin.btnLogin_Click")
        End Try
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub chkRememberMe_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRememberMe.CheckedChanged
        If chkRememberMe.Checked = False Then chkRememberMyPassword.Checked = False
    End Sub

    Private Sub chkRememberMyPassword_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRememberMyPassword.CheckedChanged
        If chkRememberMyPassword.Checked = True Then chkRememberMe.Checked = True
    End Sub

    Private Function LoginUser(ByVal username As String, ByVal password As String) As Boolean
        Try
            Dim userInfo As DataTable = _objBLLSecurity.LoginUser(username, password)
            If userInfo.Rows.Count > 0 Then
                Dim userInfoData As DataRow = userInfo.Rows(0)
                UserInformation.UserId = Utility.GetSafeInteger(userInfoData("USER_ID"))
                UserInformation.UserName = Utility.GetSafeString(userInfoData("USER_NAME"))
                UserInformation.UserFullName = Utility.GetSafeString(userInfoData("EMPLOYEE_NAME"))
                UserInformation.UserEmail = Utility.GetSafeString(userInfoData("EMAIL_ADDRESS"))
                UserInformation.GroupId = Utility.GetSafeInteger(userInfoData("GROUP_ID"))
                UserInformation.GroupName = Utility.GetSafeString(userInfoData("GROUP_NAME"))
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmLogin.LoginUser")
        End Try
    End Function

    Private Sub SaveToFile()
        Try
            Dim objStreamWriter As New StreamWriter(AppConstants.LoginFileName, False)
            If Me.chkRememberMe.Checked = True Then
                objStreamWriter.WriteLine(Me.txtUsername.Text)
            Else
                objStreamWriter.WriteLine("")
            End If
            If chkRememberMyPassword.Checked = True Then
                objStreamWriter.WriteLine(Me.txtPassword.Text)
            Else
                objStreamWriter.WriteLine("")
            End If
            objStreamWriter.Flush()
            objStreamWriter.Close()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmLogin.SaveToTextFile")
        End Try
    End Sub

    Private Sub ReadFromFile()
        Try
            Dim objStreamReader As New StreamReader(AppConstants.LoginFileName)
            Me.txtUsername.Text = objStreamReader.ReadLine()
            Me.txtPassword.Text = objStreamReader.ReadLine()
            If Me.txtUsername.Text.Length > 0 Then
                Me.chkRememberMe.Checked = True
                Me.txtPassword.Select()
            Else
                Me.txtUsername.Select()
            End If
            If Me.txtPassword.Text.Length > 0 Then
                Me.chkRememberMyPassword.Checked = True
                Me.btnLogin.Select()
            Else
                Me.txtPassword.Select()
            End If
            objStreamReader.Close()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmLogin.ReadFromFile")
        End Try
    End Sub

End Class