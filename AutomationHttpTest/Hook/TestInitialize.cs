using AventStack.ExtentReports.Gherkin.Model;
using NUnit.Framework;
using TechTalk.SpecFlow;
using AngusHttpTest.Utilities;
using AngusHttpTest.ConfigFiles;

[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(3)]

namespace AngusHttpTest.Hook
{
    [Binding]
    public sealed class TestInitialize : ExtentReport
    {
        private readonly ScenarioContext _scenarioContext;

        public TestInitialize(ScenarioContext scenarioContext) : base(scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            //Console.WriteLine("Running before test run...");
            ExtentReportInit();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            //Console.WriteLine("Running after test run...");
            ExtentReportTearDown();
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            //Console.WriteLine("Running before feature...");
            _feature = _extentReports.CreateTest<Feature>(featureContext.FeatureInfo.Title);

            featureContext.Add("stopTest", false);
            featureContext.Add("RunScenariosIndividually", false);

        }

        [AfterFeature]
        public static void AfterFeature()
        {
            //Console.WriteLine("Running after feature...");
        }
        
        [BeforeScenario("@sanity")]
        public void BeforeScenarioWithTag(FeatureContext featureContext)
        {
            switch (featureContext.FeatureInfo.Title)
            {
                case "FeatureSanityTest1":
                    if (AppConfig.sanity_Test1.ToLower().Equals("no"))
                        SkipScenario();
                    break;
                case "FeatureSanityTest2":
                    if (AppConfig.sanity_Test2.ToLower().Equals("no"))
                        SkipScenario();
                    break;
                default:
                    Assert.Fail($"Feature: {featureContext.FeatureInfo.Title} not found on sanityconfig. Skipping test");
                    break;
            }
        }
        
        [BeforeScenario]
        public void BeforeScenario(FeatureContext featureContext)
        {
            //Console.WriteLine("Running before scenario...");

            featureContext.TryGetValue("stopTest", out bool stopTest);
            featureContext.TryGetValue("RunScenariosIndividually", out bool runScenariosIndivisually);

            if (!stopTest)
                _scenario = _feature.CreateNode<Scenario>(_scenarioContext.ScenarioInfo.Title);
            else if (runScenariosIndivisually)
                _scenario = _feature.CreateNode<Scenario>(_scenarioContext.ScenarioInfo.Title);
            else
            {
                _scenario = _feature.CreateNode<Scenario>($"SKIPPED - {_scenarioContext.ScenarioInfo.Title}\n\n ... Scenario not run, previous Scenario failed.")
                    .Skip("SKIPPED - Scenario not run, previous Scenario failed.");
                Assert.Inconclusive("SKIPPED - Scenario not run...previous Scenario failed.");
            }
        }

        [AfterScenario]
        public void AfterScenario()
        {
            //Console.WriteLine("Running after scenario...");
        }

        [BeforeStep]
        public void BeforeStep()
        {

        }

        [AfterStep]
        public void AfterStep(FeatureContext featureContext, ExtentReportLogger reportLog)
        {
            //Console.WriteLine("Running after step....");
            string stepType = _scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            string stepName = _scenarioContext.StepContext.StepInfo.Text;

            //When scenario passed
            if (_scenarioContext.TestError == null)
            {
                if (stepType == "Given")
                {
                    if(!stepName.Equals("Run Test Scenarios individually"))
                        _scenario.CreateNode<Given>(stepName);
                }
                else if (stepType == "When")
                    _scenario.CreateNode<When>(stepName);
                else if (stepType == "Then")
                    _scenario.CreateNode<Then>(stepName);
                else if (stepType == "And")
                    _scenario.CreateNode<And>(stepName);
            }


            //When scenario fails
            if (_scenarioContext.TestError != null)
            {
                featureContext["stopTest"] = true;

                if (stepType == "Given")
                {
                    _scenario.CreateNode<Given>(stepName).Fail(_scenarioContext.TestError.Message).Info(reportLog.GetLog());
                }
                else if (stepType == "When")
                {
                    _scenario.CreateNode<When>(stepName).Fail(_scenarioContext.TestError.Message).Info(reportLog.GetLog());
                }
                else if (stepType == "Then")
                {
                    _scenario.CreateNode<Then>(stepName).Fail(_scenarioContext.TestError.Message).Info(reportLog.GetLog());
                }
                else if (stepType == "And")
                {
                    _scenario.CreateNode<And>(stepName).Fail(_scenarioContext.TestError.Message).Info(reportLog.GetLog());
                }

            }

        }

        public void SkipScenario()
        {
            string testDisabledMessage = "Test disabled in sanityConfig.";
            _scenario = _feature.CreateNode<Scenario>($"DISABLED - {_scenarioContext.ScenarioInfo.Title}\n\n ... {testDisabledMessage}")
                            .Skip(testDisabledMessage);
            Assert.Ignore(testDisabledMessage);
        }

    }
}

