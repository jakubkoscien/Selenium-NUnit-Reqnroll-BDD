@Inventory
Feature: Inventory and Cart Operati

  Background:
    Given User is on the "LoginPage" page
    When User enters "standard_user" as username and "secret_sauce" as password
    And User click the login button

	Scenario: Add a product to the cart
		Given User is on the "InventoryUrl" page
		When User adds "<product>" to the cart
		Then User should see the cart icon with a count of 1
		And User should see remove button for "<product>"
	Examples:
	| product			    |
	| Sauce Labs Backpack	|
	| Sauce Labs Bike Light |

Scenario: Remove a product from the cart on inventory page
		Given User has added "<product>" to the cart
		When User removes "<product>" from the cart by clicking the remove button
		Then User should see Add to Cart button for "<product>"
	Examples:
	| product			  |
	| Sauce Labs Backpack |

