using AngusHttpTest.Authentication.Handler;

namespace AngusHttpTest.Authentication
{
    public class AuthenticationSample1API
    {
        private AuthenticationOptions _authOptions;
        public AuthenticationSample1API(AuthenticationOptions _authOptions)
        {
            this._authOptions = _authOptions;
        }

        public void GetToken_Basic(string username, string password)
        {
            /*
             * Code to generate token for Bearer Authentication
             *             */
            string authorization = username+password;

            _authOptions.TokenSample1API = authorization;
        }

    }
}
