# Customers Module Definition

The **Customers Module** manages customer CRM master profiles, multi-address books, VIP tier lifecycle, and back-office staff interaction notes.

---

## 🎯 Purpose & Scope

The Customers bounded context acts as the single source of truth for customer identity, relationship history, and account status across the commerce platform:
1. **Event-Driven Profile Creation:** Automatically provisions a customer CRM profile upon receiving `ClientCreatedIntegrationEvent` from UserAccess.
2. **Multi-Address Management:** Manages billing and shipping delivery addresses with standard validation.
3. **VIP Loyalty Progression:** Automatically upgrades customers exceeding **$10,000 USD** in lifetime spending from `Standard` to `VIP` tier.
4. **Staff Interaction History:** Back-office support and account managers record notes, phone call logs, support tickets, and complaint resolutions.

---

## 🏛️ Domain Model

### `Customer`
Aggregate root:
- `Id`: Customer GUID (aligned with `Client.Id` in UserAccess).
- `Name`: Full name.
- `Email`: Contact email address.
- `Segment`: `CustomerSegment` (`Standard = 1`, `VIP = 2`, `Wholesale = 3`).
- `Status`: `CustomerStatus` (`Active = 1`, `Inactive = 2`, `Suspended = 3`).
- `TotalSpending`: Cumulative historical spend across all completed orders.
- `Addresses`: List of `CustomerAddress`.
- `Interactions`: List of `CustomerInteraction`.

### `CustomerAddress`
Entity:
- `Id`: Address GUID.
- `CustomerId`: Associated customer.
- `Type`: `CustomerAddressType` (`Shipping = 1`, `Billing = 2`).
- `Street`, `City`, `State`, `ZipCode`, `Country`.
- `IsDefault`: Flag indicating default shipping or billing address.

### `CustomerInteraction`
Entity:
- `Id`: Interaction record GUID.
- `CustomerId`: Associated customer.
- `StaffCollaboratorId`: Collaborator logging the interaction.
- `Type`: `CustomerInteractionType` (`Inquiry = 1`, `SupportTicket = 2`, `CallLog = 3`, `Complaint = 4`).
- `Notes`: Detailed interaction summary.
- `OccurredAtUtc`: UTC timestamp.

---

## 🌐 API Surface

- `GET /api/customers/v1/me`: Retrieve current authenticated customer profile and addresses.
- `POST /api/customers/v1/me/addresses`: Add new delivery or billing address.
- `GET /api/customers/v1`: Staff search for customer profiles (paginated, filter by search term and status).
- `GET /api/customers/v1/{id}`: Staff detailed customer view including interaction timeline.
- `POST /api/customers/v1/{id}/interactions`: Staff append interaction note or ticket.
