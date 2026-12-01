using Microsoft.Playwright;
using TricentisTests.Support;

namespace TricentisTests.Pages;

/// <summary>
/// The automobile insurance quote form (app.php): one page with five steps shown one at a time.
/// Vehicle, insurant, product and quote fields are filled from plain-English keys used in the feature tables.
/// </summary>
public class QuotePage : BasePage
{
    /// <summary>Step name -> an input that is only visible while that step is shown.</summary>
    private static readonly (string Step, string Selector)[] StepMarkers =
    {
        ("Enter Vehicle Data", "#make"),
        ("Enter Insurant Data", "#firstname"),
        ("Enter Product Data", "#startdate"),
        ("Select Price Option", "#priceTable"),
        ("Send Quote", "#email"),
    };

    /// <summary>Feature-table key -> input id.</summary>
    private static readonly Dictionary<string, string> FieldIds = new()
    {
        ["make"] = "make", ["engine performance"] = "engineperformance", ["date of manufacture"] = "dateofmanufacture",
        ["number of seats"] = "numberofseats", ["fuel type"] = "fuel", ["list price"] = "listprice",
        ["license plate number"] = "licenseplatenumber", ["annual mileage"] = "annualmileage",
        ["first name"] = "firstname", ["last name"] = "lastname", ["date of birth"] = "birthdate",
        ["street address"] = "streetaddress", ["country"] = "country", ["zip code"] = "zipcode", ["city"] = "city",
        ["occupation"] = "occupation", ["website"] = "website",
        ["start date"] = "startdate", ["insurance sum"] = "insurancesum", ["merit rating"] = "meritrating",
        ["damage insurance"] = "damageinsurance", ["courtesy car"] = "courtesycar",
        ["e-mail"] = "email", ["phone"] = "phone", ["username"] = "username", ["password"] = "password",
        ["confirm password"] = "confirmpassword", ["comments"] = "Comments",
    };

    private static readonly Dictionary<string, string> HobbyIds = new()
    {
        ["Speeding"] = "speeding", ["Bungee Jumping"] = "bungeejumping", ["Cliff Diving"] = "cliffdiving",
        ["Skydiving"] = "skydiving", ["Other"] = "other",
    };

    private static readonly Dictionary<string, string> OptionalProductIds = new()
    {
        ["Euro Protection"] = "EuroProtection", ["Legal Defense Insurance"] = "LegalDefenseInsurance",
    };

    public QuotePage(IPage page) : base(page)
    {
    }

    private ILocator PriceTable => Page.Locator("#priceTable");
    public ILocator SuccessAlert => Page.Locator(".sweet-alert.visible");
    public ILocator SuccessTitle => SuccessAlert.Locator("h2");

    /// <summary>Goes through the home page so the app records the vehicle type; opening app.php directly leaves it undefined.</summary>
    public async Task<QuotePage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/index.php");
        await Page.Locator("#nav_automobile").First.ClickAsync(); // the id appears twice on the home page
        await Page.Locator("#make").WaitForAsync();
        return this;
    }

    public async Task<string> CurrentStepAsync()
    {
        foreach (var (step, selector) in StepMarkers)
        {
            if (await Page.Locator(selector).IsVisibleAsync())
            {
                return step;
            }
        }
        return "unknown";
    }

    public async Task<QuotePage> WaitForStepAsync(string step)
    {
        await Page.Locator(StepMarkers.First(m => m.Step == step).Selector).WaitForAsync();
        return this;
    }

    /// <summary>The visible step's Next button (one per step, all with class "next").</summary>
    public async Task<QuotePage> NextAsync()
    {
        await Page.Locator("button.next:visible").First.ClickAsync();
        return this;
    }

    public async Task<IReadOnlyList<string>> MakeOptionsAsync() =>
        (await Page.Locator("#make option").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    /// <summary>Fills only the keys present. Dropdowns are matched by visible text; dates are typed and the picker closed.</summary>
    public async Task<QuotePage> FillAsync(IReadOnlyDictionary<string, string> form)
    {
        foreach (var (key, value) in form)
        {
            switch (key)
            {
                case "gender":
                    await ClickLabelAsync(value.Equals("Male", StringComparison.OrdinalIgnoreCase) ? "gendermale" : "genderfemale");
                    break;
                case "hobbies":
                    await SplitAndClickAsync(value, HobbyIds);
                    break;
                case "optional products":
                    await SplitAndClickAsync(value, OptionalProductIds);
                    break;
                default:
                    await SetFieldAsync(key, value);
                    break;
            }
        }
        return this;
    }

    private async Task SetFieldAsync(string key, string value)
    {
        if (!FieldIds.TryGetValue(key, out var id))
        {
            throw new ArgumentException($"Unknown form field: {key}");
        }
        var element = Page.Locator($"#{id}");
        var tag = await element.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
        if (tag == "select")
        {
            await element.SelectOptionAsync(new SelectOptionValue { Label = value });
        }
        else
        {
            // Type key by key so the form's keyup validation runs, as it would for a real user.
            await element.ClickAsync();
            await element.FillAsync("");
            await element.PressSequentiallyAsync(value);
            if (id.Contains("date"))
            {
                await element.PressAsync("Escape"); // close the jQuery UI date picker
            }
        }
    }

    private async Task SplitAndClickAsync(string commaSeparated, IReadOnlyDictionary<string, string> ids)
    {
        foreach (var label in commaSeparated.Split(','))
        {
            if (!ids.TryGetValue(label.Trim(), out var id))
            {
                throw new ArgumentException($"Unknown option: {label}");
            }
            await ClickLabelAsync(id);
        }
    }

    /// <summary>Radios and checkboxes are custom-styled and wrapped in their label, so the label is the clickable element.</summary>
    private Task ClickLabelAsync(string inputId) => Page.Locator($"label:has(#{inputId})").ClickAsync();

    public Task SelectPriceOptionAsync(string option) => ClickLabelAsync("select" + option.ToLowerInvariant());

    /// <summary>Price option names from the table header, e.g. Silver, Gold, Platinum, Ultimate.</summary>
    public async Task<IReadOnlyList<string>> PriceOptionsAsync() =>
        (await PriceTable.Locator("thead th").AllInnerTextsAsync()).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();

    /// <summary>Yearly prices in the first body row, e.g. ["122", "233", "344", "455"].</summary>
    public async Task<IReadOnlyList<string>> YearlyPricesAsync() =>
        (await PriceTable.Locator("tbody tr:first-child td").AllInnerTextsAsync()).Skip(1).Select(t => t.Trim()).ToList();

    /// <summary>The validation message shown for a field, or "" when the field is valid.</summary>
    public Task<string> FieldErrorAsync(string key) =>
        Page.Locator($"#{FieldIds[key]}").EvaluateAsync<string>(
            "el => { const f = el.closest('.field'); const e = f ? f.querySelector('.error') : null; return e ? e.textContent.trim() : ''; }");

    public async Task WaitForFieldErrorAsync(string key, string expected)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(TestConfig.ExpectTimeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            if (await FieldErrorAsync(key) == expected)
            {
                return;
            }
            await Task.Delay(200);
        }
    }

    public async Task<QuotePage> SendEmailAsync()
    {
        await Page.Locator("#sendemail").ClickAsync();
        await SuccessAlert.WaitForAsync();
        return this;
    }

    public async Task<string> SuccessMessageAsync() => (await SuccessTitle.InnerTextAsync()).Trim();
}
