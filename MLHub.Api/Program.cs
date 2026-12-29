using Serilog;
using Serilog.Extensions.Logging;
using MLHub.Api.ML.PilotHourRegression;
using MLHub.Api.ML.PilotHourRegression.Data;
using MLHub.Api.ML.PilotHourRegression.Models;
using MLHub.Api.ML.PilotHourRegression.Training;

var builder = WebApplication.CreateBuilder(args);

// Also writes the logs to Logs/mlhub-<date>.log, a new file each day, keeping the last 31.
// Which messages are written is set under "Logging" in appsettings, the same as for the console.
var fileLogger = new LoggerConfiguration()
    .MinimumLevel.Verbose()
    .WriteTo.File(Path.Combine(builder.Environment.ContentRootPath, "Logs", "mlhub-.log"),
        rollingInterval: RollingInterval.Day, retainedFileCountLimit: 31)
    .CreateLogger();
// Registered this way, not with AddSerilog, which would ignore the levels in appsettings.
builder.Services.AddSingleton<ILoggerProvider>(_ => new SerilogLoggerProvider(fileLogger, dispose: true));

builder.Services.AddPilotHoursPrediction(builder.Configuration, builder.Environment.ContentRootPath);
var connectionString = builder.Configuration.GetConnectionString("MLNetDB")
    ?? throw new InvalidOperationException("Set the MLNetDB connection string first.");
builder.Services.AddPilotHoursTraining(builder.Configuration, connectionString, builder.Environment.ContentRootPath);

// "dotnet run -- evaluate" checks the accuracy and exits, without starting the web server.
var evaluate = args.Contains("evaluate");
// Set "TrainingJob:Enabled" to false to turn the background training off.
if (!evaluate && builder.Configuration.GetValue("TrainingJob:Enabled", true))
{
    builder.Services.AddHostedService<TrainingWorker>();
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Lets the Angular dev server (http://localhost:4200) call this API from the browser.
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (evaluate)
{
    using var scope = app.Services.CreateScope();
    var repository = scope.ServiceProvider.GetRequiredService<IPilotRepository>();
    Evaluation.Run(repository.LoadMissionRows(), new PilotModel());
    return;
}

app.UseCors();
app.MapControllers();

// API reference pages at /scalar/v1 and /swagger, for development only.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // The Scalar.AspNetCore package needs .NET 8, so this page loads Scalar's UI from a CDN instead.
    app.MapGet("/scalar/v1", () => Results.Content(@"
        <!doctype html>
        <html>
          <head><title>MLHub API</title><meta charset=""utf-8""></head>
          <body>
            <script id=""api-reference"" data-url=""/swagger/v1/swagger.json""></script>
            <script src=""https://cdn.jsdelivr.net/npm/@scalar/api-reference@1.89.0""></script>
          </body>
        </html>
        ", "text/html")).ExcludeFromDescription();
}
app.Run();
