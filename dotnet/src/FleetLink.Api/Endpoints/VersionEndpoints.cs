namespace FleetLink.Api.Endpoints;

/// <summary>
/// Added in Module 2.B as a brownfield "safe first change" — deliberately mirrors the
/// <see cref="HealthEndpoints"/> pattern (static class, Map… extension, minimal-API MapGet).
/// No new libraries, no new conventions. Non-domain.
/// </summary>
public static class VersionEndpoints
{
    public static IEndpointRouteBuilder MapVersionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/version", () => Results.Ok(new
        {
            app = "FleetLink",
            version = "0.2.0"
        }));

        return app;
    }
}
