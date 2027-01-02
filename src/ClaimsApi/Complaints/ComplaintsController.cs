using Microsoft.AspNetCore.Mvc;

using ClaimsApi.Orders;
namespace ClaimsApi.Complaints;

using AnalyzeResult = ActionResult<AnalyzeComplaintResponseDto>;


[ApiController]
[Route("api/complaints")]
public class ComplaintsController(IComplaintAnalyzer complaintAnalyzer, OrderRepository orderRepository) : ControllerBase
{
    [HttpPost("analyze")]
    public async Task<AnalyzeResult> Analyze(AnalyzeComplaintRequestDto request)
    {
        var order = orderRepository.Find(request.OrderNumber);

        if (order is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                detail: $"Order {request.OrderNumber} not found.");
        }

        var response = await complaintAnalyzer.AnalyzeAsync(request.Description);

        return Ok(response);
    }
}