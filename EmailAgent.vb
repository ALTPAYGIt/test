Imports System
Imports System.Text
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Net.Mail

Public Class EmailAgent

    Private _mailMsg As MailMessage
    Private _smtpMail As SmtpClient
    Private _emailUsername As String = ""
    Private _emailPassword As String = ""
    Private _emailSmtpHost As String = ""
    Private _emailSubject As String = ""
    Private _fromAdress As String = ""
    Private _toAddress As String = ""
    Private _ccAddress As String = ""
    Private _bccAddress As String = ""

    Public Sub New(ByVal host As String, ByVal user As String, ByVal pass As String)
        Me._emailSmtpHost = host
        Me._emailUsername = user
        Me._emailPassword = pass
        Me._mailMsg = New MailMessage()
    End Sub

    Public Property Username() As String
        Get
            Return Me._emailUsername
        End Get
        Set(ByVal value As String)
            Me._emailUsername = value
        End Set
    End Property

    Public Property Password() As String
        Get
            Return Me._emailPassword
        End Get
        Set(ByVal value As String)
            Me._emailPassword = value
        End Set
    End Property

    Public Property Host() As String
        Get
            Return Me._emailSmtpHost
        End Get
        Set(ByVal value As String)
            Me._emailSmtpHost = value
        End Set
    End Property

    Public Property FromAddress() As String
        Get
            Return Me._fromAdress
        End Get
        Set(ByVal value As String)
            Me._fromAdress = value
        End Set
    End Property

    Public Property ToAddress() As String
        Get
            Return Me._toAddress
        End Get
        Set(ByVal value As String)
            Me._toAddress = value
        End Set
    End Property

    Public Property CCAddress() As String
        Get
            Return Me._ccAddress
        End Get
        Set(ByVal value As String)
            Me._ccAddress = value
        End Set
    End Property

    Public Property BCCAddress() As String
        Get
            Return Me._bccAddress
        End Get
        Set(ByVal value As String)
            Me._bccAddress = value
        End Set
    End Property

    Public Property Subject() As String
        Get
            Return Me._emailSubject
        End Get
        Set(ByVal value As String)
            Me._emailSubject = value
        End Set
    End Property

    Public Sub SendEmail(ByVal mailPriority As MailPriority, ByVal msgBody As String, ByVal isBodyHtml As Boolean)
        Try
            Me._mailMsg.From = New MailAddress(Me._fromAdress)
            Dim tmpToAddress() As String
            tmpToAddress = Me._toAddress.ToString().Split(CChar(";"))
            For counter As Integer = 0 To tmpToAddress.Length - 1
                Me._mailMsg.To.Add(New MailAddress(tmpToAddress(counter).ToString()))
            Next
            If Me._ccAddress <> "" Then
                Dim tmpCCAddress() As String
                tmpCCAddress = Me._ccAddress.ToString().Split(CChar(";"))
                For counter As Integer = 0 To tmpCCAddress.Length - 1
                    Me._mailMsg.CC.Add(New MailAddress(tmpCCAddress(counter).ToString()))
                Next
            End If
            If Me._bccAddress <> "" Then
                Dim tmpBCCAddress() As String
                tmpBCCAddress = Me._bccAddress.ToString().Split(CChar(";"))
                For counter As Integer = 0 To tmpBCCAddress.Length - 1
                    Me._mailMsg.Bcc.Add(New MailAddress(tmpBCCAddress(counter).ToString()))
                Next
            End If
            Me._mailMsg.Subject = Me._emailSubject
            Me._mailMsg.Body = msgBody
            Me._mailMsg.Priority = mailPriority
            Me._mailMsg.IsBodyHtml = isBodyHtml
            Me._smtpMail = New SmtpClient()
            Me._smtpMail.Host = Me._emailSmtpHost
            Me._smtpMail.Credentials = New System.Net.NetworkCredential(Me._emailUsername, Me._emailPassword)
            Me._smtpMail.Send(Me._mailMsg)
        Catch ex As Exception
            EventLogger.LogException(ex, "Email.SendEmail")
        Finally
            Me._mailMsg = Nothing
            Me._smtpMail = Nothing
            Me._fromAdress = ""
            Me._toAddress = ""
            Me._ccAddress = ""
            Me._bccAddress = ""
        End Try

    End Sub

End Class
