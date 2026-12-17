# Vehicle Insurance Quote UI Automation (Playwright + C#, Reqnroll BDD)

Playwright / Reqnroll / NUnit framework on .NET 8 for the public Tricentis Vehicle Insurance sample app:
[sampleapp.tricentis.com/101/app.php](https://sampleapp.tricentis.com/101/app.php).
The app is a five-step automobile insurance quote: vehicle data, insurant data, product data,
price option and sending the quote by e-mail. No login is involved.

Scenarios are written in Gherkin under `Features/`. Step definitions drive a single `QuotePage`
Page Object that maps plain-English field names (as used in the feature tables) to the form, and a
per-scenario `ScenarioState` (Reqnroll context injection) carries state. Reqnroll is the open-source
successor of SpecFlow with the same bindings and project model. One browser is launched per test
run and every scenario gets its own browser context.

A matching Selenium + Java (Cucumber BDD) framework lives in the separate `insurance-selenium-java` repository.

Notes on the app:

- The form must be entered through the home page (`index.php`, Automobile link). Opening `app.php`
  directly leaves the vehicle type undefined, the hidden truck/motorcycle fields then count as
  required, and the price table never appears.
- Yearly prices are formatted with thousands separators (for example 1,448.00).
- Radios and checkboxes (gender, hobbies, optional products, price option) are custom-styled, so the
  page object clicks their labels.
- Text fields are typed key by key (`PressSequentially`) so the form's keyup validation runs as it
  would for a real user; date fields then get Escape to close the jQuery UI date picker.
- Validation messages come from the idealforms library (`Must be a number between 1 and 2000`,
  `Must be only digits`, ...) plus three custom rules for dates and age.

## Features and scenarios (21)

| Feature (tag) | Scenario |
|---|---|
| vehicle (`@vehicle`) | Make dropdown offers the supported manufacturers |
| vehicle | Valid vehicle data leads to the insurant data step |
| vehicle | Engine performance outside the allowed range is rejected |
| vehicle | Date of manufacture must be in the past |
| insurant (`@insurant`) | Valid insurant data leads to the product data step |
| insurant | Insurant must be between 18 and 70 years of age |
| insurant | Zip code must be digits |
| insurant | Valid product data leads to the price options |
| insurant | Start date must be more than one month in the future |
| quote (`@quote`) | Any price option can be selected (Silver, Gold, Platinum, Ultimate) |
| quote | Sending the quote with valid contact details succeeds |
| quote | Confirm password must match the password |
| quote | E-mail must be a valid address |
| vehicle-types (`@vehicletypes`) | The home page offers insurance for four vehicle types |
| vehicle-types | The motorcycle form asks for the model and cylinder capacity |
| vehicle-types | The truck form asks for payload and total weight |
| vehicle-types | A truck's payload must be between 1 and 1000 |
| vehicle-types | The camper form asks for payload, total weight and right hand drive |
| vehicle-types | Going back to the vehicle step keeps the entered data |
| vehicle-types | The price table compares the plans on claims discount and worldwide cover |

## Running

Requirements: .NET 8 SDK (or newer) and PowerShell 7 for the browser install.

```powershell
dotnet build
```

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

```powershell
dotnet test
```

Run one feature by tag (Reqnroll maps tags to NUnit categories):

```powershell
dotnet test --filter "TestCategory=quote"
```

| Setting | Env var | Default (appsettings.json) |
|---|---|---|
| Browser | `BROWSER` | `chromium` (`firefox`, `webkit`, or a channel such as `chrome`, `msedge`) |
| Headless | `HEADLESS` | `true` |
| Base URL | `BASE_URL` | `https://sampleapp.tricentis.com/101` |
| Traces | `PW_TRACE` | `retain-on-failure` (`on`, `off`) |

Artifacts land next to the test assembly: `bin/Debug/net8.0/test-artifacts/traces/*.zip`
(open with `pwsh bin/Debug/net8.0/playwright.ps1 show-trace <file>`) and
`bin/Debug/net8.0/test-artifacts/screenshots/`.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the scenarios headless for every push and pull request to `main`, then uploads results and traces.

## Layout

```
TricentisTests.csproj
appsettings.json
reqnroll.json
GlobalUsings.cs
Features/                  vehicle, insurant, quote
Steps/QuoteSteps.cs
Support/Hooks.cs           browser per run, context per scenario, trace + screenshot on failure
Support/ScenarioState.cs   state shared between steps, table helpers
Support/TestConfig.cs      settings with env overrides
Pages/                     BasePage, QuotePage
```
