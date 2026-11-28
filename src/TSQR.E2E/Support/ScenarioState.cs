using System.Text.Json;
using Microsoft.Playwright;

namespace TSQR.E2E.Support;

public sealed class ScenarioState
{
    public IAPIRequestContext Api { get; set; } = null!;

    public IPage? Page { get; set; }

    public IAPIResponse? Response { get; set; }

    public JsonDocument? Json { get; set; }

    public string? AccessToken { get; set; }

    public ScriptRun? SchemaScript { get; set; }
}

public sealed record ScriptRun(bool Succeeded, string Output);
