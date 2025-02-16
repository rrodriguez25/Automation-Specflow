using AngusHttpTest.Authentication.Handler;
using AngusHttpTest.Utilities;
using NUnit.Framework;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace AngusHttpTest.API.APIHandler
{
    public class APIController
    {
        private HttpBaseClass httpBaseClass;
        private DataMapper testdata;
        string? endpointInfo;

        public APIController(HttpBaseClass httpBaseClass, DataMapper testdata)
        {
            this.httpBaseClass = httpBaseClass;
            this.testdata = testdata;
        }

        // Helper method to log endpoint info
        public void LogEndpointInfo(IApiModel apiModel, string methodName)
        {
            endpointInfo = $"API: {apiModel.ApiName} - API endpoint: {methodName}";
            Console.WriteLine(endpointInfo);
        }

        // Helper method to build and send request
        public async Task<string> SendRequestAsync(EntryPoint auth, Dictionary<string, string> parameters, IHttpBase endpointModel, int expectedResponseCode, string expectedResponse = "")
        {

            // Add Parameters to testdata
            foreach (var param in parameters)
            {
                testdata.AddOrUpdate(param.Key.ToLower(), param.Value);
            }

            // Build Request from Model and fill in Parameters
            var (reqMethod, reqUrl, reqBody) = buildRequest(testdata, endpointModel);

            // Send Request and handle different HTTP methods
            int responseCode;
            string response;
            switch (reqMethod.ToUpper())
            {
                case "POST":
                    (responseCode, response) = await httpBaseClass.HttpPost(auth, reqUrl, reqBody);
                    break;
                case "GET":
                    (responseCode, response) = await httpBaseClass.HttpGet(auth, reqUrl);
                    break;
                case "PUT":
                    (responseCode, response) = await httpBaseClass.HttpPut(auth, reqUrl, reqBody);
                    break;
                case "PATCH":
                    (responseCode, response) = await httpBaseClass.HttpPatch(auth, reqUrl, reqBody);
                    break;
                case "DELETE":
                    (responseCode, response) = await httpBaseClass.HttpDelete(auth, reqUrl);
                    break;
                default:
                    throw new Exception("Invalid request method specified.");
            }

            // Validate response
            validateResponse(endpointInfo!, responseCode, response, expectedResponseCode, expectedResponse);

            return response;
        }

        // Helper method to build and send request
        public async Task<string> SendRequestAsyncUploadFile(EntryPoint auth, Dictionary<string, string> parameters, IHttpBase endpointModel, string filePath, string contentType, int expectedResponseCode, string expectedResponse = "")
        {

            // Add Parameters to testdata
            foreach (var param in parameters)
            {
                testdata.AddOrUpdate(param.Key.ToLower(), param.Value);
            }

            // Build Request from Model and fill in Parameters
            var (reqMethod, reqUrl, reqBody) = buildRequest(testdata, endpointModel);

            // Send Request and handle different HTTP methods
            int responseCode;
            string response;
            if (reqMethod.ToUpper() == "POST")
                (responseCode, response) = await httpBaseClass.HttpPostFile(auth, reqUrl, filePath, contentType, reqBody);
            else
                throw new Exception("Invalid request method specified.");

            // Validate response
            validateResponse(endpointInfo!, responseCode, response, expectedResponseCode, expectedResponse);

            return response;
        }

        //This tuple is used to build an HTTP request.
        public (string, string, string) buildRequest(DataMapper testdata, IHttpBase httpBase)
        {
            string requestmethod = httpBase.ReqMethod.ToUpper();
            string requestpath = httpBase.ReqPath;
            string requestbody = httpBase.ReqBody;

            (requestpath, requestbody) = fillInParameters(requestpath, requestbody, testdata);

            return (requestmethod, requestpath, requestbody);
        }

        //Replaces placeholders in the request path and body with values from the DataMapper instance
        public (string, string) fillInParameters(string requestpath, string requestbody, DataMapper testdata)
        {
            requestpath = testdata.MatchDataWith(requestpath);
            requestbody = testdata.MatchDataWith(requestbody);
            return (requestpath, requestbody);
        }

        //To get the method name of an async method
        public MethodBase getMethodName(MethodBase asyncMethod)
        {
            var generatedType = asyncMethod.DeclaringType;
            var originalType = generatedType.DeclaringType;
            var matchingMethods =
                from methodInfo in originalType.GetMethods()
                let attr = methodInfo.GetCustomAttribute<AsyncStateMachineAttribute>()
                where attr != null && attr.StateMachineType == generatedType
                select methodInfo;

            // If this throws, the async method scanning failed.
            var foundMethod = matchingMethods.Single();
            return foundMethod;
        }

        //Validates the response code and response text of an HTTP request
        public void validateResponse(string endpointInfo, int responseCode, string response, int expectedResponseCode, string expectedVerifyText = "")
        {
            Assert.That(responseCode == expectedResponseCode, $"ERROR on {endpointInfo}. responseCode returned " + responseCode + ". Expected: " + expectedResponseCode);
            Assert.That(response.Contains(expectedVerifyText), $"ERROR on {endpointInfo}. responseCode returned " + response);
        }
    }
}
