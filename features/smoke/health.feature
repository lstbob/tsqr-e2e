Feature: Service health
  The gateway routes health checks to the services.

  @api @REQ-SMOKE-1
  Scenario: The auth service is healthy
    When I send a GET request to "/api/auth/health"
    Then the response status is 200

  @api @REQ-SMOKE-2
  Scenario: The support service is healthy
    When I send a GET request to "/api/support/health"
    Then the response status is 200
