using MLHub.Api.ML.Features.PilotHours;

namespace MLHub.Api.ML.Trainer;

// Runs in the background: waits, runs the training jobs, and waits again.
public class TrainingWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<TrainingWorker> _logger;

    public TrainingWorker(IServiceScopeFactory scopes, ILogger<TrainingWorker> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // TESTING ONLY: train 1 minute from now.
            var delay = TimeSpan.FromMinutes(500);

            // PRODUCTION: train every midnight (local time).
            // Remove the testing line above and uncomment the line below.
            // var delay = DateTime.Today.AddDays(1) - DateTime.Now;

            _logger.LogInformation("Next training at {Time:yyyy-MM-dd HH:mm:ss}", DateTime.Now + delay);
            await Task.Delay(delay, stoppingToken);

            try
            {
                // A new scope each run, so the database context is not kept between runs.
                using var scope = _scopes.CreateScope();
                scope.ServiceProvider.GetRequiredService<PilotHoursTrainingJob>().Run();
            }
            catch (Exception error)
            {
                // The previous file stays, and the next run tries again.
                _logger.LogError(error, "Training failed");
            }
        }
    }
}
