Imports System.Windows.Forms

Public Class Dialog2
    Dim dt As New DataTable ' — создание объекта таблица данных
    Dim ds As New DataSet ' — создание объекта набор данных
    Dim LL As LVarBase
    Dim Rules As List(Of String)
    Public Sub setVars(ByRef LVariables As LVarBase)
        TextBox1.Text = ""
        TextBox2.Text = ""
        LL = LVariables
        ListBox1.Items.Clear()
        For Each x As Lvar In LL
            If x.Antecedent = True Then
                ListBox1.Items.Add(x.Name)
            End If
        Next

        ListBox3.Items.Clear()
        For Each x As Lvar In LL
            If x.Antecedent = False Then
                ListBox3.Items.Add(x.Name)
            End If
        Next
    End Sub
    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub Dialog2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Связывание DataTable с DataGridView
        DataGridView1.DataSource = dt
        ' Добавить объект dt в DataSet:
        ds.Tables.Clear()
        ds.Tables.Add(dt)
        If Rules Is Nothing Then Rules = New List(Of String)
        RefreshRules()
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
    End Sub

    Public Function GetRules() As List(Of String)
        If Rules Is Nothing Then Return New List(Of String)
        Return New List(Of String)(Rules)
    End Function

    Public Sub SetRules(items As IEnumerable(Of String))
        Rules = New List(Of String)
        If items IsNot Nothing Then
            For Each item In items
                If Not String.IsNullOrWhiteSpace(item) Then Rules.Add(item)
            Next
        End If
        RefreshRules()
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        ListBox2.Items.Clear()
        If LL.Count > 0 And ListBox1.SelectedIndex > -1 Then
            Dim ind As Integer = LL.IndexByName(ListBox1.Items(ListBox1.SelectedIndex))
            If ind > -1 Then
                For Each T As LTerm In LL.Item(ind)
                    ListBox2.Items.Add(T.Name)
                Next
            End If
        End If
    End Sub

    Private Sub ListBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox3.SelectedIndexChanged
        ListBox4.Items.Clear()
        If LL.Count > 0 And ListBox3.SelectedIndex > -1 Then
            Dim ind As Integer = LL.IndexByName(ListBox3.Items(ListBox3.SelectedIndex))
            If ind > -1 Then
                For Each T As LTerm In LL.Item(ind)
                    ListBox4.Items.Add(T.Name)
                Next
            End If
        End If
    End Sub

    Private Sub ListBox2_DoubleClick(sender As Object, e As EventArgs) Handles ListBox2.DoubleClick
        If LL.Count > 0 And ListBox1.SelectedIndex > -1 And ListBox2.SelectedIndex > -1 Then
            Dim ind As Integer = LL.IndexByName(ListBox1.Items(ListBox1.SelectedIndex))
            If ind > -1 And LL.Item(ind).Count > 0 Then
                If TextBox1.Text = "" Then
                    TextBox1.Text = LL.Item(ind).Name & "." & LL.Item(ind).Item(ListBox2.SelectedIndex).Name
                ElseIf (RadioButton1.Checked) Then
                    TextBox1.Text = TextBox1.Text & " and " & LL.Item(ind).Name & "." & LL.Item(ind).Item(ListBox2.SelectedIndex).Name
                ElseIf (RadioButton2.Checked) Then
                    TextBox1.Text = TextBox1.Text & " or " & LL.Item(ind).Name & "." & LL.Item(ind).Item(ListBox2.SelectedIndex).Name
                End If
            End If
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TextBox1.Text = ""
    End Sub

    Private Sub ListBox4_DoubleClick(sender As Object, e As EventArgs) Handles ListBox4.DoubleClick
        If LL.Count > 0 And ListBox3.SelectedIndex > -1 And ListBox3.SelectedIndex > -1 Then
            Dim ind As Integer = LL.IndexByName(ListBox3.Items(ListBox3.SelectedIndex))
            If ind > -1 And LL.Item(ind).Count > 0 Then
                TextBox2.Text = LL.Item(ind).Name & "." & LL.Item(ind).Item(ListBox4.SelectedIndex).Name

            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox2.Text = ""
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text <> "" And TextBox2.Text <> "" Then
            Rules.Add(TextBox1.Text & " then " & TextBox2.Text)
            RefreshRules()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If Rules Is Nothing OrElse Rules.Count = 0 OrElse DataGridView1.CurrentRow Is Nothing Then
            MsgBox("Выберите правило в списке.")
            Exit Sub
        End If

        Dim index = DataGridView1.CurrentRow.Index
        If index < 0 OrElse index >= Rules.Count Then Exit Sub
        Rules.RemoveAt(index)
        RefreshRules()
    End Sub

    Private Sub RefreshRules()
        dt.Clear()
        If dt.Columns.Count = 0 Then
            dt.Columns.Add("Индекс")
            dt.Columns.Add("Правило")
            dt.TableName = "Rules"
        End If

        Dim i As Integer = 0
        For Each rule As String In Rules
            dt.Rows.Add(i.ToString(), rule)
            i += 1
        Next
    End Sub


End Class
