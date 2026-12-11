Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FUZZYDataSet.Elems' table. You can move, or remove it, as needed.
        Me.ElemsTableAdapter.Fill(Me.FUZZYDataSet.Elems)
        'TODO: This line of code loads data into the 'FUZZYDataSet.Terms' table. You can move, or remove it, as needed.
        Me.TermsTableAdapter.Fill(Me.FUZZYDataSet.Terms)
        'TODO: This line of code loads data into the 'FUZZYDataSet.Terms' table. You can move, or remove it, as needed.
        'Me.TermsTableAdapter.Fill(Me.FUZZYDataSet.Terms)
        'TODO: This line of code loads data into the 'FUZZYDataSet.Variable' table. You can move, or remove it, as needed.
        'Me.VariableTableAdapter.Fill(Me.FUZZYDataSet.Variable)
        'TODO: This line of code loads data into the 'FUZZYDataSet.ListVars' table. You can move, or remove it, as needed.
        'Me.ListVarsTableAdapter.Fill(Me.FUZZYDataSet.ListVars)
        'TODO: This line of code loads data into the 'FUZZYDataSet.Variable' table. You can move, or remove it, as needed.
        Me.VariableTableAdapter1.Fill(Me.FUZZYDataSet.Variable)
        'TODO: This line of code loads data into the 'FUZZYDataSet.ListVars' table. You can move, or remove it, as needed.
        Me.ListVarsTableAdapter.Fill(Me.FUZZYDataSet.ListVars)

    End Sub



    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        If e.KeyCode = Keys.Enter Then
            ListVarsBindingSource.EndEdit()
            ListVarsTableAdapter.Update(ListVarsBindingSource.DataSource)
        End If
    End Sub

    Private Sub BindingSource1_DataError(sender As Object, e As BindingManagerDataErrorEventArgs) Handles BindingSource1.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub ListVarsBindingSource_DataError(sender As Object, e As BindingManagerDataErrorEventArgs) Handles ListVarsBindingSource.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub FKVariableListVarsBindingSource_DataError(sender As Object, e As BindingManagerDataErrorEventArgs) Handles FKVariableListVarsBindingSource.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub FKTermsVariableBindingSource_DataError(sender As Object, e As BindingManagerDataErrorEventArgs) Handles FKTermsVariableBindingSource.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub FKElemsTermsBindingSource_DataError(sender As Object, e As BindingManagerDataErrorEventArgs) Handles FKElemsTermsBindingSource.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub DataGridView4_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView4.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub DataGridView3_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView3.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub DataGridView2_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView2.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub

    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView1.DataError
        MsgBox("Connection error " & e.Exception.Message.ToString)
    End Sub
End Class