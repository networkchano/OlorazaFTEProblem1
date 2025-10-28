Imports System.Management.Instrumentation

Public Class Form1
    ' Sample data structure to hold artwork details
    Private Artworks As New List(Of Artwork) From {
        New Artwork("Painting", 500),
        New Artwork("Sculpture", 1200),
        New Artwork("Drawing", 300),
        New Artwork("Painting", 700),
        New Artwork("Sculpture", 1500)
    }

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Calculate total number of artworks
        Dim totalArtworks = Artworks.Count

        ' Calculate average artwork price
        Dim averagePrice = Artworks.Average(Function(a) a.Price)

        ' Find the highest priced artwork
        Dim highestPrice = Artworks.Max(Function(a) a.Price)

        ' Find the lowest priced artwork
        Dim lowestPrice = Artworks.Min(Function(a) a.Price)

        ' Count artworks per category
        Dim artworksPerCategory = Artworks.GroupBy(Function(a) a.Category).
                                           ToDictionary(Function(g) g.Key, Function(g) g.Count())

        ' Display results
        Dim result As String = $"Total number of artworks: {totalArtworks}" & vbCrLf &
                               $"Average artwork price: {averagePrice:C}" & vbCrLf &
                               $"Highest priced artwork: {highestPrice:C}" & vbCrLf &
                               $"Lowest priced artwork: {lowestPrice:C}" & vbCrLf &
                               "Number of artworks per category:" & vbCrLf

        For Each category In artworksPerCategory
            result &= $"{category.Key}: {category.Value}" & vbCrLf
        Next

        MessageBox.Show(result, "Artwork Analysis")
    End Sub
End Class

' Artwork class to represent an artwork
Public Class Artwork
    Public Property Category As String
    Public Property Price As Decimal

    Public Sub New(category As String, price As Decimal)
        Me.Category = category
        Me.Price = price
    End Sub
End Class
