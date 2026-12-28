using MLHub.Api.ML;
using MLHub.Api.ML.Models;

namespace MLHub.Api.ML.Features.PilotHours.Data;

// Turns database entities into the shapes the models and the API use.
public static class PilotDataMapping
{
    public static List<MissionRow> LoadMissionRows(this IPilotRepository repository)
    {
        var rows =
            from total in repository.GetMonthlyTotals()
            select new MissionRow
            {
                PilotId = total.PilotNumber.ToString(),
                Year = total.Year,
                Month = total.Month,
                DayFlyMinutes = total.DayFlyMinutes,
                NightFlyMinutes = total.NightFlyMinutes
            };

        return rows.ToList();
    }

    public static List<Pilot> LoadPilotList(this IPilotRepository repository)
    {
        var pilots =
            from pilot in repository.GetPilots()
            select new Pilot(pilot.Id, pilot.PilotNumber.ToString(), pilot.FullName);

        return pilots.ToList();
    }
}
