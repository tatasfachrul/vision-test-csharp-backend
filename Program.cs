var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Logging.AddConsole();

var app = builder.Build();

app.MapControllers();

app.MapGet("/", () => new { message = "Server is running on port 5047" });

app.Run();

