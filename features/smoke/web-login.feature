Feature: Web app

  @ui @REQ-SMOKE-5
  Scenario: The admin signs in to the web app
    Given I am signed in to the web app as the admin
    Then the page URL contains "/portal"

  @ui @REQ-SMOKE-6
  Scenario: The home page shows a heading
    Given I open the page "/"
    Then I see the heading "TownsSquare"
