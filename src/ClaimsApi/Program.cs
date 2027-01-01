using ClaimsApi.Orders;
using ClaimsApi.Complaints;

using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers()
    .AddJsonOptions(options =>
    {
        var namingPolicy = JsonNamingPolicy.SnakeCaseUpper;
        var enumConverter = new JsonStringEnumConverter(namingPolicy);
        var converterList = options.JsonSerializerOptions.Converters;

        converterList.Add(enumConverter);
    });

services
    .AddSingleton<OrderRepository>()
    .AddSingleton<IComplaintAnalyzer, ManualReviewAnalyzer>();

var app = builder.Build();

app.MapControllers();
app.Run();

