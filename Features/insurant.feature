@insurant
Feature: Enter insurant and product data
  As a customer requesting an automobile insurance quote
  I want to enter my personal details and the product I need
  So that I can see the price options

  Background:
    Given I open the automobile insurance form
    And I have entered valid vehicle data
    And I continue to the next step

  Scenario: Valid insurant data leads to the product data step
    When I enter the insurant data:
      | first name     | Jane         |
      | last name      | Doe          |
      | date of birth  | 05/20/1985   |
      | gender         | Female       |
      | street address | 1 Main St    |
      | country        | Germany      |
      | zip code       | 12345        |
      | city           | Berlin       |
      | occupation     | Employee     |
      | hobbies        | Speeding     |
    And I continue to the next step
    Then I am on the "Enter Product Data" step

  Scenario: Insurant must be between 18 and 70 years of age
    When I enter the insurant data:
      | date of birth | 05/20/2015 |
    Then the "date of birth" field shows the error "You must be between 18 and 70 years of age"

  Scenario: Zip code must be digits
    When I enter the insurant data:
      | zip code | AB123 |
    Then the "zip code" field shows the error "Must be only digits"

  Scenario: Valid product data leads to the price options
    Given I have entered valid insurant data
    And I continue to the next step
    When I enter the product data:
      | start date        | 06/01/2027       |
      | insurance sum     | 7.000.000,00     |
      | merit rating      | Bonus 1          |
      | damage insurance  | Partial Coverage |
      | optional products | Euro Protection  |
      | courtesy car      | Yes              |
    And I continue to the next step
    Then I am on the "Select Price Option" step
    And the price options are:
      | Silver   |
      | Gold     |
      | Platinum |
      | Ultimate |
    And every price option shows a yearly price

  Scenario: Start date must be more than one month in the future
    Given I have entered valid insurant data
    And I continue to the next step
    When I enter the product data:
      | start date | 01/01/2020 |
    Then the "start date" field shows the error "Must be more than one month in the future"
