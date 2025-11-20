Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

Public Class MenuElement

    Private _name As String
    Private _index As Integer
    Private _text As String
    Private _icon As Image
    Private _controlName As String
    Private _menus As MenuCollection

    Public Sub New(ByVal name As String)
        Me._name = name
    End Sub

    Public Property Name() As String
        Get
            Return Me._name
        End Get
        Set(ByVal value As String)
            Me._name = value
        End Set
    End Property

    Public Property Text() As String
        Get
            Return Me._text
        End Get
        Set(ByVal value As String)
            Me._text = value
        End Set
    End Property

    Public Property Index() As Integer
        Get
            Return Me._index
        End Get
        Set(ByVal value As Integer)
            Me._index = value
        End Set
    End Property

    Public Property Icon() As Image
        Get
            Return Me._icon
        End Get
        Set(ByVal value As Image)
            Me._icon = value
        End Set
    End Property

    Public Property ControlName() As String
        Get
            Return Me._controlName
        End Get
        Set(ByVal value As String)
            Me._controlName = value
        End Set
    End Property

    Public ReadOnly Property Menus() As MenuCollection
        Get
            If Me._menus Is Nothing Then
                Me._menus = New MenuCollection(Me._name)
            End If
            Return Me._menus
        End Get
    End Property

End Class
