Imports System
Imports System.Text
Imports System.Data

Public Class BLLGroups : Inherits BLLBase

    Public Function GetQuery() As String
        Return "SELECT * FROM SEC_GROUP"
    End Function

    Public Function GetAll() As DataTable
        Dim query As String = "SELECT * FROM SEC_GROUP"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetById(ByVal recordId As Integer) As DataTable
        Dim query As String = "SELECT * FROM SEC_GROUP WHERE GROUP_ID='" + CStr(recordId) + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetRights(ByVal recordId As Integer) As DataTable
        Dim query As String = "SELECT * FROM SEC_GROUP_RIGHTS WHERE GROUP_ID='" + CStr(recordId) + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function Insert(ByVal groupName As String, ByVal groupRights As String) As Integer
        Try
            DAL.BeginTransaction()
            Dim query As String = "INSERT INTO SEC_GROUP(GROUP_NAME,GROUP_STATUS" + MyBase.GetInsertQueryF() + ") " + _
                                  "VALUES('" + groupName + "','1'" + MyBase.GetInsertQueryV() + ")"
            Dim result As Integer = DAL.ExecuteNonQuery(query, OperationType.Insert)
            If result = 0 Then Throw New Exception()
            Dim recordId As Integer = Utility.GetSafeInteger(DAL.ExecuteScalar(MyBase.GetIdentityText(), OperationType.Other))
            Dim groupRightsArr() As String = groupRights.Split(AppConstants.Seperator)
            query = "DELETE FROM SEC_GROUP_RIGHTS WHERE GROUP_ID='" + CStr(recordId) + "' ; "
            For counter As Integer = 0 To groupRightsArr.Length - 2
                query = query + "INSERT INTO SEC_GROUP_RIGHTS(GROUP_ID,MODULE_ID) VALUES('" + CStr(recordId) + "','" + groupRightsArr(counter) + "') ; "
            Next
            result = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            DAL.CommitTransaction()
            Return result
        Catch ex As Exception
            DAL.RollbackTransaction()
            Return 0
        End Try
    End Function

    Public Function Update(ByVal recordId As Integer, ByVal groupName As String, ByVal groupRights As String) As Integer
        Try
            DAL.BeginTransaction()
            Dim query As String = "UPDATE SEC_GROUP SET GROUP_NAME='" + groupName + "'" + _
                                  "" + MyBase.GetUpdateQuery() + " WHERE GROUP_ID='" + CStr(recordId) + "'"
            Dim result As Integer = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            Dim groupRightsArr() As String = groupRights.Split(AppConstants.Seperator)
            query = "DELETE FROM SEC_GROUP_RIGHTS WHERE GROUP_ID='" + CStr(recordId) + "' ; "
            For counter As Integer = 0 To groupRightsArr.Length - 2
                query = query + "INSERT INTO SEC_GROUP_RIGHTS(GROUP_ID,MODULE_ID) VALUES('" + CStr(recordId) + "','" + groupRightsArr(counter) + "') ; "
            Next
            result = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            DAL.CommitTransaction()
            Return result
        Catch ex As Exception
            DAL.RollbackTransaction()
            Return 0
        End Try
    End Function

End Class
