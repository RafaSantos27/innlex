using InnLex.Api.Configs;
using InnLex.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var logDirectory = "/home/LogFiles";

if (!Directory.Exists(logDirectory))
    Directory.CreateDirectory(logDirectory);

var logFilePath = Path.Combine(logDirectory, "app.log");

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDbContext<ApplicationDbContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), x =>
    {
        x.MigrationsAssembly("InnLex.Data");
        x.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
    });
    options.ConfigureWarnings(w => w.Throw(RelationalEventId.MultipleCollectionIncludeWarning));
});

builder.Services.AddIdentityConfig(builder.Configuration);
builder.Services.AddApiConfig();
builder.Services.AddSwaggerConfig();
builder.Services.RegisterServices(builder.Configuration);

var app = builder.Build();

AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    Log.Fatal(e.ExceptionObject as Exception, "Exceção Não Tratata");
};

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerConfig();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.RunDatabaseSeed();
app.UseApiConfig(app.Environment);

app.Run();
