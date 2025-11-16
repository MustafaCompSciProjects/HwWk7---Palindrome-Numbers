Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Hello World!")
        Dim listOfPalindromes As New List(Of Integer)



        For ii = 999 To 100 Step -1
            For i = 999 To 100 Step -1
                Dim numProduct As Integer = i * ii

                If numProduct.ToString = StrReverse(numProduct.ToString) Then
                    listOfPalindromes.Add(numProduct)
                End If
            Next

        Next

        listOfPalindromes.Sort()
        Console.WriteLine(listOfPalindromes(listOfPalindromes.Count - 1))

    End Sub
End Module
