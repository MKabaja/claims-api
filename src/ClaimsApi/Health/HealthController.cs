using Microsoft.AspNetCore.Mvc;

namespace ClaimsApi.Health;

public record HealthResponse(string Status);

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<HealthResponse> Get()
    {
        return Ok(new HealthResponse("ok"));
    }
}