Imports System.Globalization

''' <summary>Нечёткий вывод: парсинг правил, вычисление, дефаззификация.</summary>
Public Module FuzzyEngine

    Public Const OpAnd As Integer = 5001
    Public Const OpOr As Integer = 5002

    Public Enum TNormKind
        Minimum
        Product
        Lukasiewicz
    End Enum

    Public Enum SNormKind
        Maximum
        ProbabilisticSum
        Lukasiewicz
    End Enum

    Public Class ParsedRule
        Public Antecedent As New List(Of TermIndex)
        Public Consequent As New List(Of TermIndex)
    End Class

    Public Class InferenceSeries
        Public Property Name As String
        Public Property FiringDegree As Double
        Public Property Points As New List(Of KeyValuePair(Of Double, Double))
        Public Property DefuzzifiedValue As Double
    End Class

    Public Class RuleParser

        Public Shared Function Parse(tokens As IEnumerable(Of String), lVars As LVarBase) As ParsedRule
            Dim result As New ParsedRule()
            Dim section As Integer = 0

            For Each rawToken As String In tokens
                Dim token As String = rawToken.Trim()
                If token.Length = 0 Then Continue For

                Dim lower = token.ToLowerInvariant()
                If lower = "and" Then
                    If section < 50 Then
                        result.Antecedent.Add(New TermIndex(OpAnd, OpAnd))
                    Else
                        result.Consequent.Add(New TermIndex(OpAnd, OpAnd))
                    End If
                ElseIf lower = "or" Then
                    If section < 50 Then
                        result.Antecedent.Add(New TermIndex(OpOr, OpOr))
                    Else
                        result.Consequent.Add(New TermIndex(OpOr, OpOr))
                    End If
                ElseIf lower = "then" Then
                    section = 50
                Else
                    Dim parts = token.Split("."c)
                    If parts.Length < 2 Then
                        Throw New ArgumentException("Ожидается формат Variable.Term, получено: " & token)
                    End If

                    Dim varIndex = lVars.IndexByName(parts(0))
                    If varIndex < 0 Then
                        Throw New ArgumentException("Не найдена переменная: " & parts(0))
                    End If

                    Dim termIndex = lVars(varIndex).IndexByName(parts(1))
                    If termIndex < 0 Then
                        Throw New ArgumentException("Не найден терм: " & parts(1))
                    End If

                    If section < 50 Then
                        result.Antecedent.Add(New TermIndex(varIndex, termIndex))
                    Else
                        result.Consequent.Add(New TermIndex(varIndex, termIndex))
                    End If
                End If
            Next

            Return result
        End Function

        Public Shared Function Validate(lVars As LVarBase, acds As List(Of TermIndex), cvnts As List(Of TermIndex)) As String
            For Each item As TermIndex In acds
                If item.var < 5000 AndAlso lVars(item.var).Count < 1 Then
                    Return "Не найдено термов во входной лингвистической переменной."
                End If
            Next

            For Each item As TermIndex In cvnts
                If item.var < 5000 AndAlso lVars(item.var).Count < 1 Then
                    Return "Не найдено термов в выходной лингвистической переменной."
                End If
            Next

            Return Nothing
        End Function
    End Class

    Public Class FuzzyCalculator

        Private Shared Function ParseInvariant(value As String) As Double
            Return Double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture)
        End Function

        Public Shared Function Calc(expression As String) As Double
            Dim tokens = expression.Split({" "c, vbTab}, StringSplitOptions.RemoveEmptyEntries)
            If tokens.Length = 0 Then Return 0

            Dim multiplyIndex = Array.IndexOf(tokens, "*")
            If multiplyIndex > 0 AndAlso multiplyIndex < tokens.Length - 1 Then
                Dim left = ParseInvariant(tokens(multiplyIndex - 1))
                Dim right = ParseInvariant(tokens(multiplyIndex + 1))
                Dim reduced = ReplacePair(tokens, multiplyIndex, MinV(left, right).ToString(CultureInfo.InvariantCulture))
                Return Calc(reduced)
            End If

            Dim addIndex = Array.IndexOf(tokens, "+")
            If addIndex > 0 AndAlso addIndex < tokens.Length - 1 Then
                Dim left = ParseInvariant(tokens(addIndex - 1))
                Dim right = ParseInvariant(tokens(addIndex + 1))
                Dim reduced = ReplacePair(tokens, addIndex, MaxV(left, right).ToString(CultureInfo.InvariantCulture))
                Return Calc(reduced)
            End If

            Return ParseInvariant(tokens(0))
        End Function

        Private Shared Function ReplacePair(tokens As String(), operatorIndex As Integer, replacement As String) As String
            Dim builder As New System.Text.StringBuilder()
            For i As Integer = 0 To tokens.Length - 1
                If i = operatorIndex - 1 Then
                    builder.Append(replacement)
                ElseIf i = operatorIndex OrElse i = operatorIndex + 1 Then
                    Continue For
                Else
                    If builder.Length > 0 Then builder.Append(" "c)
                    builder.Append(tokens(i))
                End If
            Next
            Return builder.ToString()
        End Function

        Public Shared Function BuildAntecedentExpression(acds As List(Of TermIndex), lVars As LVarBase, x As Double) As String
            Dim builder As New System.Text.StringBuilder()
            For Each item As TermIndex In acds
                If item.var < 5000 Then
                    Dim membership As Double = lVars(item.var)(item.term).GetAlgn(x)
                    builder.Append(" ")
                    builder.Append(membership.ToString(CultureInfo.InvariantCulture))
                ElseIf item.var = OpAnd Then
                    builder.Append(" *")
                ElseIf item.var = OpOr Then
                    builder.Append(" +")
                End If
            Next
            Return builder.ToString().Trim()
        End Function

        Public Shared Function EvaluateAntecedent(acds As List(Of TermIndex), lVars As LVarBase, x As Double) As Double
            Dim expression = BuildAntecedentExpression(acds, lVars, x)
            If expression.Length = 0 Then Return 0
            Return Calc(expression)
        End Function
    End Class

    Public Class Defuzzifier

        Public Shared Function Centroid(points As IEnumerable(Of KeyValuePair(Of Double, Double))) As Double
            Dim numerator As Double = 0
            Dim denominator As Double = 0

            For Each point In points
                numerator += point.Key * point.Value
                denominator += point.Value
            Next

            If denominator <= 0 Then Return 0
            Return numerator / denominator
        End Function

        Public Shared Function Bisector(points As List(Of KeyValuePair(Of Double, Double))) As Double
            If points Is Nothing OrElse points.Count = 0 Then Return 0

            Dim totalArea As Double = 0
            For i As Integer = 0 To points.Count - 2
                Dim x1 = points(i).Key
                Dim y1 = points(i).Value
                Dim x2 = points(i + 1).Key
                Dim y2 = points(i + 1).Value
                totalArea += (x2 - x1) * (y1 + y2) / 2
            Next

            If totalArea <= 0 Then Return points(0).Key

            Dim halfArea = totalArea / 2
            Dim accumulated As Double = 0
            For i As Integer = 0 To points.Count - 2
                Dim x1 = points(i).Key
                Dim y1 = points(i).Value
                Dim x2 = points(i + 1).Key
                Dim y2 = points(i + 1).Value
                Dim segmentArea = (x2 - x1) * (y1 + y2) / 2
                If accumulated + segmentArea >= halfArea Then
                    Dim remaining = halfArea - accumulated
                    Dim avgHeight = (y1 + y2) / 2
                    If avgHeight <= 0 Then Return x1
                    Return x1 + remaining / avgHeight
                End If
                accumulated += segmentArea
            Next

            Return points(points.Count - 1).Key
        End Function
    End Class

    Public Class FuzzyNorms

        Public Shared Function TNorm(kind As TNormKind, a As Double, b As Double) As Double
            Select Case kind
                Case TNormKind.Product
                    Return a * b
                Case TNormKind.Lukasiewicz
                    Return Math.Max(0, a + b - 1)
                Case Else
                    Return MinV(a, b)
            End Select
        End Function

        Public Shared Function SNorm(kind As SNormKind, a As Double, b As Double) As Double
            Select Case kind
                Case SNormKind.ProbabilisticSum
                    Return a + b - a * b
                Case SNormKind.Lukasiewicz
                    Return Math.Min(1, a + b)
                Case Else
                    Return MaxV(a, b)
            End Select
        End Function

        Public Shared Function TNormSeries(kind As TNormKind, values As IEnumerable(Of Double)) As Double
            Dim result As Double = 1
            Dim hasValue = False
            For Each value In values
                If Not hasValue Then
                    result = value
                    hasValue = True
                Else
                    result = TNorm(kind, result, value)
                End If
            Next
            Return If(hasValue, result, 0)
        End Function

        Public Shared Function SNormSeries(kind As SNormKind, values As IEnumerable(Of Double)) As Double
            Dim result As Double = 0
            For Each value In values
                result = SNorm(kind, result, value)
            Next
            Return result
        End Function
    End Class

    Public Class InferenceEngine

        Public Shared Function BuildConsequentSeries(
            lVars As LVarBase,
            acds As List(Of TermIndex),
            consequent As TermIndex,
            inputX As Double,
            stepSize As Double) As InferenceSeries

            Dim domain = lVars(consequent.var).GetDomDef()
            Dim firingDegree = FuzzyCalculator.EvaluateAntecedent(acds, lVars, inputX)
            Dim term = lVars(consequent.var)(consequent.term)
            Dim series As New InferenceSeries With {
                .Name = lVars(consequent.var).Name & "." & term.Name,
                .FiringDegree = firingDegree
            }

            Dim j As Double = domain.v0
            While j <= domain.v1
                series.Points.Add(New KeyValuePair(Of Double, Double)(j, term.GetAlgnSup(j, firingDegree)))
                j += stepSize
            End While

            series.DefuzzifiedValue = Defuzzifier.Centroid(series.Points)
            Return series
        End Function

        Public Shared Function InferAll(
            lVars As LVarBase,
            acds As List(Of TermIndex),
            cvnts As List(Of TermIndex),
            inputX As Double,
            stepSize As Double) As List(Of InferenceSeries)

            Dim results As New List(Of InferenceSeries)
            For Each consequent As TermIndex In cvnts
                If consequent.var < 5000 Then
                    results.Add(BuildConsequentSeries(lVars, acds, consequent, inputX, stepSize))
                End If
            Next
            Return results
        End Function

        Public Shared Function AggregateMax(seriesList As IEnumerable(Of InferenceSeries)) As List(Of KeyValuePair(Of Double, Double))
            Dim aggregated As New Dictionary(Of Double, Double)

            For Each series In seriesList
                For Each point In series.Points
                    If aggregated.ContainsKey(point.Key) Then
                        aggregated(point.Key) = MaxV(aggregated(point.Key), point.Value)
                    Else
                        aggregated(point.Key) = point.Value
                    End If
                Next
            Next

            Return aggregated.OrderBy(Function(kvp) kvp.Key).ToList()
        End Function
    End Class

End Module
