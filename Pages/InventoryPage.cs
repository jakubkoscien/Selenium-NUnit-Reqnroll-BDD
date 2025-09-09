using OpenQA.Selenium;

namespace SauceDemoTesting.Pages
{
    public class InventoryPage
    {
        private readonly IWebDriver _driver;

        public InventoryPage(IWebDriver driver)
        {
            _driver = driver;
        }

        IWebElement ProductTitle => _driver.FindElement(By.ClassName("inventory_item_name"));
        IWebElement AddToCartButton(string productName) => 
            _driver.FindElement(By.XPath($"//div[contains(text(), '{productName}')]/following-sibling::button[contains(@class, 'btn_inventory')]"));
    }
}
