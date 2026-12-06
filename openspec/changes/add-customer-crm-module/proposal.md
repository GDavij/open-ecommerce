## Why
The platform currently has a full Staff CRM (HumanResources with contracts, collaborators, hours, and ATS), but has zero Customer Relationship Management (CRM). There is no customer profile management, communication history, address book, or customer interaction timeline.

## What Changes
- Create `Core.Modules.Customers` as an autonomous bounded context with its own database (`customers-postgres-db`).
- Entities:
  - `Customer`: Id, UserId, Name, Email, Phone, Segment (Standard, VIP, Corporate), Status.
  - `CustomerAddress`: Shipping and billing addresses.
  - `CustomerInteraction`: Interaction logs (notes, support calls, complaints, inquiries) linked to the staff collaborator who logged the interaction.
- API Endpoints at `/api/v1/customers`:
  - `GET /me`: customer self-profile query.
  - `PUT /me`: customer profile update.
  - `GET /me/addresses` & `POST /me/addresses`: address book management.
  - Staff CRM endpoints: `GET /` (search customers, filter by segment), `GET /{id}` (customer 360-degree view with orders and interactions), `POST /{id}/interactions` (log staff note/interaction).
- Event Consumer: Listens to `ClientCreatedIntegrationEvent` from UserAccess to automatically provision the CRM customer record.

## Capabilities
### New Capabilities
- `customer-crm`: comprehensive customer relationship management, profile 360, address book, and staff interaction timeline.

### Modified Capabilities
- `customer-crm`: closes the missing customer CRM gap.

## Impact
New project `Core.Modules.Customers`, new DbContext `CustomersContext`, new PostgreSQL database, migrations, and registrations in `Program.cs`.
