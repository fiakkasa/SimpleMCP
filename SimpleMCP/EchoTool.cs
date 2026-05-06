using System.ComponentModel;
using ModelContextProtocol.Server;

namespace SimpleMCP;

[McpServerToolType]
public static class EchoTool
{
    [
        McpServerTool(Name = "echo"),
        Description("Echoes the message back to the client.")
    ]
    public static string Echo([Description("Message to echo")] string message) =>
        $"hello {message}";
}
