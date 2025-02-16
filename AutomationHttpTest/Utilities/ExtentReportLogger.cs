namespace AngusHttpTest.Utilities
{
    public class ExtentReportLogger
    {
        private string? logger_message;

        //public string LogInfo { get; set; }

        public void LogInfo(string url, int status, string response)
        {
            logger_message = $"<b>Url:</b> {url} <br />" +
                    $"<b>StatusCode:</b> {status} <br />" +
                    $"<b>Response:</b> {response}";
        }

        public void LogInfo(string url, string postData, int status, string response)
        {
            logger_message = $"<b>Url:</b> {url} <br />" +
                    $"<b>PostData:</b> {postData} <br />" +
                    $"<b>StatusCode:</b> {status} <br />" +
                    $"<b>Response:</b> {response}";
        }

        public void LogSQLInfo(string query)
        {
            logger_message = $"<b>SQL Query:</b> {query}";
        }

        public string GetLog()
        {
            return logger_message!;
        }

        public void ClearLog()
        {
            logger_message = "";
        }

    }
}
