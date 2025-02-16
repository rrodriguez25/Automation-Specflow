Feature: RestCountries_SampleTest

Sample test that would get all countries list and search country by names
GET https://restcountries.com/v3.1/all
GET	https://restcountries.com/v3.1/name/{name}

@restcountryapi
Scenario: Get All Countries List
	When User request list for all countries, verify response status code is 200
	Then Ensure the response body contains 250 countries

@restcountryapi
Scenario: Search for a country by partial name
	When User search for a country by partial name "United"
	Then Ensure the response body returns all countries with name containing "United"

@restcountryapi
Scenario: Search for a country by full name
	When User search for a country by full name "Canada"
	Then Ensure the response body returns country with name "Canada"

