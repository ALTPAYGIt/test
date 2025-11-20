Public Class UserInformation
    Public Shared UserId As Integer = 0
    Public Shared UserName As String = ""
    Public Shared UserEmail As String = ""
    Public Shared UserFullName As String = ""
    Public Shared GroupId As Integer = 0
    Public Shared GroupName As String = ""
End Class

Public Class AuditFields
    Public Shared CreatedOn As String = "CREATED_ON"
    Public Shared CreatedBy As String = "CREATED_BY"
    Public Shared UpdatedOn As String = "UPDATED_ON"
    Public Shared UpdatedBy As String = "UPDATED_BY"
    Public Shared GetDate As String = "GetDate()"
End Class

Public Class AppConstants
    Public Shared AppName As String = "DigiArchive"
    Public Shared Seperator As String = "|"
    Public Shared AddMode As String = "Form Mode: Adding..."
    Public Shared EditMode As String = "Form Mode: Editing..."
    Public Shared LoginFileName As String = "LoginInfo.inf"
    Public Shared ImageBasePath As String = "..\..\Images\"
    Public Shared LineBreak As String = vbCrLf + vbCrLf
    Public Shared DefaultPad As String = "       "
    Public Shared TinyPad As String = "   "
    Public Shared NewImage As Image = Nothing
    Public Shared MasterImage As Image = Nothing
End Class

Public Class AppCache
    Public Shared StatusValues As DataTable
End Class

Public Enum MsgBoxType
    [Information] = 1
    [Error] = 2
    [Exception] = 3
    [Warning] = 4
End Enum

Public Enum OperationType
    [Select] = 1
    [Insert] = 2
    [Update] = 3
    [Delete] = 4
    [Other] = 9
End Enum

