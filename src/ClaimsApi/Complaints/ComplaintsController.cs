using Microsoft.AspNetCore.Mvc;

namespace ClaimsApi.Complaints;

using AnalyzeResult = ActionResult<AnalyzeComplaintResponseDto>;

[ApiController]
[Route("api/complaints")]
public class ComplaintsController(IComplaintAnalyzer complaintAnalyzer) : ControllerBase
{
    [HttpPost("analyze")]
    public async Task<AnalyzeResult> Analyze(AnalyzeComplaintRequestDto request)
    {
        var response = await complaintAnalyzer.AnalyzeAsync(request.Description);

        return Ok(response);
    }
}