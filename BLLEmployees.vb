Imports System
Imports System.Text
Imports System.Data

Public Class BLLEmployees : Inherits BLLBase

    Public Function GetQuery() As String
        Return "SELECT * FROM MGT_EMPLOYEE"
    End Function

    Public Function GetAll() As DataTable
        Dim query As String = "SELECT * FROM MGT_EMPLOYEE"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetById(ByVal recordId As Integer) As DataTable
        Dim query As String = "SELECT * FROM MGT_EMPLOYEE WHERE EMPLOYEE_ID='" + CStr(recordId) + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function Insert(ByVal employeeName As String, ByVal nicNumber As String, ByVal contactNumber As String, ByVal emailAddress As String, ByVal dateOfBirth As String, ByVal genderCode As String) As Integer
        Try
            Dim query As String = "INSERT INTO MGT_EMPLOYEE(EMPLOYEE_NAME,NIC_NUMBER,CONTACT_NUMBER,EMAIL_ADDRESS,DATE_OF_BIRTH,GENDER_CODE" + MyBase.GetInsertQueryF() + ") " + _
                                  "VALUES('" + employeeName + "','" + nicNumber.Replace("-", "") + "'," + contactNumber.Replace("-", "") + ",'" + emailAddress + "'," + dateOfBirth + ",'" + genderCode + "'" + MyBase.GetInsertQueryV() + ")"
            Return DAL.ExecuteNonQuery(query, OperationType.Insert)
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function Update(ByVal recordId As Integer, ByVal employeeName As String, ByVal nicNumber As String, ByVal contactNumber As String, ByVal emailAddress As String, ByVal dateOfBirth As String, ByVal genderCode As String) As Integer
        Try
            Dim query As String = "UPDATE MGT_EMPLOYEE SET EMPLOYEE_NAME='" + employeeName + "',NIC_NUMBER='" + nicNumber.Replace("-", "") + "',CONTACT_NUMBER='" + contactNumber.Replace("-", "") + "',EMAIL_ADDRESS='" + emailAddress + "',DATE_OF_BIRTH='" + dateOfBirth + "',GENDER_CODE='" + genderCode + "'" + _
                                  "" + MyBase.GetUpdateQuery() + " WHERE EMPLOYEE_ID='" + CStr(recordId) + "'"
            Return DAL.ExecuteNonQuery(query, OperationType.Update)
        Catch ex As Exception
            Return 0
        End Try
    End Function

End Class
