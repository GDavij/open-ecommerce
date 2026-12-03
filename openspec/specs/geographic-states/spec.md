# geographic-states Specification

## Purpose
Specification of geographic states/provinces reference data (`Core.Modules.HumanResources`), providing address validation for staff records.

## Requirements

### Requirement: States Reference Data Management
The system SHALL support creating and listing geographic states via `/api/v1/human-resources/states`.

#### Scenario: Create State
- **WHEN** `POST /api/v1/human-resources/states` is called with `Name` and `Initials` (e.g. `SP`, `São Paulo`)
- **THEN** the state record is persisted

#### Scenario: List States
- **WHEN** `GET /api/v1/human-resources/states` is called
- **THEN** all registered states are returned for address selection
