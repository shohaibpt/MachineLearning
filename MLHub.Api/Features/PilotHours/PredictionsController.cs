using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MLHub.Core.Features.PilotHours;

namespace MLHub.Api.Features.PilotHours;

[ApiController]
[Route("api/predictions")]
public class PredictionsController(PilotPredictionService service) : ControllerBase
{
    // BindRequired: a missing value is rejected instead of silently becoming 0.
    [HttpGet]
    public ActionResult<PilotPrediction> Get(
        [BindRequired] long pilotId, [BindRequired] int year, [BindRequired] int month)
    {
        if (month is < 1 or > 12) return BadRequest("Month must be 1 to 12.");

        if (!service.IsReady) return StatusCode(503, "The models are not trained yet.");

        var id = pilotId.ToString();
        var prediction = service.Predict(id, year, month);
        if (prediction is null) return NotFound($"There is no history for pilot {id}.");

        return prediction;
    }
}
