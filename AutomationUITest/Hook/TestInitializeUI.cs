using DocumentFormat.OpenXml.Bibliography;
using NUnit.Framework;
using OpenQA.Selenium;
using ProleaseUITest.Drivers;
using ProleaseUITest.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;

[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(3)]

namespace ProleaseUITest.Hook
{
    [Binding]
    public class TestInitializeUI : ExtentReportUI
    {
        private readonly ScenarioContext _scenarioContextUI;

        public TestInitializeUI(ScenarioContext scenarioContext) : base(scenarioContext) => _scenarioContextUI = scenarioContext;

        [BeforeTestRun]
        public static void InitializeReport()
        {
            ExtentReportInit();
        }

        [AfterTestRun]
        public static void TearDownReport()
        {
            ExtentReportTearDown();

            DuplicateReport(reportPath + "index.html");
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            Create_BeforeFeatureReport(featureContext);
        }

        [AfterFeature]
        public static void AfterFeature()
        {

        }

        [BeforeScenario]
        public void BeforeScenario(FeatureContext featureContext)
        {
            featureContext.TryGetValue("stopTest", out bool stopTest);
            featureContext.TryGetValue("RunScenariosIndividually", out bool runScenariosIndivisually);

            Create_BeforeScenarioReport(stopTest, runScenariosIndivisually);

            Console.WriteLine("Starting " + _scenarioContextUI.ScenarioInfo.Title);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            //Kill the driver
            //_scenarioContextUI.Get<IWebDriver>("WebDriver").Close(); //redundant
            _scenarioContextUI.Get<IWebDriver>("WebDriver").Quit();
        }

        [BeforeStep]
        public void BeforeStep()
        {

        }

        [AfterStep]
        public void InsertReportingSteps(FeatureContext featureContext)
        {
            Create_ReportingSteps(featureContext);
        }


        

    }
}
