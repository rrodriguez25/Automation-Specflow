using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace AngusHttpTest.API.APIHandler
{
    public class DataMapper
    {
        private ConcurrentDictionary<string, string> _dataDictionary = new ConcurrentDictionary<string, string>();

        // Method to add or update entries in the internal ConcurrentDictionary
        public void AddOrUpdate(string key, string value)
        {
            _dataDictionary.AddOrUpdate(key, value, (oldKey, oldValue) => value);
        }

        // Method to retrieve a value from the internal ConcurrentDictionary
        public string GetValue(string key)
        {
            return _dataDictionary.TryGetValue(key, out var value) ? value : null;
        }

        // Method to replace placeholders in a string with values from the internal ConcurrentDictionary
        public string MatchDataWith(string original)
        {
            MatchCollection matches = Regex.Matches(original, @"{\w+}");

            foreach (Match match in matches)
            {
                foreach (Capture capture in match.Captures)
                {
                    string key = capture.Value.Trim('{', '}').ToLower();

                    if (_dataDictionary.TryGetValue(key, out string value))
                        original = original.Replace(capture.Value, value);
                    else
                        throw new KeyNotFoundException($"Match data is missing for {capture.Value}");
                }
            }

            return original;
        }

        // Method to extract a value from a JSON array based on specific criteria
        public string getValuefromJsonArray(string response, string searchname, string searchValue, string finalName)
        {
            string locationCode = "";

            JArray array = JArray.Parse(response);
            foreach (JToken token in array)
            {
                var type = (string)token.SelectToken(searchname);
                if (type == searchValue)
                {
                    locationCode = (string)token.SelectToken(finalName);
                    Console.WriteLine($"{searchValue} is {locationCode}");
                    break;
                }
            }

            return locationCode;
        }

        // Method to find the value of a specific member in a JSON response
        public string? findFirstMember(string response, string memberName)
        {
            try
            {
                var json = JObject.Parse(response);
                return json[memberName]?.ToString();
            }
            catch (JsonException ex)
            {
                throw new ArgumentException("Invalid JSON response format.", ex);
            }
        }


    }
}
