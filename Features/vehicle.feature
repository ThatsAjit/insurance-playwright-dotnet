@vehicle
Feature: Enter vehicle data
  As a customer requesting an automobile insurance quote
  I want to enter my vehicle details
  So that I can move on to the insurant details

  Scenario: Make dropdown offers the supported manufacturers
    Given I open the automobile insurance form
    Then the make dropdown includes:
      | Audi          |
      | BMW           |
      | Ford          |
      | Mercedes Benz |
      | Porsche       |
      | Skoda         |

  Scenario: Valid vehicle data leads to the insurant data step
    Given I open the automobile insurance form
    When I enter the vehicle data:
      | make                 | BMW        |
      | engine performance   | 150        |
      | date of manufacture  | 01/15/2020 |
      | number of seats      | 5          |
      | fuel type            | Petrol     |
      | list price           | 45000      |
      | license plate number | BDD-1234   |
      | annual mileage       | 12000      |
    And I continue to the next step
    Then I am on the "Enter Insurant Data" step

  Scenario: Engine performance outside the allowed range is rejected
    Given I open the automobile insurance form
    When I enter the vehicle data:
      | make                | Audi       |
      | engine performance  | 5000       |
      | date of manufacture | 01/15/2020 |
      | number of seats     | 4          |
      | fuel type           | Diesel     |
      | list price          | 30000      |
      | annual mileage      | 8000       |
    Then the "engine performance" field shows the error "Must be a number between 1 and 2000"

  Scenario: Date of manufacture must be in the past
    Given I open the automobile insurance form
    When I enter the vehicle data:
      | date of manufacture | 01/15/2099 |
    Then the "date of manufacture" field shows the error "Must be today or somewhere in the past"
