using NUnit.Framework;

namespace AngusHttpTest.ConfigFiles
{
    public static class AppConfig
    {
        //GENERIC SETTINGS
        public static string domain;
        public static string domainURL;

        //V4 DB
        public static string dbconnectionString;
        public static string dbServer;
        public static string dbCredentials;
        public static string dbPort;

        //SANITY CONFIG FILE
        public static string sanity_Test1;
        public static string sanity_Test2;

        static AppConfig()
        {
            //GENERIC
            domain = TestContext.Parameters["HttpTestDomain"] ?? throw new ArgumentNullException("HttpDomain");

            dbServer = TestContext.Parameters["DBserver"] ?? throw new ArgumentNullException("DBserver");
            dbCredentials = TestContext.Parameters["DBloginCredentials"] ?? throw new ArgumentNullException("DBloginCredentials");
            dbPort = TestContext.Parameters["DBport"] ?? throw new ArgumentNullException("DBport");

            domainURL = $"https://{domain}.com";

            //V4 DB connection
            if (dbPort.Equals(""))
                dbconnectionString = "Server=tcp:" + dbServer + ";User ID=" + dbCredentials.Split("\\")[0] + ";Password=" + dbCredentials.Split("\\")[1] + ";Connection Timeout=30;TrustServerCertificate=True;";
            else
                dbconnectionString = "Server=tcp:" + dbServer + "," + dbPort + ";User ID=" + dbCredentials.Split("\\")[0] + ";Password=" + dbCredentials.Split("\\")[1] + ";Connection Timeout=30;TrustServerCertificate=True;";

            //SANITY CONFIG FILE
            string workingDirectory = Environment.CurrentDirectory;
            string projectDirectory = Directory.GetParent(workingDirectory)!.Parent!.Parent!.Parent!.FullName;
            string filePath = projectDirectory + "\\AutomationHttpTest\\ConfigFiles\\sanityconfig.properties";
            var dic = File.ReadLines(filePath).Where(a => !a.StartsWith("#")).ToArray()
              .Where(x => !string.IsNullOrWhiteSpace(x))
              .Select(l => l.Split(new[] { '=' }))
              .ToDictionary(s => s[0].Trim(), s => s[1].Trim());

            sanity_Test1 = dic["SanityTest1"];
            sanity_Test2 = dic["SanityTest2"];
        }
    }
}
