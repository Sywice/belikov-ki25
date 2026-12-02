using FuelPriceNamespace;

public class GraphTests
{
    [Fact]
    public void BuildAndReturnMatrix_UsesSignedColumnsAndMarksLoops()
    {
        var graph = new Graph();

        graph.ParseLines(["A -> B", "B -> B", "B -> C", "A -> B"]);
        int[,] matrix = graph.BuildAndReturnMatrix();

        Assert.Equal(3, matrix.GetLength(0));
        Assert.Equal(4, matrix.GetLength(1));
        Assert.Equal(
            new[] { 1, 0, 0, 1, -1, 2, 1, -1, 0, 0, -1, 0 },
            matrix.Cast<int>().ToArray());
    }

    [Theory]
    [InlineData("A -> B -> C")]
    [InlineData("A ->   ")]
    public void ProcessLine_InvalidEdge_ThrowsFormatException(string line)
    {
        var graph = new Graph();

        Assert.Throws<FormatException>(() => graph.ProcessLine(line));
    }

    [Fact]
    public void ReadFile_ReplacesPreviouslyLoadedEdges()
    {
        DirectoryInfo directory = Directory.CreateTempSubdirectory("graph-tests-");
        try
        {
            string path = Path.Combine(directory.FullName, "graph.txt");
            var graph = new Graph();
            File.WriteAllText(path, "A -> B\nB -> C");
            graph.ReadFile(path);
            Assert.Equal(3, graph.BuildAndReturnMatrix().GetLength(0));

            File.WriteAllText(path, "D -> D");
            graph.ReadFile(path);

            int[,] matrix = graph.BuildAndReturnMatrix();
            Assert.Equal(1, matrix.GetLength(0));
            Assert.Equal(1, matrix.GetLength(1));
            Assert.Equal(2, matrix[0, 0]);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void ReadFile_MissingFile_ThrowsFileNotFoundException()
    {
        DirectoryInfo directory = Directory.CreateTempSubdirectory("graph-tests-");
        try
        {
            string path = Path.Combine(directory.FullName, "missing.txt");
            var graph = new Graph();

            FileNotFoundException error = Assert.Throws<FileNotFoundException>(() => graph.ReadFile(path));

            Assert.Equal(path, error.FileName);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
