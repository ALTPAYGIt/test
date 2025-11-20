Imports System
Imports System.Text
Imports System.Data

Public Class BLLUsers : Inherits BLLBase

    Public Function GetQuery() As String
        Return "SELECT     SEC_USER.USER_ID, SEC_USER.USER_NAME, SEC_USER.USER_STATUS, " + _
               "           SEC_USER.EMPLOYEE_ID, MGT_EMPLOYEE.EMPLOYEE_NAME, " + _
               "           SEC_USER.GROUP_ID, SEC_GROUP.GROUP_NAME, " + _
               "           SEC_USER.CREATED_BY, SEC_USER.CREATED_ON, SEC_USER.UPDATED_BY, SEC_USER.UPDATED_ON " + _
               "FROM       MGT_EMPLOYEE INNER JOIN " + _
               "           SEC_USER ON MGT_EMPLOYEE.EMPLOYEE_ID = SEC_USER.EMPLOYEE_ID INNER JOIN " + _
               "           SEC_GROUP ON SEC_USER.GROUP_ID = SEC_GROUP.GROUP_ID "
    End Function

    Public Function GetAll() As DataTable
        Dim query As String = "SELECT * FROM SEC_USER"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetById(ByVal recordId As Integer) As DataTable
        Dim query As String = "SELECT * FROM SEC_USER WHERE USER_ID='" + CStr(recordId) + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function Insert(ByVal userName As String, ByVal password As String, ByVal employeeId As String, ByVal groupId As String) As Integer
        Try
            Dim query As String = "INSERT INTO SEC_USER(USER_NAME,USER_PASSWORD,EMPLOYEE_ID,GROUP_ID,USER_STATUS" + MyBase.GetInsertQueryF() + ") " + _
                                  "VALUES('" + userName + "','" + Utility.CryptText(password) + "'," + employeeId + ",'" + groupId + "','1'" + MyBase.GetInsertQueryV() + ")"
            Return DAL.ExecuteNonQuery(query, OperationType.Insert)
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function Update(ByVal recordId As Integer, ByVal userName As String, ByVal password As String, ByVal employeeId As String, ByVal groupId As String) As Integer
        Try
            Dim query As String = "UPDATE SEC_USER SET USER_NAME='" + userName + "',USER_PASSWORD='" + Utility.CryptText(password) + "',EMPLOYEE_ID='" + employeeId + "',GROUP_ID='" + groupId + "'" + _
                                  "" + MyBase.GetUpdateQuery() + " WHERE USER_ID='" + CStr(recordId) + "'"
            Return DAL.ExecuteNonQuery(query, OperationType.Update)
        Catch ex As Exception
            Return 0
        End Try
    End Function

End Class
