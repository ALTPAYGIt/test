Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Collections.Generic


Public Class MenuCollection

    Public Const Tail As Integer = -1

    Private _name As String
     Private _list As List(Of MenuElement)

    Public Sub New(ByVal name As String)
        Me._name = name
        Me._list = New List(Of MenuElement)()
    End Sub

    Public Property Name() As String
        Get
            Return Me._name
        End Get
        Set(ByVal value As String)
            Me._name = value
        End Set
    End Property

    Public ReadOnly Property MenuElements() As List(Of MenuElement)
        Get
            Return Me._list
        End Get
    End Property

    Public Function GetIndex(ByVal name As String) As Integer
        Dim retVal As Integer = MenuCollection.Tail
        name = name.ToLowerInvariant()
        For idx As Integer = 0 To Me._list.Count - 1
            If name.CompareTo(Me._list(idx).Name) = 0 Then
                retVal = idx
                Exit For
            End If
        Next idx
        Return retVal
    End Function

    Public Sub Add(ByVal value As MenuElement)
        Dim index As Integer = Me.GetIndex(value.Name)
        If index = MenuCollection.Tail Then
            Me._list.Add(value)
        Else
            Me._list(index) = value
        End If

    End Sub

    Public Function GetByIndex(ByVal index As Integer) As MenuElement
        If index < Me._list.Count Then
            Return Me._list(index)
        Else
            Return Nothing
        End If
    End Function

    Public Function GetByName(ByVal name As String) As MenuElement
        Dim index As Integer = Me.GetIndex(name)
        If index <> MenuCollection.Tail Then
            Return Me._list(index)
        Else
            Return Nothing
        End If
    End Function

    Public Sub Remove(ByVal value As MenuElement)
        Dim index As Integer = Me.GetIndex(value.Name)
        If index <> MenuCollection.Tail Then
            Me._list.RemoveAt(index)
        End If
    End Sub

    Public Function RemoveAtIndex(ByVal index As Integer) As MenuElement
        Dim retVal As MenuElement = Nothing
        If index < Me._list.Count Then
            retVal = Me._list(index)
            Me._list.RemoveAt(index)
        End If
        Return retVal
    End Function

End Class