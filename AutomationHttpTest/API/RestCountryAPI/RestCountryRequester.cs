using AngusHttpTest.API.APIHandler;
using System.Reflection;

namespace AutomationHttpTest.API.RestCountryAPI
{
    public class RestCountryRequester
    {
        private RestCountryModel apiModel;
        private APIController apiHandler;

        public RestCountryRequester(RestCountryModel apiModel, APIController apiHandler)
        {
            this.apiModel = apiModel;
            this.apiHandler = apiHandler;
        }

        public async Task<string> Get_All()
        {
            apiHandler.LogEndpointInfo(apiModel, apiHandler.getMethodName(MethodBase.GetCurrentMethod()!).Name);

            var parameters = new Dictionary<string, string>
            {

            };

            return await apiHandler.SendRequestAsync(apiModel.Auth, parameters, apiModel.Get_All,
                200);
        }

        public async Task<string> Get_SearchCountries(string name, bool fullText = false)
        {
            apiHandler.LogEndpointInfo(apiModel, apiHandler.getMethodName(MethodBase.GetCurrentMethod()!).Name);

            var parameters = new Dictionary<string, string>
            {
                { "name", name },
                { "bool", fullText.ToString() }
            };

            return await apiHandler.SendRequestAsync(apiModel.Auth, parameters, apiModel.Get_SearchCountries,
                200);
        }
    }
}
