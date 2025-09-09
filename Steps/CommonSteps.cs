using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using SauceDemoTesting.Configuration;

namespace SauceDemoTesting.Steps
{
    [Binding]
    public class CommonSteps
    {
        private IWebDriver _driver;
        private readonly TestConfiguration _config;

        public CommonSteps(IWebDriver driver, TestConfiguration config)
        {
            _driver = driver;
            _config = config;
        }

        [Given("User is on the {string} page")]
        public void NavigateTo(string pageName)
        {
            string url = _config.GetUrl(pageName);

            if (string.IsNullOrEmpty(url))
            {
                throw new ArgumentException($"URL for {pageName} is not configured in TestSettings.");
            }

            _driver.Navigate().GoToUrl(url);
        }
    }
}
