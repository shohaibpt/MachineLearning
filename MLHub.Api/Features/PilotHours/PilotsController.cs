using Microsoft.AspNetCore.Mvc;
using MLHub.Core.Features.PilotHours;

namespace MLHub.Api.Features.PilotHours;

[ApiController]
[Route("api/pilots")]
public class PilotsController(PilotPredictionService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Pilot>> GetPilots()
    {
        if (!service.IsReady) return StatusCode(503, "The models are not trained yet.");

        return Ok(service.GetPilots());
    }
}
