@quote
Feature: Select a price option and send the quote
  As a customer requesting an automobile insurance quote
  I want to pick a price plan and receive the quote by e-mail
  So that I can buy the policy

  Background:
    Given I open the automobile insurance form
    And I have entered valid vehicle data
    And I continue to the next step
    And I have entered valid insurant data
    And I continue to the next step
    And I have entered valid product data
    And I continue to the next step

  Scenario Outline: Any price option can be selected
    When I select the "<option>" price option
    And I continue to the next step
    Then I am on the "Send Quote" step

    Examples:
      | option   |
      | Silver   |
      | Gold     |
      | Platinum |
      | Ultimate |

  Scenario: Sending the quote with valid contact details succeeds
    Given I select the "Gold" price option
    And I continue to the next step
    When I enter the quote contact details:
      | e-mail           | jane.doe@example.com |
      | phone            | 01234567890          |
      | username         | janedoe2027          |
      | password         | Secret123            |
      | confirm password | Secret123            |
      | comments         | BDD end-to-end quote |
    And I send the e-mail
    Then I see the quote success message "Sending e-mail success!"

  Scenario: Confirm password must match the password
    Given I select the "Silver" price option
    And I continue to the next step
    When I enter the quote contact details:
      | password         | Secret123 |
      | confirm password | Other456  |
    Then the "confirm password" field shows the error "Must have the same value as the Password field"

  Scenario: E-mail must be a valid address
    Given I select the "Silver" price option
    And I continue to the next step
    When I enter the quote contact details:
      | e-mail | not-an-email |
    Then the "e-mail" field shows the error "Must be at least a valid email format"
