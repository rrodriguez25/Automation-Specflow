using AngusHttpTest.Authentication.Handler;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using TechTalk.SpecFlow;

namespace AngusHttpTest.Utilities
{
    public class HttpBaseClass
    {
        public CookieContainer cookiecontainer = new CookieContainer();
        ExtentReportLogger _reportlog;
        AuthenticationHandler _authHandler;

        public HttpBaseClass(ScenarioContext _scenarioContext, ExtentReportLogger _reportlog, AuthenticationHandler _authHandler)
        {
            this._reportlog = _reportlog;
            this._authHandler = _authHandler;
        }

        public async Task<(int, string)> HttpGet(EntryPoint entrypoint, string url)
        {
            Console.WriteLine("Url is " + url);

            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };
            var client = new HttpClient(httpClientHandler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            //Set Authentication Header
            client = _authHandler.SetAuthenticationHeaders(client, entrypoint);

            //Send GET request
            HttpResponseMessage response = await client.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
                if (requestCookies != null)
                    foreach (var cookieString in requestCookies)
                    {
                        Cookie cookie = addSpecialCookie(cookieString, url);
                        cookiecontainer.Add(cookie);
                        if (cookie.Name.Equals("TokenWebSample"))
                            _authHandler._authOptions.TokenWebSample = cookie.Value;
                    }
            }
            else
            {
                Console.WriteLine("Error: " + response.StatusCode);
                Console.WriteLine("Error: " + responseContent);
                _reportlog.LogInfo(url, (int)response.StatusCode, responseContent);
                return ((int)response.StatusCode, responseContent);
            }

            _reportlog.LogInfo(url, (int)response.StatusCode, responseContent);
            return ((int)response.StatusCode, responseContent);
        }

        public async Task<(int, string)> HttpPost(EntryPoint entrypoint, string url, string postData)
        {
            Console.WriteLine("Url is " + url);
            StringContent content;
            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };
            var client = new HttpClient(httpClientHandler);
            
            //Set Headers
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            //Set Authentication Header
            client = _authHandler.SetAuthenticationHeaders(client, entrypoint);

            //Set Content Type
            if (postData.StartsWith("{") || postData.StartsWith("[{"))
                content = new StringContent(postData, Encoding.UTF8, "application/json");
            else
                content = new StringContent(postData, Encoding.UTF8, "application/x-www-form-urlencoded");

