@vehicletypes
Feature: Vehicle types and price plans
  As a customer with a truck, motorcycle or camper
  I want the quote form to ask only what applies to my vehicle
  So that I can compare the price plans for it

  Scenario: The home page offers insurance for four vehicle types
    Given I open the insurance home page
    Then the navigation offers:
      | Automobile |
      | Truck      |
      | Motorcycle |
      | Camper     |

  Scenario: The motorcycle form asks for the model and cylinder capacity
    Given I open the "Motorcycle" insurance form
    Then the form title is "Motorcycle Insurance"
    And the vehicle step shows the fields:
      | model              |
      | cylinder capacity  |
      | engine performance |
      | motorcycle seats   |
    And the vehicle step hides the fields:
      | fuel type            |
      | license plate number |
      | payload              |

  Scenario: The truck form asks for payload and total weight
    Given I open the "Truck" insurance form
    Then the form title is "Truck Insurance"
    And the vehicle step shows the fields:
      | payload         |
      | total weight    |
      | number of seats |
    And the vehicle step hides the fields:
      | model             |
      | cylinder capacity |
      | right hand drive  |

  Scenario: A truck's payload must be between 1 and 1000
    Given I open the "Truck" insurance form
    When I enter the vehicle data:
      | payload | 5000 |
    Then the "payload" field shows the error "Must be a number between 1 and 1000"

  Scenario: The camper form asks for payload, total weight and right hand drive
    Given I open the "Camper" insurance form
    Then the form title is "Camper Insurance"
    And the vehicle step shows the fields:
      | payload          |
      | total weight     |
      | fuel type        |
      | right hand drive |
    And the vehicle step hides the fields:
      | model             |
      | cylinder capacity |
      | motorcycle seats  |

  Scenario: Going back to the vehicle step keeps the entered data
    Given I open the automobile insurance form
    And I have entered valid vehicle data
    And I continue to the next step
    When I go back to the previous step
    Then I am on the "Enter Vehicle Data" step
    And the "make" field has the value "BMW"
    And the "engine performance" field has the value "150"
    And the "license plate number" field has the value "BDD-1234"

  Scenario: The price table compares the plans on claims discount and worldwide cover
    Given I open the automobile insurance form
    And I have entered valid vehicle data
    And I continue to the next step
    And I have entered valid insurant data
    And I continue to the next step
    And I have entered valid product data
    And I continue to the next step
    Then I am on the "Select Price Option" step
    And the price table row "Claims Discount (%)" reads:
      | No |
      | 2  |
      | 5  |
      | 10 |
    And the price table row "Worldwide Cover" reads:
      | No        |
      | Limited   |
      | Limited   |
      | Unlimited |
