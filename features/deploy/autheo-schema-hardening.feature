Feature: Autheo schema hardening script
  The PostgreSQL init must complete on a new volume, and the script must be safe to run again.

  @api @REQ-1
  Scenario: The stack starts on a new volume
    Given the stack starts on a new PostgreSQL volume
    When the PostgreSQL init finishes
    Then the autheo schema hardening script reports no error
    And the gateway accepts the sign-in of the seeded admin user

  @api @REQ-2
  Scenario: The autheo schema hardening script runs a second time
    Given the stack runs on a new PostgreSQL volume
    When the autheo schema hardening script runs again on the autheo database
    Then the autheo schema hardening script reports no error
