namespace MLHub.Trainer.Features.PilotHours.Data;

// One pilot's flying minutes for one month, added up from the missions.
public record MonthlyTotal(long PilotNumber, int Year, int Month, int DayFlyMinutes, int NightFlyMinutes);
