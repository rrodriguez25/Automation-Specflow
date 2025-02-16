using AngusHttpTest.API.APIHandler;
using AngusHttpTest.Authentication.Handler;
using AngusHttpTest.ConfigFiles;

namespace AutomationHttpTest.API.RestCountryAPI
{
    public class RestCountryModel : IApiModel
    {
        public string ApiName => "RestCountryAPI";
        public string RootUrl => AppConfig.domainURL + "/v3.1";
        public EntryPoint Auth => EntryPoint.None;

        //Countries
        public IHttpBase Get_All = new IHttpBase();
        public IHttpBase Get_SearchCountries = new IHttpBase();


        public RestCountryModel()
        {
            Get_All.ReqMethod = "Get";
            Get_All.ReqPath = RootUrl + "/all";

            Get_SearchCountries.ReqMethod = "Get";
            Get_SearchCountries.ReqPath = RootUrl + "/name/{name}?fullText={bool}";

        }
    }
}
