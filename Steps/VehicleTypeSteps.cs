using NUnit.Framework;
using Reqnroll;
using TricentisTests.Pages;
using TricentisTests.Support;

namespace TricentisTests.Steps;

/// <summary>The home page, the truck / motorcycle / camper variants of the form, stepping back and the price table.</summary>
[Binding]
public sealed class VehicleTypeSteps
{
    private readonly ScenarioState _state;

    public VehicleTypeSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open the insurance home page")]
    public async Task GivenIOpenTheInsuranceHomePage()
    {
        _state.Quote = await new QuotePage(_state.Page).OpenHomeAsync();
    }

    [Given("I open the {string} insurance form")]
    public async Task GivenIOpenTheInsuranceForm(string vehicleType)
    {
        _state.Quote = await new QuotePage(_state.Page).OpenFormAsync(vehicleType);
    }

    [When("I go back to the previous step")]
    public Task WhenIGoBackToThePreviousStep() => _state.RequireQuote().PrevAsync();

    [Then("the navigation offers:")]
    public async Task ThenTheNavigationOffers(DataTable table)
    {
        var links = await _state.RequireQuote().NavigationLinksAsync();
        foreach (var link in ScenarioState.Column(table))
        {
            Assert.That(links, Does.Contain(link));
        }
    }

    [Then("the form title is {string}")]
    public async Task ThenTheFormTitleIs(string title)
    {
        Assert.That(await _state.RequireQuote().FormTitleAsync(), Is.EqualTo(title), "Form title");
    }

    [Then("the vehicle step shows the fields:")]
    public async Task ThenTheVehicleStepShowsTheFields(DataTable table)
    {
        foreach (var field in ScenarioState.Column(table))
        {
            Assert.That(await _state.RequireQuote().IsFieldShownAsync(field), Is.True, $"Field shown: {field}");
        }
    }

    [Then("the vehicle step hides the fields:")]
    public async Task ThenTheVehicleStepHidesTheFields(DataTable table)
    {
        foreach (var field in ScenarioState.Column(table))
        {
            Assert.That(await _state.RequireQuote().IsFieldShownAsync(field), Is.False, $"Field hidden: {field}");
        }
    }

    [Then("the {string} field has the value {string}")]
    public async Task ThenTheFieldHasTheValue(string field, string value)
    {
        Assert.That(await _state.RequireQuote().FieldValueAsync(field), Is.EqualTo(value), $"Value of {field}");
    }

    [Then("the price table row {string} reads:")]
    public async Task ThenThePriceTableRowReads(string label, DataTable table)
    {
        Assert.That(await _state.RequireQuote().PriceTableRowAsync(label), Is.EqualTo(ScenarioState.Column(table)), $"Row {label}");
    }
}
