using Microsoft.Extensions.Logging;
using MLHub.Api.ML.Models;

namespace MLHub.Api.ML;

// Keeps the saved data in memory, and reads the file again when the trainer replaces it.
public class ModelStore
{
    private readonly string _path;
    private readonly ILogger<ModelStore> _logger;
    private readonly object _lock = new();
    private TrainedPilotData? _data;
    private DateTime _fileTime;

    public ModelStore(string path, ILogger<ModelStore> logger)
    {
        _path = path;
        _logger = logger;
    }

    // Returns null until the trainer has saved a file.
    public TrainedPilotData? Get()
    {
        lock (_lock)
        {
            if (!File.Exists(_path)) return _data;

            var fileTime = File.GetLastWriteTimeUtc(_path);
            if (fileTime == _fileTime) return _data;

            try
            {
                _data = ModelFile.Load(_path);
                _fileTime = fileTime;
                _logger.LogInformation("Loaded models trained at {TrainedAt} from {Path}", _data.TrainedAt, _path);
            }
            catch (Exception error)
            {
                // Keep answering with the previous data and try again on the next request.
                _logger.LogError(error, "Could not load {Path}", _path);
            }

            return _data;
        }
    }
}
