using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MLHub.Api.ML.PilotHourRegression.Prediction;

namespace MLHub.Api.ML.PilotHourRegression.Controllers;

[ApiController]
[Route("api/predictions")]
public class PredictionsController : ControllerBase
{
    private readonly PilotPredictionService _service;

    public PredictionsController(PilotPredictionService service) => _service = service;

    // BindRequired: a missing value is rejected instead of silently becoming 0.
    [HttpGet]
    public ActionResult<PilotPrediction> Get(
        [BindRequired] long pilotId, [BindRequired] int year, [BindRequired] int month)
    {
        if (month is < 1 or > 12) return BadRequest("Month must be 1 to 12.");

        if (!_service.IsReady) return StatusCode(503, "The models are not trained yet.");

        var id = pilotId.ToString();
        var prediction = _service.Predict(id, year, month);
        if (prediction is null) return NotFound($"There is no history for pilot {id}.");

        return prediction;
    }
}
