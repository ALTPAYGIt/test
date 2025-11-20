Imports System
Imports System.Text
Imports System.Data

Public Class AuditTrail : Inherits BLLBase

    Public Shared Sub LogData(ByVal logQuery As String, ByVal logType As OperationType)
        Return
        If logType = OperationType.Other Then
            Return
        ElseIf logType = OperationType.Select Then
            LogFetch(logQuery, logType)
        Else
            LogModify(logQuery, logType)
        End If
    End Sub

    Private Shared Sub LogFetch(ByVal logQuery As String, ByVal logType As OperationType)
        Dim query As String = "INSERT INTO LOG_FETCH VALUES(GetDate(),'" + CStr(UserInformation.UserId) + "','" + logQuery.Replace("'", "''") + "')"
        DAL.ExecuteNonQuery(query, OperationType.Other)
    End Sub

    Private Shared Sub LogModify(ByVal logQuery As String, ByVal logType As OperationType)
        Dim query As String = "INSERT INTO LOG_MODIFY VALUES(GetDate(),'" + CStr(UserInformation.UserId) + "','" + [Enum].GetName(GetType(OperationType), logType) + "','" + logQuery.Replace("'", "''") + "')"
        DAL.ExecuteNonQuery(query, OperationType.Other)
    End Sub

End Class
