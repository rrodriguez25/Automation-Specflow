using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;

namespace AutomationUITest.Utilities
{
    public class WaitHelper
    {
        private readonly IWebDriver driver;
        private readonly ScenarioContext _scenarioContext;

        public WaitHelper(ScenarioContext _scenarioContext)
        {
            this._scenarioContext = _scenarioContext;
            driver = _scenarioContext.Get<IWebDriver>("WebDriver");
        }

        //Method to wait for an element to be clickable
        public IWebElement WaitForElementToBeClickable(By locator, int timeOut = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeOut));

            try
            {
                // Wait for the element to be both displayed and enabled (clickable)
                var element = wait.Until(d =>
                {
                    var el = d.FindElement(locator);
                    return el.Displayed && el.Enabled ? el : null;
                });

                return element!;
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine($"Timeout: Element with locator {locator} is not clickable.");
                throw; // Optionally, handle or log further
            }
        }

        public IWebElement WaitForElementToBeClickable(By locator, int timeOut = 5, int retryCount = 1)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeOut));
            IWebElement? element = null;

            for (int attempt = 1; attempt <= retryCount; attempt++)
            {
                try
                {
                    // Wait for the element to be both displayed and enabled (clickable)
                    element = wait.Until(d =>
                    {
                        var el = d.FindElement(locator);
                        return el.Displayed && el.Enabled ? el : null;
                    })!;
                    break; // Exit the loop if the element is found
                }
                catch (WebDriverTimeoutException)
                {
                    Console.WriteLine($"Attempt {attempt} failed: Element with locator {locator} is not clickable.");
                    if (attempt == retryCount) throw; // Rethrow if last attempt
                }
                catch (StaleElementReferenceException)
                {
                    Console.WriteLine($"Attempt {attempt} failed: Element with locator {locator} is stale.");
                    if (attempt == retryCount) throw; // Rethrow if last attempt
                }
            }

            return element!;
        }
    }
}
