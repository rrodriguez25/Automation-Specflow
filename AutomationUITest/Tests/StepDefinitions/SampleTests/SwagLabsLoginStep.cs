using AutomationUITest.PageModels;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace AutomationUITest.Tests.StepDefinitions.SampleTests
{
    [Binding]
    public class SwagLabsLoginStep
    {
        IWebDriver driver;
        //WebDriverLibrary webDriverLibrary;
        private readonly ScenarioContext _scenarioContext;
        SwagLabsLoginPage swaglabsLoginPage;

        public SwagLabsLoginStep(ScenarioContext scenarioContext, SwagLabsLoginPage swaglabsLoginPage)
        {
            //Dependency Injection
            _scenarioContext = scenarioContext;
            this.swaglabsLoginPage = swaglabsLoginPage;
            driver = _scenarioContext.Get<IWebDriver>("WebDriver");
            
        }

        [When(@"User logs in to Swag Labs as:")]
        public void GivenUserLogsInToProLeaseAs(Table table)
        {
            dynamic data = table.CreateDynamicInstance();

            //Login to Swag Labs
            swaglabsLoginPage.login(driver, data.UserName, data.Password);

            Assert.That(swaglabsLoginPage.isLoggedIn(), "Error, Not signed in to Swag Labs");
        }

        [Then(@"Navigates to (.*) page")]
        public void ThenEnsureUserIsInInventoryPage(string pageName)
        {
            Assert.That(driver.Url.Contains(pageName.ToLower()), $"Error, Not in Inventory Page. URL: {driver.Url}");
        }

    }
}
