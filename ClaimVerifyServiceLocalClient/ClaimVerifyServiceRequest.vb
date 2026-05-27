Option Explicit On
Option Strict On

Imports System.Runtime.Serialization

Public Class ClaimVerifyServiceRequest

    Public Property RequestId As String

    Public Property UserName As String

    Public Property UserPw As String

    Public Property SSN As String

    Public Property DateOfBirth As DateTime

    Public Property FirstName As String

    Public Property LastName As String

End Class
