using Reqnroll;
using TSQR.E2E.Support;

namespace TSQR.E2E.Steps;

[Binding]
public sealed class DatabaseSteps(ScenarioState state)
{
    private const string AutheoDatabase = "tsqr_autheo";
    private const string AutheoHardeningScript = "/docker-entrypoint-initdb.d/22-autheo-schema-hardening.sql";

    [Given("the stack starts on a new PostgreSQL volume")]
    public Task GivenTheStackStartsOnANewPostgreSqlVolume() => AssertPostgreSqlIsReady();

    [Given("the stack runs on a new PostgreSQL volume")]
    public Task GivenTheStackRunsOnANewPostgreSqlVolume() => AssertPostgreSqlIsReady();

    [When("the PostgreSQL init finishes")]
    public async Task WhenThePostgreSqlInitFinishes()
    {
        var logs = await DockerCompose.RunAsync("logs", "--no-color", "postgres");
        Assert.Equal(0, logs.ExitCode);
        Assert.Contains("PostgreSQL init process complete", logs.Output);
        state.SchemaScript = new ScriptRun(!logs.Output.Contains("ERROR:"), logs.Output);
    }

    [When("the autheo schema hardening script runs again on the autheo database")]
    public async Task WhenTheAutheoSchemaHardeningScriptRunsAgain()
    {
        var result = await DockerCompose.RunAsync(
            "exec", "-T", "postgres", "sh", "-c",
            $"psql -v ON_ERROR_STOP=1 -U \"$POSTGRES_USER\" -d {AutheoDatabase} -f {AutheoHardeningScript}");
        state.SchemaScript = new ScriptRun(result.ExitCode == 0 && !result.Output.Contains("ERROR:"), result.Output);
    }

    [Then("the autheo schema hardening script reports no error")]
    public void ThenTheAutheoSchemaHardeningScriptReportsNoError()
    {
        var run = state.SchemaScript ?? throw new InvalidOperationException("No run of the schema script was recorded.");
        Assert.True(run.Succeeded, $"The autheo schema hardening script reported an error:\n{run.Output}");
    }

    private static async Task AssertPostgreSqlIsReady()
    {
        var result = await DockerCompose.RunAsync("exec", "-T", "postgres", "pg_isready");
        Assert.True(result.ExitCode == 0, $"PostgreSQL is not ready:\n{result.Output}");
    }
}
