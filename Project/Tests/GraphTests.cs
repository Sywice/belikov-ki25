using FuelPriceNamespace;

public class GraphTests
{
    [Fact]
    public void BuildAndReturnMatrix_TwoDirectedEdges_ReturnsSignedMatrix()
    {
        var graph = new Graph();
        graph.ParseLines(["A -> B", "B -> C"]);

        int[,] matrix = graph.BuildAndReturnMatrix();

        Assert.Equal(3, matrix.GetLength(0));
        Assert.Equal(2, matrix.GetLength(1));

        Assert.Equal(1, matrix[0, 0]);
        Assert.Equal(-1, matrix[1, 0]);
        Assert.Equal(0, matrix[2, 0]);

        Assert.Equal(0, matrix[0, 1]);
        Assert.Equal(1, matrix[1, 1]);
        Assert.Equal(-1, matrix[2, 1]);
    }

    [Fact]
    public void BuildAndReturnMatrix_Loop_ReturnsTwoInSingleCell()
    {
        var graph = new Graph();
        graph.ProcessLine("A -> A");

        int[,] matrix = graph.BuildAndReturnMatrix();

        Assert.Equal(1, matrix.GetLength(0));
        Assert.Equal(1, matrix.GetLength(1));
        Assert.Equal(2, matrix[0, 0]);
    }

    [Fact]
    public void BuildAndReturnMatrix_RepeatedEdge_KeepsBothColumns()
    {
        var graph = new Graph();
        graph.ParseLines(["A -> B", "A -> B"]);

        int[,] matrix = graph.BuildAndReturnMatrix();

        Assert.Equal(2, matrix.GetLength(0));
        Assert.Equal(2, matrix.GetLength(1));
        Assert.Equal(1, matrix[0, 0]);
        Assert.Equal(-1, matrix[1, 0]);
        Assert.Equal(1, matrix[0, 1]);
        Assert.Equal(-1, matrix[1, 1]);
    }

    [Fact]
    public void BuildAndReturnMatrix_BlankLines_ReturnsEmptyMatrix()
    {
        var graph = new Graph();
        graph.ParseLines(["", "   "]);

        int[,] matrix = graph.BuildAndReturnMatrix();

        Assert.Equal(0, matrix.GetLength(0));
        Assert.Equal(0, matrix.GetLength(1));
    }

    [Theory]
    [InlineData("A -> B -> C")]
    [InlineData("A ->   ")]
    public void ProcessLine_InvalidEdge_ThrowsFormatException(string line)
    {
        var graph = new Graph();

        Assert.Throws<FormatException>(() => graph.ProcessLine(line));
    }
}
