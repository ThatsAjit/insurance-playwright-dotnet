using NUnit.Framework;
using Reqnroll;
using TricentisTests.Pages;
using TricentisTests.Support;

namespace TricentisTests.Steps;

[Binding]
public sealed class QuoteSteps
{
    /// <summary>Known-good data reused by the Given shortcuts.</summary>
    private static readonly Dictionary<string, string> ValidVehicle = new()
    {
        ["make"] = "BMW", ["engine performance"] = "150", ["date of manufacture"] = "01/15/2020",
        ["number of seats"] = "5", ["fuel type"] = "Petrol", ["list price"] = "45000",
        ["license plate number"] = "BDD-1234", ["annual mileage"] = "12000",
    };

    private static readonly Dictionary<string, string> ValidInsurant = new()
    {
        ["first name"] = "Jane", ["last name"] = "Doe", ["date of birth"] = "05/20/1985", ["gender"] = "Female",
        ["street address"] = "1 Main St", ["country"] = "Germany", ["zip code"] = "12345", ["city"] = "Berlin",
        ["occupation"] = "Employee", ["hobbies"] = "Speeding",
    };

    private static readonly Dictionary<string, string> ValidProduct = new()
    {
        ["start date"] = "06/01/2027", ["insurance sum"] = "7.000.000,00", ["merit rating"] = "Bonus 1",
        ["damage insurance"] = "Partial Coverage", ["optional products"] = "Euro Protection", ["courtesy car"] = "Yes",
    };

    private readonly ScenarioState _state;

    public QuoteSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open the automobile insurance form")]
    public async Task GivenIOpenTheAutomobileInsuranceForm()
    {
        _state.Quote = await new QuotePage(_state.Page).OpenAsync();
    }

    [Given("I have entered valid vehicle data")]
    public Task GivenIHaveEnteredValidVehicleData() => _state.RequireQuote().FillAsync(ValidVehicle);

    [Given("I have entered valid insurant data")]
    public Task GivenIHaveEnteredValidInsurantData() => _state.RequireQuote().FillAsync(ValidInsurant);

    [Given("I have entered valid product data")]
    public Task GivenIHaveEnteredValidProductData() => _state.RequireQuote().FillAsync(ValidProduct);

    [When("I enter the vehicle data:")]
    [When("I enter the insurant data:")]
    [When("I enter the product data:")]
    [When("I enter the quote contact details:")]
    public Task WhenIEnterTheData(DataTable table) => _state.RequireQuote().FillAsync(ScenarioState.KeyValues(table));

    [Given("I continue to the next step")]
    [When("I continue to the next step")]
    public Task WhenIContinueToTheNextStep() => _state.RequireQuote().NextAsync();

    [Given("I select the {string} price option")]
    [When("I select the {string} price option")]
    public Task WhenISelectThePriceOption(string option) => _state.RequireQuote().SelectPriceOptionAsync(option);

    [When("I send the e-mail")]
    public Task WhenISendTheEmail() => _state.RequireQuote().SendEmailAsync();

    [Then("the make dropdown includes:")]
    public async Task ThenTheMakeDropdownIncludes(DataTable table)
    {
        var makes = await _state.RequireQuote().MakeOptionsAsync();
        foreach (var make in ScenarioState.Column(table))
        {
            Assert.That(makes, Does.Contain(make));
        }
    }

    [Then("I am on the {string} step")]
    public async Task ThenIAmOnTheStep(string step)
    {
        await _state.RequireQuote().WaitForStepAsync(step);
        Assert.That(await _state.RequireQuote().CurrentStepAsync(), Is.EqualTo(step), "Current step");
    }

    [Then("the {string} field shows the error {string}")]
    public async Task ThenTheFieldShowsTheError(string field, string error)
    {
        await _state.RequireQuote().WaitForFieldErrorAsync(field, error);
        Assert.That(await _state.RequireQuote().FieldErrorAsync(field), Is.EqualTo(error), $"Error for {field}");
    }

    [Then("the price options are:")]
    public async Task ThenThePriceOptionsAre(DataTable table)
    {
        Assert.That(await _state.RequireQuote().PriceOptionsAsync(), Is.EqualTo(ScenarioState.Column(table)), "Price options");
    }

    [Then("every price option shows a yearly price")]
    public async Task ThenEveryPriceOptionShowsAYearlyPrice()
    {
        var prices = await _state.RequireQuote().YearlyPricesAsync();
        Assert.Multiple(() =>
        {
            Assert.That(prices, Has.Count.EqualTo(4), "Four prices");
            // Prices are formatted with thousands separators, e.g. 1,448.00
            Assert.That(prices, Has.All.Match(@"^[\d,]+(\.\d+)?$"), "Numeric prices");
        });
    }

    [Then("I see the quote success message {string}")]
    public async Task ThenISeeTheQuoteSuccessMessage(string message)
    {
        Assert.That(await _state.RequireQuote().SuccessMessageAsync(), Is.EqualTo(message), "Success message");
    }
}
