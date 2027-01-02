using Microsoft.AspNetCore.Mvc;

namespace ClaimsApi.Orders;

[ApiController]
[Route("api/orders")]
public class OrdersController(OrderRepository orderRepository) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Order>> GetAll([FromQuery] string? customerName = null) =>
        Ok(orderRepository.GetAll(customerName));


    [HttpGet("{orderNumber}")]
    public ActionResult<Order> GetByNumber(string orderNumber)
    {
        var order = orderRepository.Find(orderNumber);

        return order is null
            ? Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Order {orderNumber} not found.")
            : Ok(order);
    }
}