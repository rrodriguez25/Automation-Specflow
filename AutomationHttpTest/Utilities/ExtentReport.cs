using AventStack.ExtentReports.Reporter.Configuration;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports;
using TechTalk.SpecFlow;

namespace AngusHttpTest.Utilities
{
    public class ExtentReport
    {
        private readonly ScenarioContext _scenarioContext;

        public static ExtentReports _extentReports;
        [ThreadStatic]
        public static ExtentTest _feature;
        [ThreadStatic]
        public static ExtentTest _scenario;
        //public static ExtentTest testlog;


        public static String dir = AppDomain.CurrentDomain.BaseDirectory;
        public static String testResultPath = dir.Replace("bin\\Debug\\net6.0", "TestResults");

        public ExtentReport(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        public static void ExtentReportInit()
        {
            var htmlReporter = new ExtentHtmlReporter(testResultPath);
            htmlReporter.Config.ReportName = "Automation Status Report";
            htmlReporter.Config.DocumentTitle = "Automation Status Report";
            htmlReporter.Config.Theme = Theme.Standard;
            htmlReporter.Start();

            _extentReports = new ExtentReports();
            _extentReports.AttachReporter(htmlReporter);
            _extentReports.AddSystemInfo("Application", "TBD App");
            _extentReports.AddSystemInfo("TestType", "Http");
            _extentReports.AddSystemInfo("OS", "Windows");
        }

        public static void ExtentReportTearDown()
        {
            _extentReports.Flush();
        }


    }
}
