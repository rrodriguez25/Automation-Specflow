using AutomationUITest.Config;
using OpenQA.Selenium;
using ProleaseUITest.Drivers;
using TechTalk.SpecFlow;

namespace ProleaseUITest.Tests.StepDefinitions
{
    [Binding]
    public class GlobalSteps
    {
        IWebDriver? driver;
        private FeatureContext _featureContext;
        private ScenarioContext _scenarioContext;

        public GlobalSteps(FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            _featureContext = featureContext;
            _scenarioContext = scenarioContext;
        }

        [Given(@"Run Test Scenarios individually")]
        public void GivenRunTestScenariosIndividually()
        {
            _featureContext["RunScenariosIndividually"] = true;
        }

        [Given(@"Open Browser as: (.*)")]
        public void GivenOpenBrowserAsChrome(string browser)
        {
            //Setup WebDriver IMPLICIT TIME WAIT
            WebDriverLibrary webDriverLibrary = new WebDriverLibrary(_scenarioContext);
            driver = webDriverLibrary.Setup(browser);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Double.Parse(AppConfig.implicitWait));
            driver.Manage().Window.Maximize();
        }

        [Given(@"Browser domain url for: (.*)")]
        public void GivenBrowserDomainUrlForProlease(string urlDomain)
        {
            if (urlDomain == "Swag Labs")
                driver!.Url = AppConfig.domainURL;
            else
                throw new Exception("Invalid URL Domain");
        }



    }
}
