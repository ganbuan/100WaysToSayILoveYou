using System.Text.Json;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 120;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
});

var app = builder.Build();

app.UseRateLimiter();

// Read quotes from JSON file
List<string> quotes = new();
var jsonContent = await File.ReadAllTextAsync("love_quotes.json");
quotes = JsonSerializer.Deserialize<List<string>>(jsonContent) ?? new List<string>();

var random = new Random();

app.MapGet("/ily", () =>
{
    var quote = quotes[random.Next(quotes.Count)];
    return Results.Json(new {quote});
})
.RequireRateLimiting("fixed");

await app.RunAsync();
