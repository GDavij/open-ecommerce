# work-hours Specification

## Purpose
Specification of staff work hours accounting (`Core.Modules.HumanResources`), tracking hours worked against employment contracts and contribution years.

## Requirements

### Requirement: Record Work Hours
The system SHALL record work hours on a contract via `POST /api/v1/human-resources/contracts/{id}/work-hours`.

#### Scenario: Add work hours
- **WHEN** hours worked and date are posted for a valid contract
- **THEN** a work hour record is added to the contract contribution year

### Requirement: Delete Work Hours
The system SHALL remove recorded work hours via `DELETE /api/v1/human-resources/contracts/work-hours/{id}`.

#### Scenario: Remove work hours
- **WHEN** a work hour deletion request is received
- **THEN** the entry is removed from the contract contribution records
