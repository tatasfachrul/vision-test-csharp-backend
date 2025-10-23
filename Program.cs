using CSharpSimpleBackend.WebSockets;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.UseWebSockets();

app.MapGet("/", () => new { message = "Server is running on port 5047" });

// WebSocket route
var wsHandler = new WebSocketHandler();
app.Map("/ws", wsHandler.HandleAsync);

app.Run();

