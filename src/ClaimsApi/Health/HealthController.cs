using Microsoft.AspNetCore.Mvc;

namespace ClaimsApi.health;

[ApiController]
[Route("health")]

public record HealthResponse(string Status);
public class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<HealthResponse> Get()
    {
        return Ok(new HealthResponse("ok"));
    }
}