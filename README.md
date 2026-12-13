# Selenium .NET Automation

A hands-on learning project for browser automation using **C#**, **.NET 10**, **Selenium WebDriver**, and **NUnit**.

The tests use the public SauceDemo practice website: https://www.saucedemo.com/

## Technologies

- C#
- .NET 10
- Selenium WebDriver 4.55.0
- Selenium Support 4.55.0
- NUnit

## Current test coverage

1. **Valid login and cart flow**
   - Opens SauceDemo.
   - Signs in with the standard test account.
   - Verifies that the Products page is displayed.
   - Adds the Sauce Labs Backpack to the cart.
   - Opens the cart and verifies the product name.

2. **Invalid login**
   - Attempts to sign in with invalid credentials.
   - Reads the displayed error message.
   - Verifies the expected error text.

## Project structure

```text
SeleniumAutomation/
├── Pages/
│   └── LoginPage.cs
├── UnitTest1.cs
└── SeleniumAutomation.csproj
```

The test class is currently named `LoginTests`, although its file is still named `UnitTest1.cs`.

## Run the tests

From the directory containing `SeleniumAutomation.csproj`, run:

```bash
dotnet test
```

The tests launch Chrome through Selenium WebDriver. Keep Chrome installed and available on your machine.

## Concepts covered so far

- `IWebDriver` controls the browser session.
- `IWebElement` represents an element on a page.
- Locators such as `By.Id()` and `By.ClassName()` find elements.
- `SendKeys()`, `Click()`, and `.Text` interact with and read page elements.
- NUnit `[Test]` marks test methods.
- `Assert.That()` checks expected results.
- Explicit waits using `WebDriverWait` wait for elements instead of relying on fixed delays.
- The Page Object Model (POM) keeps login-page locators and actions inside `LoginPage`.

## Revision checklist

- [ ] Explain the role of `IWebDriver` and `IWebElement`.
- [ ] Explain how `By.Id` and `By.ClassName` locate elements.
- [ ] Explain the difference between `Click()`, `SendKeys()`, and `.Text`.
- [ ] Explain why explicit waits are preferred to `Thread.Sleep()`.
- [ ] Explain the purpose of the `LoginPage` class.
- [ ] Explain how NUnit assertions verify application behaviour.
- [ ] Run `dotnet test` and confirm both tests pass.

## Learning status

**Completed:** browser launch, login automation, positive and negative login tests, cart verification, explicit waits, and the first Page Object Model refactor.

**Next:** continue improving the page-object structure and organize the test files.
