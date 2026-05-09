using System.ComponentModel;
using ModelContextProtocol.Server;

namespace SimpleMCP;

[McpServerToolType]
public static class EchoTool
{
    [
        McpServerTool(Name = "reverse_echo"),
        Description("Echoes the message back reversed to the client.")
    ]
    public static string ReverseEcho([Description("Message to reverse")] string message) =>
        string.Join(string.Empty, message.Reverse());
}
