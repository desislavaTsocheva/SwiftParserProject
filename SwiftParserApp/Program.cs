using Scalar.AspNetCore; 
using Serilog;
using SwiftParserApp.Data;
using SwiftParserApp.Services;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/swift_app_log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddScoped<ISwiftParser, SwiftParser>();
builder.Services.AddOpenApi();

var app = builder.Build();

try
{
    DatabaseContext.Initialize();
    Log.Information("Базата данни е инициализирана успешно.");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Грешка при инициализация на базата данни.");
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.Run();