Imports System.Reflection
Imports System.Math
Imports System.Xml
Public Class Form1
    'Задаём лингвистическую переменную [ List(Of LTerm) ]
    'Dim LVarbl As New Lvar

    'Функции WinAPI для подсветки окна или контролов
    Private Declare Function FlashWindow Lib "user32" (ByVal hwnd As Long, ByVal bInvert As Long) As Long
    Private Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Long)

    Dim LVars As New LVarBase 'Список Лингв. переменных
    Dim RslTblForm As New Dialog1 'Форма для отображения результата в таблице
    Dim RuleDialog As New Dialog2
    Dim dt As New DataTable ' — создание объекта таблица данных
    Dim ds As New DataSet ' — создание объекта набор данных
    Dim FileName As String = ""
    Dim lastIndex As Integer = 0  ' переменная для сохранения последнего значения combobox1

    Dim Tflag1 As Boolean 'флаг для добавления термов в окно (панель) Тнормы,Sнормы
    Dim Tflag2 As Boolean 'флаг для добавления термов в окно (панель) Тнормы,Sнормы
    Dim termChart As TermChartForm
    Dim loadedRules As New List(Of String)
    Dim loadRulesButton As Button

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Загрузка формы

        Dim x As New Lvar
        LVars.Add(x)
        LVars(lastIndex).Name = "LP0"
        LVars(lastIndex).Antecedent = 1

        LoadVarsList()

        loadRulesButton = New Button With {
            .Name = "LoadRulesButton",
            .Text = "Загрузка",
            .Location = New Point(448, 418),
            .Size = New Size(110, 23)
        }
        AddHandler loadRulesButton.Click, AddressOf LoadRulesButton_Click
        Controls.Add(loadRulesButton)

        'Связывание DataTable с DataGridView
        RslTblForm.DataGridView1.DataSource = dt
        ' Добавить объект dt в DataSet:
        ds.Tables.Add(dt)
    End Sub

    Private Sub LoadVarsList()
        ComboBox1.Items.Clear()
        'Загрузка списка лингвистических переменных в ComboBox
        Dim i As Integer = 0
        For Each v As Lvar In LVars
            ComboBox1.Items.Add(v.Name)
            ' ComboBox1.Text = v.Name
            ComboBox1.SelectedIndex = i
            lastIndex = i
            i = i + 1
        Next
        ShowAntecedent()
        ShowDefLimits()
        ShowTerms()
        AddData()

    End Sub
    Private Sub ShowAntecedent()
        'Отображает Антецендент или консеквент
        If LVars(lastIndex).Antecedent = True Then
            RadioButton6.Checked = True
            RadioButton7.Checked = False
        Else
            RadioButton6.Checked = False
            RadioButton7.Checked = True
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Заполнение списка термов
        Dim var1 As New LTerm
        Dim tmp As New El
        If RadioButton1.Checked And Not Nothing = TextBox5.Text And
            Not Nothing = TextBox1.Text And Not Nothing = TextBox2.Text And
            IsNumeric(TextBox1.Text) And IsNumeric(TextBox2.Text) Then

            'LVarbl.AddZTerm(TextBox5.Text, CDbl(TextBox1.Text), CDbl(TextBox2.Text))
            LVars(lastIndex).AddZTerm(TextBox5.Text, CDbl(TextBox1.Text), CDbl(TextBox2.Text))

            'var1.Name = TextBox5.Text
            'var1.Type = "Z"
            'tmp.x = CDbl(TextBox1.Text)
            'tmp.y = 1
            'var1.Elems = New List(Of El)
            'var1.Elems.Add(tmp)
            'tmp.x = CDbl(TextBox2.Text)
            'tmp.y = 0
            'var1.Elems.Add(tmp)

        ElseIf RadioButton4.Checked And Not Nothing = TextBox5.Text And
            Not Nothing = TextBox3.Text And Not Nothing = TextBox4.Text And
            IsNumeric(TextBox3.Text) And IsNumeric(TextBox4.Text) Then

            'LVarbl.AddSTerm(TextBox5.Text, CDbl(TextBox3.Text), CDbl(TextBox4.Text))
            LVars(lastIndex).AddSTerm(TextBox5.Text, CDbl(TextBox3.Text), CDbl(TextBox4.Text))
            'var1.Name = TextBox5.Text
            'var1.Type = "S"
            'tmp.x = CDbl(TextBox3.Text)
            'tmp.y = 0
            'var1.Elems = New List(Of El)
            'var1.Elems.Add(tmp)
            'tmp.x = CDbl(TextBox4.Text)
            'tmp.y = 1
            'var1.Elems.Add(tmp)

        ElseIf RadioButton2.Checked And Not Nothing = TextBox5.Text And
            Not Nothing = TextBox1.Text And Not Nothing = TextBox2.Text And
            Not Nothing = TextBox3.Text And Not Nothing = TextBox4.Text And
            IsNumeric(TextBox1.Text) And IsNumeric(TextBox2.Text) And
            IsNumeric(TextBox3.Text) And IsNumeric(TextBox4.Text) Then

            'LVarbl.AddPTerm(TextBox5.Text, CDbl(TextBox1.Text), CDbl(TextBox2.Text), CDbl(TextBox3.Text), CDbl(TextBox4.Text))
            LVars(lastIndex).AddPTerm(TextBox5.Text, CDbl(TextBox1.Text), CDbl(TextBox2.Text), CDbl(TextBox3.Text), CDbl(TextBox4.Text))
            'var1.Name = TextBox5.Text
            'var1.Type = "P"
            'tmp.x = CDbl(TextBox1.Text)
            'tmp.y = 0
            'var1.Elems = New List(Of El)
            'var1.Elems.Add(tmp)
            'tmp.x = CDbl(TextBox2.Text)
            'tmp.y = 1
            'var1.Elems.Add(tmp)
            'tmp.x = CDbl(TextBox3.Text)
            'tmp.y = 1
            'var1.Elems.Add(tmp)
            'tmp.x = CDbl(TextBox4.Text)
            'tmp.y = 0
            'var1.Elems.Add(tmp)

        ElseIf RadioButton3.Checked And Not Nothing = TextBox5.Text And
            Not Nothing = TextBox1.Text And Not Nothing = TextBox2.Text And
            Not Nothing = TextBox3.Text And
            IsNumeric(TextBox1.Text) And IsNumeric(TextBox2.Text) And
            IsNumeric(TextBox3.Text) Then

            'LVarbl.AddLTerm(TextBox5.Text, CDbl(TextBox1.Text), CDbl(TextBox2.Text), CDbl(TextBox3.Text))
            LVars(lastIndex).AddLTerm(TextBox5.Text, CDbl(TextBox1.Text), CDbl(TextBox2.Text), CDbl(TextBox3.Text))
            'var1.Name = TextBox5.Text
            'var1.Type = "L"
            'tmp.x = CDbl(TextBox1.Text)
            'tmp.y = 0
            'var1.Elems = New List(Of El)
            'var1.Elems.Add(tmp)
            'tmp.x = CDbl(TextBox2.Text)
            'tmp.y = 1
            'var1.Elems.Add(tmp)
            'tmp.x = CDbl(TextBox3.Text)
            'tmp.y = 0
            'var1.Elems.Add(tmp)
        ElseIf RadioButton5.Checked And Not Nothing = TextBox11.Text And
            Not Nothing = TextBox5.Text Then
            LVars(lastIndex).AddCTerm(TextBox5.Text, TextBox11.Text)
        Else
            MsgBox("Параметры заданы не верно")
            Exit Sub
        End If

        AddData()
        ShowTerms()
        ListBox1.SelectedIndex = LVars(lastIndex).Count - 1
        'Dim flag As Boolean = False

        ''Проверка работы функции принадлежности
        ''TextBox3.Text = var1.GetAlgn(4.0).ToString

        ''Проверка - если существует терм с таким именем, заменяем, иначе добавляем
        'Dim ii As Integer = 0
        'If LVarbl.Count > 0 Then
        '    For Each tvr As LTerm In LVarbl
        '        If tvr.Name = var1.Name Then
        '            LVarbl.RemoveAt(ii)
        '            LVarbl.Insert(ii, var1)
        '            flag = True
        '            Exit For
        '            'LVarbl(ii).Elems.Clear()
        '            'LVarbl(ii).Elems.AddRange(var1.Elems.AsEnumerable())

        '            ' Dim fi As FieldInfo() = var1.GetType().GetFields()
        '            ' Dim tStruct As ValueType = var1
        '            ' For k As Integer = 0 To fi.Length - 1
        '            ' fi(k).SetValue(tStruct, var1.)
        '            ' Next
        '            'tvr = CType(var1, LTerm)
        '            'tvr.Elems.Clear()
        '            'tvr.Elems.AddRange(var1.Elems.AsEnumerable())
        '            ''tvr.Elems = var1.Elems
        '            'tvr.Type = New String(var1.Type)
        '            ''tvr.Type =


        '        End If
        '        ii += 1
        '    Next
        '    If flag = False Then
        '        LVarbl.Add(var1)
        '    End If
        'Else
        '    LVarbl.Add(var1)
        'End If



    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        TextBox11.Enabled = False
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        TextBox11.Enabled = False
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = False
        TextBox11.Enabled = False
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        TextBox1.Enabled = False
        TextBox2.Enabled = False
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        TextBox11.Enabled = False
    End Sub
    Private Sub RadioButton5_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton5.CheckedChanged
        TextBox1.Enabled = False
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        TextBox11.Enabled = True
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Удаление терма из ЛП
        If -1 <> ListBox1.SelectedIndex Then
            LVars(lastIndex).RemoveAt(ListBox1.SelectedIndex)
            ListBox1.Items.RemoveAt(ListBox1.SelectedIndex)
            'Передобавляем содержание таблицы
            AddData()
        End If

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        'Выбор терма ЛП из списка
        If -1 <> ListBox1.SelectedIndex Then
            'Настройка трекбара 
            Dim v0 As Double = LVars(lastIndex).GetDomDef().v0
            Dim v1 As Double = LVars(lastIndex).GetDomDef().v1


            TrackBar1.SetRange(CLng(v0), CLng(v1))
            NumericUpDown2.Minimum = Round(v0, 1, MidpointRounding.AwayFromZero)
            NumericUpDown2.Maximum = Round(v1, 1, MidpointRounding.AwayFromZero)
            NumericUpDown2.Enabled = True
            TrackBar1.Enabled = True
            'If NumericUpDown2.Value Then

            Select Case (LVars(lastIndex).Item(ListBox1.SelectedIndex).Type)
                Case "Z"
                    RadioButton1.Select()
                    TextBox5.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
                    TextBox1.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(0).x
                    TextBox2.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(1).x
                Case "S"
                    RadioButton4.Select()
                    TextBox5.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
                    TextBox3.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(0).x
                    TextBox4.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(1).x
                Case "P"
                    RadioButton2.Select()
                    TextBox5.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
                    TextBox1.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(0).x
                    TextBox2.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(1).x
                    TextBox3.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(2).x
                    TextBox4.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(3).x
                Case "L"
                    RadioButton3.Select()
                    TextBox5.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
                    TextBox1.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(0).x
                    TextBox2.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(1).x
                    TextBox3.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems(2).x
                Case "C"
                    RadioButton5.Select()
                    TextBox5.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
                    Dim list1 As New String("")
                    For Each elt As El In LVars(lastIndex).Item(ListBox1.SelectedIndex).Elems
                        list1 = list1 & elt.y.ToString & "/" & elt.x.ToString & ";"
                    Next
                    TextBox11.Text = list1.ToString
            End Select

            If Tflag1 Then

                TextBox6.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
            End If
            If Tflag2 Then

                TextBox7.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
            End If
        Else
            'настройка трекбара
            TrackBar1.Enabled = False
            NumericUpDown2.Enabled = False
        End If
        Tflag1 = False
        Tflag2 = False
    End Sub





    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Вызов диалога с таблицей
        RslTblForm.Text = "Список термов переменной " & LVars(lastIndex).Name
        RslTblForm.ShowDialog()
    End Sub

    Private Sub AddData()

        ' Заполнение шапки таблицы, для datagridview
        dt.Clear()
        dt.Columns.Clear()
        dt.Columns.Add("Имя терма")
        dt.Columns.Add("Значение")
        dt.Columns.Add("Тип")
        dt.TableName = LVars(lastIndex).Name
        Dim list1 As New String("")
        For Each vr As LTerm In LVars(lastIndex)

            'добавляем значения в таблицу диалога

            For Each elt As El In vr.Elems
                list1 = list1 & elt.y.ToString & "/" & elt.x.ToString & ";"
            Next
            dt.Rows.Add(vr.Name, list1, vr.Type)
            list1 = ""
        Next
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ShowSelectedTermChart()
    End Sub

    Private Sub ListBox1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles ListBox1.MouseDoubleClick
        ShowSelectedTermChart()
    End Sub

    Private Sub ShowSelectedTermChart()
        If LVars.Count < 1 OrElse lastIndex < 0 OrElse lastIndex >= LVars.Count Then
            MsgBox("Нет лингвистической переменной.")
            Exit Sub
        End If
        If ListBox1.SelectedIndex < 0 OrElse ListBox1.SelectedIndex >= LVars(lastIndex).Count Then
            MsgBox("Выберите терм в списке.")
            Exit Sub
        End If

        Dim term = LVars(lastIndex)(ListBox1.SelectedIndex)
        Dim domain = LVars(lastIndex).GetDomDef()
        If termChart Is Nothing OrElse termChart.IsDisposed Then
            termChart = New TermChartForm()
        End If
        termChart.ShowTerm(LVars(lastIndex).Name, term, domain.v0, domain.v1, NumericUpDown1.Value)
    End Sub

    Public Sub ShowTerms()
        ListBox1.Items.Clear()
        For Each vr As LTerm In LVars(lastIndex)
            ListBox1.Items.Add(vr.Name)
        Next
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        lastIndex = ComboBox1.SelectedIndex
        ShowDefLimits()
        ShowAntecedent()
        ShowTerms()
        AddData()
    End Sub



    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        lastIndex = ComboBox1.Items.Count - 1
        Dim newName As String
        newName = CheckComboboxName("LP")
        ComboBox1.Items.Add(newName)
        lastIndex = ComboBox1.Items.Count - 1
        Dim x As New Lvar
        LVars.Add(x)
        LVars(lastIndex).Name = ComboBox1.Items.Item(lastIndex)
        ComboBox1.SelectedIndex = lastIndex

    End Sub
    Private Function CheckComboboxName(ByVal name As String) As String
        Dim ind As Integer = 0
        While (-1 <> ComboBox1.FindString(name & lastIndex.ToString + ind))
            ind += 1
        End While
        CheckComboboxName = name & lastIndex.ToString + ind
    End Function

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If ComboBox1.Items.Count - 1 >= lastIndex And ComboBox1.Items.Count > 1 Then
            LVars.RemoveAt(lastIndex)
            LoadVarsList()
        End If
        'If ComboBox1.Items.Count - 1 >= lastIndex And ComboBox1.Items.Count > 1 Then
        '    ComboBox1.Items.RemoveAt(lastIndex)
        '    ComboBox1.SelectedIndex = 0
        '    lastIndex = 0
        '    ComboBox1.Items().Item(lastIndex) = ComboBox1.Text
        'End If
        'ComboBox1_SelectedIndexChanged(sender, e)

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

        If CheckBox1.Checked Then
            If Not Nothing = TextBox9.Text And
            Not Nothing = TextBox10.Text And
            IsNumeric(TextBox9.Text) And IsNumeric(TextBox10.Text) Then
                If CDbl(TextBox9.Text) <= CDbl(TextBox10.Text) Then
                    LVars(lastIndex).domD = True
                    LVars(lastIndex).dMin = CDbl(TextBox9.Text)
                    LVars(lastIndex).dMax = CDbl(TextBox10.Text)
                Else
                    MsgBox("Область определения ЛП слишком мала (=0)")
                End If
            Else
                MsgBox("Вы ввели пустые, либо нечисловые значения для области определения ЛП")
            End If
        Else
            LVars(lastIndex).domD = False
        End If
        If Not Nothing = ComboBox1.Text Then
            If Not (-1 <> ComboBox1.Text.IndexOfAny("  ;/?,|\^:%$#@!&*(){}[]-+=<>`'\~""") Or
                -1 <> ComboBox1.Text.Chars(0).ToString.IndexOfAny("0123456789")) Then 'Фильтр для имени пременной 
                ComboBox1.Items().Item(lastIndex) = ComboBox1.Text
                LVars(lastIndex).Name = ComboBox1.Text
            Else
                MsgBox("Имя лингвистической переменной (ЛП) не может начинаться с цифры и содержать  пробела, табуляции или символов ;/?,|\^:%$#@!&*(){}[]-+=<>`'\~""")
            End If

        Else
            MsgBox("Введите имя лингвистической переменной (ЛП)")

        End If

    End Sub
    Private Sub ShowDefLimits()
        If LVars(lastIndex).domD Then
            CheckBox1.Checked = LVars(lastIndex).domD
            TextBox9.Text = LVars(lastIndex).dMin.ToString
            TextBox10.Text = LVars(lastIndex).dMax.ToString
        Else
            CheckBox1.Checked = False
            TextBox9.Text = ""
            TextBox10.Text = ""
        End If

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        ListBox1.Focus()
        Tflag1 = True
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Tflag2 = True
    End Sub

    Private Sub ListBox1_Click(sender As Object, e As EventArgs) Handles ListBox1.Click
        If -1 <> ListBox1.SelectedIndex Then

            If Tflag1 Then

                TextBox6.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
            End If
            If Tflag2 Then

                TextBox7.Text = LVars(lastIndex).Item(ListBox1.SelectedIndex).Name
            End If
        End If
        Tflag1 = False
        Tflag2 = False
    End Sub

    Private Sub DrawTSnorm(flag As Boolean)
        If LVars.Count < 1 Then
            MsgBox("Не найдено переменных (ЛП)")
            Exit Sub
        End If
        If LVars(lastIndex).Count < 1 Then
            MsgBox("Не найдено термов (ЛП)")
            Exit Sub
        End If
        If LVars(lastIndex).IndexByName(TextBox6.Text) < 0 Then
            MsgBox("Не найдено такого Терма: " & TextBox6.Text)
            Dim c&, lngBuf&
            Exit Sub
        End If
        If LVars(lastIndex).IndexByName(TextBox7.Text) < 0 Then
            MsgBox("Не найдено такого Терма: " & TextBox7.Text)
            Exit Sub
        End If

        Dim t1 As LTerm = LVars(lastIndex)(LVars(lastIndex).IndexByName(TextBox6.Text))

        Dim t2 As LTerm = LVars(lastIndex)(LVars(lastIndex).IndexByName(TextBox7.Text))

        If LVars(lastIndex).Count > 0 Then

            'Задаём конечную точку на графике
            Dim end0 As Double = Double.MaxValue
            Dim end1 As Double = Double.MinValue
            end0 = LVars(lastIndex).GetDomDef().v0
            end1 = LVars(lastIndex).GetDomDef().v1

            'end1 = end1 + 20
            'end0 = end0 - 20


            'Построение графика
            Dim i As Integer
            Dim j As Double
            i = 0

            'Добавление  графика функции  
            If flag Then
                If Chart1.Series.IsUniqueName("TNorm") Then
                    Chart1.Series.Add("TNorm")
                    Chart1.Series("TNorm").Points.Clear()
                    Chart1.Series("TNorm").ChartType = DataVisualization.Charting.SeriesChartType.FastLine
                    Try
                        For j = end0 To end1 Step NumericUpDown1.Value
                            Chart1.Series("TNorm").Points.AddXY(j, LVars(lastIndex).TNormMin(j, t1, t2))
                        Next
                    Catch ex As Exception
                        MsgBox("Err")
                    End Try
                End If
            Else
                If Chart1.Series.IsUniqueName("SNorm") Then
                    Chart1.Series.Add("SNorm")
                    Chart1.Series("SNorm").Points.Clear()
                    Chart1.Series("SNorm").ChartType = DataVisualization.Charting.SeriesChartType.FastLine
                    Try
                        For j = end0 To end1 Step NumericUpDown1.Value
                            Chart1.Series("SNorm").Points.AddXY(j, LVars(lastIndex).SNormMax(j, t1, t2))
                        Next
                    Catch ex As Exception
                        MsgBox("Err")
                    End Try
                End If
            End If
        End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        DrawTSnorm(1)
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        DrawTSnorm(0)
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        ShowTerms()
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If GroupBox1.Visible = False Then
            GroupBox1.Show()
        Else
            GroupBox1.Hide()
            Tflag1 = False
            Tflag2 = False
        End If
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Try
            Dim tmptext As String = TextBox8.Text
            Do While InStr(1, tmptext, "  ") > 0
                tmptext = Replace(tmptext, "  ", " ")
            Loop

            Dim tokens = tmptext.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
            If LVars.Count < 1 OrElse tokens.Length < 1 Then Exit Sub

            Dim parsed = RuleParser.Parse(tokens, LVars)
            Dim validation = RuleParser.Validate(LVars, parsed.Antecedent, parsed.Consequent)
            If validation IsNot Nothing Then
                MsgBox(validation)
                Exit Sub
            End If

            BuildOutputGraph(parsed.Antecedent, parsed.Consequent, NumericUpDown2.Value)
        Catch ex As Exception
            MsgBox("Ошибка разбора правила: " & ex.Message)
        End Try
    End Sub

    Private Sub BuildOutputGraph(acds As List(Of TermIndex), cvnts As List(Of TermIndex), x As Double)
        Chart1.Series.Clear()
        If LVars.Count < 1 Then
            MsgBox("Не найдено переменных (ЛП)")
            Exit Sub
        End If

        Dim stepSize = NumericUpDown1.Value
        Dim seriesList = InferenceEngine.InferAll(LVars, acds, cvnts, x, stepSize)

        For Each series In seriesList
            If Chart1.Series.IsUniqueName(series.Name) Then
                Chart1.Series.Add(series.Name)
                Chart1.Series(series.Name).ChartType = DataVisualization.Charting.SeriesChartType.FastLine
                Chart1.Series(series.Name).Points.Clear()
                For Each point In series.Points
                    Chart1.Series(series.Name).Points.AddXY(point.Key, point.Value)
                Next
            End If
        Next

        If seriesList.Count = 0 Then Exit Sub

        Dim aggregated = InferenceEngine.AggregateMax(seriesList)
        If Chart1.Series.FindByName("Aggregated") Is Nothing Then
            Chart1.Series.Add("Aggregated")
        End If
        Chart1.Series("Aggregated").ChartType = DataVisualization.Charting.SeriesChartType.FastLine
        Chart1.Series("Aggregated").BorderWidth = 2
        Chart1.Series("Aggregated").Color = Color.Red
        Chart1.Series("Aggregated").Points.Clear()
        For Each point In aggregated
            Chart1.Series("Aggregated").Points.AddXY(point.Key, point.Value)
        Next

        Dim centroid = Defuzzifier.Centroid(aggregated)
        Chart1.Titles.Clear()
        Chart1.Titles.Add("Дефаззификация (центроид): " & centroid.ToString("F3"))
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        TextBox9.Enabled = CheckBox1.Checked
        TextBox10.Enabled = CheckBox1.Checked
    End Sub


    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        ComboBox1_SelectedIndexChanged(sender, e)
    End Sub

    Private Sub NumericUpDown2_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown2.ValueChanged
        TrackBar1.Value = Round(NumericUpDown2.Value, 0, MidpointRounding.AwayFromZero)
    End Sub

    Private Sub TrackBar1_Scroll(sender As Object, e As EventArgs) Handles TrackBar1.Scroll
        If TrackBar1.Value < NumericUpDown2.Minimum Or TrackBar1.Value > NumericUpDown2.Maximum Then
            TrackBar1.Value = NumericUpDown2.Minimum
        End If

        NumericUpDown2.Value = TrackBar1.Value
    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        Me.Activate()
    End Sub

    Private Sub RadioButton6_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton6.CheckedChanged
        If LVars.Count > 0 Then
            If RadioButton6.Checked Then
                LVars(lastIndex).Antecedent = True
            End If
        End If
    End Sub

    Private Sub RadioButton7_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton7.CheckedChanged
        If LVars.Count > 0 Then
            If RadioButton7.Checked Then
                LVars(lastIndex).Antecedent = False
            End If
        End If
    End Sub

    Private Sub TextBox9_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox9.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox10.Focus()
        End If
    End Sub

    Private Sub TextBox10_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox10.KeyDown
        If e.KeyCode = Keys.Enter Then
            Button7_Click(sender, e)
        End If
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        RuleDialog.setVars(LVars)
        RuleDialog.Text = "Добавить правило"
        If RuleDialog.ShowDialog() = DialogResult.OK Then
            loadedRules = RuleDialog.GetRules()
            If RuleDialog.TextBox1.Text <> "" And RuleDialog.TextBox2.Text <> "" Then
                TextBox8.Text = RuleDialog.TextBox1.Text & " then " & RuleDialog.TextBox2.Text
            ElseIf loadedRules.Count > 0 Then
                TextBox8.Text = loadedRules(0)
            End If
        End If

        ' Заполнение шапки таблицы, для datagridview
        'dt.Clear()
        'dt.Columns.Clear()
        'dt.Columns.Add("Имя терма")
        'dt.Columns.Add("Значение")
        'dt.Columns.Add("Тип")
        'dt.TableName = LVars(lastIndex).Name
        'Dim list1 As New String("")
        'For Each vr As LTerm In LVars(lastIndex)

        '    'добавляем значения в таблицу диалога

        '    For Each elt As El In vr.Elems
        '        list1 = list1 & elt.y.ToString & "/" & elt.x.ToString & ";"
        '    Next
        '    dt.Rows.Add(vr.Name, list1, vr.Type)
        '    list1 = ""
        'Next
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs)


    End Sub

    Private Sub Button23_Click(sender As Object, e As EventArgs) Handles Button23.Click
        If loadedRules.Count = 0 Then
            MsgBox("Список правил пуст. Соберите правила или загрузите пресет.")
            Exit Sub
        End If

        Using picker As New Form()
            picker.Text = "Правила"
            picker.StartPosition = FormStartPosition.CenterParent
            picker.ClientSize = New Size(520, 280)
            picker.FormBorderStyle = FormBorderStyle.FixedDialog
            picker.MinimizeBox = False
            picker.MaximizeBox = False

            Dim list As New ListBox With {.Dock = DockStyle.Fill}
            For Each rule In loadedRules
                list.Items.Add(rule)
            Next
            Dim choose As New Button With {.Text = "Выбрать", .Dock = DockStyle.Bottom, .Height = 32}
            AddHandler choose.Click, Sub()
                                          If list.SelectedIndex >= 0 Then
                                              TextBox8.Text = loadedRules(list.SelectedIndex)
                                              picker.DialogResult = DialogResult.OK
                                          End If
                                      End Sub
            AddHandler list.DoubleClick, Sub() choose.PerformClick()
            picker.Controls.Add(list)
            picker.Controls.Add(choose)
            picker.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        NotifyIcon1.Visible = False
    End Sub

    Private Function PresetsFolder() As String
        Dim folder = IO.Path.Combine(Application.StartupPath, "presets")
        IO.Directory.CreateDirectory(folder)
        Return folder
    End Function

    Private Sub Button24_Click(sender As Object, e As EventArgs) Handles Button24.Click
        Using dialog As New SaveFileDialog()
            dialog.Title = "Сохранить пресет"
            dialog.Filter = "JSON (*.json)|*.json|All files (*.*)|*.*"
            dialog.DefaultExt = "json"
            dialog.AddExtension = True
            dialog.OverwritePrompt = True
            Dim folder = PresetsFolder()
            dialog.InitialDirectory = folder
            dialog.FileName = IO.Path.Combine(folder, "preset.json")
            If dialog.ShowDialog() <> DialogResult.OK Then Exit Sub
            Try
                Dim presetName = IO.Path.GetFileNameWithoutExtension(dialog.FileName)
                Dim rules = CollectRules()
                KnowledgeBaseExporter.ExportToJson(LVars, dialog.FileName, presetName, TextBox8.Text, rules)
                loadedRules = rules
                MsgBox("Пресет сохранён: " & dialog.FileName)
            Catch ex As Exception
                MsgBox("Ошибка сохранения: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Function CollectRules() As List(Of String)
        Dim rules As New List(Of String)
        For Each rule In RuleDialog.GetRules()
            If Not rules.Contains(rule) Then rules.Add(rule)
        Next
        For Each rule In loadedRules
            If Not rules.Contains(rule) Then rules.Add(rule)
        Next
        Dim current = TextBox8.Text.Trim()
        If current <> "" AndAlso Not rules.Contains(current) Then rules.Add(current)
        Return rules
    End Function

    Private Sub LoadRulesButton_Click(sender As Object, e As EventArgs)
        Using dialog As New OpenFileDialog()
            dialog.Filter = "JSON (*.json)|*.json|All files (*.*)|*.*"
            dialog.Title = "Загрузить правила"
            dialog.InitialDirectory = PresetsFolder()
            If dialog.ShowDialog() <> DialogResult.OK Then Exit Sub
            Try
                ApplyPreset(KnowledgeBaseExporter.LoadPreset(dialog.FileName, LVars))
                MsgBox("Загружено правил: " & loadedRules.Count.ToString())
            Catch ex As Exception
                MsgBox("Ошибка загрузки: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub ApplyPreset(preset As PresetData)
        loadedRules = New List(Of String)(preset.Rules)
        RuleDialog.SetRules(loadedRules)
        TextBox8.Text = preset.Rule

        ComboBox1.Items.Clear()
        For Each variable As Lvar In LVars
            ComboBox1.Items.Add(variable.Name)
        Next
        If ComboBox1.Items.Count > 0 Then
            ComboBox1.SelectedIndex = 0
            lastIndex = 0
            ComboBox1_SelectedIndexChanged(Me, EventArgs.Empty)
        End If
    End Sub

    Private Sub ImportKnowledgeBase()
        Using dialog As New OpenFileDialog()
            dialog.Filter = "JSON (*.json)|*.json|All files (*.*)|*.*"
            If dialog.ShowDialog() <> DialogResult.OK Then Exit Sub
            Try
                KnowledgeBaseExporter.ImportFromJson(LVars, dialog.FileName)
                ComboBox1.Items.Clear()
                For Each variable As Lvar In LVars
                    ComboBox1.Items.Add(variable.Name)
                Next
                If ComboBox1.Items.Count > 0 Then
                    ComboBox1.SelectedIndex = 0
                    lastIndex = 0
                End If
                ComboBox1_SelectedIndexChanged(Me, EventArgs.Empty)
                MsgBox("База знаний импортирована: " & dialog.FileName)
            Catch ex As Exception
                MsgBox("Ошибка импорта: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
