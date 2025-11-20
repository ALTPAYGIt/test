Imports System
Imports System.Drawing
Imports System.Text
Imports System.Windows.Forms
Imports System.Threading
Imports System.Reflection

Public Class frmMain

    Public LoginForm As Form = Nothing

    Private _objBLLMenu As BLLMenu = Nothing
    Private _menuCounter As Integer = 0
    Private _mainMenu As MenuCollection


    Public Sub New()
        Me.InitializeComponent()
        Me._objBLLMenu = New BLLMenu()
        Me._mainMenu = Me.GenerateMenus()
        AppConstants.NewImage = Utility.GetExternalImage("New.gif")
        AppConstants.MasterImage = Utility.GetExternalImage("Master.gif")
    End Sub

    Private Function GenerateMenus() As MenuCollection
        Dim mainMenu As New MenuCollection("mainMenu")
        Try
            Dim parentItems As DataView = Me._objBLLMenu.GetParentItems(CStr(UserInformation.GroupId))
            For parentCounter As Integer = 0 To parentItems.Count - 1
                Dim moduleId As String = Utility.GetSafeString(parentItems(parentCounter)("MODULE_ID"))
                Dim moduleName As String = Utility.GetSafeString(parentItems(parentCounter)("MODULE_NAME"))
                Dim menuElement As New MenuElement(moduleId)
                menuElement.Text = moduleName
                menuElement.Icon = Utility.GetExternalImage(moduleName + ".gif")
                mainMenu.MenuElements.Add(menuElement)
                Dim childMenu As MenuCollection = mainMenu.MenuElements(parentCounter).Menus
                Me.GenerateSubMenus(moduleId, moduleName, childMenu)
            Next
            Return mainMenu
        Catch ex As Exception
            EventLogger.LogException(ex, "frmMain.GenerateMenus")
            Return mainMenu
        End Try
    End Function

    Private Sub GenerateSubMenus(ByVal moduleId As String, ByVal moduleName As String, ByVal childMenu As MenuCollection)
        Try
            Dim childItems As DataView = Me._objBLLMenu.GetChildItems(moduleId)
            For childCounter As Integer = 0 To childItems.Count - 1
                Dim transId As String = Utility.GetSafeString(childItems(childCounter)("MODULE_ID"))
                Dim transName As String = Utility.GetSafeString(childItems(childCounter)("MODULE_NAME"))
                Dim transControl As String = Utility.GetSafeString(childItems(childCounter)("MODULE_CONTROL_NAME"))
                Dim childElement As New MenuElement(transId)
                childElement.Text = transName
                childElement.Icon = Utility.GetExternalImage(moduleName + ".gif")
                childElement.ControlName = transControl
                childMenu.MenuElements.Add(childElement)
            Next
        Catch ex As Exception
            EventLogger.LogException(ex, "frmMain.GenerateSubMenus")
        End Try
    End Sub

    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            imgBackground.Image = Utility.GetExternalImage("Back.jpg")
            lblUserInfo.Image = Utility.GetExternalImage("User.gif")
            Me.tmrDateTime_Tick(Me, Nothing)
            Dim navigationMenu As New NavigationMenu()
            navigationMenu.ParentForm = Me
            navigationMenu.CreateMenu(Me.pnlMenu, Me._mainMenu, New EventHandler(AddressOf Me.frmMain_MenuItemClicked))
            lblApplication.Text = "Loaded successfully! Ready to use..."
        Catch ex As Exception
            lblApplication.Text = "Exception: " + ex.Message
            EventLogger.LogException(ex, "frmMain.frmMain_Load")
        End Try
    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As System.Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            Dim currentAction As DialogResult = MsgBox.Show("Are you sure you want to Exit DigiArchive?", MsgBoxType.Warning, MessageBoxButtons.YesNo)
            If currentAction = Windows.Forms.DialogResult.Yes Then
                e.Cancel = False
                Me.LoginForm.Close()
            Else
                e.Cancel = True
            End If
            Exit Sub
        Catch ex As Exception
            EventLogger.LogException(ex, "frmMain.frmMain_FormClosing")
            Application.Exit()
        End Try
    End Sub

    Private Sub frmMain_MenuItemClicked(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim currentItem As ToolStripMenuItem = CType(sender, ToolStripMenuItem)
            Select Case currentItem.Name
                Case "mnuAbout"
                    MessageBox.Show("Change Password")
                Case "mnuAbout"
                    MessageBox.Show("DigiArchive (C) 2009")
                Case "mnuExit"
                    Me.Close()
                Case Else
                    Dim formName As String = CStr(currentItem.Tag)
                    Dim refferedAssembly As Assembly = Assembly.Load(AppConstants.AppName)
                    Dim objectHandle As Runtime.Remoting.ObjectHandle = Activator.CreateInstanceFrom(refferedAssembly.CodeBase, AppConstants.AppName + "." + formName)
                    Dim currentForm As Form = CType(objectHandle.Unwrap, Form)
                    currentForm.AccessibleDescription = currentItem.Name
                    currentForm.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedSingle
                    currentForm.MaximizeBox = False
                    currentForm.StartPosition = FormStartPosition.CenterScreen
                    currentForm.Text = currentItem.Text
                    lblApplication.Text = currentItem.Text
                    currentForm.ShowDialog()
                    lblApplication.Text = "DigiArchive is ready!"
            End Select
        Catch ex As Exception
            EventLogger.LogException(ex, "frmMain.MenuItemClicked")
        End Try
    End Sub

    Private Sub tmrDateTime_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrDateTime.Tick
        lblUserInfo.Text = " Welcome " + CStr(IIf(UserInformation.UserFullName.Trim() = "", "System Administrator", UserInformation.UserFullName.Trim())) + " [" + Now.ToString("MMM dd, yyyy HH:mm") + "]"
    End Sub

End Class
