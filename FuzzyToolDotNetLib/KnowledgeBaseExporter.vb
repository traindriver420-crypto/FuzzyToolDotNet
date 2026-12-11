Imports System.IO
Imports System.Text
Imports System.Globalization

Public Module KnowledgeBaseExporter

    Public Class PresetData
        Public Name As String = ""
        Public Rule As String = ""
        Public Rules As New List(Of String)
    End Class

    Public Sub ExportToJson(lVars As LVarBase, filePath As String, Optional presetName As String = "", Optional rule As String = "", Optional rules As IEnumerable(Of String) = Nothing)
        Dim ruleList As New List(Of String)
        If rules IsNot Nothing Then
            For Each item In rules
                If Not String.IsNullOrWhiteSpace(item) AndAlso Not ruleList.Contains(item) Then
                    ruleList.Add(item)
                End If
            Next
        End If
        If Not String.IsNullOrWhiteSpace(rule) AndAlso Not ruleList.Contains(rule) Then
            ruleList.Add(rule)
        End If

        Dim builder As New StringBuilder()
        builder.AppendLine("{")
        builder.Append("  ""name"": """).Append(EscapeJson(presetName)).AppendLine(""",")
        builder.Append("  ""rule"": """).Append(EscapeJson(rule)).AppendLine(""",")
        builder.AppendLine("  ""rules"": [")
        For i As Integer = 0 To ruleList.Count - 1
            builder.Append("    """).Append(EscapeJson(ruleList(i))).Append("""")
            If i < ruleList.Count - 1 Then builder.Append(",")
            builder.AppendLine()
        Next
        builder.AppendLine("  ],")
        builder.AppendLine("  ""variables"": [")

        For v As Integer = 0 To lVars.Count - 1
            Dim variable = lVars(v)
            builder.Append("    {")
            builder.Append("""name"": """).Append(EscapeJson(variable.Name)).Append(""", ")
            builder.Append("""antecedent"": ").Append(If(variable.Antecedent, "true", "false")).Append(", ")
            builder.Append("""domD"": ").Append(If(variable.domD, "true", "false")).Append(", ")
            builder.Append("""dMin"": ").Append(variable.dMin.ToString(CultureInfo.InvariantCulture)).Append(", ")
            builder.Append("""dMax"": ").Append(variable.dMax.ToString(CultureInfo.InvariantCulture)).Append(", ")
            builder.Append("""terms"": [")

            For t As Integer = 0 To variable.Count - 1
                Dim term = variable(t)
                builder.Append("{")
                builder.Append("""name"": """).Append(EscapeJson(term.Name)).Append(""", ")
                builder.Append("""type"": """).Append(EscapeJson(term.Type)).Append(""", ")
                builder.Append("""points"": [")
                For p As Integer = 0 To term.Elems.Count - 1
                    Dim el = term.Elems(p)
                    builder.Append("{""x"": ").Append(el.x.ToString(CultureInfo.InvariantCulture))
                    builder.Append(", ""y"": ").Append(el.y.ToString(CultureInfo.InvariantCulture)).Append("}")
                    If p < term.Elems.Count - 1 Then builder.Append(", ")
                Next
                builder.Append("]}")
                If t < variable.Count - 1 Then builder.Append(", ")
            Next

            builder.Append("]}")
            If v < lVars.Count - 1 Then builder.Append(",")
            builder.AppendLine()
        Next

        builder.AppendLine("  ]")
        builder.AppendLine("}")
        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8)
    End Sub

    Public Function SavePreset(presetName As String, rule As String, rules As IEnumerable(Of String), lVars As LVarBase) As String
        Dim safeName = SanitizeFileName(presetName)
        If safeName.Length = 0 Then
            Throw New ArgumentException("Имя пресета пустое.")
        End If

        Dim folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "presets")
        Directory.CreateDirectory(folder)
        Dim filePath = Path.Combine(folder, safeName & ".json")
        ExportToJson(lVars, filePath, presetName, rule, rules)
        Return filePath
    End Function

    Public Function LoadPreset(filePath As String, lVars As LVarBase) As PresetData
        ImportFromJson(lVars, filePath)
        Dim json = File.ReadAllText(filePath, Encoding.UTF8)
        Dim data As New PresetData With {
            .Name = ReadStringField(json, "name"),
            .Rule = ReadStringField(json, "rule"),
            .Rules = ReadStringArray(json, "rules")
        }
        If data.Rules.Count = 0 AndAlso Not String.IsNullOrWhiteSpace(data.Rule) Then
            data.Rules.Add(data.Rule)
        End If
        If String.IsNullOrWhiteSpace(data.Rule) AndAlso data.Rules.Count > 0 Then
            data.Rule = data.Rules(0)
        End If
        Return data
    End Function

    Private Function SanitizeFileName(value As String) As String
        Dim invalid = Path.GetInvalidFileNameChars()
        Dim builder As New StringBuilder()
        For Each ch In value.Trim()
            If invalid.Contains(ch) OrElse ch = "."c Then
                builder.Append("_"c)
            Else
                builder.Append(ch)
            End If
        Next
        Return builder.ToString().Trim()
    End Function

    Public Sub ImportFromJson(lVars As LVarBase, filePath As String)
        Dim json = File.ReadAllText(filePath, Encoding.UTF8)
        lVars.Clear()

        Dim variablesBlock = ExtractArray(json, """variables""")
        If String.IsNullOrEmpty(variablesBlock) Then
            Throw New InvalidDataException("JSON не содержит массив variables.")
        End If

        For Each variableJson In SplitTopLevelObjects(variablesBlock)
            Dim variable As New Lvar With {
                .Name = ReadStringField(variableJson, "name"),
                .Antecedent = ReadBoolField(variableJson, "antecedent", True),
                .domD = ReadBoolField(variableJson, "domD", False),
                .dMin = ReadDoubleField(variableJson, "dMin", Double.MinValue),
                .dMax = ReadDoubleField(variableJson, "dMax", Double.MaxValue)
            }

            Dim termsBlock = ExtractArray(variableJson, """terms""")
            For Each termJson In SplitTopLevelObjects(termsBlock)
                Dim term As New LTerm With {
                    .Name = ReadStringField(termJson, "name"),
                    .Type = ReadStringField(termJson, "type"),
                    .Elems = New List(Of El)
                }

                Dim pointsBlock = ExtractArray(termJson, """points""")
                For Each pointJson In SplitTopLevelObjects(pointsBlock)
                    Dim el As El
                    el.x = ReadDoubleField(pointJson, "x", 0)
                    el.y = ReadDoubleField(pointJson, "y", 0)
                    term.Elems.Add(el)
                Next

                variable.ImportTerm(term)
            Next

            lVars.Add(variable)
        Next
    End Sub

    Private Function EscapeJson(value As String) As String
        If value Is Nothing Then Return String.Empty
        Return value.Replace("\", "\\").Replace("""", "\""")
    End Function

    Private Function ExtractArray(json As String, fieldName As String) As String
        Dim marker = fieldName & ": ["
        Dim start = json.IndexOf(marker, StringComparison.Ordinal)
        If start < 0 Then Return String.Empty
        start += marker.Length

        Dim depth = 1
        Dim i = start
        While i < json.Length AndAlso depth > 0
            Select Case json(i)
                Case "["c
                    depth += 1
                Case "]"c
                    depth -= 1
            End Select
            i += 1
        End While

        Return json.Substring(start, i - start - 1)
    End Function

    Private Function SplitTopLevelObjects(arrayBody As String) As List(Of String)
        Dim items As New List(Of String)
        If String.IsNullOrWhiteSpace(arrayBody) Then Return items

        Dim depth = 0
        Dim start = -1
        For i As Integer = 0 To arrayBody.Length - 1
            Select Case arrayBody(i)
                Case "{"c
                    If depth = 0 Then start = i
                    depth += 1
                Case "}"c
                    depth -= 1
                    If depth = 0 AndAlso start >= 0 Then
                        items.Add(arrayBody.Substring(start, i - start + 1))
                        start = -1
                    End If
            End Select
        Next

        Return items
    End Function

    Private Function ReadStringField(json As String, fieldName As String) As String
        Dim marker = """" & fieldName & """: """
        Dim start = json.IndexOf(marker, StringComparison.Ordinal)
        If start < 0 Then Return String.Empty
        start += marker.Length

        Dim builder As New StringBuilder()
        Dim i = start
        While i < json.Length
            Dim ch = json(i)
            If ch = "\"c AndAlso i + 1 < json.Length Then
                builder.Append(json(i + 1))
                i += 2
                Continue While
            End If
            If ch = """"c Then Exit While
            builder.Append(ch)
            i += 1
        End While

        Return builder.ToString()
    End Function

    Private Function ReadBoolField(json As String, fieldName As String, defaultValue As Boolean) As Boolean
        Dim marker = """" & fieldName & """: "
        Dim start = json.IndexOf(marker, StringComparison.Ordinal)
        If start < 0 Then Return defaultValue
        start += marker.Length
        Dim tail = json.Substring(start).TrimStart()
        If tail.StartsWith("true", StringComparison.OrdinalIgnoreCase) Then Return True
        If tail.StartsWith("false", StringComparison.OrdinalIgnoreCase) Then Return False
        Return defaultValue
    End Function

    Private Function ReadDoubleField(json As String, fieldName As String, defaultValue As Double) As Double
        Dim marker = """" & fieldName & """: "
        Dim start = json.IndexOf(marker, StringComparison.Ordinal)
        If start < 0 Then Return defaultValue
        start += marker.Length

        Dim endIndex = start
        While endIndex < json.Length AndAlso "0123456789.-+eE".Contains(json(endIndex))
            endIndex += 1
        End While

        Dim token = json.Substring(start, endIndex - start)
        Dim parsed As Double
        If Double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, parsed) Then
            Return parsed
        End If
        Return defaultValue
    End Function

    Private Function ReadStringArray(json As String, fieldName As String) As List(Of String)
        Dim result As New List(Of String)
        Dim body = ExtractArray(json, """" & fieldName & """")
        If String.IsNullOrEmpty(body) Then Return result

        Dim i = 0
        While i < body.Length
            If body(i) = """"c Then
                i += 1
                Dim value As New StringBuilder()
                While i < body.Length
                    If body(i) = "\"c AndAlso i + 1 < body.Length Then
                        value.Append(body(i + 1))
                        i += 2
                        Continue While
                    End If
                    If body(i) = """"c Then
                        i += 1
                        Exit While
                    End If
                    value.Append(body(i))
                    i += 1
                End While
                result.Add(value.ToString())
            Else
                i += 1
            End If
        End While

        Return result
    End Function

End Module
