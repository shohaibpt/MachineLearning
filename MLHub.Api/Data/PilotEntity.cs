namespace MLHub.Api.Data;

public class PilotEntity
{
    public Guid Id { get; set; }
    public long PilotNumber { get; set; }
    public string FullName { get; set; } = "";
    public List<PilotMissionEntity> Missions { get; } = new();
}
