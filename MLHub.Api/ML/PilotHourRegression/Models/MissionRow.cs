namespace MLHub.Api.ML.PilotHourRegression.Models;

public class MissionRow
{
    public string PilotId { get; set; } = "";
    public float Year { get; set; }
    public float Month { get; set; }
    public float DayFlyMinutes { get; set; }
    public float NightFlyMinutes { get; set; }

    // December and January are neighbours, but 12 and 1 look far apart.
    // Placing the month on a circle fixes that.
    public float MonthSin => MathF.Sin(2 * MathF.PI * Month / 12);
    public float MonthCos => MathF.Cos(2 * MathF.PI * Month / 12);
}
