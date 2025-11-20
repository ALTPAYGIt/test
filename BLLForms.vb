Imports System
Imports System.Text
Imports System.Data

Public Class BLLForms : Inherits BLLBase

    Public Function GetQuery() As String
        Return "SELECT * FROM MGT_FORM"
    End Function

    Public Function GetAll() As DataTable
        Dim query As String = "SELECT * FROM MGT_FORM"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function GetById(ByVal recordId As Integer) As DataTable
        Dim query As String = "SELECT * FROM MGT_FORM WHERE FORM_ID='" + CStr(recordId) + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function Insert(ByVal formName As String, ByVal attributesCount As Integer, ByVal primaryImage As Byte(), ByVal primaryIndex As Integer, ByVal secondaryImage As Byte(), ByVal secondaryIndex As Integer) As Integer
        Try
            DAL.AddParameter("PrimaryImage", primaryImage)
            DAL.AddParameter("SecondaryImage", secondaryImage)
            Dim query As String = "INSERT INTO MGT_FORM(FORM_NAME,ATTRIBUTE_COUNT,PRIMARY_IMAGE,PRIMARY_INDEX,SECONDARY_IMAGE,SECONDARY_INDEX,FORM_STATUS" + MyBase.GetInsertQueryF() + ") " + _
                                  "VALUES('" + formName + "','" + CStr(attributesCount) + "',@PrimaryImage,'" + CStr(primaryIndex) + "',@SecondaryImage,'" + CStr(secondaryIndex) + "','1'" + MyBase.GetInsertQueryV() + ")"
            Return DAL.ExecuteNonQuery(query, OperationType.Insert)
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function Update(ByVal recordId As Integer, ByVal formName As String, ByVal attributesCount As Integer, ByVal primaryImage As Byte(), ByVal primaryIndex As Integer, ByVal secondaryImage As Byte(), ByVal secondaryIndex As Integer) As Integer
        Try
            DAL.AddParameter("PrimaryImage", primaryImage)
            DAL.AddParameter("SecondaryImage", secondaryImage)
            Dim query As String = "UPDATE MGT_FORM SET FORM_NAME='" + formName + "',ATTRIBUTE_COUNT='" + CStr(attributesCount) + "',PRIMARY_IMAGE=@PrimaryImage,PRIMARY_INDEX='" + CStr(primaryIndex) + "',SECONDARY_IMAGE=@SecondaryImage,SECONDARY_INDEX='" + CStr(secondaryIndex) + "'" + _
                                  "" + MyBase.GetUpdateQuery() + " WHERE FORM_ID='" + CStr(recordId) + "'"
            Return DAL.ExecuteNonQuery(query, OperationType.Update)
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function GetAttributes(ByVal formId As Integer) As DataTable
        Dim query As String = "SELECT * FROM MGT_FORM_ATTRIBUTE WHERE FORM_ID='" + CStr(formId) + "'"
        Return DAL.ExecuteDataTable(query, OperationType.Select)
    End Function

    Public Function UpdateAttributes(ByVal formId As Integer, ByVal formName As String, ByVal attributeCount As Integer, ByVal attributeNames() As String, ByVal attributeTypes() As String, ByVal attributeTypesX() As String, ByVal imageIndices() As Integer, ByVal xCoordinates() As Integer, ByVal yCoordinates() As Integer, ByVal updateMode As Boolean) As Integer
        Try
            DAL.BeginTransaction()
            Dim query As String = "DELETE FROM MGT_FORM_ATTRIBUTE WHERE FORM_ID='" + CStr(formId) + "' ; "
            For counter As Integer = 1 To attributeCount
                query = query + "INSERT INTO MGT_FORM_ATTRIBUTE(FORM_ID,ATTRIBUTE_NAME,ATTRIBUTE_TYPE,ATTRIBUTE_TYPEX,IMAGE_INDEX,X_COORDINATE,Y_COORDINATE) VALUES('" + CStr(formId) + "','" + attributeNames(counter) + "','" + attributeTypes(counter) + "','" + attributeTypesX(counter) + "','" + CStr(imageIndices(counter)) + "','" + CStr(xCoordinates(counter)) + "','" + CStr(yCoordinates(counter)) + "') ; "
            Next
            result = DAL.ExecuteNonQuery(query, OperationType.Update)
            If result = 0 Then Throw New Exception()
            If updateMode = False Then
                formName = formName.ToUpperInvariant().Replace(" ", "")
                query = "SET ANSI_NULLS ON ; " + _
                        "SET QUOTED_IDENTIFIER ON ; " + _
                        "CREATE TABLE [dbo].[DGR_" + formName + "_FILES]( " + _
                        "	[FILE_ID] [int] NOT NULL, " + _
                        "	[FILE_STATUS] [int] NOT NULL, " + _
                        "	[CREATED_BY] [int] NULL, " + _
                        "	[CREATED_ON] [datetime] NULL, " + _
                        "	[ENTERED_BY] [int] NULL, " + _
                        "	[ENTERED_ON] [datetime] NULL, " + _
                        "	[APPROVED_BY] [int] NULL, " + _
                        "	[APPROVED_ON] [datetime] NULL, " + _
                        " CONSTRAINT [PK_DGR_" + formName + "_FILES] PRIMARY KEY CLUSTERED  " + _
                        " ([FILE_ID] ASC) WITH (IGNORE_DUP_KEY = OFF) ON [PRIMARY] " + _
                        ") ON [PRIMARY] ; " + _
                        "CREATE TABLE [dbo].[DGR_" + formName + "_IMAGES]( " + _
                        "	[IMAGE_ID] [int] IDENTITY(1,1) NOT NULL, " + _
                        "	[FILE_ID] [int] NOT NULL, " + _
                        "	[IMAGE_DATA] [image] NULL, " + _
                        "	[IMAGE_INDEX] [int] NULL, " + _
                        " CONSTRAINT [PK_DGR_" + formName + "_IMAGES] PRIMARY KEY CLUSTERED  " + _
                        " ([IMAGE_ID] ASC) WITH (IGNORE_DUP_KEY = OFF) ON [PRIMARY] " + _
                        ") ON [PRIMARY] ; " + _
                        "CREATE TABLE [dbo].[DGR_" + formName + "_DATA]( " + _
                        "	[FILE_ID] [int] NOT NULL, "
                For counter As Integer = 1 To attributeCount
                    Dim dataType As String = "[nvarchar](300)"
                    If attributeTypes(counter).ToLower() = "number" Then
                        dataType = "[int]"
                    ElseIf attributeTypes(counter).ToLower() = "date" Then
                        dataType = "[datetime]"
                    End If
                    query += "	[DATA_" + attributeNames(counter).ToUpperInvariant().Replace(" ", "") + "] " + dataType + " NULL, "
                Next
                query += "	[CREATED_ON] [datetime] NULL, "
                query += " CONSTRAINT [PK_DGR_" + formName + "_DATA] PRIMARY KEY CLUSTERED  " + _
                        " ([FILE_ID] ASC) WITH (IGNORE_DUP_KEY = OFF) ON [PRIMARY] " + _
                        ") ON [PRIMARY] ; " + _
                         "CREATE TABLE [dbo].[DGR_" + formName + "_DATAX]( " + _
                        "	[FILE_ID] [int] NOT NULL, "
                For counter As Integer = 1 To attributeCount
                    Dim dataType As String = "[nvarchar](300)"
                    If attributeTypes(counter).ToLower() = "number" Then
                        dataType = "[int]"
                    ElseIf attributeTypes(counter).ToLower() = "date" Then
                        dataType = "[datetime]"
                    End If
                    query += "	[DATA_" + attributeNames(counter).ToUpperInvariant().Replace(" ", "") + "] " + dataType + " NULL, "
                Next
                query += "	[CREATED_ON] [datetime] NULL, "
                query += " CONSTRAINT [PK_DGR_" + formName + "_DATAX] PRIMARY KEY CLUSTERED  " + _
                        " ([FILE_ID] ASC) WITH (IGNORE_DUP_KEY = OFF) ON [PRIMARY] " + _
                        ") ON [PRIMARY] ; "
                result = DAL.ExecuteNonQuery(query, OperationType.Other)
                If result = 0 Then Throw New Exception()
            End If
            DAL.CommitTransaction()
            Return result
        Catch ex As Exception
            DAL.RollbackTransaction()
            Return 0
        End Try
    End Function

End Class
