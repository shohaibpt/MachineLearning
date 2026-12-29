using MLHub.Api.Data;

namespace MLHub.Api.ML.PilotHourRegression.Data;

// What the rest of the application can ask of the database.
public interface IPilotRepository
{
    // Every pilot, sorted by pilot number.
    List<PilotEntity> GetPilots();

    // Minutes per pilot per month, oldest first.
    List<MonthlyTotal> GetMonthlyTotals();
}
