using Reqnroll;
using TSQR.E2E.Support;

namespace TSQR.E2E.Steps;

[Binding]
public sealed class DatabaseSteps(ScenarioState state)
{
    private const string AutheoDatabase = "tsqr_autheo";
    private const string AutheoHardeningScript = "/docker-entrypoint-initdb.d/22-autheo-schema-hardening.sql";
    private const string RoleNameConstraint = "ck_users_rolename";

    [Given("the stack starts on a new PostgreSQL volume")]
    public Task GivenTheStackStartsOnANewPostgreSqlVolume() => AssertPostgreSqlIsReady();

    [Given("the stack runs on a new PostgreSQL volume")]
    public Task GivenTheStackRunsOnANewPostgreSqlVolume() => AssertPostgreSqlIsReady();

    [Given("the stack runs on a database that already has the autheo schema hardening applied")]
    public async Task GivenTheStackRunsOnADatabaseWithTheAutheoSchemaHardeningApplied()
    {
        await AssertPostgreSqlIsReady();

        var result = await DockerCompose.RunAsync(
            "exec", "-T", "postgres", "sh", "-c",
            $"psql -tA -v ON_ERROR_STOP=1 -U \"$POSTGRES_USER\" -d {AutheoDatabase} -c \"SELECT COUNT(*) FROM pg_constraint WHERE conname = '{RoleNameConstraint}'\"");
        Assert.Equal(0, result.ExitCode);
        Assert.Equal("1", result.Output.Trim().Split('\n')[^1].Trim());
    }

    [When("the PostgreSQL init finishes")]
    public async Task WhenThePostgreSqlInitFinishes()
    {
        var logs = await DockerCompose.RunAsync("logs", "--no-color", "postgres");
        Assert.Equal(0, logs.ExitCode);
        Assert.Contains("PostgreSQL init process complete", logs.Output);
        state.SchemaScript = new ScriptRun(!logs.Output.Contains("ERROR:"), logs.Output);
    }

    [When("the autheo schema hardening script runs again on the autheo database")]
    public Task WhenTheAutheoSchemaHardeningScriptRunsAgain() => RunAutheoSchemaHardeningScript();

    [When("the autheo schema hardening script runs again on the same database")]
    public Task WhenTheAutheoSchemaHardeningScriptRunsAgainOnTheSameDatabase() => RunAutheoSchemaHardeningScript();

    [Then("the autheo schema hardening script reports no error")]
    public void ThenTheAutheoSchemaHardeningScriptReportsNoError() => AssertNoScriptError();

    [Then("the PostgreSQL init reports no error")]
    public void ThenThePostgreSqlInitReportsNoError() => AssertNoScriptError();

    [Then("the script reports no error")]
    public void ThenTheScriptReportsNoError() => AssertNoScriptError();

    private async Task RunAutheoSchemaHardeningScript()
    {
        var result = await DockerCompose.RunAsync(
            "exec", "-T", "postgres", "sh", "-c",
            $"psql -v ON_ERROR_STOP=1 -U \"$POSTGRES_USER\" -d {AutheoDatabase} -f {AutheoHardeningScript}");
        state.SchemaScript = new ScriptRun(result.ExitCode == 0 && !result.Output.Contains("ERROR:"), result.Output);
    }

    private void AssertNoScriptError()
    {
        var run = state.SchemaScript ?? throw new InvalidOperationException("No run of the schema script was recorded.");
        Assert.True(run.Succeeded, $"The PostgreSQL init or the autheo schema hardening script reported an error:\n{run.Output}");
    }

    private static async Task AssertPostgreSqlIsReady()
    {
        var result = await DockerCompose.RunAsync("exec", "-T", "postgres", "pg_isready");
        Assert.True(result.ExitCode == 0, $"PostgreSQL is not ready:\n{result.Output}");
    }
}