            //SEND POST request
            var response = await client.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
                if (requestCookies != null)
                {
                    foreach (var cookieString in requestCookies)
                    {
                        Cookie cookie = addSpecialCookie(cookieString, url);
                        cookiecontainer.Add(cookie);
                    }
                }
            }
            else
            {
                Console.WriteLine("Error: " + response.StatusCode);
                _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
                return ((int)response.StatusCode, responseContent);
            }

            _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
            return ((int)response.StatusCode, responseContent);
        }

        public async Task<(int, string)> HttpGet_DownloadFile(string url, string saveAsfileName)
        {
            Console.WriteLine("Url is " + url);

            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            httpClientHandler.CookieContainer = cookiecontainer;
            var client = new HttpClient(httpClientHandler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            //Send GET request
            HttpResponseMessage response = await client.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
                if (requestCookies != null)
                    foreach (var cookieString in requestCookies)
                    {
                        var cookieParts = cookieString.Split(';');
                        Cookie cookie = new Cookie(cookieParts[0].Split('=')[0], cookieParts[0].Split('=')[1], cookieParts[2].Split('=')[1], cookieParts[1].Split('=')[1]);
                        if (cookieParts[3].ToLower().Contains("secure"))
                            cookie.Secure = true;
                        if (cookieParts[4].ToLower().Contains("httponly"))
                            cookie.HttpOnly = true;
                        cookiecontainer.Add(cookie);
                    }
            }
            else
            {
                Console.WriteLine("Error: " + response.StatusCode);
                Console.WriteLine("Error: " + responseContent);
                return ((int)response.StatusCode, responseContent);
            }

            _reportlog.LogInfo(url, (int)response.StatusCode, responseContent);
            return ((int)response.StatusCode, responseContent);
        }

        public async Task<(int, string, string?)> HttpGet_returnLocationHeader(string url)
        {
            Console.WriteLine("Url is " + url);

            //Build Client Request - headers, cookies, etc.
            var httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };

            var client = new HttpClient(httpClientHandler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            //Send GET request
            HttpResponseMessage response = await client.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();
            string? location = response.Headers.Location?.ToString();

                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
            if (requestCookies != null)
                foreach (var cookieString in requestCookies)
                {
                    Cookie cookie = addSpecialCookie(cookieString, url);
                    cookiecontainer.Add(cookie);
                }

            _reportlog.LogInfo(url, (int)response.StatusCode, responseContent);
            return ((int)response.StatusCode, responseContent, location);
        }

        public async Task<(int, string, string?)> HttpPost_returnLocationHeader(string url, string postData)
        {
            Console.WriteLine("Url is " + url);

            StringContent content;
            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };

            httpClientHandler.CookieContainer = cookiecontainer;
            var client = new HttpClient(httpClientHandler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            if (postData.StartsWith("{") || postData.StartsWith("[{"))
                content = new StringContent(postData, Encoding.UTF8, "application/json");
            else
                content = new StringContent(postData, Encoding.UTF8, "application/x-www-form-urlencoded");


            //SEND POST request
            var response = await client.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            string? location = response.Headers.Location?.ToString();

                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
                if (requestCookies != null)
                {
                    foreach (var cookieString in requestCookies)
                    {
                        Cookie cookie = addSpecialCookie(cookieString, url);
                        cookiecontainer.Add(cookie);
                        if (cookie.Name.Equals("TokenWebSample"))
                                _authHandler._authOptions.TokenWebSample = cookie.Value;
                    }
                }

            _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
            return ((int)response.StatusCode, responseContent, location);
        }
        
        public async Task<(int, string)> HttpPut(EntryPoint entrypoint, string url, string postData)
        {
            Console.WriteLine("Url is " + url);

            StringContent content;
            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };
            var client = new HttpClient(httpClientHandler);

            //Set Headers
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            //Set Authentication Header
            client = _authHandler.SetAuthenticationHeaders(client, entrypoint);

            //Set Content Type
            if (postData.StartsWith("{") || postData.StartsWith("[{"))
                content = new StringContent(postData, Encoding.UTF8, "application/json");
            else
                content = new StringContent(postData, Encoding.UTF8, "application/x-www-form-urlencoded");

            //SEND POST request
            var response = await client.PutAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
                if (requestCookies != null)
                {
                    foreach (var cookieString in requestCookies)
                    {
                        Cookie cookie = addSpecialCookie(cookieString, url);
                        cookiecontainer.Add(cookie);
                    }
                }
            }
            else
            {
                Console.WriteLine("Error: " + response.StatusCode);
                _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
                return ((int)response.StatusCode, responseContent);
            }

            _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
            return ((int)response.StatusCode, responseContent);
        }

        public async Task<(int, string)> HttpPatch(EntryPoint entrypoint, string url, string postData)
        {
            Console.WriteLine("Url is " + url);

            StringContent content;
            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };
            var client = new HttpClient(httpClientHandler);

            //Set Headers
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");
            
            //Set Authentication Header
            client = _authHandler.SetAuthenticationHeaders(client, entrypoint);

            //Set Content Type
            if (postData.StartsWith("{") || postData.StartsWith("[{"))
                content = new StringContent(postData, Encoding.UTF8, "application/json");
            else
                content = new StringContent(postData, Encoding.UTF8, "application/x-www-form-urlencoded");

            //SEND POST request
            var response = await client.PatchAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
                if (requestCookies != null)
                {
                    foreach (var cookieString in requestCookies)
                    {
                        Cookie cookie = addSpecialCookie(cookieString, url);
                        cookiecontainer.Add(cookie);
                    }
                }
            }
            else
            {
                Console.WriteLine("Error: " + response.StatusCode);
                _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
                return ((int)response.StatusCode, responseContent);
            }

            _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
            return ((int)response.StatusCode, responseContent);
        }

        public async Task<(int, string)> HttpPostFile(EntryPoint entrypoint, string url, string filepath, string filetype, string postData = "")
        {

            Console.WriteLine("Url is " + url);
            //Set Client User Agent: DefaultRequestHeaders.UserAgent.ParseAdd
            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };
            var client = new HttpClient(httpClientHandler);

            //Set Headers
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            //Set Authentication Header
            client = _authHandler.SetAuthenticationHeaders(client, entrypoint);

            //decalre multipart content
            using (var multipartContent = new MultipartFormDataContent())
            {
                // Add payload
                if (!string.IsNullOrEmpty(postData))
                {
                    var content = new StringContent(postData, Encoding.UTF8, postData.StartsWith("{") || postData.StartsWith("[{") ? "application/json" : "application/x-www-form-urlencoded");
                    content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = postData.StartsWith("{") || postData.StartsWith("[{") ? "" : "data"
                    };
                    multipartContent.Add(content);
                }

                // Add a file
                using (var fileStream = new FileStream(filepath, FileMode.Open, FileAccess.Read))
                {
                    var streamContent = new StreamContent(fileStream);
                    streamContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "file",
                        FileName = Path.GetFileName(filepath)
                    };
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(filetype);
                    multipartContent.Add(streamContent);

                    //SEND POST request
                    var response = await client.PostAsync(url, multipartContent);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                        Console.WriteLine(responseContent);
                    else
                    {
                        // Handle the error
                        Console.WriteLine($"Error: {response.StatusCode}");
                        _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
                        return ((int)response.StatusCode, responseContent);
                    }

                    _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
                    return ((int)response.StatusCode, responseContent);
                }
            }
        }

        public async Task<(int, string)> HttpDelete(EntryPoint entrypoint, string url)
        {
            Console.WriteLine("HttpDelete Url is " + url);

            //Build Client Request - headers, cookies, etc.
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };
            var client = new HttpClient(httpClientHandler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");

            //Set Authentication Header
            client = _authHandler.SetAuthenticationHeaders(client, entrypoint);

            //Send Delete request
            HttpResponseMessage response = await client.DeleteAsync(url);

            if (response.IsSuccessStatusCode)
            {
                //Add cookies to cookie container
                IEnumerable<String> requestCookies = response.Headers.SingleOrDefault(header => header.Key == "Set-Cookie").Value;
                if (requestCookies != null)
                    foreach (var cookieString in requestCookies)
                    {
                        Cookie cookie = addSpecialCookie(cookieString, url);
                        cookiecontainer.Add(cookie);
                    }
            }
            else
            {
                Console.WriteLine("Error: " + response.StatusCode);
                //Console.WriteLine("Error: " + responseContent);
                _reportlog.LogInfo(url, (int)response.StatusCode, "");
                return ((int)response.StatusCode, "");
            }

            _reportlog.LogInfo(url, (int)response.StatusCode, "");
            return ((int)response.StatusCode, "");

        }

        public async Task<(int, string)> HttpDeleteAsync(EntryPoint entrypoint, string url, string postData = "")
        {
            Console.WriteLine("Url is " + url);

            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookiecontainer,
                AllowAutoRedirect = false
            };
            var client = new HttpClient(httpClientHandler);

            //Set Headers
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/75.0.3770.100 Safari/537.36");
            // Set Authentication Header based on EntryPoint
            client = _authHandler.SetAuthenticationHeaders(client, entrypoint);

            try
            {
                // Construct HttpRequestMessage
                using (var request = new HttpRequestMessage(HttpMethod.Delete, url))
                {
                    if (!string.IsNullOrEmpty(postData))
                    {
                        var contentType = postData.StartsWith("{") || postData.StartsWith("[{") ? "application/json" : "application/x-www-form-urlencoded";
                        request.Content = new StringContent(postData, Encoding.UTF8, contentType);
                    }

                    // Send DELETE request
                    var response = await client.SendAsync(request);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine(responseContent);
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode}");
                        _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
                        return ((int)response.StatusCode, responseContent);
                    }

                    _reportlog.LogInfo(url, postData, (int)response.StatusCode, responseContent);
                    return ((int)response.StatusCode, responseContent);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw;
            }
        }

        public Cookie addSpecialCookie(string cookieString, string url)
        {
            var parts = cookieString.Split(';')
                        .Where(i => i.Contains("=")) // filter out empty values
                        .Select(i => i.Trim().Split('=')) // trim to remove leading blank
                        .Select(i => new { Name = i.First(), Value = i.Last() });
            string cookie_name = parts.First().Name;
            string cookie_value = parts.First().Value;
            var cookie_path = parts.Single(s => s.Name == "path").Value;
            string domain = betweenStrings(url, "https://", "/");
            Cookie cookie = new Cookie(cookie_name, cookie_value, cookie_path, domain);
            cookie.Expires = DateTime.Now.AddMinutes(15);
            cookie.HttpOnly = true;
            cookie.Secure = true;
            return cookie;
            
        }

        public String betweenStrings(String text, String start, String end)
        {
            int p1 = text.IndexOf(start) + start.Length;
            int p2 = text.IndexOf(end, p1);

            if (end == "") return (text.Substring(p1));
            else return text.Substring(p1, p2 - p1);
        }


    }
}
