using Manji.Application;
using Manji.Infrastructure;
using Manji.Infrastructure.Database.Migrations;
using Manji.WebApp.Endpoints.Extensions;
using Manji.WebApp.Hosting;
using Manji.WebApp.Hosting.RateLimit;
using Manji.WebApp.OpenApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.HardenKestrel();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddErrorHandling();
builder.Services.AddRateLimiting();
builder.Services.AddApiDocumentation();
builder.Services.AddValidation();

var app = builder.Build();

#if DEBUG
app.Services.ForceMigration();
#endif

app.UseSecurityHeaders();
app.UseErrorHandling();
app.UsePublicAssets();
app.UseRateLimiter();
app.MapEndpointGroups();
app.MapApiReference();

app.MapPages();

app.Run();
