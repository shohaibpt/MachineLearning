using Microsoft.EntityFrameworkCore;
using MLHub.Trainer.Features.PilotHours.Data;

namespace MLHub.Trainer.Features.PilotHours;

public static class PilotHoursRegistration
{
    public static IServiceCollection AddPilotHoursTraining(
        this IServiceCollection services, string connectionString, string modelPath)
    {
        services.AddDbContext<PilotDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IPilotRepository, PilotRepository>();
        services.AddScoped(provider =>
            ActivatorUtilities.CreateInstance<PilotHoursTrainingJob>(provider, modelPath));
        return services;
    }
}
