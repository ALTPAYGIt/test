Imports System
Imports System.Text

Public Class EventLogger

    Public Shared Sub LogException(ByVal ex As Exception, ByVal source As String)
        EventLogger.LogError("Exception" + AppConstants.LineBreak + ex.Message + AppConstants.LineBreak + ex.StackTrace, source)
    End Sub

    Public Shared Sub LogError(ByVal message As String, ByVal source As String)
        If source = "" Then source = AppConstants.AppName + ".Unknown"
        If EventLog.SourceExists(source) = False Then EventLog.CreateEventSource(source, AppConstants.AppName)
        Dim objEventLog As New EventLog()
        objEventLog.Source = source
        objEventLog.WriteEntry(message, EventLogEntryType.Error)
    End Sub

End Class
