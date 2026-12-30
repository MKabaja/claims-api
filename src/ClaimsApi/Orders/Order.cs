namespace ClaimsApi.Orders;

public record Order(
    string Number,
    string Customer,
    string CustomerEmail,
    string Product,
    int Quantity,
    DateOnly DeliveredAt
);