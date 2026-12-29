using System.IO.Compression;
using System.Text.Json;
using Microsoft.ML;
using MLHub.Api.ML.PilotHourRegression.Data;

namespace MLHub.Api.ML.PilotHourRegression.Models;

// Saves the trained data to one file and reads it back.
// One file means a reader never sees a new day model next to an old night model.
public static class ModelFile
{
    public const string FileName = "pilot-models.zip";

    private record Snapshot(List<Pilot> Pilots, List<MissionRow> Rows, DateTime TrainedAt);

    // The folder is shared by the trainer (writes) and the API (reads).
    // A relative setting starts at the project folder.
    public static string GetPath(string contentRoot, string? folder) =>
        Path.GetFullPath(Path.Combine(contentRoot, folder ?? Path.Combine("..", "models"), FileName));

    public static void Save(TrainedPilotData data, string path)
    {
        var ml = new MLContext();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        // Write beside the real file first, so a failed run leaves the previous file usable.
        var temporary = path + ".tmp";
        var schema = ml.Data.LoadFromEnumerable(data.Rows).Schema;
        using (var zip = new ZipArchive(File.Create(temporary), ZipArchiveMode.Create))
        {
            AddModel("day.zip", data.DayModel);
            AddModel("night.zip", data.NightModel);

            using var json = zip.CreateEntry("data.json").Open();
            JsonSerializer.Serialize(json, new Snapshot(data.Pilots, data.Rows, data.TrainedAt));

            void AddModel(string name, ITransformer model)
            {
                // ML.NET needs a stream it can seek in, which a zip entry is not.
                using var memory = new MemoryStream();
                ml.Model.Save(model, schema, memory);
                using var entry = zip.CreateEntry(name).Open();
                memory.WriteTo(entry);
            }
        }

        File.Move(temporary, path, overwrite: true);
    }

    public static TrainedPilotData Load(string path)
    {
        var ml = new MLContext();

        // Read it all at once, so the file is open only briefly and the trainer can replace it.
        using var zip = new ZipArchive(new MemoryStream(File.ReadAllBytes(path)), ZipArchiveMode.Read);

        using var json = zip.GetEntry("data.json")!.Open();
        var snapshot = JsonSerializer.Deserialize<Snapshot>(json)!;

        return new TrainedPilotData(
            LoadModel("day.zip"), LoadModel("night.zip"),
            snapshot.Pilots, snapshot.Rows, snapshot.TrainedAt);

        ITransformer LoadModel(string name)
        {
            using var memory = new MemoryStream();
            using (var entry = zip.GetEntry(name)!.Open()) entry.CopyTo(memory);
            memory.Position = 0;
            return ml.Model.Load(memory, out _);
        }
    }
}
