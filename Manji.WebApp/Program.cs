using Manji.Application;
using Manji.Infrastructure;
using Manji.Infrastructure.Database.Migrations;
using Manji.WebApp;
using Manji.WebApp.Endpoints.Extensions;
using Manji.WebApp.Hosting;
using Manji.WebApp.OpenApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.HardenKestrel();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWebServices();

var app = builder.Build();

#if DEBUG
app.Services.ForceMigration();
#endif

app.UseSecurityHeaders();
app.UseErrorHandling();
app.UsePublicAssets();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapEndpointGroups();
app.MapApiReference();

app.MapPages();

app.Run();
