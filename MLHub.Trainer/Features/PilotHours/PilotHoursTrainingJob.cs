using MLHub.Core.Features.PilotHours;
using MLHub.Trainer.Features.PilotHours.Data;

namespace MLHub.Trainer.Features.PilotHours;

// One training run: read the missions, train both models, and save them.
public class PilotHoursTrainingJob(
    IPilotRepository repository, string modelPath, ILogger<PilotHoursTrainingJob> logger)
{
    public void Run()
    {
        var rows = repository.LoadMissionRows();
        if (rows.Count == 0)
        {
            logger.LogWarning("There are no missions, so nothing was trained or saved");
            return;
        }

        var pilotModel = new PilotModel();
        var data = new TrainedPilotData(
            pilotModel.Train(rows, nameof(MissionRow.DayFlyMinutes)),
            pilotModel.Train(rows, nameof(MissionRow.NightFlyMinutes)),
            repository.LoadPilotList(),
            rows,
            DateTime.Now);

        ModelFile.Save(data, modelPath);
        logger.LogInformation("Trained on {Count} monthly totals and saved {Path}", rows.Count, modelPath);
    }
}
