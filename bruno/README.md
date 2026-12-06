# Bruno API Client Collection & OpenAPI Import Guide

This directory contains the OpenAPI v3 specification for **Open Ecommerce Core API**, tailored for seamless import into the [Bruno API Client](https://usebruno.com/).

## 🚀 How to Open in Bruno

### Option A: Open Native Collection (Recommended)
1. Open **Bruno**.
2. Click **Open Collection** on the home screen.
3. Select the `bruno/` directory directly.
4. Select the `Local-Dev` environment (`http://localhost:5000`).

### Option B: Import from OpenAPI Spec
1. Open **Bruno**.
2. Click **Import Collection** on the home screen or menu.
3. Select **OpenAPI V3 Spec**.
4. Choose `bruno/openapi.json`.

Bruno will automatically load all endpoint folders, requests, URL parameters, and request body templates for:
- **Shipping & Logistics**: `/api/shipping/v1/Shipments`, `/fiscal-intake`, `/delivery-failure` (3-attempt SLA), `/deliver` (PIN verification & POD photo), and `/Manifests` (Romaneios, sequencing, and dispatch).
- **Stock Module**: `/api/stock/v1/Products`, `/api/stock/v1/Brands`, `/api/stock/v1/MeasureUnit`, `/api/stock/v1/Tags`, `/api/stock/v1/Suppliers`, `/api/stock/v1/Inventory`, `/api/stock/v1/RestockOrders`
- **UserAccess Module**: `/api/user-access/v1/Auth/permissions`, `/api/user-access/v1/Collaborators/Session`, `/api/user-access/v1/Clients/Session`, `/api/user-access/v1/Clients/Signup`, `/api/user-access/v1/Administrators`
- **HumanResources Module**: `/api/human-resources/v1/Collaborators`, `/api/human-resources/v1/Contracts`, `/api/human-resources/v1/JobApplication`, `/api/human-resources/v1/States`
- **Customers Module**: `/api/customers/v1/me`, `/api/customers/v1` (CRM profiles, addresses, interaction notes)
- **Ordering Module**: `/api/ordering/v1/Cart`, `/api/ordering/v1/Orders`, `/api/ordering/v1/Orders/checkout` (Checkout Saga)
- **Finance Module**: `/api/finance/v1/FinanceAuthorizations`, `/api/finance/v1/FinanceInvoices`, `/api/finance/v1/FinanceBudgets`
- **Audit Module**: `/api/audit/v1/AuditLogs` (Centralized immutable audit trail)

---

## 🔑 Environment Variables Setup in Bruno

Create a new environment (e.g. `Local-Dev`) in Bruno with the following variables:

| Variable | Recommended Initial Value | Description |
| :--- | :--- | :--- |
| `baseUrl` | `https://localhost:7001` or `http://localhost:5000` | Base URL of `Core.API` |
| `jwtToken` | `{{auth_token_from_login}}` | Bearer token returned by `/api/user-access/v1/Collaborators/Session` |

### Setting Bearer Token in Bruno Collection Auth
1. Right-click the imported Collection in Bruno -> **Settings** -> **Auth**.
2. Select **Bearer Token**.
3. Set Token to `{{jwtToken}}`. All child requests marked `[IsAuthenticated]` will inherit this automatically.

---

## 🧪 Testing Flow

1. **Authenticate Collaborator**:
   - `POST /api/user-access/v1/Collaborators/Session`
   - Capture `result.token` and store in `jwtToken`.
2. **Query Stock Products**:
   - `GET /api/stock/v1/Products?Page=1&PageSize=20`
3. **Manage Contracts & Staff**:
   - `GET /api/human-resources/v1/States` (Public lookup)
   - `POST /api/human-resources/v1/Contracts` (Requires valid HR collaborator session)
