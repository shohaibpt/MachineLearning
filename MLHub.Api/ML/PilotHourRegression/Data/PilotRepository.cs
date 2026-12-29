using Microsoft.EntityFrameworkCore;
using MLHub.Api.ML.Models;

namespace MLHub.Api.ML.Features.PilotHours.Data;

public class PilotRepository : IPilotRepository
{
    private readonly PilotDbContext _db;

    public PilotRepository(PilotDbContext db) => _db = db;

    public List<PilotEntity> GetPilots()
    {
        var pilots =
            from pilot in _db.Pilots.AsNoTracking()
            orderby pilot.PilotNumber
            select pilot;

        return pilots.ToList();
    }

    public List<MonthlyTotal> GetMonthlyTotals()
    {
        // The database adds up the missions, so only one row per pilot per month is returned.
        var totals =
            from mission in _db.PilotMissions
            group mission by new
            {
                mission.Pilot.PilotNumber,
                mission.MissionDate.Year,
                mission.MissionDate.Month
            }
            into month
            orderby month.Key.Year, month.Key.Month, month.Key.PilotNumber
            select new MonthlyTotal(
                month.Key.PilotNumber,
                month.Key.Year,
                month.Key.Month,
                (from mission in month select mission.DayFlyMinutes).Sum(),
                (from mission in month select mission.NightFlyMinutes).Sum());

        return totals.ToList();
    }
}
