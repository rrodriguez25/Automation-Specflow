using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using AventStack.ExtentReports.Reporter.Configuration;
using NUnit.Framework;

namespace ProleaseUITest.Utilities
{
    public class ExtentReportUI
    {
        private readonly ScenarioContext _scenarioContext;

        private static ExtentReports? _extentReportsUI;
        [ThreadStatic]
        private static ExtentTest? _featureExtentUI;
        [ThreadStatic]
        private static ExtentTest? _scenarioExtentUI;
        
        public static string reportPath = "";

        public ExtentReportUI(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        public static void ExtentReportInit()
        {
            //Set Report Path to view UI Test Results
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory)!.Parent!.Parent!.FullName;
            reportPath = projectDirectory + $"\\TestResultsUI\\TestResultsUI{DateTime.Now:yyyyMMddHHmmss}\\";

            var htmlReporter = new ExtentHtmlReporter(reportPath);
            htmlReporter.Config.ReportName = "Automation Status Report";
            htmlReporter.Config.DocumentTitle = "Automation Status Report";
            htmlReporter.Config.Theme = Theme.Standard;
            htmlReporter.Start();

            _extentReportsUI = new ExtentReports();
            _extentReportsUI.AttachReporter(htmlReporter);
            _extentReportsUI.AddSystemInfo("Application", "TBD UI App");
            _extentReportsUI.AddSystemInfo("TestType", "UI");
            _extentReportsUI.AddSystemInfo("OS", "Windows");
        }

        public static void ExtentReportTearDown()
        {
            _extentReportsUI!.Flush();
        }

        public static void Create_BeforeFeatureReport(FeatureContext featureContext)
        {
            _featureExtentUI = _extentReportsUI!.CreateTest<Feature>(featureContext.FeatureInfo.Title);

            featureContext.Add("stopTest", false);
            featureContext.Add("RunScenariosIndividually", false);
        }

        public MediaEntityModelProvider GetScreenshot(string name)
        {
            var screenshot = ((ITakesScreenshot)_scenarioContext.Get<IWebDriver>("WebDriver")).GetScreenshot().AsBase64EncodedString;
            return MediaEntityBuilder.CreateScreenCaptureFromBase64String(screenshot, name).Build();
        }

        
        public void Create_ReportingSteps(FeatureContext featureContext)
        {
            var _stepType = _scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            var _stepInfo = _scenarioContext.StepContext.StepInfo.Text;

            if (_scenarioContext.TestError == null)
            {
                if (_stepType == "Given")
                {
                    if (!_stepInfo.Equals("Run Test Scenarios individually"))
                        _scenarioExtentUI!.CreateNode<Given>(": " + _stepInfo);
                }
                else if (_stepType == "When")
                    _scenarioExtentUI!.CreateNode<When>($": " + _stepInfo);
                else if (_stepType == "Then")
                    _scenarioExtentUI!.CreateNode<Then>($": " + _stepInfo);
                else if (_stepType == "And")
                    _scenarioExtentUI!.CreateNode<And>($": " + _stepInfo);

            }
            else if (_scenarioContext.TestError != null)
            {
                featureContext["stopTest"] = true;
                var mediaEntity = GetScreenshot(_scenarioContext.ScenarioInfo.Title.Trim());

                if (_stepType == "Given")
                    _scenarioExtentUI!.CreateNode<Given>($": " + _stepInfo).Fail(_scenarioContext.TestError.Message, mediaEntity);
                else if (_stepType == "When")
                    _scenarioExtentUI!.CreateNode<When>($": " + _stepInfo).Fail(_scenarioContext.TestError.Message, mediaEntity);
                else if (_stepType == "Then")
                    _scenarioExtentUI!.CreateNode<Then>($": " + _stepInfo).Fail(_scenarioContext.TestError.Message, mediaEntity);
            }
        }
        
        public void Create_BeforeScenarioReport(bool stopTest, bool runScenariosIndivisually)
        {
            if (!stopTest)
                _scenarioExtentUI = _featureExtentUI!.CreateNode<Scenario>(_scenarioContext.ScenarioInfo.Title);
            else if (runScenariosIndivisually)
                _scenarioExtentUI = _featureExtentUI!.CreateNode<Scenario>(_scenarioContext.ScenarioInfo.Title);
            else
            {
                _scenarioExtentUI = _featureExtentUI!.CreateNode<Scenario>($"SKIPPED - {_scenarioContext.ScenarioInfo.Title}\n\n ... Scenario not run, previous Scenario failed.")
                    .Skip("SKIPPED - Scenario not run, previous Scenario failed.");
                Assert.Inconclusive("SKIPPED - Scenario not run...previous Scenario failed.");
            }
        }

        
        public static void DuplicateReport(string path)
        {
            FileInfo f = new FileInfo(path);

            string directory = Path.GetDirectoryName(path)!;
            string directoryUp = Directory.GetParent(directory)!.FullName;
            string extension = Path.GetExtension(path);
            string newFullPath;

            if (File.Exists(path))
            {
                string newFilename = $"Automation_UITest_Report{extension}";
                newFullPath = Path.Combine(directoryUp, newFilename);
                f.CopyTo(newFullPath, true);
            }

        }
        

    }
}
