using AutomationUITest.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;

namespace ProleaseUITest.Drivers
{
    public class WebDriverLibrary
    {
        private readonly ScenarioContext _scenarioContext;

        public WebDriverLibrary(ScenarioContext scenarioContext) => _scenarioContext = scenarioContext;

        public IWebDriver Setup(string browserName = "chrome")
        {
            var driver = GetBrowserOptions(browserName);

            _scenarioContext["WebDriver"] = driver;
            return driver;
        }

        private dynamic GetBrowserOptions(string browserName)
        {

            switch (browserName.ToLower())
            {
                case "chrome":
                    {
                        var options = new ChromeOptions();

                        //Get download directory
                        string downloadDir = GetDownloadDirectory();

                        //Set Chrome profile to set the download directory
                        options.AddUserProfilePreference("download.default_directory", downloadDir);

                        //Set Chrome options to run headless
                        if (AppConfig.headlessMode == "true")
                        {
                            options.AddArguments("headless"); // Enable headless mode
                            options.AddArguments("no-sandbox"); // Avoids issues in CI environments (e.g., Docker)
                        }

                        return new ChromeDriver(options);
                    }
                case "firefox":
                    {
                        var options = new FirefoxOptions();

                        // Get download directory
                        string downloadDir = GetDownloadDirectory();

                        // Configure the Firefox profile to set the download directory
                        options.SetPreference("browser.download.dir", downloadDir);
                        options.SetPreference("browser.download.folderList", 2);  // 2 means custom location, 1 means desktop, 0 means default location
                        options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "application/octet-stream");  // Automatically download files without asking

                        //Set Edge options to run headless
                        if (AppConfig.headlessMode == "true")
                        {
                            options.AddArguments("--headless"); // Enable headless mode
                        }
                        return new FirefoxDriver(options);//FirefoxOptions();
                    }   
                case "edge":
                    {
                        var options = new EdgeOptions();

                        // Get download directory
                        string downloadDir = GetDownloadDirectory();

                        //Set Edge profile to set the download directory
                        options.AddUserProfilePreference("download.default_directory", downloadDir);
                        //Set Edge options to run headless
                        if (AppConfig.headlessMode == "true")
                        {
                            options.AddArguments("headless"); // Enable headless mode
                            options.AddArguments("no-sandbox"); // Avoids issues in CI environments (e.g., Docker)
                        }
                        return new EdgeDriver(options);
                    }
                default:
                    break;
            }

            return new ChromeDriver();//ChromeOptions();
        }

        private string GetDownloadDirectory()
        {
            string pth = Directory.GetCurrentDirectory();
            string actualPath = pth.Substring(0, pth.LastIndexOf("bin"));
            string projectPath = new Uri(actualPath).LocalPath;
            return projectPath + $"Downloads\\";
        }
    }
}
