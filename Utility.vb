Imports System
Imports System.Text
Imports System.Data
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Reflection
Imports System.Threading
Imports System.Globalization

Public Class Utility

    Public Shared Function GetSafeString(ByVal currentItem As Object) As String
        Try
            If currentItem Is Nothing Then Throw New Exception
            Return CStr(currentItem)
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Shared Function GetSafeInteger(ByVal currentItem As Object) As Integer
        Try
            If currentItem Is Nothing Then Throw New Exception
            Return CInt(currentItem)
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Shared Function GetSafeDouble(ByVal currentItem As Object) As Double
        Try
            If currentItem Is Nothing Then Throw New Exception
            Return CDbl(currentItem)
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Shared Function GetSafeBoolean(ByVal currentItem As Object) As Boolean
        Try
            If currentItem Is Nothing Then Throw New Exception
            Return CBool(currentItem)
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Shared Function GetSafeDBNull(ByVal currentItem As Object) As String
        If currentItem Is Nothing Then Return "NULL"
        If currentItem Is DBNull.Value Then Return "NULL"
        Return currentItem.ToString()
    End Function

    Public Shared Function SetSafeDBNull(ByVal currentItem As Object) As Object
        If currentItem Is Nothing Then Return DBNull.Value
        If currentItem Is "" Then Return DBNull.Value
        Return currentItem.ToString
    End Function

    Public Shared Function ConvertBlankToDBNull(ByVal query As String) As String
        Return query.Replace("''", " NULL ")
    End Function

    Public Shared Function GetDateTimeFormat() As String
        Dim currentCulture As CultureInfo = Thread.CurrentThread.CurrentUICulture
        Dim currentFormat As String = currentCulture.DateTimeFormat.ShortDatePattern
        Dim timeSep As String = currentCulture.DateTimeFormat.TimeSeparator
        currentFormat = currentFormat + " HH" + timeSep + "mm" + timeSep + "ss"
        Return currentFormat
    End Function

    Public Shared Function GetDateFormat() As String
        Dim currentCulture As CultureInfo = Thread.CurrentThread.CurrentUICulture
        Dim currentFormat As String = currentCulture.DateTimeFormat.ShortDatePattern
        Return currentFormat
    End Function

    Public Shared Function GetCurrentDate() As String
        Dim currentFormat As String = GetDateTimeFormat()
        Return Now.ToString(currentFormat)
    End Function

    Public Shared Function DateFromString(ByVal currentValue As String) As String
        Dim currentDate As Date = Date.Parse(currentValue, Thread.CurrentThread.CurrentUICulture)
        Return currentDate.ToString("MM\/dd\/yyyy")
    End Function

    Public Shared Function DateTimeFromString(ByVal currentValue As String) As String
        Dim currentDate As Date = Date.Parse(currentValue, Thread.CurrentThread.CurrentUICulture)
        Return currentDate.ToString("MM\/dd\/yyyy HH:mm:ss")
    End Function

    Public Shared Function DateToString(ByVal currentValue As String) As String
        Dim currentDate As Date = Date.Parse(currentValue)
        Return currentDate.ToString(Thread.CurrentThread.CurrentUICulture)
    End Function

    Public Shared Function GetControlByName(ByVal controlName As String) As Control
        Try
            Dim refferedAssembly As Assembly = Assembly.Load(controlName.Substring(0, controlName.LastIndexOf("."c)))
            Dim objectHandle As Runtime.Remoting.ObjectHandle = Activator.CreateInstanceFrom(refferedAssembly.CodeBase, controlName)
            Return CType(objectHandle.Unwrap, Control)
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Shared Function GetExternalImage(ByVal imageName As String) As Image
        Try
            Return Image.FromFile(AppConstants.ImageBasePath + imageName)
        Catch
            Return Nothing
        End Try
    End Function

    Public Shared Function GetEmbeddedImage(ByVal imageName As String) As Image
        Try
            Return Image.FromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream(imageName))
        Catch
            Return Nothing
        End Try
    End Function

    Public Shared Function CreateFont(ByVal fontParts As String) As Font
        Dim resultFont As New Font("Tahoma", 10)
        Try
            Dim currentParts() As String = fontParts.Split(","c)
            If currentParts.Length = 1 Then
                resultFont = New Font(currentParts(0), 10, FontStyle.Regular)
            ElseIf currentParts.Length = 2 Then
                resultFont = New Font(currentParts(0), CType(currentParts(1), Integer), FontStyle.Regular)
            ElseIf currentParts.Length = 3 Then
                resultFont = New Font(currentParts(0), CType(currentParts(1), Integer), CType(currentParts(2), FontStyle))
            End If
            Return resultFont
        Catch
            Return resultFont
        End Try
    End Function

    Public Shared Function GetListBoxValue(ByVal currentControl As Control) As String
        Try
            If CType(currentControl, ListControl).SelectedIndex < 0 Then Throw New Exception
            If CType(currentControl, ListControl).DataSource.GetType().Name = "DataTable" Then
                Return Convert.ToString(CType(CType(currentControl, ListControl).DataSource, DataTable).Rows(CType(currentControl, ListControl).SelectedIndex)(CType(currentControl, ListControl).ValueMember))
            Else
                Return currentControl.Text
            End If
        Catch
            Return "0"
        End Try
    End Function

    Public Shared Sub FillListBox(ByRef currentControl As ListBox, ByVal currentData As DataTable, ByVal valueMember As String, ByVal displayMember As String)
        Try
            currentControl.Items.Clear()
            For counter As Integer = 0 To currentData.Rows.Count - 1
                If valueMember = displayMember Then
                    currentControl.Items.Add(Utility.GetSafeString(currentData.Rows(counter)(valueMember)))
                Else
                    currentControl.Items.Add(Utility.GetSafeString(currentData.Rows(counter)(valueMember)) + " - " + Utility.GetSafeString(currentData.Rows(counter)(displayMember)))
                End If
            Next
        Catch
        End Try
    End Sub

    Public Shared Function CryptText(ByVal text As String) As String
        Dim temp As String = ""
        For counter As Integer = 1 To Len(text)
            If Asc(Mid$(text, counter, 1)) < 128 Then
                temp = CType(Asc(Mid$(text, counter, 1)) + 128, String)
            ElseIf Asc(Mid$(text, counter, 1)) > 128 Then
                temp = CType(Asc(Mid$(text, counter, 1)) - 128, String)
            End If
            Mid$(text, counter, 1) = Chr(CType(temp, Integer))
        Next
        Return text
    End Function

    Public Shared Function GetStreamFromImage(ByVal currentImage As Image) As Byte()
        Try
            Dim currentStream As New MemoryStream()
            currentImage.Save(currentStream, Imaging.ImageFormat.Gif)
            Return currentStream.ToArray()
        Catch
            Return Nothing
        End Try
    End Function

    Public Shared Function GetImageFromStream(ByVal currentBytes As Byte()) As Image
        Try
            Dim currentStream As New IO.MemoryStream()
            currentStream.Write(currentBytes, 0, currentBytes.Length)
            Return Image.FromStream(currentStream, True)
        Catch
            Return Nothing
        End Try
    End Function

End Class
