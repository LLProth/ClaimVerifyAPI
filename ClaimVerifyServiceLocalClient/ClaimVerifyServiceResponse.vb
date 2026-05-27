Option Explicit On
Option Strict On

Imports System.Runtime.Serialization
Imports System.Xml.Serialization

<XmlRoot("ClaimVerifyServiceResponse")>
Public Class ClaimVerifyServiceResponse

    Public Sub New()
    End Sub

    Public Property Status As String

    Public Property Exception As String

    Public Property RequestId As String

    <XmlArray("ClaimList")>
    <XmlArrayItem("Claim")>
    Public Property ClaimList As List(Of Claim)

End Class

Public Class Claim

    Public Property FirstName As String

    Public Property MiddleName As String

    Public Property LastName As String

    Public Property DateOfBirth As Date

    Public Property TypeOfInjury As String

    Public Property InjuryDate As DateTime

    Public Property EmployerName As String

    Public Property ClaimStatus As String

    Public Property PayStatus As String

End Class
