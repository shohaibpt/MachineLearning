using Microsoft.EntityFrameworkCore;
using MLHub.Api.ML.PilotHourRegression.Data;
using MLHub.Api.ML.PilotHourRegression.Models;
using MLHub.Api.ML.PilotHourRegression.Prediction;
using MLHub.Api.ML.PilotHourRegression.Training;

namespace MLHub.Api.ML.PilotHourRegression;

public static class PilotHoursRegistration
{
    // The training job saves the model in this folder, and predictions read it from there.
    private static string GetModelPath(IConfiguration configuration, string contentRoot) =>
        ModelFile.GetPath(contentRoot, configuration["TrainingJob:ModelFolder"]);

    // Reads the model file that the training job saves.
    public static IServiceCollection AddPilotHoursPrediction(
        this IServiceCollection services, IConfiguration configuration, string contentRoot)
    {
        var modelPath = GetModelPath(configuration, contentRoot);
        services.AddSingleton(provider => new ModelStore(modelPath, provider.GetRequiredService<ILogger<ModelStore>>()));
        services.AddSingleton<PilotPredictionService>();
        return services;
    }

    // Reads the missions from the database, trains the models and saves the model file.
    public static IServiceCollection AddPilotHoursTraining(
        this IServiceCollection services, IConfiguration configuration,
        string connectionString, string contentRoot)
    {
        var modelPath = GetModelPath(configuration, contentRoot);
        services.AddDbContext<PilotDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IPilotRepository, PilotRepository>();
        services.AddScoped(provider =>
            ActivatorUtilities.CreateInstance<PilotHoursTrainingJob>(provider, modelPath));
        return services;
    }
}
