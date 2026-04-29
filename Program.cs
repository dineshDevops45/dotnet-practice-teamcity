var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/message", () =>
{
    Console.WriteLine("🚀 Running from STAGING slot");

    var message = Environment.GetEnvironmentVariable("MESSAGE") ?? "Default Message";
    var env = Environment.GetEnvironmentVariable("ENVIRONMENT") ?? "DEV";

    return $"🚀 STAGING VERSION | Environment: {env} | Message: {message}";
});

app.Run();