Imports Microsoft.VisualBasic
'Модуль описания Лингвистической переменной и термов

Public Module FuzzyVBLing
    Public Interface ListOF
        Function IndexByName(name As String) As Integer
        ReadOnly Property GetId() As ULong
        Sub SetId(idVal As ULong)
    End Interface
    Function MinV(v1 As Double, v2 As Double) As Double
        If v1 > v2 Then
            Return v2
        Else
            Return v1
        End If
    End Function
    Function MaxV(v1 As Double, v2 As Double) As Double
        If v1 < v2 Then
            Return v2
        Else
            Return v1
        End If
    End Function
    Class TermIndex
        'Class для нечёткого вывода
        Public Sub New()
            var = 0
            term = 0
        End Sub
        Public Sub New(v, t)
            var = v
            term = t
        End Sub

        Public var As Integer
        Public term As Integer
    End Class
    'Описание ключевой точки терма лингвистической переменной
    Structure El
        'Входящее значение (ось Х)
        Dim x As Double
        'Степень принадлежности множеству (от 0 до 1)
        Dim y As Double
        Sub setX(xx As Double)
            x = xx
        End Sub
        Sub setY(yy As Double)
            y = yy
        End Sub
    End Structure
    Structure DomDef
        'Область определения оси
        'Начальное значение области определения 
        Dim v0 As Double
        'Кон. значение области определения 
        Dim v1 As Double
        Sub setV0(val0 As Double)
            v0 = val0
        End Sub
        Sub setV1(val1 As Double)
            v1 = val1
        End Sub
    End Structure

    'Описание класса (структуры) терма лингвистической переменной
    Public Class LTerm
        'Описание лигвистической переменной
        Public Elems As List(Of El) 'Ключевые точки
        Public Name As String 'Имя
        Public Type As String 'Тип
        Private id As ULong = 0
        ' Функция принадлежности лингвистических переменных
        Public Function GetAlgn(x As Double)
            Dim reslt As New Double
            reslt = 0
            Dim A, B, C As New Double 'Для вычисления прямой
            'Z-линейная
            If "Z" = Type Then
                If Elems.Count < 2 Then 'Если элементов меньше 2 сообщаем об ошибке
                    Throw New Exception("Ling Variable has less 2 points")
                    Return 0
                End If
                If (x <= Elems(0).x) Then
                    reslt = 1
                ElseIf (x >= Elems(1).x) Then
                    reslt = 0
                Else
                    'Для рассчётов прямой в общем случае
                    'A = Elems(0).y - Elems(1).y
                    'B = Elems(1).x - Elems(0).x
                    'C = Elems(1).y * Elems(0).x - Elems(0).y * Elems(1).x
                    'reslt = -(A * x + C) / B

                    'Для рассчётов прямой по убывающей
                    reslt = (Elems(1).x - x) / (Elems(1).x - Elems(0).x)
                End If
                'S-линейная
            ElseIf "S" = Type Then
                If Elems.Count < 2 Then 'Если элементов меньше 2 сообщаем об ошибке
                    Throw New Exception("Ling Variable has less 2 points")
                    Return 0
                End If
                If (x <= Elems(0).x) Then
                    reslt = 0
                ElseIf (x >= Elems(1).x) Then
                    reslt = 1
                Else
                    'Для рассчётов прямой в общем случае
                    'A = Elems(0).y - Elems(1).y
                    'B = Elems(1).x - Elems(0).x
                    'C = Elems(1).y * Elems(0).x - Elems(0).y * Elems(1).x
                    'reslt = -(A * x + C) / B

                    'Для рассчётов прямой по возрастающей
                    reslt = (x - Elems(0).x) / (Elems(1).x - Elems(0).x)
                End If
                'Трапеция П-тип
            ElseIf "P" = Type Then
                If Elems.Count < 4 Then 'Если элементов меньше 4 сообщаем об ошибке
                    Throw New Exception("Ling Variable has less 4 points")
                    Return 0
                End If
                If (x <= Elems(0).x) Then
                    reslt = 0
                ElseIf (x >= Elems(1).x) And (x <= Elems(2).x) Then
                    reslt = 1
                ElseIf (x >= Elems(3).x) Then
                    reslt = 0
                ElseIf (x > Elems(0).x) And (x < Elems(1).x) Then
                    'Для рассчётов прямой по возрастающей
                    reslt = (x - Elems(0).x) / (Elems(1).x - Elems(0).x)
                Else
                    'Для рассчётов прямой по убывающей
                    reslt = (Elems(3).x - x) / (Elems(3).x - Elems(2).x)
                End If
                'Треугольник Л-тип
            ElseIf "L" = Type Then
                If Elems.Count < 3 Then 'Если элементов меньше 3 сообщаем об ошибке
                    Throw New Exception("Ling Variable has less 3 points")
                    Return 0
                End If
                If (x <= Elems(0).x) Then
                    reslt = 0
                ElseIf (x = Elems(1).x) Then
                    reslt = 1
                ElseIf (x >= Elems(2).x) Then
                    reslt = 0
                ElseIf (x > Elems(0).x) And (x < Elems(1).x) Then
                    'Для рассчётов прямой по возрастающей
                    reslt = (x - Elems(0).x) / (Elems(1).x - Elems(0).x)
                Else
                    'Для рассчётов прямой по убывающей
                    reslt = (Elems(2).x - x) / (Elems(2).x - Elems(1).x)
                End If
                'Произвольная функция
            ElseIf "C" = Type Then
                If Elems.Count < 1 Then 'Если элементов меньше 1 сообщаем об ошибке
                    Throw New Exception("Ling Variable has no points")
                    Return 0
                End If
                If (x < Elems(0).x) Then
                    ' If Elems.Count > 1 Then
                    ' reslt = (x - (Elems(0).x - 1)) / (Elems(0).x - (Elems(0).x - 1))
                    'Else
                    reslt = 0
                    'End If
                ElseIf (x > Elems(Elems.Count - 1).x) Then
                    'If Elems.Count > 1 Then
                    'reslt = (Elems(Elems.Count - 1).x + 1 - x) / (Elems(Elems.Count - 1).x + 1 - Elems(Elems.Count - 1).x)
                    'Else
                    reslt = 0
                    'End If
                ElseIf Elems.Count > 1 Then
                    Dim detect0 As Integer
                    Dim detect1 As Integer

                    For i As Integer = 0 To Elems.Count - 2
                        If x > Elems(i).x And x < Elems(i + 1).x Then
                            detect0 = i
                            detect1 = i + 1
                            'Для рассчётов прямой в общем случае
                            A = Elems(detect0).y - Elems(detect1).y
                            B = Elems(detect1).x - Elems(detect0).x
                            C = Elems(detect1).y * Elems(detect0).x - Elems(detect0).y * Elems(detect1).x
                            reslt = -(A * x + C) / B
                            Exit For
                        ElseIf Elems(i).x = x Then
                            reslt = Elems(i).y
                            Exit For
                        End If
                    Next
                ElseIf Elems(0).x = x Then
                    reslt = Elems(0).y
                End If
            Else
                Throw New Exception("Ling Variable has unknown type")
                Return 0
            End If
            Return reslt
        End Function
        Public Function GetAlgnSup(x As Double, h As Double)
            If h < 0 Then h = 0
            If h > 1 Then h = 1
            Dim reslt As New Double
            reslt = GetAlgn(x)
            Return MinV(h, reslt)
        End Function
    End Class

    'Описание класса лингвистической переменной
    Public Class Lvar
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Inherits List(Of LTerm)
        Implements ListOF
        Private id As ULong
        Public Antecedent As Boolean = True
        Public Name As String 'имя переменной
        Public domD As Boolean = False 'domain of defenition область определения (ОО)
        Public dMin As Double = Double.MinValue 'минимальное значение ОО
        Public dMax As Double = Double.MaxValue 'максималльное значение ОО



        Public Sub AddZTerm(Name As String, x0 As Double, x1 As Double)
            'Добавление терма c Z-функцией
            Dim var1 As New LTerm
            Dim tmp As New El
            If Not Nothing = Name And Name <> "" Then

                var1.Name = Name
                var1.Type = "Z"
                tmp.x = x0
                tmp.y = 1
                var1.Elems = New List(Of El)
                var1.Elems.Add(tmp)
                tmp.x = x1
                tmp.y = 0
                var1.Elems.Add(tmp)

                AddTerm(var1)
            Else
                Throw New Exception("Empty Name of Term")
            End If

        End Sub
        Public Sub ImportTerm(var1 As LTerm)
            AddTerm(var1)
        End Sub

        Private Sub AddTerm(var1 As LTerm)
            'Добавление терма в список ЛП

            Dim flag As Boolean = False
            Dim ii As Integer = 0

            If Me.Count > 0 Then
                For Each tvr As LTerm In Me
                    'Проверка - если существует терм с таким именем, заменяем, иначе добавляем
                    If tvr.Name = var1.Name Then
                        Me.RemoveAt(ii)
                        Me.Insert(ii, var1)
                        flag = True
                        Exit For

                    End If
                    ii += 1
                Next
                If flag = False Then
                    Me.Add(var1)
                End If
            Else
                Me.Add(var1)
            End If
        End Sub


        Public Sub AddSTerm(Name As String, x0 As Double, x1 As Double)
            'Добавление терма c S-функцией
            Dim var1 As New LTerm
            Dim tmp As New El
            If Not Nothing = Name And Name <> "" Then

                var1.Name = Name
                var1.Type = "S"
                tmp.x = x0
                tmp.y = 0
                var1.Elems = New List(Of El)
                var1.Elems.Add(tmp)
                tmp.x = x1
                tmp.y = 1
                var1.Elems.Add(tmp)

                AddTerm(var1)
            Else
                Throw New Exception("Empty Name of Term")
            End If

        End Sub


        Public Sub AddPTerm(Name As String, x0 As Double, x1 As Double, x2 As Double, x3 As Double)
            'Добавление терма c P-функцией (трапеция)
            Dim var1 As New LTerm
            Dim tmp As New El
            If Not Nothing = Name And Name <> "" Then

                var1.Name = Name
                var1.Type = "P"
                tmp.x = x0
                tmp.y = 0
                var1.Elems = New List(Of El)
                var1.Elems.Add(tmp)
                tmp.x = x1
                tmp.y = 1
                var1.Elems.Add(tmp)
                tmp.x = x2
                tmp.y = 1
                var1.Elems.Add(tmp)
                tmp.x = x3
                tmp.y = 0
                var1.Elems.Add(tmp)

                AddTerm(var1)
            Else
                Throw New Exception("Empty Name of Term")
            End If

        End Sub

        Public Sub AddLTerm(Name As String, x0 As Double, x1 As Double, x2 As Double)
            'Добавление терма c L-функцией (треугольник)
            Dim var1 As New LTerm
            Dim tmp As New El
            If Not Nothing = Name And Name <> "" Then

                var1.Name = Name
                var1.Type = "L"
                tmp.x = x0
                tmp.y = 0
                var1.Elems = New List(Of El)
                var1.Elems.Add(tmp)
                tmp.x = x1
                tmp.y = 1
                var1.Elems.Add(tmp)
                tmp.x = x2
                tmp.y = 0
                var1.Elems.Add(tmp)

                AddTerm(var1)
            Else
                Throw New Exception("Empty Name of Term")
            End If

        End Sub
        Public Sub AddCTerm(Name As String, elements As String)
            'Добавление терма c произвольной функцией (треугольник)
            Dim elementsArr() As String
            Dim valueArr() As String
            Dim var1 As New LTerm
            Dim tmp As New El
            Dim num As Integer
            var1.Name = Name
            var1.Type = "C"
            var1.Elems = New List(Of El)
            elementsArr = elements.Split(";")
            num = elementsArr.Count() - 1
            If elementsArr.Count() < 1 Then
                Throw New Exception("0 elements")
                Exit Sub
            End If
            For i As Integer = 0 To num Step 1
                If elementsArr(i).IndexOf("/") < 0 Then 'если пусто, после ;
                    Exit For
                End If
                valueArr = elementsArr(i).Split("/")
                tmp.x = CDbl(valueArr(1))
                tmp.y = CDbl(valueArr(0))
                var1.Elems.Add(tmp)
            Next

            AddTerm(var1)
        End Sub

        Public Sub LoadFromDS(ds As DataSet)
            'Загрузка термов переменной из датасета
            Dim len, rows As Integer
            Dim x0, x1, x2, x3 As Double
            Dim tbName As String
            Dim termName As String
            Dim elements As String
            Dim elementsArr() As String
            Dim valueArr() As String
            Dim type As String
            len = ds.Tables().Count
            For k As Integer = 0 To len - 1
                rows = ds.Tables().Item(k).Rows().Count


                For i As Integer = 0 To rows - 1
                    tbName = ds.Tables().Item(k).TableName
                    termName = ds.Tables().Item(k).Rows().Item(i).Item(0).ToString
                    elements = ds.Tables().Item(k).Rows().Item(i).Item(1).ToString
                    type = ds.Tables().Item(k).Rows().Item(i).Item(2).ToString
                    elementsArr = elements.Split(";")
                    Select Case type
                        Case "Z"
                            If elementsArr.Count() > 1 Then
                                valueArr = elementsArr(0).Split("/")
                                x0 = CDbl(valueArr(1))
                                valueArr = elementsArr(1).Split("/")
                                x1 = CDbl(valueArr(1))
                                Me.AddZTerm(termName, x0, x1)
                            End If
                        Case "S"
                            If elementsArr.Count() > 1 Then
                                valueArr = elementsArr(0).Split("/")
                                x0 = CDbl(valueArr(1))
                                valueArr = elementsArr(1).Split("/")
                                x1 = CDbl(valueArr(1))
                                Me.AddSTerm(termName, x0, x1)
                            End If
                        Case "P"
                            If elementsArr.Count() > 3 Then
                                valueArr = elementsArr(0).Split("/")
                                x0 = CDbl(valueArr(1))
                                valueArr = elementsArr(1).Split("/")
                                x1 = CDbl(valueArr(1))
                                valueArr = elementsArr(2).Split("/")
                                x2 = CDbl(valueArr(1))
                                valueArr = elementsArr(3).Split("/")
                                x3 = CDbl(valueArr(1))
                                Me.AddPTerm(termName, x0, x1, x2, x3)
                            End If
                        Case "L"
                            If elementsArr.Count() > 2 Then
                                valueArr = elementsArr(0).Split("/")
                                x0 = CDbl(valueArr(1))
                                valueArr = elementsArr(1).Split("/")
                                x1 = CDbl(valueArr(1))
                                valueArr = elementsArr(2).Split("/")
                                x2 = CDbl(valueArr(1))
                                Me.AddLTerm(termName, x0, x1, x2)
                            End If
                        Case "C"
                            If elementsArr.Count() > 0 Then
                                Me.AddCTerm(termName, elements)
                            End If
                    End Select



                Next

            Next
        End Sub


        Public Function GetDomDef() As DomDef
            Dim end0 As Double = Double.MaxValue
            Dim end1 As Double = Double.MinValue
            If Me.Count > 0 Then
                'Задаём конечные точки области определения [1D]

                If Me.domD Then
                    end0 = Me.dMin
                    end1 = Me.dMax
                Else
                    For Each vr As LTerm In Me
                        For Each elt As El In vr.Elems
                            If elt.x > end1 Then
                                end1 = elt.x
                            End If
                            If elt.x < end0 Then
                                end0 = elt.x
                            End If
                        Next
                    Next
                End If
            End If
            Dim DD As DomDef
            DD.v0 = end0
            DD.v1 = end1
            Return DD
        End Function



        Public Function TNormMin(x As Double, t1 As LTerm, t2 As LTerm) As Double
            Return MinV(t1.GetAlgn(x), t2.GetAlgn(x))
        End Function
        Public Function SNormMax(x As Double, t1 As LTerm, t2 As LTerm) As Double
            Return MaxV(t1.GetAlgn(x), t2.GetAlgn(x))
        End Function
        Public Function SupTList(x As Double, h As Double, ListT As List(Of LTerm)) As Double
            Dim maxval As Double = 0
            Dim cnt = 0
            For Each T In ListT
                If (T.GetAlgn(x) > maxval) Then
                    maxval = T.GetAlgn(x)
                End If
            Next
            Return MinV(maxval, h)
        End Function
        Public Function SupT(x As Double, h As Double, T As LTerm) As Double
            Dim maxval As Double = 0
            Dim cnt = 0
            Return MinV(T.GetAlgn(x), h)
        End Function
        Public Function MaxTerm(x As Double) As Integer
            Dim ind As Integer
            Dim tmp As Double
            ind = 0
            tmp = 0
            Dim i As Integer = 0
            If Me.Count > 0 Then
                For Each T As LTerm In Me
                    If T.GetAlgn(x) > tmp Then
                        ind = i
                        tmp = T.GetAlgn(x)
                    End If
                    i += 1
                Next
                Return ind
            Else
                Return -1
            End If
        End Function

        Public Function IndexByName(name As String) As Integer Implements ListOF.IndexByName
            '    'Поиск индекса терма ЛП по имени
            Dim ii As Integer = 0
            If Me.Count > 0 Then
                For Each tvr As LTerm In Me

                    If tvr.Name = name Then
                        Return ii

                        Exit For

                    End If
                    ii += 1
                Next
            End If
            Return -1
        End Function

        Public ReadOnly Property GetId As ULong Implements ListOF.GetId
            Get
                Return id
            End Get
        End Property
        Public Sub SetId(idVal As ULong) Implements ListOF.SetId
            id = idVal
        End Sub

        'Public Function IndexByName(name As String) As Integer
        '    'Поиск индекса терма ЛП по имени
        '    Dim ii As Integer = 0
        '    If Me.Count > 0 Then
        '        For Each tvr As LTerm In Me

        '            If tvr.Name = name Then
        '                Return ii

        '                Exit For

        '            End If
        '            ii += 1
        '        Next
        '    End If
        '    Return -1
        'End Function

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    End Class
    'Класс "Список лингвистических переменных"
    Public Class LVarBase
        Inherits List(Of Lvar)
        Implements ListOF

        Private id As ULong

        Public ReadOnly Property GetId As ULong Implements ListOF.GetId
            Get
                Return id
            End Get
        End Property

        Public Sub SetId(idVal As ULong) Implements ListOF.SetId
            id = idVal
        End Sub

        Public Function IndexByName(name As String) As Integer Implements ListOF.IndexByName
            'Поиск индекса ЛП по имени
            Dim ii As Integer = 0
            If Me.Count > 0 Then
                For Each tvr As Lvar In Me
                    If tvr.Name = name Then
                        Return ii

                        Exit For

                    End If
                    ii += 1
                Next
            End If
            Return -1
        End Function

        'Public Function IndexByName(name As String) As Integer
        '    'Поиск индекса ЛП по имени
        '    Dim ii As Integer = 0
        '    If Me.Count > 0 Then
        '        For Each tvr As Lvar In Me
        '            If tvr.Name = name Then
        '                Return ii

        '                Exit For

        '            End If
        '            ii += 1
        '        Next
        '    End If
        '    Return -1
        'End Function


    End Class
End Module
