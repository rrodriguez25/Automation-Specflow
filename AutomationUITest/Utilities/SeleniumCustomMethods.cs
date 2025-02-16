using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationUITest.Utilities
{
    public static class SeleniumCustomMethods
    {

        public static void EnterText(this IWebElement locator, string text)
        {
            locator.Clear();
            locator.SendKeys(text);
        }

        public static void SelectDropDownByText(this IWebElement locator, string value)
        {
            var selectElement = new SelectElement(locator);
            selectElement.SelectByText(value, true);
        }

        public static void ClickButtonWithShadowRoot(this IWebElement locator)
        {
            locator.GetShadowRoot().FindElement(By.CssSelector("button")).Click();
        }

        public static void SelectTableDropDownByText(this IWebElement locator, IWebDriver driver, string value)
        {
            locator.Click();
            driver.FindElement(By.XPath($"//td[text()='{value}']")).Click();
        }
    }
}
