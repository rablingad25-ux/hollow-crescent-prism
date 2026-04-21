using HollowCrescentPrism;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// Render assigns a PORT env variable; bind to it if present.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    app.Urls.Clear();
    app.Urls.Add($"http://0.0.0.0:{port}");
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors();

app.MapPost("/api/calculate", (CrescentInput input) =>
{
    try
    {
        var result = VolumeCalculator.Compute(input);
        return Results.Ok(result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run();
