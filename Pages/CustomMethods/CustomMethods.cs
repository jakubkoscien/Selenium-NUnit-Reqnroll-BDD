using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace SauceDemoTesting.Pages.CustomMethods
{
    public static class CustomMethods
    {
        public static void EnterText(this IWebElement Locator, string text)
        {
            if (Locator != null)
            {
                Locator.Clear();
                Locator.SendKeys(text);
            }
            else
            {
                throw new ArgumentNullException(nameof(Locator), "Element cannot be null");
            }
        }
    }
}
