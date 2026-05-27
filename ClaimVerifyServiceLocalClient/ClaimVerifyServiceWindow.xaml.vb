Imports System.Configuration
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Security
Imports System.Runtime.Serialization
Imports System.Text
Imports System.Windows.Markup
Imports System.Xml
Imports System.Xml.Serialization

Class MainWindow

    Public Shared Function ValidateCert() As Boolean

        Return True

    End Function


    Private Sub submitButton_Click(ByVal sender As System.Object, ByVal e As System.Windows.RoutedEventArgs) Handles submitButton.Click

        Dim req As New CVS.ClaimVerifyServiceRequest()

        ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf ValidateCert)
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

        requestIdTextbox.Text = Guid.NewGuid().ToString()

        Try
            ' Fill the Request structure
            req.UserName = loginNameTextbox.Text
            req.UserPw = pwTextbox.Text
            If DateOfBirthTextbox.Text.Length > 0 Then
                req.DateOfBirth = DateOfBirthTextbox.Text
            End If
            req.FirstName = FirstNameTextbox.Text
            req.LastName = LastNameTextbox.Text
            req.SSN = ssnTextbox.Text
            req.RequestId = requestIdTextbox.Text
            ' Create XML from the Request structure
            Dim xml = Serialize(req)
            requestXmlTextbox.Text = xml

            ' Set up the http call
            Dim baseAddress As String = System.Configuration.ConfigurationManager.AppSettings("baseUrl")
            Dim http As HttpWebRequest = WebRequest.Create(New Uri(baseAddress))
            http.Accept = "application/xml"
            http.ContentType = "application/xml"
            http.Method = "POST"

            ' Add the XML data
            Dim Encoding = New ASCIIEncoding()
            Dim bytes As Byte() = Encoding.GetBytes(xml)
            Dim newStream As Stream = http.GetRequestStream()
            newStream.Write(bytes, 0, bytes.Length)
            newStream.Close()

            'Call the Web API
            Dim response = http.GetResponse()

            ' Read the response
            Dim Stream = response.GetResponseStream()
            Dim bytesRet(9000) As Byte
            Stream.Read(bytesRet, 0, 9000)
            'Clean up the response
            Dim respString = System.Text.Encoding.ASCII.GetString(bytesRet).Replace(vbNullChar, "").Trim()
            'Fill the response object with data from Web API
            Dim resp As ClaimVerifyServiceResponse = DeserializeXml(Of ClaimVerifyServiceResponse)(respString)

            'Report back to the user the information that was returned
            responseXmlTextbox.Text = respString
            statusTextbox.Text = resp.Status
            exceptionTextbox.Text = resp.Exception
            resultsGrid.DataContext = resp.ClaimList

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            MessageBox.Show(ex.StackTrace)

        End Try

    End Sub

    ''' <summary>
    ''' This function takes a filled-in data structure and creates an XML string from it
    ''' </summary>
    ''' <typeparam name="T"></typeparam>
    ''' <param name="obj"></param>
    ''' <returns>string</returns>
    Public Shared Function Serialize(Of T)(ByVal obj As T) As String

        Dim ser As New DataContractSerializer(GetType(T))

        Using backing As New System.IO.StringWriter()
            Using write As New System.Xml.XmlTextWriter(backing)
                ser.WriteObject(write, obj)
                Return backing.ToString()
            End Using

        End Using


    End Function

    ''' <summary>
    ''' This function takes an XML string and fills a object of the type T specified in the call.
    ''' </summary>
    ''' <param name="xmlString"></param> This is the XML with the data.
    ''' <returns>Object of type T</returns>
    Public Function DeserializeXml(Of T)(xmlString As String) As T
        ' Guard clause to handle empty inputs
        If String.IsNullOrWhiteSpace(xmlString) Then Return Nothing

        Try
            Dim serializer As New XmlSerializer(GetType(T))

            Using reader As New StringReader(xmlString)
                Using xmlReader As New NamespaceIgnoredXmlReader(reader)
                    ' Deserialize and cast directly to the target type
                    Return CType(serializer.Deserialize(xmlReader), T)
                End Using
            End Using

        Catch ex As Exception
            ' Handle or log parsing errors here
            Console.WriteLine($"Deserialization failed: {ex.Message}")
            Return Nothing
        End Try
    End Function
    Private Sub MainWindow_Loaded(ByVal sender As Object, ByVal e As System.Windows.RoutedEventArgs) Handles Me.Loaded
        ' "dhsuser1" And pw = "DhsVerify1@" 
        loginNameTextbox.Text = "dhsuser1"
        pwTextbox.Text = "DhsVerify1@"
        server.Content = System.Configuration.ConfigurationManager.AppSettings("baseUrl")
    End Sub
End Class
Public Class NamespaceIgnoredXmlReader
    Inherits XmlTextReader

    Public Sub New(reader As TextReader)
        MyBase.New(reader)
    End Sub

    ' Force the reader to treat all namespaces as empty strings
    Public Overrides ReadOnly Property NamespaceURI As String
        Get
            Return String.Empty
        End Get
    End Property
End Class