using Microsoft.ML;

namespace MLHub.Core.Features.PilotHours;

public record Pilot(Guid Id, string PilotNumber, string FullName);

// Everything the API needs, so it never has to read the database.
public record TrainedPilotData(
    ITransformer DayModel,
    ITransformer NightModel,
    List<Pilot> Pilots,
    List<MissionRow> Rows,   // monthly totals the models learned from
    DateTime TrainedAt);
