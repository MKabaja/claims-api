namespace ClaimsApi.Orders;

public class OrderRepository
{
    public Order? Find(string orderNumber) =>
         _orders.GetValueOrDefault(orderNumber);

    public List<Order> GetAll(string? customerName = null)
    {
        IEnumerable<Order> orders = _orders.Values;
        var comparison = StringComparison.OrdinalIgnoreCase;
        bool MatchesCustomerName(Order order) => string.IsNullOrWhiteSpace(customerName) || order.Customer.Contains(customerName, comparison);

        return orders
             .Where(MatchesCustomerName)
             .OrderByDescending(order => order.DeliveredAt)
             .ToList();
    }

    private readonly Dictionary<string, Order> _orders = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ZAM-001"] = new Order(
            "ZAM-001",
            "Drukarnia Demo",
            "biuro@drukarnia-demo.example",
            "Karton klapowy 400x300x200",
            1200,
            new DateOnly(2026, 12, 14)
        ),
        ["ZAM-002"] = new Order(
            "ZAM-002",
            "Sklep Przykład",
            "biuro@sklep-przyklad.example",
            "Karton fasonowy z nadrukiem",
            500,
            new DateOnly(2026, 12, 15)
        ),
        ["ZAM-003"] = new Order(
            "ZAM-003",
            "Browar Testowy",
            "kontakt@browar-testowy.example",
            "Opakowanie na 6 butelek",
            3000,
            new DateOnly(2026, 12, 16)
        ),
        ["ZAM-004"] = new Order(
            "ZAM-004",
            "Drukarnia Demo",
            "biuro@drukarnia-demo.example",
            "Przekładka z tektury falistej",
            8000,
            new DateOnly(2026, 12, 17)
        ),
        ["ZAM-005"] = new Order(
            "ZAM-005",
            "Meble Fikcyjne",
            "kontakt@meble-fikcyjne.example",
            "Karton pięciowarstwowy",
            250,
            new DateOnly(2026, 12, 18)
        ),
        ["ZAM-006"] = new Order(
            "ZAM-006",
            "Sklep Przykład",
            "biuro@sklep-przyklad.example",
            "Karton wysyłkowy A4",
            2000,
            new DateOnly(2026, 12, 21)
        )
    };
}