Imports System
Imports System.Text
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmMaster

    Private _objBLLBase As New BLLBase()

    Private _query As String = ""
    Private _table As String = ""
    Private _idCol As String = ""
    Private _cols() As String = Nothing
    Private _captions() As String = Nothing
    Private _colCount As Integer = 0

    Private _data As DataTable = Nothing
    Private _result As Integer = 0

    Public ReadOnly Property Result() As Integer
        Get
            Return Me._result
        End Get
    End Property

    Public Sub New(ByVal query As String, ByVal table As String, ByVal idCol As String, ByVal cols() As String, ByVal captions() As String)
        InitializeComponent()
        Me._query = query
        Me._table = table
        Me._idCol = idCol
        Me._cols = cols
        Me._captions = captions
        Me._colCount = Me._cols.Length
    End Sub

    Private Sub frmMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me._data = Me._objBLLBase.GetMaster(Me._query)
            Me.grdMaster.AutoGenerateColumns = True
            Me.grdMaster.DataSource = Me._data
            For counter As Integer = 0 To Me.grdMaster.ColumnCount - 1
                Dim index As Integer = Array.IndexOf(Me._cols, Me.grdMaster.Columns(counter).Name)
                If index < 0 Then
                    Me.grdMaster.Columns(counter).Visible = False
                Else
                    Me.grdMaster.Columns(counter).HeaderText = Me._captions(index)
                End If
            Next
            Me.grdMaster.AutoResizeColumns()
        Catch ex As Exception
            EventLogger.LogException(ex, "frmMaster.frmMaster_Load")
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me._result = 0
        Me.Close()
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        Try
            If grdMaster.SelectedRows(0).Index > -1 Then
                Me._result = Utility.GetSafeInteger(grdMaster.SelectedRows(0).Cells(_idCol).Value)
                Me.Close()
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmMaster.btnEdit_Click")
        End Try
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            If grdMaster.SelectedRows(0).Index > -1 Then
                Dim currentAction As DialogResult = MsgBox.Show("Are you sure you want to delete this record?", MsgBoxType.Warning, MessageBoxButtons.YesNo)
                If currentAction = Windows.Forms.DialogResult.Yes Then
                    If Me._objBLLBase.Delete(Me._table, Me._idCol, Utility.GetSafeInteger(grdMaster.SelectedRows(0).Cells(_idCol).Value)) > 0 Then
                        MsgBox.Show("Record deleted successfully!", MsgBoxType.Information)
                        Me._result = -1
                        Me.frmMaster_Load(Me, e)
                    Else
                        MsgBox.Show("Error deleting record!", MsgBoxType.Error)
                    End If
                End If
            End If
        Catch ex As Exception
            EventLogger.LogException(ex, "frmMaster.btnDelete_Click")
        End Try
    End Sub

    Private Sub grdMaster_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdMaster.CellDoubleClick
        Try
            Me.btnEdit_Click(Me, Nothing)
        Catch
        End Try
    End Sub

    Private Sub grdMaster_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdMaster.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Me.btnEdit_Click(Me, Nothing)
            ElseIf e.KeyCode = Keys.Delete Then
                Me.btnDelete_Click(Me, Nothing)
            End If
        Catch
        End Try

    End Sub

End Class