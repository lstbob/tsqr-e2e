using System.Diagnostics;

namespace TSQR.E2E.Support;

public static class DockerCompose
{
    public static async Task<CommandResult> RunAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo("docker")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        start.ArgumentList.Add("compose");
        start.ArgumentList.Add("-p");
        start.ArgumentList.Add(E2EConfig.ComposeProject);
        start.ArgumentList.Add("-f");
        start.ArgumentList.Add(Path.Combine(E2EConfig.DeployDir, "docker-compose.yml"));
        start.ArgumentList.Add("--env-file");
        start.ArgumentList.Add(E2EConfig.DeployEnv);
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("The docker command could not start.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return new CommandResult(process.ExitCode, await stdout + await stderr);
    }
}

public sealed record CommandResult(int ExitCode, string Output);
