Imports System
Imports System.Collections.Generic
Imports System.IO
Imports FuzzyToolDotNetLib
Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass()>
Public Class FuzzyEngineTests

    <TestMethod()>
    Public Sub ZTerm_IsOneOnTheLeftAndZeroOnTheRight()
        Dim variable As New Lvar()
        variable.AddZTerm("low", 0, 10)

        Assert.AreEqual(1.0, CDbl(variable(0).GetAlgn(-1)), 0.001)
        Assert.AreEqual(1.0, CDbl(variable(0).GetAlgn(0)), 0.001)
        Assert.AreEqual(0.5, CDbl(variable(0).GetAlgn(5)), 0.001)
        Assert.AreEqual(0.0, CDbl(variable(0).GetAlgn(10)), 0.001)
    End Sub

    <TestMethod()>
    Public Sub STerm_RisesFromZeroToOne()
        Dim variable As New Lvar()
        variable.AddSTerm("high", 0, 10)

        Assert.AreEqual(0.0, CDbl(variable(0).GetAlgn(0)), 0.001)
        Assert.AreEqual(0.5, CDbl(variable(0).GetAlgn(5)), 0.001)
        Assert.AreEqual(1.0, CDbl(variable(0).GetAlgn(10)), 0.001)
    End Sub

    <TestMethod()>
    Public Sub TriangleAndTrapezoid_PeakAtOne()
        Dim variable As New Lvar()
        variable.AddLTerm("mid", 0, 5, 10)
        variable.AddPTerm("flat", 0, 2, 8, 10)

        Assert.AreEqual(1.0, CDbl(variable(0).GetAlgn(5)), 0.001)
        Assert.AreEqual(0.0, CDbl(variable(0).GetAlgn(0)), 0.001)
        Assert.AreEqual(1.0, CDbl(variable(1).GetAlgn(5)), 0.001)
        Assert.AreEqual(0.0, CDbl(variable(1).GetAlgn(0)), 0.001)
    End Sub

    <TestMethod()>
    Public Sub GetAlgnSup_TruncatesByFiringDegree()
        Dim variable As New Lvar()
        variable.AddSTerm("high", 0, 10)

        Assert.AreEqual(0.4, CDbl(variable(0).GetAlgnSup(10, 0.4)), 0.001)
        Assert.AreEqual(0.0, CDbl(variable(0).GetAlgnSup(10, -1)), 0.001)
    End Sub

    <TestMethod()>
    Public Sub Calculator_AppliesMinBeforeMax()
        Assert.AreEqual(0.4, FuzzyCalculator.Calc("0.8 * 0.4 + 0.2"), 0.001)
        Assert.AreEqual(0.7, FuzzyCalculator.Calc("0.3 + 0.7"), 0.001)
        Assert.AreEqual(0.2, FuzzyCalculator.Calc("0.2 * 0.9 * 0.5"), 0.001)
    End Sub

    <TestMethod()>
    Public Sub RuleParser_SplitsAntecedentAndOperators()
        Dim base As LVarBase = SampleBase()
        Dim rule As ParsedRule = RuleParser.Parse(New String() {"Temp.cold", "and", "Load.high", "then", "Fan.fast"}, base)

        Assert.AreEqual(3, rule.Antecedent.Count)
        Assert.AreEqual(FuzzyEngine.OpAnd, rule.Antecedent(1).var)
        Assert.AreEqual(1, rule.Consequent.Count)
        Assert.AreEqual("Fan", base(rule.Consequent(0).var).Name)
    End Sub

    <TestMethod()>
    Public Sub RuleParser_RejectsUnknownVariable()
        Dim base As LVarBase = SampleBase()
        Try
            RuleParser.Parse(New String() {"Missing.cold", "then", "Fan.fast"}, base)
            Assert.Fail("Ожидалось исключение для неизвестной переменной.")
        Catch ex As ArgumentException
            StringAssert.Contains(ex.Message, "Missing")
        End Try
    End Sub

    <TestMethod()>
    Public Sub Inference_FiringDegreeFollowsAntecedent()
        Dim base As LVarBase = SampleBase()
        Dim rule As ParsedRule = RuleParser.Parse(New String() {"Temp.cold", "then", "Fan.fast"}, base)
        Dim series As InferenceSeries = InferenceEngine.BuildConsequentSeries(base, rule.Antecedent, rule.Consequent(0), 0, 2)

        Assert.AreEqual(1.0, series.FiringDegree, 0.001)
        Assert.IsTrue(series.Points.Count > 1)
        Assert.AreEqual(series.Points(series.Points.Count \ 2).Key, series.DefuzzifiedValue, 5)
    End Sub

    <TestMethod()>
    Public Sub AggregateMax_KeepsHigherMembership()
        Dim first As New InferenceSeries()
        first.Points.Add(New KeyValuePair(Of Double, Double)(0, 0.2))
        first.Points.Add(New KeyValuePair(Of Double, Double)(1, 0.8))
        Dim second As New InferenceSeries()
        second.Points.Add(New KeyValuePair(Of Double, Double)(0, 0.7))
        second.Points.Add(New KeyValuePair(Of Double, Double)(1, 0.1))

        Dim aggregated As List(Of KeyValuePair(Of Double, Double)) = InferenceEngine.AggregateMax({first, second})
        Assert.AreEqual(0.7, aggregated(0).Value, 0.001)
        Assert.AreEqual(0.8, aggregated(1).Value, 0.001)
    End Sub

    <TestMethod()>
    Public Sub Defuzzifier_CentroidOfTriangleIsPeak()
        Dim points As New List(Of KeyValuePair(Of Double, Double)) From {
            New KeyValuePair(Of Double, Double)(0, 0),
            New KeyValuePair(Of Double, Double)(10, 1),
            New KeyValuePair(Of Double, Double)(20, 0)
        }

        Assert.AreEqual(10.0, Defuzzifier.Centroid(points), 0.1)
    End Sub

    <TestMethod()>
    Public Sub Norms_CoverMinProductAndLukasiewicz()
        Assert.AreEqual(0.4, FuzzyNorms.TNorm(TNormKind.Minimum, 0.4, 0.9), 0.001)
        Assert.AreEqual(0.2, FuzzyNorms.TNorm(TNormKind.Product, 0.5, 0.4), 0.001)
        Assert.AreEqual(0.0, FuzzyNorms.TNorm(TNormKind.Lukasiewicz, 0.2, 0.3), 0.001)
        Assert.AreEqual(0.9, FuzzyNorms.SNorm(SNormKind.Maximum, 0.4, 0.9), 0.001)
        Assert.AreEqual(0.7, FuzzyNorms.SNorm(SNormKind.ProbabilisticSum, 0.5, 0.4), 0.001)
        Assert.AreEqual(1.0, FuzzyNorms.SNorm(SNormKind.Lukasiewicz, 0.6, 0.7), 0.001)
    End Sub

    <TestMethod()>
    Public Sub Preset_RoundTripsVariablesAndRules()
        Dim source As LVarBase = SampleBase()
        Dim rules As New List(Of String) From {
            "Temp.cold then Fan.fast",
            "Load.high then Fan.fast"
        }
        Dim filePath = Path.Combine(Path.GetTempPath(), "fuzzy-preset-test.json")

        KnowledgeBaseExporter.ExportToJson(source, filePath, "demo", rules(0), rules)
        Dim loaded As New LVarBase()
        Dim preset As PresetData = KnowledgeBaseExporter.LoadPreset(filePath, loaded)

        Assert.AreEqual(3, loaded.Count)
        Assert.AreEqual("Temp", loaded(0).Name)
        Assert.AreEqual("cold", loaded(0)(0).Name)
        Assert.AreEqual(2, preset.Rules.Count)
        Assert.AreEqual(rules(0), preset.Rule)
        Assert.AreEqual(0.5, CDbl(loaded(0)(0).GetAlgn(5)), 0.001)
    End Sub

    Private Shared Function SampleBase() As LVarBase
        Dim base As New LVarBase()
        Dim temperature As New Lvar With {.Name = "Temp", .Antecedent = True}
        temperature.AddZTerm("cold", 0, 10)
        base.Add(temperature)

        Dim load As New Lvar With {.Name = "Load", .Antecedent = True}
        load.AddSTerm("high", 0, 10)
        base.Add(load)

        Dim fan As New Lvar With {.Name = "Fan", .Antecedent = False}
        fan.AddSTerm("fast", 0, 10)
        base.Add(fan)
        Return base
    End Function

End Class
