using Microsoft.Extensions.Configuration;
using SeqMcpServer.Services;

namespace SeqMcpServer.Tests;

public class SerilogStdoutCheckTests
{
    [Fact]
    public void ConsoleSinkWithDefaultOutput_IsRejected()
    {
        var configuration = Build(new()
        {
            ["Serilog:WriteTo:0:Name"] = "Console",
        });

        Assert.Throws<InvalidOperationException>(() => SerilogStdoutCheck.ThrowIfConsoleCanWriteToStdout(configuration));
    }

    [Fact]
    public void ConsoleSinkSendingEveryLevelToStderr_IsAllowed()
    {
        var configuration = Build(new()
        {
            ["Serilog:WriteTo:0:Name"] = "Console",
            ["Serilog:WriteTo:0:Args:standardErrorFromLevel"] = "Verbose",
        });

        SerilogStdoutCheck.ThrowIfConsoleCanWriteToStdout(configuration);
    }

    [Fact]
    public void SeqSink_IsAllowed()
    {
        var configuration = Build(new()
        {
            ["Serilog:WriteTo:0:Name"] = "Seq",
            ["Serilog:WriteTo:0:Args:serverUrl"] = "http://localhost:5341",
        });

        SerilogStdoutCheck.ThrowIfConsoleCanWriteToStdout(configuration);
    }

    private static IConfiguration Build(Dictionary<string, string?> settings)
    {
        return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }
}
