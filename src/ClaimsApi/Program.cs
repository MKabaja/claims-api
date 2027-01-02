using ClaimsApi.Orders;
using ClaimsApi.Complaints;
using ClaimsApi.Security;

using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var apiKey = builder.Configuration["Auth:ApiKey"] ?? throw new InvalidOperationException("Missing API key configuration.");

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

app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    api => api.UseMiddleware<ApiKeyMiddleware>(apiKey)
);

app.MapControllers();
app.Run();

