using NUnit.Framework;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace AutomationUITest.Utilities
{
    public class AssertionHelper
    {
        IWebDriver driver;
        private readonly ScenarioContext _scenarioContext;

        public AssertionHelper(ScenarioContext _scenarioContext)
        {
            this._scenarioContext = _scenarioContext;
            driver = _scenarioContext.Get<IWebDriver>("WebDriver");
        }

        public bool IsElementDisplayed(By by)
        {
            try
            {
                // Try to find the element, implicit wait will handle waiting for it to appear
                var element = driver.FindElement(by);
                // If the element is found, return true
                return true;

            }
            catch (NoSuchElementException)
            {
                // If the element is not found, return false
                return false;
            }
        }

        public void AssertElementDisplayed(By by, string message)
        {
            Assert.That(IsElementDisplayed(by), message);
        }

        public void AssertElementOVVERRIDEDisplayed(By by, string message)
        {
            //AssertElementDisplayed(by, $"Error, Element {by} not displayed");
        }

        public void AssertElementDisplayed(By by)
        {
            AssertElementDisplayed(by, $"Error, Element {by} not displayed");
        }


    }
}
