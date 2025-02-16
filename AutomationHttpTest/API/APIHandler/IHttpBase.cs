namespace AngusHttpTest.API.APIHandler
{
    public class IHttpBase
    {
        public string? ReqMethod { get; set; }
        public string? ReqPath { get; set; }
        public string ReqBody { get; set; } = "";
        //public string ReqFile { get; set; }
        //public string VerifyText { get; set; }


    }
}
