using MLHub.Api.ML.Models;

namespace MLHub.Api.ML.Features.PilotHours.Data;

public class PilotEntity
{
    public Guid Id { get; set; }
    public long PilotNumber { get; set; }
    public string FullName { get; set; } = "";
    public List<PilotMissionEntity> Missions { get; } = new();
}

public class PilotMissionEntity
{
    public long Id { get; set; }
    public Guid PilotId { get; set; }
    public PilotEntity Pilot { get; set; } = null!;
    public DateTime MissionDate { get; set; }
    public int DayFlyMinutes { get; set; }
    public int NightFlyMinutes { get; set; }
}
