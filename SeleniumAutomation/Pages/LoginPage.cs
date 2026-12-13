using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumAutomation.Pages;

public class LoginPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    public LoginPage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    private IWebElement WaitForElement(By locator)
    {
        return wait.Until(d =>
        {
            IWebElement element = d.FindElement(locator);
            return element.Displayed ? element : null;
        });
    }

    public void Open()
    {
        driver.Navigate().GoToUrl("https://www.saucedemo.com/");
    }

    public void EnterUsername(string username)
    {
        WaitForElement(By.Id("user-name")).SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        WaitForElement(By.Id("password")).SendKeys(password);
    }

    public void ClickLogin()
    {
        WaitForElement(By.Id("login-button")).Click();
    }

    public string GetErrorMessage()
    {
        return WaitForElement(
            By.ClassName("error-message-container")).Text;
    }
}