using Microsoft.Extensions.AI;
using OllamaSharp;
using WebAppOllama26Dec.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ChatService>();
builder.Services.AddSingleton<IChatClient>(_ =>
{
    var endpoint = builder.Configuration["Ollama:Endpoint"] ?? "";
    var model = builder.Configuration["Ollama:Model"] ?? "";
    return new OllamaApiClient(endpoint, model);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();