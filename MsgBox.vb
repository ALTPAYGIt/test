Imports System
Imports System.Text
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class MsgBox

    Public Shared Function Show(ByVal message As String, ByVal type As MsgBoxType) As DialogResult
        Return MsgBox.Show(message, type, MessageBoxButtons.OK)
    End Function

    Public Shared Function Show(ByVal message As String, ByVal type As MsgBoxType, ByVal buttons As MessageBoxButtons) As DialogResult
        Try
            Dim icon As MessageBoxIcon = MessageBoxIcon.Error
            If type = MsgBoxType.Information Then
                icon = MessageBoxIcon.Information
            ElseIf type = MsgBoxType.Warning Then
                icon = MessageBoxIcon.Warning
            End If
            Return MessageBox.Show(message, AppConstants.AppName + " - " + [Enum].GetName(GetType(MsgBoxType), type).ToString(), buttons, icon)
        Catch ex As Exception
            EventLogger.LogException(ex, "MsgBox.Show")
            Return DialogResult.None
        End Try
    End Function

End Class
