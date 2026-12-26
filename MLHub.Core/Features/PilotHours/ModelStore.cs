using Microsoft.Extensions.Logging;

namespace MLHub.Core.Features.PilotHours;

// Keeps the saved data in memory, and reads the file again when the trainer replaces it.
public class ModelStore(string path, ILogger<ModelStore> logger)
{
    private readonly Lock _lock = new();
    private TrainedPilotData? _data;
    private DateTime _fileTime;

    // Returns null until the trainer has saved a file.
    public TrainedPilotData? Get()
    {
        lock (_lock)
        {
            if (!File.Exists(path)) return _data;

            var fileTime = File.GetLastWriteTimeUtc(path);
            if (fileTime == _fileTime) return _data;

            try
            {
                _data = ModelFile.Load(path);
                _fileTime = fileTime;
                logger.LogInformation("Loaded models trained at {TrainedAt} from {Path}", _data.TrainedAt, path);
            }
            catch (Exception error)
            {
                // Keep answering with the previous data and try again on the next request.
                logger.LogError(error, "Could not load {Path}", path);
            }

            return _data;
        }
    }
}
