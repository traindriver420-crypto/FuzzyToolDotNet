<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.IdDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ListVarsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FUZZYDataSet = New FuzzyToolDotNet.FUZZYDataSet()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.IdDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FkidDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NameDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AntecedentDataGridViewCheckBoxColumn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DomDDataGridViewCheckBoxColumn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.MinValDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MaxValDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FKVariableListVarsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridView3 = New System.Windows.Forms.DataGridView()
        Me.IdDataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FkidDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NameDataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TypeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FKTermsVariableBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridView4 = New System.Windows.Forms.DataGridView()
        Me.IdDataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FkidDataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.XDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.YDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FKElemsTermsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ListVarsTableAdapter = New FuzzyToolDotNet.FUZZYDataSetTableAdapters.ListVarsTableAdapter()
        Me.VariableTableAdapter1 = New FuzzyToolDotNet.FUZZYDataSetTableAdapters.VariableTableAdapter()
        Me.TermsTableAdapter = New FuzzyToolDotNet.FUZZYDataSetTableAdapters.TermsTableAdapter()
        Me.ElemsTableAdapter = New FuzzyToolDotNet.FUZZYDataSetTableAdapters.ElemsTableAdapter()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ListVarsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FUZZYDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FKVariableListVarsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FKTermsVariableBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FKElemsTermsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IdDataGridViewTextBoxColumn, Me.NameDataGridViewTextBoxColumn})
        Me.DataGridView1.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.ListVarsBindingSource, "Name", True))
        Me.DataGridView1.DataSource = Me.ListVarsBindingSource
        Me.DataGridView1.Location = New System.Drawing.Point(12, 12)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(251, 144)
        Me.DataGridView1.TabIndex = 0
        '
        'IdDataGridViewTextBoxColumn
        '
        Me.IdDataGridViewTextBoxColumn.DataPropertyName = "id"
        Me.IdDataGridViewTextBoxColumn.HeaderText = "id"
        Me.IdDataGridViewTextBoxColumn.Name = "IdDataGridViewTextBoxColumn"
        '
        'NameDataGridViewTextBoxColumn
        '
        Me.NameDataGridViewTextBoxColumn.DataPropertyName = "Name"
        Me.NameDataGridViewTextBoxColumn.HeaderText = "Name"
        Me.NameDataGridViewTextBoxColumn.Name = "NameDataGridViewTextBoxColumn"
        '
        'ListVarsBindingSource
        '
        Me.ListVarsBindingSource.DataMember = "ListVars"
        Me.ListVarsBindingSource.DataSource = Me.FUZZYDataSet
        '
        'FUZZYDataSet
        '
        Me.FUZZYDataSet.DataSetName = "FUZZYDataSet"
        Me.FUZZYDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DataGridView2
        '
        Me.DataGridView2.AutoGenerateColumns = False
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView2.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IdDataGridViewTextBoxColumn1, Me.FkidDataGridViewTextBoxColumn, Me.NameDataGridViewTextBoxColumn1, Me.AntecedentDataGridViewCheckBoxColumn, Me.DomDDataGridViewCheckBoxColumn, Me.MinValDataGridViewTextBoxColumn, Me.MaxValDataGridViewTextBoxColumn})
        Me.DataGridView2.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.FKVariableListVarsBindingSource, "id", True))
        Me.DataGridView2.DataSource = Me.FKVariableListVarsBindingSource
        Me.DataGridView2.Location = New System.Drawing.Point(12, 173)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.Size = New System.Drawing.Size(751, 150)
        Me.DataGridView2.TabIndex = 1
        '
        'IdDataGridViewTextBoxColumn1
        '
        Me.IdDataGridViewTextBoxColumn1.DataPropertyName = "id"
        Me.IdDataGridViewTextBoxColumn1.HeaderText = "id"
        Me.IdDataGridViewTextBoxColumn1.Name = "IdDataGridViewTextBoxColumn1"
        '
        'FkidDataGridViewTextBoxColumn
        '
        Me.FkidDataGridViewTextBoxColumn.DataPropertyName = "fk_id"
        Me.FkidDataGridViewTextBoxColumn.HeaderText = "fk_id"
        Me.FkidDataGridViewTextBoxColumn.Name = "FkidDataGridViewTextBoxColumn"
        '
        'NameDataGridViewTextBoxColumn1
        '
        Me.NameDataGridViewTextBoxColumn1.DataPropertyName = "Name"
        Me.NameDataGridViewTextBoxColumn1.HeaderText = "Name"
        Me.NameDataGridViewTextBoxColumn1.Name = "NameDataGridViewTextBoxColumn1"
        '
        'AntecedentDataGridViewCheckBoxColumn
        '
        Me.AntecedentDataGridViewCheckBoxColumn.DataPropertyName = "Antecedent"
        Me.AntecedentDataGridViewCheckBoxColumn.HeaderText = "Antecedent"
        Me.AntecedentDataGridViewCheckBoxColumn.Name = "AntecedentDataGridViewCheckBoxColumn"
        '
        'DomDDataGridViewCheckBoxColumn
        '
        Me.DomDDataGridViewCheckBoxColumn.DataPropertyName = "domD"
        Me.DomDDataGridViewCheckBoxColumn.HeaderText = "domD"
        Me.DomDDataGridViewCheckBoxColumn.Name = "DomDDataGridViewCheckBoxColumn"
        '
        'MinValDataGridViewTextBoxColumn
        '
        Me.MinValDataGridViewTextBoxColumn.DataPropertyName = "MinVal"
        Me.MinValDataGridViewTextBoxColumn.HeaderText = "MinVal"
        Me.MinValDataGridViewTextBoxColumn.Name = "MinValDataGridViewTextBoxColumn"
        '
        'MaxValDataGridViewTextBoxColumn
        '
        Me.MaxValDataGridViewTextBoxColumn.DataPropertyName = "MaxVal"
        Me.MaxValDataGridViewTextBoxColumn.HeaderText = "MaxVal"
        Me.MaxValDataGridViewTextBoxColumn.Name = "MaxValDataGridViewTextBoxColumn"
        '
        'FKVariableListVarsBindingSource
        '
        Me.FKVariableListVarsBindingSource.DataMember = "FK_Variable_ListVars"
        Me.FKVariableListVarsBindingSource.DataSource = Me.ListVarsBindingSource
        '
        'DataGridView3
        '
        Me.DataGridView3.AutoGenerateColumns = False
        Me.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView3.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IdDataGridViewTextBoxColumn2, Me.FkidDataGridViewTextBoxColumn1, Me.NameDataGridViewTextBoxColumn2, Me.TypeDataGridViewTextBoxColumn})
        Me.DataGridView3.DataSource = Me.FKTermsVariableBindingSource
        Me.DataGridView3.Location = New System.Drawing.Point(13, 341)
        Me.DataGridView3.Name = "DataGridView3"
        Me.DataGridView3.Size = New System.Drawing.Size(451, 150)
        Me.DataGridView3.TabIndex = 2
        '
        'IdDataGridViewTextBoxColumn2
        '
        Me.IdDataGridViewTextBoxColumn2.DataPropertyName = "id"
        Me.IdDataGridViewTextBoxColumn2.HeaderText = "id"
        Me.IdDataGridViewTextBoxColumn2.Name = "IdDataGridViewTextBoxColumn2"
        '
        'FkidDataGridViewTextBoxColumn1
        '
        Me.FkidDataGridViewTextBoxColumn1.DataPropertyName = "fk_id"
        Me.FkidDataGridViewTextBoxColumn1.HeaderText = "fk_id"
        Me.FkidDataGridViewTextBoxColumn1.Name = "FkidDataGridViewTextBoxColumn1"
        '
        'NameDataGridViewTextBoxColumn2
        '
        Me.NameDataGridViewTextBoxColumn2.DataPropertyName = "Name"
        Me.NameDataGridViewTextBoxColumn2.HeaderText = "Name"
        Me.NameDataGridViewTextBoxColumn2.Name = "NameDataGridViewTextBoxColumn2"
        '
        'TypeDataGridViewTextBoxColumn
        '
        Me.TypeDataGridViewTextBoxColumn.DataPropertyName = "Type"
        Me.TypeDataGridViewTextBoxColumn.HeaderText = "Type"
        Me.TypeDataGridViewTextBoxColumn.Name = "TypeDataGridViewTextBoxColumn"
        '
        'FKTermsVariableBindingSource
        '
        Me.FKTermsVariableBindingSource.DataMember = "FK_Terms_Variable"
        Me.FKTermsVariableBindingSource.DataSource = Me.FKVariableListVarsBindingSource
        '
        'DataGridView4
        '
        Me.DataGridView4.AutoGenerateColumns = False
        Me.DataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView4.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IdDataGridViewTextBoxColumn3, Me.FkidDataGridViewTextBoxColumn2, Me.XDataGridViewTextBoxColumn, Me.YDataGridViewTextBoxColumn})
        Me.DataGridView4.DataSource = Me.FKElemsTermsBindingSource
        Me.DataGridView4.Location = New System.Drawing.Point(469, 341)
        Me.DataGridView4.Name = "DataGridView4"
        Me.DataGridView4.Size = New System.Drawing.Size(450, 150)
        Me.DataGridView4.TabIndex = 3
        '
        'IdDataGridViewTextBoxColumn3
        '
        Me.IdDataGridViewTextBoxColumn3.DataPropertyName = "id"
        Me.IdDataGridViewTextBoxColumn3.HeaderText = "id"
        Me.IdDataGridViewTextBoxColumn3.Name = "IdDataGridViewTextBoxColumn3"
        '
        'FkidDataGridViewTextBoxColumn2
        '
        Me.FkidDataGridViewTextBoxColumn2.DataPropertyName = "fk_id"
        Me.FkidDataGridViewTextBoxColumn2.HeaderText = "fk_id"
        Me.FkidDataGridViewTextBoxColumn2.Name = "FkidDataGridViewTextBoxColumn2"
        '
        'XDataGridViewTextBoxColumn
        '
        Me.XDataGridViewTextBoxColumn.DataPropertyName = "x"
        Me.XDataGridViewTextBoxColumn.HeaderText = "x"
        Me.XDataGridViewTextBoxColumn.Name = "XDataGridViewTextBoxColumn"
        '
        'YDataGridViewTextBoxColumn
        '
        Me.YDataGridViewTextBoxColumn.DataPropertyName = "y"
        Me.YDataGridViewTextBoxColumn.HeaderText = "y"
        Me.YDataGridViewTextBoxColumn.Name = "YDataGridViewTextBoxColumn"
        '
        'FKElemsTermsBindingSource
        '
        Me.FKElemsTermsBindingSource.DataMember = "FK_Elems_Terms"
        Me.FKElemsTermsBindingSource.DataSource = Me.FKTermsVariableBindingSource
        '
        'BindingSource1
        '
        Me.BindingSource1.DataSource = Me.FUZZYDataSet
        Me.BindingSource1.Position = 0
        '
        'ListVarsTableAdapter
        '
        Me.ListVarsTableAdapter.ClearBeforeFill = False
        '
        'VariableTableAdapter1
        '
        Me.VariableTableAdapter1.ClearBeforeFill = False
        '
        'TermsTableAdapter
        '
        Me.TermsTableAdapter.ClearBeforeFill = True
        '
        'ElemsTableAdapter
        '
        Me.ElemsTableAdapter.ClearBeforeFill = True
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(931, 504)
        Me.Controls.Add(Me.DataGridView4)
        Me.Controls.Add(Me.DataGridView3)
        Me.Controls.Add(Me.DataGridView2)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "Form2"
        Me.Text = "Form2"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ListVarsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FUZZYDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FKVariableListVarsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FKTermsVariableBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FKElemsTermsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents FUZZYDataSet As FUZZYDataSet
    Friend WithEvents ListVarsBindingSource As BindingSource
    Friend WithEvents ListVarsTableAdapter As FUZZYDataSetTableAdapters.ListVarsTableAdapter
    Friend WithEvents FKVariableListVarsBindingSource As BindingSource
    Friend WithEvents VariableTableAdapter1 As FUZZYDataSetTableAdapters.VariableTableAdapter
    Friend WithEvents DataGridView3 As DataGridView
    Friend WithEvents TermsTableAdapter As FUZZYDataSetTableAdapters.TermsTableAdapter
    Friend WithEvents FKTermsVariableBindingSource As BindingSource
    Friend WithEvents DataGridView4 As DataGridView
    Friend WithEvents ElemsTableAdapter As FUZZYDataSetTableAdapters.ElemsTableAdapter
    Friend WithEvents FKElemsTermsBindingSource As BindingSource
    Friend WithEvents IdDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents IdDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents FkidDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NameDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents AntecedentDataGridViewCheckBoxColumn As DataGridViewCheckBoxColumn
    Friend WithEvents DomDDataGridViewCheckBoxColumn As DataGridViewCheckBoxColumn
    Friend WithEvents MinValDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MaxValDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents IdDataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents FkidDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents NameDataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents TypeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents IdDataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents FkidDataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents XDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents YDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
