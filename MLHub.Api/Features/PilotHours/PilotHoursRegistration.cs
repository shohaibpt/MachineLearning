using MLHub.Core.Features.PilotHours;

namespace MLHub.Api.Features.PilotHours;

public static class PilotHoursRegistration
{
    // The models are trained and saved by MLHub.Trainer; this API only reads that file.
    public static IServiceCollection AddPilotHoursPrediction(
        this IServiceCollection services, string contentRoot, string? modelsFolder)
    {
        var modelPath = ModelFile.GetPath(contentRoot, modelsFolder);
        services.AddSingleton(provider => new ModelStore(modelPath, provider.GetRequiredService<ILogger<ModelStore>>()));
        services.AddSingleton<PilotPredictionService>();
        return services;
    }
}
