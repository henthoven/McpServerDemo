using McpServerDemo.Tools;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly(typeof(MstackTools).Assembly);

var host = builder.Build();
await host.RunAsync();