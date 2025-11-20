Imports System
Imports System.Text
Imports System.Data
Imports System.Configuration
Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Data.OleDb

Public Class DataLayer : Implements IDisposable

#Region "ClassMembers"

    Private _strConnectionString As String
    Private _objConnection As DbConnection
    Private _objCommand As DbCommand
    Private _objFactory As DbProviderFactory = Nothing
    Private _boolHandleErrors As Boolean
    Private _strLastError As String
    Private _boolLogError As Boolean
    Private _strLogFile As String

    Public Enum ConnectionState
        KeepOpen
        CloseOnExit
    End Enum

#End Region

#Region "Constructors/Destructors"

    Public Sub New()
        Try
            Me._strConnectionString = ""
            If ConfigurationManager.ConnectionStrings.Count > 1 Then
                Me._strConnectionString = ConfigurationManager.ConnectionStrings(1).ConnectionString
            End If
            If Me._strConnectionString <> "" Then
                Me._objFactory = SqlClientFactory.Instance
                Me._objConnection = _objFactory.CreateConnection
                Me._objCommand = _objFactory.CreateCommand
                Me._objConnection.ConnectionString = _strConnectionString
                Me._objCommand.Connection = _objConnection
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.New")
        End Try
    End Sub

    Public Sub DisposeAll() Implements System.IDisposable.Dispose
        Try
            Me._objConnection.Close()
            Me._objConnection.Dispose()
            Me._objCommand.Dispose()
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.Dispose")
        End Try
    End Sub

#End Region

#Region "ParameterManagement"

    Public Function AddParameter(ByVal name As String, ByVal value As Object) As Integer
        Dim objParameter As DbParameter = _objFactory.CreateParameter
        objParameter.ParameterName = name
        objParameter.Value = value
        Return Me.AddParameter(objParameter)
    End Function

    Public Function AddParameter(ByVal parameter As DbParameter) As Integer
        Try
            Return Me._objCommand.Parameters.Add(parameter)
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.AddParameter")
        End Try
    End Function

    Public Sub ClearParameters()
        Try
            Me._objCommand.Parameters.Clear()
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.ClearParameter")
        End Try
    End Sub

#End Region

#Region "TransactionManagement"

    Public Sub BeginTransaction()
        Try
            If Me._objConnection.State = System.Data.ConnectionState.Closed Then
                Me._objConnection.Open()
            End If
            Me._objCommand.Transaction = Me._objConnection.BeginTransaction
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.BeginTransaction")
        End Try
    End Sub

    Public Sub CommitTransaction()
        Try
            Me._objCommand.Transaction.Commit()
            Me._objConnection.Close()
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.CommitTransaction")
        End Try
    End Sub

    Public Sub RollbackTransaction()
        Try
            Me._objCommand.Transaction.Rollback()
            Me._objConnection.Close()
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.RollbackTransaction")
        End Try
    End Sub

#End Region

#Region "ExecuteNonQuery"

    Public Function ExecuteNonQuery(ByVal query As String, ByVal operation As OperationType) As Integer
        Return ExecuteNonQuery(query, operation, CommandType.Text, ConnectionState.KeepOpen, False)
    End Function

    Public Function ExecuteNonQuery(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType) As Integer
        Return ExecuteNonQuery(query, operation, command, ConnectionState.KeepOpen, False)
    End Function

    Public Function ExecuteNonQuery(ByVal query As String, ByVal operation As OperationType, ByVal state As ConnectionState) As Integer
        Return ExecuteNonQuery(query, operation, CommandType.Text, state, False)
    End Function

    Public Function ExecuteNonQuery(ByVal query As String, ByVal operation As OperationType, ByVal transacted As Boolean) As Integer
        Return ExecuteNonQuery(query, operation, CommandType.Text, ConnectionState.KeepOpen, transacted)
    End Function

    Public Function ExecuteNonQuery(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType, ByVal state As ConnectionState, ByVal transacted As Boolean) As Integer
        Dim objResult As Integer = 0
        Try
            Me._objCommand.CommandText = query
            Me._objCommand.CommandType = command
            If transacted = True Then
                BeginTransaction()
            End If
            Try
                If Me._objConnection.State = System.Data.ConnectionState.Closed Then
                    Me._objConnection.Open()
                End If
                AuditTrail.LogData(query, operation)
                objResult = Me._objCommand.ExecuteNonQuery()
                If transacted = True Then
                    CommitTransaction()
                End If
            Catch ex As Exception
                If transacted = True Then
                    RollbackTransaction()
                End If
                Throw New Exception()
            Finally
                Me._objCommand.Parameters.Clear()
                If state = ConnectionState.CloseOnExit Then
                    Me._objConnection.Close()
                End If
            End Try
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.ExecuteNonQuery")
        End Try
        Return objResult
    End Function

