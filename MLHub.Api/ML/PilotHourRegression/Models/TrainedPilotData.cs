using Microsoft.ML;
using MLHub.Api.ML.PilotHourRegression.Data;

namespace MLHub.Api.ML.PilotHourRegression.Models;

// Everything the API needs, so it never has to read the database.
public record TrainedPilotData(
    ITransformer DayModel,
    ITransformer NightModel,
    List<Pilot> Pilots,
    List<MissionRow> Rows,   // monthly totals the models learned from
    DateTime TrainedAt);
