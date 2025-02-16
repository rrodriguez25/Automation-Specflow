Feature: SwagLabs_Login

Background: 
	Given Run Test Scenarios individually

@browsers
Scenario Outline: Test 01 - Login to Swag Labs on multiple Browsers
	Given Open Browser as: <Browser>
	Given Browser domain url for: Swag Labs
	When User logs in to Swag Labs as:
		| UserName      | Password     |
		| standard_user | secret_sauce |
	Then Navigates to Inventory page
	Examples:
	| Browser |
	| Chrome  |
	| Edge    |
	| FireFox |
