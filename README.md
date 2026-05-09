# Simple MCP

Example of a ASP.NET API with MCP.

MCP enabled client.

ex. VS Code with GitHub Copilot Chat with config:

```json
{
  "servers": {
    "my-mcp-server-35719e71": {
      "url": "http://localhost:5121",
      "type": "sse"
      // , "headers": { "Authorization": "Bearer <auth_token>" }
    }
  },
  "inputs": []
}
```

## Example Prompts

- `using #weather_forecast present the data as a list`
- `using #reverse_echo broadcast 'Hello World' and show the result`

![Example](./example.png)

## Resources

- https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html
- https://www.nuget.org/packages/ModelContextProtocol
- https://amarozka.dev/build-mcp-server-dotnet/
