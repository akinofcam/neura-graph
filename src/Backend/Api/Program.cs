// NeuraGraph Backend - ASP.NET Core 9
var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SignalR for real-time communication
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", corsPolicyBuilder =>
    {
        corsPolicyBuilder
            .WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();

// SignalR hubs
app.MapHub<ChatHub>("/hub/chat");
app.MapHub<GraphHub>("/hub/graph");

app.Run();

// Placeholder hubs
public class ChatHub : Microsoft.AspNetCore.SignalR.Hub { }
public class GraphHub : Microsoft.AspNetCore.SignalR.Hub { }
