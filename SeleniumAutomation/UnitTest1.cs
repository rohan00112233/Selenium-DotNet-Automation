using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAutomation.Pages;

namespace SeleniumAutomation;

public class LoginTests
{
    [Test]
    public void ValidLoginTest()
    {
        IWebDriver driver = new ChromeDriver();

        try
        {
            LoginPage loginPage = new LoginPage(driver);

            loginPage.Open();
            loginPage.EnterUsername("standard_user");
            loginPage.EnterPassword("secret_sauce");
            loginPage.ClickLogin();

            string heading = driver.FindElement(
                By.ClassName("title")).Text;

            Assert.That(heading, Is.EqualTo("Products"));

            driver.FindElement(
                By.Id("add-to-cart-sauce-labs-backpack")).Click();

            driver.FindElement(
                By.ClassName("shopping_cart_link")).Click();

            IWebElement cartItem = driver.FindElement(
                By.ClassName("cart_item"));

            string cartProduct = cartItem.FindElement(
                By.ClassName("inventory_item_name")).Text;

            Assert.That(cartProduct, Is.EqualTo("Sauce Labs Backpack"));
        }
        finally
        {
            driver.Quit();
        }
    }

    [Test]
    public void InvalidLoginTest()
    {
        IWebDriver driver = new ChromeDriver();

        try
        {
            LoginPage loginPage = new LoginPage(driver);

            loginPage.Open();
            loginPage.EnterUsername("invalid_user");
            loginPage.EnterPassword("invalid_password");
            loginPage.ClickLogin();

            string errorMessage = loginPage.GetErrorMessage();

            TestContext.Out.WriteLine(errorMessage);

            Assert.That(errorMessage, Is.EqualTo(
                "Epic sadface: Username and password do not match any user in this service"));
        }
        finally
        {
            driver.Quit();
        }
    }
}