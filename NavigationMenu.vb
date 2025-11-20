Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Threading
Imports System.Reflection

Public Class NavigationMenu

    Public ParentForm As Form

    Public Sub New()
        Me.ParentForm = Nothing
    End Sub

    Public Sub CreateMenu(ByVal containerControl As Control, ByVal mainMenu As MenuCollection, ByVal clickHandler As EventHandler)
        Try
            Dim mainMenuStrip As New MenuStrip()
            Me.ExtendMenuStrip(mainMenuStrip)
            Me.AppendStartItems(mainMenuStrip, clickHandler)
            For Each curMenu As MenuElement In mainMenu.MenuElements
                Dim curMenuItem As New ToolStripMenuItem()
                curMenuItem.Text = curMenu.Text
                curMenuItem.Name = curMenu.Name
                curMenuItem.Image = curMenu.Icon
                curMenuItem.Visible = True
                Me.CreateSubMenu(curMenuItem, curMenu.Menus, clickHandler)
                mainMenuStrip.Items.Add(curMenuItem)
            Next curMenu

            Dim lineLabel As New Label()
            lineLabel.BorderStyle = BorderStyle.FixedSingle
            lineLabel.Dock = DockStyle.Bottom
            lineLabel.Height = 1
            lineLabel.Name = "lineLabelC"
            containerControl.Controls.Add(mainMenuStrip)
            containerControl.Controls.Add(lineLabel)
        Catch ex As Exception
            EventLogger.LogException(ex, "NavigationMenu.CreateMenu")
        End Try
    End Sub

    Private Sub CreateSubMenu(ByVal parentMenu As ToolStripMenuItem, ByVal childMenu As MenuCollection, ByVal clickHandler As EventHandler)
        Try
            If childMenu.MenuElements.Count = 0 Then Exit Sub
            For Each curChild As MenuElement In childMenu.MenuElements
                Dim childItem As New ToolStripMenuItem()
                childItem.Text = curChild.Text
                childItem.Name = curChild.Name
                childItem.Image = curChild.Icon
                childItem.Tag = curChild.ControlName
                AddHandler childItem.Click, clickHandler
                parentMenu.DropDownItems.Add(childItem)
            Next
        Catch ex As Exception
            EventLogger.LogException(ex, "NavigationMenu.CreateSubMenu")
        End Try
    End Sub

    Private Sub ExtendMenuStrip(ByRef mainMenuStrip As MenuStrip)
        mainMenuStrip.BackColor = SystemColors.Control
        mainMenuStrip.Dock = DockStyle.Fill
        mainMenuStrip.Font = Utility.CreateFont("tahoma,8")
        mainMenuStrip.LayoutStyle = ToolStripLayoutStyle.Flow
        mainMenuStrip.Location = New System.Drawing.Point(189, 130)
        mainMenuStrip.Name = "mainMenuStrip"
        mainMenuStrip.RenderMode = ToolStripRenderMode.Professional
    End Sub

    Private Sub AppendStartItems(ByRef mainMenuStrip As MenuStrip, ByVal clickHandler As EventHandler)

        Dim applicationImage As Image = Utility.GetExternalImage("Application.gif")
        
        Dim curMenuItem As ToolStripMenuItem
        Dim curChildItem As ToolStripMenuItem

        curMenuItem = New ToolStripMenuItem()
        curMenuItem.Text = "Application"
        curMenuItem.Name = "mnuApplication"
        curMenuItem.Image = applicationImage
        mainMenuStrip.Items.Add(curMenuItem)

        curChildItem = New ToolStripMenuItem()
        curChildItem.Text = "About DigiArchive"
        curChildItem.Name = "mnuAbout"
        curChildItem.Image = applicationImage
        AddHandler curChildItem.Click, clickHandler
        curMenuItem.DropDownItems.Add(curChildItem)

        curChildItem = New ToolStripMenuItem()
        curChildItem.Text = "Change Password"
        curChildItem.Name = "mnuPassword"
        curChildItem.Image = applicationImage
        AddHandler curChildItem.Click, clickHandler
        curMenuItem.DropDownItems.Add(curChildItem)

        curChildItem = New ToolStripMenuItem()
        curChildItem.Text = "Exit Application"
        curChildItem.Name = "mnuExit"
        curChildItem.Image = applicationImage
        AddHandler curChildItem.Click, clickHandler
        curMenuItem.DropDownItems.Add(curChildItem)

    End Sub

End Class
