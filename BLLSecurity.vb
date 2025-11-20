Imports System
Imports System.Text
Imports System.Data

Public Class BLLSecurity : Inherits BLLBase

    Public Function LoginUser(ByVal username As String, ByVal password As String) As DataTable
        Dim query As String = "SELECT SEC_USER.USER_ID, SEC_USER.USER_NAME, SEC_USER.USER_PASSWORD, SEC_USER.EMPLOYEE_ID, SEC_USER.GROUP_ID, " + _
                              "       SEC_USER.USER_STATUS, MGT_EMPLOYEE.EMPLOYEE_NAME, MGT_EMPLOYEE.EMAIL_ADDRESS, SEC_GROUP.GROUP_NAME " + _
                              "FROM SEC_USER INNER JOIN SEC_GROUP ON SEC_USER.GROUP_ID = SEC_GROUP.GROUP_ID " + _
                              "              INNER JOIN MGT_EMPLOYEE ON SEC_USER.EMPLOYEE_ID = MGT_EMPLOYEE.EMPLOYEE_ID " + _
                              "WHERE SEC_USER.USER_STATUS=1 AND SEC_USER.USER_NAME='" + username + "' AND SEC_USER.USER_PASSWORD='" + Utility.CryptText(password) + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetAllModules() As DataTable
        Dim query As String = "SELECT * FROM SEC_MODULE WHERE MODULE_PARENT_ID<>0 ORDER BY MODULE_ID"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

End Class
