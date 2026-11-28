namespace TSQR.E2E.Support;

public static class E2EConfig
{
    public static string BaseUrl => Required("TSQR_BASE_URL");

    public static string UiUrl => Required("TSQR_UI_URL");

    public static string AdminEmail => Optional("TSQR_ADMIN_EMAIL", "admin@townssquare.local");

    public static string AdminPassword => Optional("TSQR_ADMIN_PASSWORD", "ChangeMe!123");

    public static string ComposeProject => Required("BSHIP_COMPOSE_PROJECT");

    public static string DeployDir => Required("BSHIP_DEPLOY_DIR");

    public static string DeployEnv => Required("BSHIP_DEPLOY_ENV");

    public static bool Headed =>
        bool.TryParse(Environment.GetEnvironmentVariable("TSQR_HEADED"), out var headed) && headed;

    private static string Required(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"The environment variable {name} is not set.");
        }

        return value.TrimEnd('/');
    }

    private static string Optional(string name, string fallback)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }
}
