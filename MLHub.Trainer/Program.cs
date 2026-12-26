using MLHub.Core.Features.PilotHours;
using MLHub.Trainer;
using MLHub.Trainer.Features.PilotHours;
using MLHub.Trainer.Features.PilotHours.Data;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MLNetDB")
    ?? throw new InvalidOperationException("Set the MLNetDB connection string first.");
var modelPath = ModelFile.GetPath(builder.Environment.ContentRootPath, builder.Configuration["Models:Folder"]);

builder.Services.AddPilotHoursTraining(connectionString, modelPath);

// "dotnet run -- evaluate" checks the accuracy and exits, without starting the worker.
var evaluate = args.Contains("evaluate");
if (!evaluate)
{
    builder.Services.AddHostedService<TrainingWorker>();
}

var host = builder.Build();

if (evaluate)
{
    using var scope = host.Services.CreateScope();
    var repository = scope.ServiceProvider.GetRequiredService<IPilotRepository>();
    Evaluation.Run(repository.LoadMissionRows(), new PilotModel());
    return;
}

host.Run();
