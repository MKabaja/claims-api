namespace ClaimsApi.Security;

public class ApiKeyMiddleware(RequestDelegate next, string apiKey)
{
    private const string HeaderName = "X-Api-Key";

    public async Task InvokeAsync(HttpContext context)
    {
        var hasApiKeyHeader = context.Request.Headers.TryGetValue(HeaderName, out var providedKey);

        if (!hasApiKeyHeader || providedKey != apiKey)
        {
            await Results.Problem(
              statusCode: StatusCodes.Status401Unauthorized,
              detail: "Missing or invalid API key.")
            .ExecuteAsync(context);

            return;
        }
        await next(context);
    }
}