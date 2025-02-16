using AngusHttpTest.Authentication.Handler;
using AngusHttpTest.Utilities;
using AngusHttpTest.Utilities.FunctionHelperSpace;
using System.Net;

namespace AngusHttpTest.Authentication
{
    public class AuthenticationWebSample
    {
        private HttpBaseClass httpBaseClass;
        private AuthenticationOptions _authOptions;
        private FunctionHelper helper;
        private string? response;
        private int responseCode;

        public AuthenticationWebSample(HttpBaseClass httpBaseClass, AuthenticationOptions _authOptions, FunctionHelper helper)
        {
            this.httpBaseClass = httpBaseClass;
            this._authOptions = _authOptions;
            this.helper = helper;
        }

        public async Task login(string username, string password)
        {
            //Clear the token, cookies and session, for a fresh login
            _authOptions.TokenWebSample = "";
            httpBaseClass.cookiecontainer = new CookieContainer();

            Console.WriteLine("\nLogin to WEB as: " + username + ", pass: " + password);
            int count = 0;
            int maxTries = 2;
            while(true)
            {
                try
                {
                    //await Get_LegacyURI(username);
                    //await Authenticate_CreateCookiesAndSession_Legacy(username, password);
                    Console.WriteLine("| User logged in succesfully.. \n");
                    break;
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\nError: {e.Message}" );
                    if (++count == maxTries)
                        throw;
                    else
                    {
                        logoff();
                        Console.WriteLine("\nTRYING AGAIN | Login to WEB as: " + username + ", pass: " + password);
                    }
                }
            }
            

        }

        public async Task Get_LegacyURI(String username)
        {
            //Authentication code
        }

        public async Task Authenticate_CreateCookiesAndSession_Legacy(string username, string password)
        {
            //More code for authentication
        }

        public void logoff()
        {
            _authOptions.TokenWebSample = "";
            httpBaseClass.cookiecontainer = new CookieContainer();
            Console.WriteLine("User logged off Web");
        }

    }
}
