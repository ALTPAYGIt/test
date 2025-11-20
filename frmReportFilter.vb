Imports System
Imports System.Text
Imports System.Data
Imports System.IO

Public Class frmReportFilter

    Private _objBLLDigiArchive As New BLLDigiArchive()
    Private _objBLLForms As New BLLForms()

    Private Sub frmReportFilter_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.dtpFrom.Value = Now
            Me.dtpTo.Value = Now
            Me.cboForm.ValueMember = "FORM_ID"
            Me.cboForm.DisplayMember = "FORM_NAME"
            Me.cboForm.DataSource = Me._objBLLForms.GetAll()
            Me.cboForm.SelectedIndex = -1
            Me.cboForm.Focus()
        Catch
        End Try
    End Sub

    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click
        If Utility.GetSafeString(Me.cboForm.Text).Replace(" ", "") <> "" Then
            If Me.AccessibleDescription = "31" Then
                Me.SaveToCSVFile("ENTR", Me._objBLLDigiArchive.GetCSVData(Me.cboForm.Text.ToUpperInvariant().Replace(" ", ""), dtpFrom.Value.ToString("MM/dd/yyyy") + " 00:00:00", dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59:59"))
            ElseIf Me.AccessibleDescription = "32" Then
                Me.SaveToCSVFile("COMP", Me._objBLLDigiArchive.GetCSVDataX(Me.cboForm.Text.ToUpperInvariant().Replace(" ", ""), dtpFrom.Value.ToString("MM/dd/yyyy") + " 00:00:00", dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59:59"))
            Else
                MsgBox.Show("Invalid Source!", MsgBoxType.Error)
                Me.cboForm.Focus()
            End If
        Else
            MsgBox.Show("Select a form type!", MsgBoxType.Error)
            Me.cboForm.Focus()
        End If
    End Sub

    Private Sub SaveToCSVFile(ByVal type As String, ByVal data As DataTable)
        Try
            Dim objStreamWriter As New StreamWriter(type + "-" + dtpFrom.Value.ToString("MMddyyyy") + "-" + dtpTo.Value.ToString("MMddyyyy") + ".csv", False)
            For colCounter As Integer = 0 To data.Columns.Count - 1
                If data.Columns(colCounter).ColumnName <> "CREATED_ON" Then
                    objStreamWriter.Write("""" + data.Columns(colCounter).ColumnName.Replace("DATA", "").Replace("_", "") + """")
                    If colCounter < data.Columns.Count - 1 Then objStreamWriter.Write(",")
                End If
            Next
            objStreamWriter.WriteLine()
            For counter As Integer = 0 To data.Rows.Count - 1
                For colCounter As Integer = 0 To data.Columns.Count - 1
                    If data.Columns(colCounter).ColumnName <> "CREATED_ON" Then
                        objStreamWriter.Write("""" + Utility.GetSafeString(data.Rows(counter)(colCounter)) + """")
                        If colCounter < data.Columns.Count - 1 Then objStreamWriter.Write(",")
                    End If
                Next
                objStreamWriter.WriteLine()
            Next
            objStreamWriter.Flush()
            objStreamWriter.Close()
            MsgBox.Show("CSV File generated successfully!", MsgBoxType.Information)
            Me.Close()
        Catch ex As Exception
            MsgBox.Show("Error generating CSV File!", MsgBoxType.Error)
            EventLogger.LogException(ex, "frmReportFilter.SaveToCSVFile")
        End Try
    End Sub

End Class