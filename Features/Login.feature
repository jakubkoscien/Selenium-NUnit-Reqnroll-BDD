@Login
Feature: User Login

Scenario: Successful login with valid credentials
	Given User is on the "LoginUrl" page
	When User enters "<username>" as username and "<password>" as password
	And User click the login button
	Then User should be redirected to the products page

Examples:
	| username       | password     | result   	     |
	| standard_user  | secret_sauce | product site   |
	| visual_user    | secret_sauce | product site   |

	
Scenario: Unsuccessful login with invalid credentials
	Given User is on the "LoginUrl" page
	When User enters "<username>" as username and "<password>" as password
	And User click the login button
	Then User should see an error message

Examples:
	| username         | password     | result   	   |
	| locked_out_user  | secret_sauce | error message   |