#End Region

#Region "ExecuteScalar"

    Public Function ExecuteScalar(ByVal query As String, ByVal operation As OperationType) As Object
        Return ExecuteScalar(query, operation, CommandType.Text, ConnectionState.KeepOpen)
    End Function

    Public Function ExecuteScalar(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType) As Object
        Return ExecuteScalar(query, operation, command, ConnectionState.CloseOnExit)
    End Function

    Public Function ExecuteScalar(ByVal query As String, ByVal operation As OperationType, ByVal state As ConnectionState) As Object
        Return ExecuteScalar(query, operation, CommandType.Text, state)
    End Function

    Public Function ExecuteScalar(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType, ByVal state As ConnectionState) As Object
        Dim objResult As Object = Nothing
        Try
            Me._objCommand.CommandText = query
            Me._objCommand.CommandType = command
            Try
                If Me._objConnection.State = System.Data.ConnectionState.Closed Then
                    Me._objConnection.Open()
                End If
                AuditTrail.LogData(query, operation)
                objResult = Me._objCommand.ExecuteScalar()
            Catch ex As Exception
                Throw New Exception()
            Finally
                Me._objCommand.Parameters.Clear()
                If state = ConnectionState.CloseOnExit Then
                    Me._objConnection.Close()
                End If
            End Try
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.ExecuteScalar")
        End Try
        Return objResult
    End Function

#End Region

#Region "ExecuteDataTable"

    Public Function ExecuteDataTable(ByVal query As String, ByVal operation As OperationType) As DataTable
        Return ExecuteDataTable(query, operation, CommandType.Text, ConnectionState.KeepOpen)
    End Function

    Public Function ExecuteDataTable(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType) As DataTable
        Return ExecuteDataTable(query, operation, command, ConnectionState.CloseOnExit)
    End Function

    Public Function ExecuteDataTable(ByVal query As String, ByVal operation As OperationType, ByVal state As ConnectionState) As DataTable
        Return ExecuteDataTable(query, operation, CommandType.Text, state)
    End Function

    Public Function ExecuteDataTable(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType, ByVal state As ConnectionState) As DataTable
        Dim objDataTable As New DataTable()
        Try
            Dim adapter As DbDataAdapter = Me._objFactory.CreateDataAdapter
            Me._objCommand.CommandText = query
            Me._objCommand.CommandType = command
            adapter.SelectCommand = Me._objCommand
            Try
                AuditTrail.LogData(query, operation)
                adapter.Fill(objDataTable)
            Catch ex As Exception
                Throw New Exception()
            Finally
                Me._objCommand.Parameters.Clear()
                If state = ConnectionState.CloseOnExit Then
                    If Me._objConnection.State = System.Data.ConnectionState.Open Then
                        Me._objConnection.Close()
                    End If
                End If
            End Try
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.ExecuteDataTable")
        End Try
        Return objDataTable
    End Function

#End Region

#Region "ExecuteDataSet"

    Public Function ExecuteDataSet(ByVal query As String, ByVal operation As OperationType) As DataSet
        Return ExecuteDataSet(query, operation, CommandType.Text, ConnectionState.KeepOpen)
    End Function

    Public Function ExecuteDataSet(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType) As DataSet
        Return ExecuteDataSet(query, operation, command, ConnectionState.CloseOnExit)
    End Function

    Public Function ExecuteDataSet(ByVal query As String, ByVal operation As OperationType, ByVal state As ConnectionState) As DataSet
        Return ExecuteDataSet(query, operation, CommandType.Text, state)
    End Function

    Public Function ExecuteDataSet(ByVal query As String, ByVal operation As OperationType, ByVal command As CommandType, ByVal state As ConnectionState) As DataSet
        Dim objDataSet As New DataSet()
        Try
            Dim adapter As DbDataAdapter = Me._objFactory.CreateDataAdapter
            Me._objCommand.CommandText = query
            Me._objCommand.CommandType = command
            adapter.SelectCommand = Me._objCommand
            Try
                AuditTrail.LogData(query, operation)
                adapter.Fill(objDataSet)
            Catch ex As Exception
                Throw New Exception()
            Finally
                Me._objCommand.Parameters.Clear()
                If state = ConnectionState.CloseOnExit Then
                    If Me._objConnection.State = System.Data.ConnectionState.Open Then
                        Me._objConnection.Close()
                    End If
                End If
            End Try
        Catch ex As Exception
            EventLogger.LogException(ex, "DAL.ExecuteDataSet")
        End Try
        Return objDataSet
    End Function

#End Region

End Class


