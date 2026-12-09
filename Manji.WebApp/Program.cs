using Manji.Application;
using Manji.WebApp.Hosting;
using Manji.WebApp.Hosting.RateLimit;

var builder = WebApplication.CreateBuilder(args);

//builder.WebHost.UseUrls("http://localhost:5000");

builder.HardenKestrel();

builder.Services.AddApplication();
builder.Services.AddRateLimiting();

var app = builder.Build();

app.UsePublicAssets();
app.UseRateLimiter();
app.MapPages();

app.Run();
