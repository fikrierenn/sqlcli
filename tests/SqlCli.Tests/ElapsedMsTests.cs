using System.Text.Json;
using SqlCli.Core;

namespace SqlCli.Tests;

// sql_query / export_query çıktısındaki "elapsedMs" alanı: geri uyumlu, yalnız süre verildiğinde yazılır.
public class ElapsedMsTests
{
    private static readonly List<string> Cols = ["a"];

    private static List<object?[]> Rows(int n) =>
        Enumerable.Range(0, n).Select(i => new object?[] { i }).ToList();

    [Fact]
    public void Serialize_WithElapsed_WritesElapsedMsNumber()
    {
        var json = McpServer.Serialize(Cols, Rows(2), false, elapsedMs: 1234);
        using var doc = JsonDocument.Parse(json);
        Assert.Equal(1234, doc.RootElement.GetProperty("elapsedMs").GetInt64());
    }

    [Fact]
    public void Serialize_KeepsExistingFields_ForOldClients()
    {
        var json = McpServer.Serialize(Cols, Rows(3), true, elapsedMs: 5);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        Assert.Equal(3, root.GetProperty("rowCount").GetInt32());
        Assert.True(root.GetProperty("truncated").GetBoolean());
        Assert.Equal(3, root.GetProperty("rows").GetArrayLength());
        Assert.Equal("a", root.GetProperty("columns")[0].GetString());
    }

    [Fact]
    public void Serialize_WithoutElapsed_OmitsField()
    {
        var json = McpServer.Serialize(Cols, Rows(1), false);
        using var doc = JsonDocument.Parse(json);
        Assert.False(doc.RootElement.TryGetProperty("elapsedMs", out _));
    }
}
