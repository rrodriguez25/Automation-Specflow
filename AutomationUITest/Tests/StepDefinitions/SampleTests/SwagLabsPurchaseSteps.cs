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
    public class SwagLabsPurchaseSteps
    {
        IWebDriver driver;
        //WebDriverLibrary webDriverLibrary;
        private readonly ScenarioContext _scenarioContext;
        //WebDriverWait wait;

        public SwagLabsPurchaseSteps(ScenarioContext scenarioContext, SwagLabsLoginPage swaglabsLogin)
        {
            //Dependency Injection
            _scenarioContext = scenarioContext;
            driver = _scenarioContext.Get<IWebDriver>("WebDriver");
            //wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [When(@"User adds items to Cart:")]
        public void WhenUserAddsItemsToCart(Table table)
        {
            dynamic products = table.CreateDynamicSet();

            foreach (var productToAdd in products)
            {
                //Add items to Cart
                string product = productToAdd.ProductName;
                product = product.ToLower().Replace(" ", "-");
                driver.FindElement(By.XPath($"//button[@id='add-to-cart-sauce-labs-{product}']")).Click();
            }
            
        }

        [Then(@"Ensure (.*) items added to Cart")]
        public void ThenEnsureItemsAddedToCart(int numProductsInCart)
        {
            Thread.Sleep(1000);
            //Check number of items in Cart
            var cartbadge = driver.FindElement(By.XPath("//a//span[@class='shopping_cart_badge']"));
            string numProducts = cartbadge.Text;
            Assert.That(numProducts.Equals(numProductsInCart.ToString()));

            var cartbadge2 = driver.FindElement(By.XPath("//a//span[@class='shopping_cart_badge']")).GetAttribute("innerText");

            //int numProducts = driver.FindElements(By.XPath("//div[@class='cart_item']")).Count;
        }

        [When(@"Click on Shopping Cart")]
        public void WhenClickOnShoppingCart()
        {
            driver.FindElement(By.XPath("//a[@class='shopping_cart_link']")).Click();
        }

        [Then(@"Ensure products are in Cart:")]
        public void ThenEnsureProductsAreInCart(Table table)
        {
            dynamic products = table.CreateDynamicSet();

            //Get elements in Cart
            foreach (var product in products)
            {
                string productName = product.ProductName;
                productName = productName.ToLower().Replace(" ", "-");
                var productInCart = driver.FindElement(By.XPath($"//div[@class='cart_list']//div[@class='cart_item_label' and contains(text(), '{productName}')]"));
                Assert.That(productInCart.Displayed);
            }

        }

        [When(@"Click on Checkout")]
        public void WhenClickOnCheckout()
        {
            driver.FindElement(By.XPath("//button[@id='checkout']")).Click();
        }

        [When(@"Enter the following details:")]
        public void WhenEnterTheFollowingDetails(Table table)
        {
            dynamic userInfo = table.CreateDynamicInstance();

            //Enter User Information
            driver.FindElement(By.XPath("//input[@id='first-name']")).SendKeys(userInfo.FirstName);
            driver.FindElement(By.XPath("//input[@id='last-name']")).SendKeys(userInfo.LastName);
            driver.FindElement(By.XPath("//input[@id='postal-code']")).SendKeys(userInfo.ZipCode);
        }

        [When(@"Click on Continue")]
        public void WhenClickOnContinue()
        {
            driver.FindElement(By.XPath("//button[@id='continue']")).Click();
        }

        [When(@"Click on Finish")]
        public void WhenClickOnFinish()
        {
            driver.FindElement(By.XPath("//button[@id='finish']")).Click();
        }

        [Then(@"Ensure the message is displayed: ""([^""]*)""")]
        public void ThenEnsureTheMessageIsDisplayed(string message)
        {
            //Check if message is displayed
            var messageDisplayed = driver.FindElement(By.XPath($"//h2[contains(text(), '{message}')]"));
            Assert.That(messageDisplayed.Displayed);
        }


    }
}
