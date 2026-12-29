using Microsoft.AspNetCore.Mvc;
using MLHub.Api.ML.PilotHourRegression.Data;
using MLHub.Api.ML.PilotHourRegression.Prediction;

namespace MLHub.Api.ML.PilotHourRegression.Controllers;

[ApiController]
[Route("api/pilots")]
public class PilotsController : ControllerBase
{
    private readonly PilotPredictionService _service;

    public PilotsController(PilotPredictionService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<Pilot>> GetPilots()
    {
        if (!_service.IsReady) return StatusCode(503, "The models are not trained yet.");

        return Ok(_service.GetPilots());
    }
}
