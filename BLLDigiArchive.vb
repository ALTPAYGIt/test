Imports System
Imports System.Text
Imports System.Data

Public Class BLLDigiArchive : Inherits BLLBase

    Public Function GetFiles(ByVal formType As String, ByVal statusVals As String) As DataTable
        Dim query As String = "SELECT * FROM DGR_" + formType + "_FILES WHERE FILE_STATUS IN (" + statusVals + ")"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetFilesForEntry(ByVal formType As String, ByVal statusVals As String) As DataTable
        Dim query As String = "SELECT * FROM DGR_" + formType + "_FILES WHERE FILE_STATUS IN (" + statusVals + ") AND ENTERED_BY='" + CStr(UserInformation.UserId) + "' "
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetFilesForApproval(ByVal formType As String, ByVal statusVals As String) As DataTable
        Dim query As String = "SELECT * FROM DGR_" + formType + "_FILES WHERE FILE_STATUS IN (" + statusVals + ") AND APPROVED_BY='" + CStr(UserInformation.UserId) + "' "
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetFileData(ByVal formType As String, ByVal fileId As String) As DataTable
        Dim query As String = "SELECT * FROM DGR_" + formType + "_DATA WHERE FILE_ID='" + fileId + "' "
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetFileDataX(ByVal formType As String, ByVal fileId As String) As DataTable
        Dim query As String = "SELECT * FROM DGR_" + formType + "_DATAX WHERE FILE_ID='" + fileId + "' "
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetFileImages(ByVal formType As String, ByVal fileId As String) As DataTable
        Dim imageData As DataTable = DAL.ExecuteDataTable("SELECT PRIMARY_INDEX,SECONDARY_INDEX FROM MGT_FORM WHERE replace(FORM_NAME,' ','')='" + formType + "'", OperationType.Select)
        If imageData Is Nothing OrElse imageData.Rows.Count = 0 Then
            Dim query As String = "SELECT * FROM DGR_" + formType + "_IMAGES WHERE FILE_ID='" + fileId + "' AND IMAGE_INDEX<2 ORDER BY IMAGE_INDEX ASC"
            Return DAL.ExecuteDataTable(query, OperationType.Select)
        Else
            Dim query As String = "SELECT * FROM DGR_" + formType + "_IMAGES WHERE FILE_ID='" + fileId + "' AND IMAGE_INDEX IN (" + imageData.Rows(0)(0).ToString() + "," + imageData.Rows(0)(1).ToString() + ") ORDER BY IMAGE_INDEX ASC"
            Return DAL.ExecuteDataTable(query, OperationType.Select)
        End If
    End Function

    Public Function UploadImages(ByVal formType As String, ByVal fileNumber As Integer, ByVal imagesIndex() As Integer, ByVal imagesData() As Image) As Integer
        Try
            DAL.BeginTransaction()
            Dim query As String = "INSERT INTO DGR_" + formType + "_FILES(FILE_ID,FILE_STATUS,CREATED_BY,CREATED_ON) " + _
                                  "VALUES('" + CStr(fileNumber) + "','1','" + CStr(UserInformation.UserId) + "'," + AuditFields.GetDate + ")"
            Dim result As Integer = DAL.ExecuteNonQuery(query, OperationType.Insert)
            If result = 0 Then
                DAL.RollbackTransaction()
                Return -1
            End If
            query = "DELETE FROM DGR_" + formType + "_DATA WHERE FILE_ID='" + CStr(fileNumber) + "'; " + _
                    "DELETE FROM DGR_" + formType + "_DATAX WHERE FILE_ID='" + CStr(fileNumber) + "'; " + _
                    "DELETE FROM DGR_" + formType + "_IMAGES WHERE FILE_ID='" + CStr(fileNumber) + "'; "
            result = DAL.ExecuteNonQuery(query, OperationType.Delete)
            query = "INSERT INTO DGR_" + formType + "_DATA(FILE_ID) " + _
                    "VALUES('" + CStr(fileNumber) + "') "
            result = DAL.ExecuteNonQuery(query, OperationType.Insert)
            If result = 0 Then Throw New Exception()
            query = "INSERT INTO DGR_" + formType + "_DATAX(FILE_ID) " + _
                    "VALUES('" + CStr(fileNumber) + "') "
            result = DAL.ExecuteNonQuery(query, OperationType.Insert)
            If result = 0 Then Throw New Exception()
            For counter As Integer = 0 To imagesIndex.Length - 1
                DAL.ClearParameters()
                If imagesData(counter) Is Nothing Then Continue For
                DAL.AddParameter("ImageData", Utility.GetStreamFromImage(imagesData(counter)))
                query = "INSERT INTO DGR_" + formType + "_IMAGES(FILE_ID,IMAGE_DATA,IMAGE_INDEX) " + _
                        "VALUES('" + CStr(fileNumber) + "',@ImageData,'" + CStr(imagesIndex(counter)) + "') "
                result = DAL.ExecuteNonQuery(query, OperationType.Update)
                If result = 0 Then Throw New Exception()
            Next
            DAL.CommitTransaction()
            Return 1
        Catch ex As Exception
            DAL.RollbackTransaction()
            Return 0
        End Try
    End Function

    Public Function AssignForDE(ByVal formType As String, ByVal userId As Integer, ByVal fileIds As String) As Integer
        Dim query As String = "UPDATE DGR_" + formType + "_FILES SET FILE_STATUS='2',ENTERED_BY='" + CStr(userId) + "' WHERE FILE_ID IN (" + fileIds + ")"
        Return DAL.ExecuteNonQuery(query, OperationType.Update)
    End Function

    Public Function EnterData(ByVal formType As String, ByVal fileId As String, ByVal names() As String, ByVal values() As String) As Integer
        Try
            DAL.BeginTransaction()
            Dim query As String = "UPDATE DGR_" + formType + "_FILES SET FILE_STATUS='3',ENTERED_BY='" + CStr(UserInformation.UserId) + "',ENTERED_ON=" + AuditFields.GetDate + " WHERE FILE_ID='" + fileId + "' "
            Dim result As Integer = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            query = "UPDATE DGR_" + formType + "_DATA SET CREATED_ON=getdate(), "
            For counter As Integer = 0 To names.Length - 1
                If Utility.GetSafeString(names(counter)) <> "" Then
                    query = query + "DATA_" + names(counter) + "='" + values(counter) + "', "
                End If
            Next
            query = query.Substring(0, query.Length - 2) + " WHERE FILE_ID='" + fileId + "' "
            result = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            DAL.CommitTransaction()
            Return result
        Catch ex As Exception
            DAL.RollbackTransaction()
            Return 0
        End Try
    End Function

    Public Function AssignForDA(ByVal formType As String, ByVal userId As Integer, ByVal fileIds As String) As Integer
        Dim query As String = "UPDATE DGR_" + formType + "_FILES SET FILE_STATUS='4',APPROVED_BY='" + CStr(userId) + "' WHERE FILE_ID IN (" + fileIds + ")"
        Return DAL.ExecuteNonQuery(query, OperationType.Update)
    End Function

    Public Function ApproveData(ByVal formType As String, ByVal fileId As String, ByVal names() As String, ByVal values() As String) As Integer
        Try
            DAL.BeginTransaction()
            Dim query As String = "UPDATE DGR_" + formType + "_FILES SET FILE_STATUS='5',APPROVED_BY='" + CStr(UserInformation.UserId) + "',APPROVED_ON=" + AuditFields.GetDate + " WHERE FILE_ID='" + fileId + "' "
            Dim result As Integer = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            query = "UPDATE DGR_" + formType + "_DATAX SET CREATED_ON=getdate(), "
            For counter As Integer = 0 To names.Length - 1
                If Utility.GetSafeString(names(counter)) <> "" Then
                    query = query + "DATA_" + names(counter) + "='" + values(counter) + "', "
                End If
            Next
            query = query.Substring(0, query.Length - 2) + " WHERE FILE_ID='" + fileId + "' "
            result = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            DAL.CommitTransaction()
            Return result
        Catch ex As Exception
            DAL.RollbackTransaction()
            Return 0
        End Try
    End Function

    Public Function GetCSVData(ByVal formType As String, ByVal fromDate As String, ByVal toDate As String) As DataTable
        Dim query As String = "SELECT * FROM DGR_" + formType + "_DATA WHERE CREATED_ON BETWEEN '" + fromDate + "' AND '" + toDate + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetCSVDataX(ByVal formType As String, ByVal fromDate As String, ByVal toDate As String) As DataTable
        Dim query As String = "SELECT * FROM DGR_" + formType + "_DATAX WHERE CREATED_ON BETWEEN '" + fromDate + "' AND '" + toDate + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

End Class
