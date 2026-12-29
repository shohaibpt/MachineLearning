namespace MLHub.Api.ML.PilotHourRegression.Data;

public class PilotMissionEntity
{
    public long Id { get; set; }
    public Guid PilotId { get; set; }
    public PilotEntity Pilot { get; set; } = null!;
    public DateTime MissionDate { get; set; }
    public int DayFlyMinutes { get; set; }
    public int NightFlyMinutes { get; set; }
}
