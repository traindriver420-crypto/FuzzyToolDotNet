Imports System.Configuration

Public Module ConnectionHelper

    Public Function GetConnectionString(name As String) As String
        Dim settings = ConfigurationManager.ConnectionStrings(name)
        If settings IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(settings.ConnectionString) Then
            Return settings.ConnectionString
        End If

        Throw New ConfigurationErrorsException("Строка подключения """ & name & """ не найдена в App.config.")
    End Function

    Public Function TryGetConnectionString(name As String, ByRef connectionString As String) As Boolean
        Dim settings = ConfigurationManager.ConnectionStrings(name)
        If settings Is Nothing OrElse String.IsNullOrWhiteSpace(settings.ConnectionString) Then
            connectionString = Nothing
            Return False
        End If

        connectionString = settings.ConnectionString
        Return True
    End Function

End Module
