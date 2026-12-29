using MLHub.Api.ML.PilotHourRegression.Data;
using MLHub.Api.ML.PilotHourRegression.Models;

namespace MLHub.Api.ML.PilotHourRegression.Training;

// One training run: read the missions, train both models, and save them.
public class PilotHoursTrainingJob
{
    private readonly IPilotRepository _repository;
    private readonly string _modelPath;
    private readonly ILogger<PilotHoursTrainingJob> _logger;

    public PilotHoursTrainingJob(
        IPilotRepository repository, string modelPath, ILogger<PilotHoursTrainingJob> logger)
    {
        _repository = repository;
        _modelPath = modelPath;
        _logger = logger;
    }

    public void Run()
    {
        var rows = _repository.LoadMissionRows();
        if (rows.Count == 0)
        {
            _logger.LogWarning("There are no missions, so nothing was trained or saved");
            return;
        }

        var pilotModel = new PilotModel();
        var data = new TrainedPilotData(
            pilotModel.Train(rows, nameof(MissionRow.DayFlyMinutes)),
            pilotModel.Train(rows, nameof(MissionRow.NightFlyMinutes)),
            _repository.LoadPilotList(),
            rows,
            DateTime.Now);

        ModelFile.Save(data, _modelPath);
        _logger.LogInformation("Trained on {Count} monthly totals and saved {Path}", rows.Count, _modelPath);
    }
}
