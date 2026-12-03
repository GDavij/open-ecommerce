# customer-crm Specification

## Purpose
Specification of Customer Relationship Management (CRM) capabilities for customer accounts, communication logs, purchase tracking, and account management.

## Requirements

### Requirement: Customer Profile and Account Center (Gap)
The system SHALL provide customer profile management, address books, purchase history tracking, and support ticketing.

## Known Gaps and Incomplete Work

### Gap 1: Missing Customer Profile CRUD
- **Description:** While staff collaborators have an entire CRM module (`HumanResources`), customer accounts have no profile management, address books, or profile update endpoints.

### Gap 2: Missing Customer Purchase Timeline
- **Description:** No CRM view exists to correlate customer accounts with placed orders, returns, or support tickets.
