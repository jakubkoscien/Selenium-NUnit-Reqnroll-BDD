using OpenQA.Selenium;
using SauceDemoTesting.Pages.CustomMethods;

namespace SauceDemoTesting.Pages
{
    public class LoginPage
    {
        private IWebDriver _driver;
        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        IWebElement UsernameField => _driver.FindElement(By.Id("user-name"));
        IWebElement PasswordField => _driver.FindElement(By.Id("password"));
        IWebElement LoginButton => _driver.FindElement(By.Id("login-button"));
        IWebElement ErrorMessage => _driver.FindElement(By.XPath("//h3[contains(@data-test,'error')]"));

        public void EnterCredentials(string username, string password)
        {
            UsernameField.EnterText(username);
            PasswordField.EnterText(password);
        }

        public void ClickLoginButton()
        {
            LoginButton.Click();
        }

        public bool ErrorMessageVisible()
        {
            return ErrorMessage.Displayed;
        }

        public void Login(string username, string password)
        {
            EnterCredentials(username, password);
            ClickLoginButton();
        }
    }
}
