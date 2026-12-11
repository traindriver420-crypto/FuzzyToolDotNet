Module Processes
    'Взято из LINQPad
    'Примеры из книги LINQ in Action

    <System.Runtime.CompilerServices.Extension()>
    Public Function TotalMemory(
        ByVal processes As IEnumerable(Of ProcessData)) _
        As Int64

        Dim result As Int64 = 0
        For Each process In processes
            result += process.Memory
        Next
        Return result
    End Function


    Class ProcessData
        Public Id As Int32
        Public Memory As Int64
        Public Name As String
    End Class




    Structure procs
        Dim TotalMemory As Double
        Dim Top2Memory As Double
        Dim Processes As List(Of ProcessData)
    End Structure


    Function DisplayProcesses(ByVal match As Func(Of Process, Boolean)) As procs
        ' implicitly-typed local variables
        Dim processes = New List(Of ProcessData)()
        For Each process In System.Diagnostics.Process.GetProcesses()
            If match(process) Then
                ' object initializers
                processes.Add(New ProcessData With {.Id = process.Id,
                .Name = process.ProcessName, .Memory = process.WorkingSet64})
            End If
        Next

        ' extension methods
        'Console.WriteLine("Total memory: {0} MB",
        'processes.TotalMemory() / 1024 / 1024)
        Dim top2Memory =
        processes _
            .OrderByDescending(Function(process) process.Memory) _
            .Take(2) _
            .Sum(Function(process) process.Memory) / 1024 / 1024
        'Console.WriteLine(
        '  "Memory consumed by the two most hungry processes: {0} MB",
        'top2Memory)

        ' anonymous types
        Dim results = New procs With {
        .TotalMemory = processes.TotalMemory() / 1024 / 1024,
        .Top2Memory = top2Memory,
        .Processes = processes}
        'results.Dump("With anonymous type")
        ' MsgBox(results.ToString)
        'processes.Dump("List<ProcessData>.Dump()")
        Return results
    End Function

End Module
'Using
'DisplayProcesses(Function(process) process.WorkingSet64 >= 20 * 1024 * 1024)