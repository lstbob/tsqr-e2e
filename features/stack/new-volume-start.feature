@api
Feature: The stack starts on a new volume
  The PostgreSQL init scripts must finish with no error on an empty volume.

  @REQ-1 @REQ-2 @REQ-3 @api
  Scenario: The autheo service works after the PostgreSQL init on a new volume
    Given the stack started on a new database volume
    When the admin signs in through the gateway
    Then the sign-in response has status 200
    And the response contains an access token
