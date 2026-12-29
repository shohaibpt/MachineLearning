using Microsoft.EntityFrameworkCore;

namespace MLHub.Api.Data;

public static class DataRegistration
{
    // The database context is shared by every feature, so it is registered once, here.
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MLNetDB")
            ?? throw new InvalidOperationException("Set the MLNetDB connection string first.");
        services.AddDbContext<PilotDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
