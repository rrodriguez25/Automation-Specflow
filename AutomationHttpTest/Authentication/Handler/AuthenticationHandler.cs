using System.Net.Http.Headers;

namespace AngusHttpTest.Authentication.Handler
{
    public class AuthenticationHandler
    {
        public AuthenticationOptions _authOptions;

        public AuthenticationHandler(AuthenticationOptions authOptions)
        {
            _authOptions = authOptions;
        }

        public HttpClient SetAuthenticationHeaders(HttpClient client, EntryPoint entrypoint)
        {
            switch (entrypoint)
            {
                case EntryPoint.Sample1API:
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authOptions.TokenSample1API);
                    break;
                case EntryPoint.WebSample:
                    client.DefaultRequestHeaders.Add("TokenHeaderName", _authOptions.TokenWebSample);
                    break;
                case EntryPoint.None:
                    break;
                default:
                    throw new ArgumentException("Invalid entry point");
            }

            return client;
        }
    }
}
