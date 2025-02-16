Feature: SwagLabs_Purchase

A short summary of the feature
Background: 
	Given Run Test Scenarios individually
	Given Open Browser as: Chrome
	Given Browser domain url for: Swag Labs

@chrome @ignore
Scenario: Purchase a product from Swag Lab Store
	When User logs in to Swag Labs as:
		| UserName      | Password     |
		| standard_user | secret_sauce |
	When User adds items to Cart:
		| ProductName |
		| Backpack    |
		| Bike Light  |
		| Bolt T-Shirt|
	Then Ensure 3 items added to Cart
	When Click on Shopping Cart
	Then Navigates to Cart page
	Then Ensure products are in Cart:
		| ProductName |
		| Backpack    |
		| Bike Light  |
		| Bolt T-Shirt|
	When Click on Checkout
	Then Navigates to Checkout-Step-One page
	When Enter the following details:
		| FirstName | LastName | PostalCode |
		| John      | Doe      | 12345      |
	When Click on Continue
	Then Navigates to Checkout-Step-Two page
	When Click on Finish
	Then Navigates to Checkout-Complete page
	Then Ensure the message is displayed: "Thank you for your order"
