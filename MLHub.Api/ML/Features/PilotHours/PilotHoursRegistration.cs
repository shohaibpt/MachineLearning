using Microsoft.EntityFrameworkCore;
using MLHub.Api.ML.Features.PilotHours.Data;
using MLHub.Api.ML;

namespace MLHub.Api.ML.Features.PilotHours;

public static class PilotHoursRegistration
{
    // Reads the model file that the training job saves.
    public static IServiceCollection AddPilotHoursPrediction(
        this IServiceCollection services, string contentRoot, string? modelsFolder)
    {
        var modelPath = ModelFile.GetPath(contentRoot, modelsFolder);
        services.AddSingleton(provider => new ModelStore(modelPath, provider.GetRequiredService<ILogger<ModelStore>>()));
        services.AddSingleton<PilotPredictionService>();
        return services;
    }

    // Reads the missions from the database, trains the models and saves the model file.
    public static IServiceCollection AddPilotHoursTraining(
        this IServiceCollection services, string connectionString, string contentRoot, string? modelsFolder)
    {
        var modelPath = ModelFile.GetPath(contentRoot, modelsFolder);
        services.AddDbContext<PilotDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IPilotRepository, PilotRepository>();
        services.AddScoped(provider =>
            ActivatorUtilities.CreateInstance<PilotHoursTrainingJob>(provider, modelPath));
        return services;
    }
}
