using AutomationUITest.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;

namespace AutomationUITest.PageModels
{
    public class SwagLabsLoginPage
    {
        IWebDriver driver;
        private readonly ScenarioContext _scenarioContext;
        private readonly WaitHelper waitHelper;

        public SwagLabsLoginPage(ScenarioContext scenarioContext, WaitHelper waitHelper)
        {
            _scenarioContext = scenarioContext;
            driver = _scenarioContext.Get<IWebDriver>("WebDriver");
            this.waitHelper = waitHelper;
        }

        IWebElement UsernameTxt => driver.FindElement(By.XPath("//input[@id='user-name']"));
        IWebElement PasswordTxt => driver.FindElement(By.XPath("//input[@id='password']"));
        IWebElement LoginBtn => driver.FindElement(By.XPath("//input[@id='login-button']"));


        public void login(IWebDriver driver, string username, string password)
        {
            //Sign in screen - Enter Username and Password
            UsernameTxt.EnterText(username);

            PasswordTxt.EnterText(password);

            LoginBtn.Click();
        }

        public bool isLoggedIn()
        {
            return waitHelper.WaitForElementToBeClickable(By.XPath("//div[@class='app_logo']"), 10).Displayed;
        }
    }
}
