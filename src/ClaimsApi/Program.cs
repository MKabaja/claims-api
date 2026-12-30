
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();




app.MapGet("/", () => "ClaimsApi");
app.MapGet("/health", () => new Health("ok"));


app.Run();

record Health(string Status);
