using Manji.Application;
using Manji.Infrastructure;
using Manji.Infrastructure.Database.Migrations;
using Manji.WebApp.Endpoints.Extensions;
using Manji.WebApp.Hosting;
using Manji.WebApp.Hosting.RateLimit;

var builder = WebApplication.CreateBuilder(args);

builder.HardenKestrel();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddErrorHandling();
builder.Services.AddRateLimiting();

var app = builder.Build();

#if DEBUG
app.Services.ForceMigration();
#endif

app.UseSecurityHeaders();
app.UseErrorHandling();
app.UsePublicAssets();
app.UseRateLimiter();
app.MapEndpointGroups();

app.MapPages();

app.Run();
