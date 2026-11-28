using System.Text.Json;
using Microsoft.Playwright;
using Reqnroll;
using TSQR.E2E.Support;

namespace TSQR.E2E.Steps;

[Binding]
public sealed class ApiSteps(ScenarioState state)
{
    private const string GatewayHealthPath = "/api/auth/health";

    [Given("I am signed in as the admin")]
    public async Task GivenIAmSignedInAsTheAdmin()
    {
        var response = await state.Api.PostAsync("/api/auth/login", new APIRequestContextOptions
        {
            DataObject = new { email = E2EConfig.AdminEmail, password = E2EConfig.AdminPassword },
        });
        Assert.True(response.Ok, $"Admin sign-in failed with status {response.Status}.");

        using var json = JsonDocument.Parse(await response.TextAsync());
        state.AccessToken = json.RootElement.GetProperty("accessToken").GetString();
    }

    [Given("I am not signed in")]
    public void GivenIAmNotSignedIn() => state.AccessToken = null;

    [Then("the gateway health endpoint answers with status {int}")]
    public async Task ThenTheGatewayHealthEndpointAnswersWithStatus(int status)
    {
        await WhenIGet(GatewayHealthPath);
        Assert.Equal(status, Response.Status);
    }

    [Given("the stack started on a new database volume")]
    public async Task GivenTheStackStartedOnANewDatabaseVolume()
    {
        var response = await state.Api.GetAsync("/api/auth/health");
        Assert.True(response.Ok, $"The auth health check failed with status {response.Status}.");
    }

    [When("the admin signs in through the gateway")]
    public Task WhenTheAdminSignsInThroughTheGateway() =>
        Send("POST", "/api/auth/login", JsonSerializer.Serialize(new { email = E2EConfig.AdminEmail, password = E2EConfig.AdminPassword }));

    [Then("the gateway accepts the sign-in of the seeded admin user")]
    public async Task ThenTheGatewayAcceptsTheSignInOfTheSeededAdminUser()
    {
        await WhenTheAdminSignsInThroughTheGateway();
        Assert.Equal(200, Response.Status);
        Assert.True(TryResolve("accessToken", out _), "The response JSON has no access token.");
    }

    [Then("the sign-in response has status {int}")]
    public void ThenTheSignInResponseHasStatus(int status) => Assert.Equal(status, Response.Status);

    [Then("the response contains an access token")]
    public void ThenTheResponseContainsAnAccessToken() =>
        Assert.True(TryResolve("accessToken", out _), "The response JSON has no access token.");

    [When("I send a GET request to {string}")]
    public Task WhenIGet(string path) => Send("GET", path, null);

    [When("I send a POST request to {string} with body:")]
    public Task WhenIPost(string path, string body) => Send("POST", path, body);

    [When("I send a PATCH request to {string} with body:")]
    public Task WhenIPatch(string path, string body) => Send("PATCH", path, body);

    [When("I send a DELETE request to {string}")]
    public Task WhenIDelete(string path) => Send("DELETE", path, null);

    [Then("the response status is {int}")]
    public void ThenTheResponseStatusIs(int status) => Assert.Equal(status, Response.Status);

    [Then("the response status is not a server error")]
    public void ThenTheResponseStatusIsNotAServerError() => Assert.True(Response.Status < 500, $"Status was {Response.Status}.");

    [Then("the response JSON has {string}")]
    public void ThenTheResponseJsonHas(string jsonPath) =>
        Assert.True(TryResolve(jsonPath, out _), $"The response JSON has no value at \"{jsonPath}\".");

    [Then("the response JSON {string} is {string}")]
    public void ThenTheResponseJsonIs(string jsonPath, string value)
    {
        Assert.True(TryResolve(jsonPath, out var element), $"The response JSON has no value at \"{jsonPath}\".");
        var actual = element.ValueKind == JsonValueKind.String ? element.GetString() : element.GetRawText();
        Assert.Equal(value, actual);
    }

    [Then("the response header {string} is {string}")]
    public void ThenTheResponseHeaderIs(string name, string value) =>
        Assert.Equal(value, Response.Headers.GetValueOrDefault(name.ToLowerInvariant()));

    [Then("the response header {string} exists")]
    public void ThenTheResponseHeaderExists(string name) =>
        Assert.True(Response.Headers.ContainsKey(name.ToLowerInvariant()), $"The response has no header \"{name}\".");

    private IAPIResponse Response => state.Response ?? throw new InvalidOperationException("No request was sent.");

    private async Task Send(string method, string path, string? body)
    {
        var headers = new Dictionary<string, string>();
        if (state.AccessToken is not null)
        {
            headers["Authorization"] = $"Bearer {state.AccessToken}";
        }

        var options = new APIRequestContextOptions { Method = method, Headers = headers };
        if (body is not null)
        {
            headers["Content-Type"] = "application/json";
            options.Data = body;
        }

        state.Response = await state.Api.FetchAsync(path, options);
        state.Json?.Dispose();
        state.Json = null;
    }

    private bool TryResolve(string jsonPath, out JsonElement element)
    {
        state.Json ??= JsonDocument.Parse(state.Response!.TextAsync().GetAwaiter().GetResult());
        element = state.Json.RootElement;
        foreach (var segment in jsonPath.Split('.'))
        {
            if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty(segment, out var child))
            {
                element = child;
            }
            else if (element.ValueKind == JsonValueKind.Array
                     && int.TryParse(segment, out var index)
                     && index >= 0
                     && index < element.GetArrayLength())
            {
                element = element[index];
            }
            else
            {
                return false;
            }
        }

        return true;
    }
}
