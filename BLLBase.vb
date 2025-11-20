Public Class BLLBase

    Protected Shared DAL As New DataLayer()

    Public Function GetInsertQueryF() As String
        Return "," + AuditFields.CreatedBy + "," + AuditFields.CreatedOn + "," + AuditFields.UpdatedBy + "," + AuditFields.UpdatedOn
    End Function

    Public Function GetInsertQueryV() As String
        Return "," + CStr(UserInformation.UserId) + "," + AuditFields.GetDate + "," + CStr(UserInformation.UserId) + "," + AuditFields.GetDate
    End Function

    Public Function GetUpdateQuery() As String
        Return "," + AuditFields.UpdatedBy + "=" + CStr(UserInformation.UserId) + "," + AuditFields.UpdatedOn + "=" + AuditFields.GetDate
    End Function

    Public Function GetIdentityText() As String
        Return "SELECT CAST(Scope_Identity() AS INT); "
    End Function

    Public Function GetMaster(ByVal query As String) As DataTable
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetStatus() As DataTable
        Dim query As String = "SELECT GEN_STATUS.STATUS_VALUE, GEN_STATUS.STATUS_NAME FROM GEN_STATUS"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function Delete(ByVal tableName As String, ByVal idColumn As String, ByVal recordId As Integer) As Integer
        Dim query As String = "DELETE FROM " + tableName + " WHERE " + idColumn + "='" + CStr(recordId) + "'; "
        If tableName = "MGT_FORM" Then
            Dim formName As String = DAL.ExecuteScalar("SELECT FORM_NAME FROM " + tableName + " WHERE " + idColumn + "='" + CStr(recordId) + "'", OperationType.Select).ToString()
            formName = formName.ToUpperInvariant().Replace(" ", "")
            query = "DELETE FROM MGT_FORM_ATTRIBUTE WHERE " + idColumn + "='" + CStr(recordId) + "'; " & query
            DAL.ExecuteNonQuery("DROP TABLE DGR_" + formName + "_FILES; DROP TABLE DGR_" + formName + "_IMAGES; DROP TABLE DGR_" + formName + "_DATA; DROP TABLE DGR_" + formName + "_DATAX; ", OperationType.Delete)
        End If
        Return DAL.ExecuteNonQuery(query, OperationType.Delete)
    End Function

End Class
