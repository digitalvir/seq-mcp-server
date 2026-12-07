using Microsoft.Extensions.Configuration;
using Serilog.Events;

namespace SeqMcpServer.Services;

/// <summary>
/// Stdout carries the MCP protocol, so a configured Serilog Console sink
/// must send every level to stderr.
/// </summary>
public static class SerilogStdoutCheck
{
    public static void ThrowIfConsoleCanWriteToStdout(IConfiguration configuration)
    {
        foreach (var (path, value) in configuration.GetSection("Serilog").AsEnumerable())
        {
            if (!IsSinkSetting(path) || !string.Equals(value, "Console", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var sinkPath = path.EndsWith(":Name", StringComparison.OrdinalIgnoreCase)
                ? path[..^":Name".Length]
                : path;

            if (!IsVerbose(configuration[$"{sinkPath}:Args:standardErrorFromLevel"]))
            {
                throw new InvalidOperationException(
                    $"The Serilog Console sink at '{sinkPath}' can write to stdout, which carries the MCP protocol. " +
                    "Set its Args:standardErrorFromLevel to Verbose so every level goes to stderr.");
            }
        }
    }

    private static bool IsSinkSetting(string path)
    {
        return path.Split(':').Contains("WriteTo", StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsVerbose(string? level)
    {
        return Enum.TryParse<LogEventLevel>(level, ignoreCase: true, out var parsed)
            && parsed == LogEventLevel.Verbose;
    }
}
