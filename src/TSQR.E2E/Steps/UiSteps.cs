using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Reqnroll;
using TSQR.E2E.Support;

namespace TSQR.E2E.Steps;

[Binding]
public sealed class UiSteps(ScenarioState state)
{
    [Given("I open the page {string}")]
    public async Task GivenIOpenThePage(string path) => await Page.GotoAsync(path);

    [Given("I am signed in to the web app as the admin")]
    public async Task GivenIAmSignedInToTheWebAppAsTheAdmin()
    {
        await Page.GotoAsync("/login");
        await Page.Locator("input[type=email]").FillAsync(E2EConfig.AdminEmail);
        await Page.Locator("input[type=password]").FillAsync(E2EConfig.AdminPassword);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign In" }).ClickAsync();
        await Assertions.Expect(Page).Not.ToHaveURLAsync(new Regex("/login"));
    }

    [When("I click the {string} button")]
    public async Task WhenIClickTheButton(string name) =>
        await Page.GetByRole(AriaRole.Button, new() { Name = name }).ClickAsync();

    [When("I click the {string} link")]
    public async Task WhenIClickTheLink(string name) =>
        await Page.GetByRole(AriaRole.Link, new() { Name = name }).ClickAsync();

    [When("I fill {string} with {string}")]
    public async Task WhenIFill(string label, string value) =>
        await Page.GetByLabel(label).FillAsync(value);

    [Then("I see the heading {string}")]
    public async Task ThenISeeTheHeading(string name) =>
        await Assertions.Expect(Page.GetByRole(AriaRole.Heading, new() { Name = name })).ToBeVisibleAsync();

    [Then("I see the text {string}")]
    public async Task ThenISeeTheText(string text) =>
        await Assertions.Expect(Page.GetByText(text).First).ToBeVisibleAsync();

    [Then("the page URL contains {string}")]
    public async Task ThenThePageUrlContains(string fragment) =>
        await Assertions.Expect(Page).ToHaveURLAsync(new Regex(Regex.Escape(fragment)));

    private IPage Page => state.Page ?? throw new InvalidOperationException("This scenario needs the @ui tag.");
}
