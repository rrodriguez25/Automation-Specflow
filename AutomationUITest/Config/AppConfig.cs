using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationUITest.Config
{
    public static class AppConfig
    {
        public static string domain;
        public static string domainURL;

        public static string dbServer;
        public static string dbCredentials;
        public static string dbPort;
        public static string dbconnectionString;

        public static string implicitWait;
        public static string headlessMode;

        public static string proLeaseEnv;
        public static string proLeaseDomain;
        public static string proLeaseWebURL;

        static AppConfig()
        {
            proLeaseEnv = "qa2";
            proLeaseDomain = "proleaseweb.com";

            //GENERIC
            domain = TestContext.Parameters["UITestDomain"] ?? throw new ArgumentNullException("UIDomain");

            dbServer = TestContext.Parameters["DBserver"] ?? throw new ArgumentNullException("DBserver");
            dbCredentials = TestContext.Parameters["DBloginCredentials"] ?? throw new ArgumentNullException("DBloginCredentials");
            dbPort = TestContext.Parameters["DBport"] ?? throw new ArgumentNullException("DBport");

            implicitWait = TestContext.Parameters["ImplicitWait"] ?? throw new ArgumentNullException("ImplicitWait");
            headlessMode = TestContext.Parameters["HeadlessMode"] ?? throw new ArgumentNullException("HeadlessMode");

            domainURL = $"https://{domain}.com";
            proLeaseWebURL = "https://" + proLeaseEnv + "." + proLeaseDomain;
            //V4 DB connection
            if (dbPort.Equals(""))
                dbconnectionString = "Server=tcp:" + dbServer + ";User ID=" + dbCredentials.Split("\\")[0] + ";Password=" + dbCredentials.Split("\\")[1] + ";Connection Timeout=30;TrustServerCertificate=True;";
            else
                dbconnectionString = "Server=tcp:" + dbServer + "," + dbPort + ";User ID=" + dbCredentials.Split("\\")[0] + ";Password=" + dbCredentials.Split("\\")[1] + ";Connection Timeout=30;TrustServerCertificate=True;";


            
        }

    }
}
