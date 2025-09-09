using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using Reqnroll.BoDi;
using SauceDemoTesting.Pages;
using SauceDemoTesting.Configuration;

namespace SauceDemoTesting.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly IObjectContainer _container;
        private readonly ScenarioContext _scenarioContext;

        public Hooks(IObjectContainer container, ScenarioContext scenarioContext)
        {
            _container = container;
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void Setup()
        {
            var tags = _scenarioContext.ScenarioInfo.Tags;
            var driver = new ChromeDriver();

            _container.RegisterInstanceAs(new TestConfiguration());
            _container.RegisterInstanceAs<IWebDriver>(driver);
            Console.WriteLine("WebDriver resolved successfully");
            if (tags.Contains("Login"))
            {
                _container.RegisterInstanceAs(new LoginPage(driver));
            }

            if (tags.Contains("Inventory"))
            {
                _container.RegisterInstanceAs(new InventoryPage(driver));
            }
        }

        [AfterScenario] 
        public void TearDown()
        {
            var driver = _container.Resolve<IWebDriver>();
            driver.Quit();
        }

    }
}
