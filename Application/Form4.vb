Imports System.Data.SqlClient

Public Class Form4
    Structure frametbl
        Dim id As Integer
        Dim Name As String
    End Structure
    Dim frtable As New List(Of frametbl)
    Private Function ResolveConnection(name As String, fallback As String) As String
        Dim configured As String = Nothing
        If TryGetConnectionString(name, configured) Then
            Return configured
        End If
        Return fallback
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim CONNECTION_STR_ = ResolveConnection("DataStoreConnection",
            "Data Source=localhost\SQLEXPRESS;Initial Catalog=DATASTORE;Integrated Security=True;Connect Timeout=30")
        Try
            OpenConnection(CONNECTION_STR_)

            Dim sqlquery As String = "SELECT COLUMN_NAME FROM DATASTORE.INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = N'MAINSTORE';"
            Dim data As SqlDataReader
            Dim adapter As New SqlDataAdapter
            Dim command As New SqlCommand
            command.CommandText = sqlquery
            command.Connection = connect
            adapter.SelectCommand = command
            data = command.ExecuteReader()
            While data.Read
                If data.HasRows = True Then
                    ListBox1.Items.Add(data(0).ToString())
                Else
                    MsgBox("No fields")
                End If
            End While

            CloseConnection()

        Catch ex As Exception
            MsgBox("Connection err: " & ex.Message)

        End Try
    End Sub



    Private connect As SqlConnection = Nothing
    Private Sub OpenConnection(connectionString As String)
        connect = New SqlConnection(connectionString)
        connect.Open()

    End Sub


    Private Sub CloseConnection()
        connect.Close()
    End Sub

    Private Sub InsertMAINSTORE(clid As String, clname As String, uptime As DateTime, now As DateTime, load As Long, temp As Long, fan As Long) 'color As String, make As String, petName As String

        ' Оператор SQL
        Dim Sql As String = String.Format("Insert Into MAINSTORE" & "(id_Client, name_Client, up_time, now_time, cpu_load, cpu_temp, cpu_fan) Values(@id_Client, @name_Client, @up_time, @now_time, @cpu_load, @cpu_temp, @cpu_fan )")

        Dim cmd As SqlCommand = New SqlCommand(Sql, Me.connect)

        ' Добавить параметры
        cmd.Parameters.AddWithValue("@id_Client", clid)
        cmd.Parameters.AddWithValue("@name_Client", clname)
        cmd.Parameters.AddWithValue("@up_time", uptime)
        cmd.Parameters.AddWithValue("@now_time", now)
        cmd.Parameters.AddWithValue("@cpu_load", load)
        cmd.Parameters.AddWithValue("@cpu_temp", temp)
        cmd.Parameters.AddWithValue("@cpu_fan", fan)

        cmd.ExecuteNonQuery()
    End Sub
    Private Sub InsertMAINSTORE_stop(clid As String, clname As String, uptime As DateTime, stoptime As DateTime, now As DateTime, load As Long, temp As Long, fan As Long) 'color As String, make As String, petName As String

        ' Оператор SQL
        Dim Sql As String = String.Format("Insert Into MAINSTORE" & "(id_Client, name_Client, up_time, off_time, now_time, cpu_load, cpu_temp, cpu_fan) Values(@id_Client, @name_Client, @up_time, @off_time, @now_time, @cpu_load, @cpu_temp, @cpu_fan )")

        Dim cmd As SqlCommand = New SqlCommand(Sql, Me.connect)

        ' Добавить параметры
        cmd.Parameters.AddWithValue("@id_Client", clid)
        cmd.Parameters.AddWithValue("@name_Client", clname)
        cmd.Parameters.AddWithValue("@up_time", uptime)
        cmd.Parameters.AddWithValue("@off_time", stoptime)
        cmd.Parameters.AddWithValue("@now_time", now)
        cmd.Parameters.AddWithValue("@cpu_load", load)
        cmd.Parameters.AddWithValue("@cpu_temp", temp)
        cmd.Parameters.AddWithValue("@cpu_fan", fan)

        cmd.ExecuteNonQuery()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim CONNECTION_STR_ = ResolveConnection("ErmilovConnection",
            "Data Source=localhost\SQLEXPRESS;Initial Catalog=ERMILOV;Integrated Security=True;Connect Timeout=30")
        Try
            OpenConnection(CONNECTION_STR_)

            Dim sqlquery As String = "SELECT id, Name From FRAMES;"
            Dim data As SqlDataReader
            Dim adapter As New SqlDataAdapter
            Dim command As New SqlCommand
            command.CommandText = sqlquery
            command.Connection = connect
            adapter.SelectCommand = command
            data = command.ExecuteReader()

            ListBox2.Items.Clear()
            frtable.Clear()
            While data.Read
                If data.HasRows = True Then
                    Dim fr As frametbl


                    ListBox2.Items.Add(data(1).ToString())
                    fr.id = CType(data(0), Integer)
                    fr.Name = data(1).ToString()
                    frtable.Add(fr)

                    '!!!
                Else
                    MsgBox("No fields")
                End If
            End While

            CloseConnection()

        Catch ex As Exception
            MsgBox("Connection err: " & ex.Message)

        End Try
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    '~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~END SQL
End Class
'SELECT TOP 1 * FROM MAINSTORE where(id_Client=111) ORDER BY now_time DESC 

'SELECT DISTINCT id_Client from MAINSTORE

'SELECT COLUMN_NAME 
'FROM DATASTORE.INFORMATION_SCHEMA.COLUMNS
'WHERE TABLE_NAME = N'MAINSTORE'