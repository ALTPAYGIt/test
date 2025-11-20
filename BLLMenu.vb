Imports System
Imports System.Text
Imports System.Data

Public Class BLLMenu : Inherits BLLBase

    Private _parentItems As DataTable
    Private _childItems As DataTable

    Public Function GetParentItems(ByVal groupId As String) As DataView
        Me._parentItems = DAL.ExecuteDataTable("SELECT * FROM SEC_MODULE WHERE MODULE_PARENT_ID=0", OperationType.Other)
        Me._childItems = DAL.ExecuteDataTable("SELECT * FROM SEC_MODULE WHERE MODULE_PARENT_ID<>0 AND MODULE_ID IN (SELECT MODULE_ID FROM SEC_GROUP_RIGHTS WHERE GROUP_ID=" + groupId + ")", OperationType.Other)
        Return _parentItems.DefaultView
    End Function

    Public Function GetChildItems(ByVal moduleId As String) As DataView
        Dim currentChilds As DataTable = Me._childItems.Copy()
        currentChilds.DefaultView.RowFilter = "[MODULE_PARENT_ID] = " + moduleId
        Return currentChilds.DefaultView
    End Function

End Class
