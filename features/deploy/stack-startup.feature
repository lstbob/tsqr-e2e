Feature: Stack startup from an empty volume
  The PostgreSQL init scripts must be safe on a new volume and safe to run again.

  @api @REQ-1
  Scenario: The stack starts on an empty volume
    Given the stack starts on a new PostgreSQL volume
    When the PostgreSQL init finishes
    Then the PostgreSQL init reports no error
    And the gateway health endpoint answers with status 200

  @api @REQ-2
  Scenario: The autheo schema hardening script runs a second time
    Given the stack runs on a database that already has the autheo schema hardening applied
    When the autheo schema hardening script runs again on the same database
    Then the script reports no error
    And the gateway health endpoint answers with status 200
