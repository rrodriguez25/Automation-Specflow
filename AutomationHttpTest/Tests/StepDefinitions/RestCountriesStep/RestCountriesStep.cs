using AutomationHttpTest.API.RestCountryAPI;
using AutomationHttpTest.SupportModel.RestCountry;
using Newtonsoft.Json;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace AutomationHttpTest.Tests.StepDefinitions.RestCountriesStep
{
    [Binding]
    public class RestCountriesStep
    {
        private ScenarioContext _scenarioContext;
        private RestCountryRequester countryAPI;

        int responseCode;
        string? response, responseLocation;

        public RestCountriesStep(ScenarioContext _scenarioContext, RestCountryRequester countryAPI)
        {
            this._scenarioContext = _scenarioContext;
            this.countryAPI = countryAPI;
        }

        [When(@"User request list for all countries, verify response status code is (.*)")]
        public async Task WhenUserRequestListForAllCountries(int expectedStatusCode)
        {
            response = await countryAPI.Get_All();
            var countryList = JsonConvert.DeserializeObject<CountryModel[]>(response);

            _scenarioContext["countryList"] = countryList;

        }

        [Then(@"Ensure the response body contains (.*) countries")]
        public void ThenEnsureTheResponseBodyContainsCountries(int numberOfCountries)
        {
            _scenarioContext.TryGetValue("countryList", out CountryModel[] countryList);

            Assert.That(numberOfCountries == countryList.Length, "Countries number not matching expected number");
        }

        [When(@"User search for a country by (.*) name ""([^""]*)""")]
        public async Task WhenUserSearchForACountryByPartialName(string isFullName, string searchName)
        {
            //parse string into boolean
            bool searchfullText = isFullName.ToLower() == "full";
            response = await countryAPI.Get_SearchCountries(searchName, searchfullText);
            var countrySearched = JsonConvert.DeserializeObject<CountryModel[]>(response);

            _scenarioContext["countrySearched"] = countrySearched;
            
        }

        [Then(@"Ensure the response body returns all countries with name containing ""([^""]*)""")]
        public void ThenEnsureTheResponseBodyReturnsAllCountriesWithNameContaining(string partialname)
        {
            _scenarioContext.TryGetValue("countrySearched", out CountryModel[] countrySearched);

            foreach (var country in countrySearched)
            {
                Assert.That(country.name.common.Contains(partialname) || country.name.official.Contains(partialname), "Country name does not contain the partial name");
            }
        }

        [Then(@"Ensure the response body returns country with name ""([^""]*)""")]
        public void ThenEnsureTheResponseBodyReturnsCountryWithName(string fullname)
        {
            _scenarioContext.TryGetValue("countrySearched", out CountryModel[] countrySearched);

            //Assert only one country returned
            Assert.That(countrySearched.Length == 1, "More than one country returned");

            foreach (var country in countrySearched)
            {
                Assert.That(country.name.common.Equals(fullname) || country.name.official.Equals(fullname), "Country name does not match the full name");
            }
        }

    }
}
