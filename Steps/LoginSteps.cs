using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using SauceDemoTesting.Pages;
using System;

namespace SauceDemoTesting.Steps
{
    [Binding]
    public class LoginSteps(IWebDriver driver, LoginPage loginPage)
    {
        #region Successful login with valid credentials

        [When("User enters {string} as username and {string} as password")]
        public void UserEntersCredentials(string username, string password)
        {
            // Assuming LoginPage has methods to enter username and password
            loginPage.EnterCredentials(username, password);
        }

        [When("User click the login button")]
        public void UserClicksLoginButton()
        {
            // Assuming LoginPage has a method to click the login button
            loginPage.ClickLoginButton();
        }

        [Then("User should be redirected to the products page")]
        public void UserShouldBeRedirectedToProductsPage()
        {
            // Assuming LoginPage has a method to verify redirection
            Assert.That(driver.Url, Is.EqualTo("https://www.saucedemo.com/inventory.html"));
        }

        #endregion

        #region Unsuccessful login with invalid credentials

        [Then("User should see an error message")]
        public void ThenUserShouldSeeAnErrorMessage()
        {
            Assert.That(loginPage.ErrorMessageVisible(), Is.True);
        }

        #endregion

    }
}
