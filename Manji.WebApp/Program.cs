using Manji.Application;
using Manji.WebApp.Hosting;
using Manji.WebApp.Hosting.RateLimit;

var builder = WebApplication.CreateBuilder(args);

builder.HardenKestrel();

builder.Services.AddApplication();
builder.Services.AddErrorHandling();
builder.Services.AddRateLimiting();

var app = builder.Build();

app.UseSecurityHeaders();
app.UseErrorHandling();
app.UsePublicAssets();
app.UseRateLimiter();
app.MapPages();

app.Run();
