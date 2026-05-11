# Simple MCP

Example of a ASP.NET API with MCP.

MCP enabled client.

ex. VS Code with GitHub Copilot Chat with config:

```json
{
  "servers": {
    "local-simple-mcp-server": {
      "url": "http://localhost:5121",
      "type": "sse"
      // , "headers": { "Authorization": "Bearer <auth_token>" }
    }
  },
  "inputs": []
}
```

## Endpoints

- http://localhost:5121/weatherforecast?location=<location>&days=<number_of_days>
  - ex. http://localhost:5121/weatherforecast?location=Wonderland&days=22

## Example Prompts

- `#weather_forecast for Wonderland`
- `#weather_forecast for 'Sugarland' and the next 12 days`
- `#reverse_echo 'Hello World' and show the result`

![Example](./example.png)

## Resources

- https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html
- https://www.nuget.org/packages/ModelContextProtocol
- https://amarozka.dev/build-mcp-server-dotnet/
