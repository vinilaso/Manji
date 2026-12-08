using Manji.Application;
using Manji.WebApp.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddApplication();

var app = builder.Build();

app.UsePublicAssets();
app.MapPages();

app.Run();
