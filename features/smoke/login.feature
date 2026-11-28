Feature: Sign in through the API

  @api @REQ-SMOKE-3
  Scenario: The admin signs in
    Given I am not signed in
    When I send a POST request to "/api/auth/login" with body:
      """
      { "email": "admin@townssquare.local", "password": "ChangeMe!123" }
      """
    Then the response status is 200
    And the response JSON has "accessToken"

  @api @REQ-SMOKE-4
  Scenario: A request with no sign-in does not cause a server error
    Given I am not signed in
    When I send a GET request to "/api/tools"
    Then the response status is not a server error
