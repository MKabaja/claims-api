using ClaimsApi.Orders;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers();
services.AddSingleton<OrderRepository>();

var app = builder.Build();

app.MapControllers();
app.Run();

