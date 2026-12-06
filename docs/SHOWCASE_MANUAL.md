# Open Ecommerce — Complete Feature Manual & Visual Showcase

> **Flagship Reference Architecture**: .NET 10 LTS Modular Monolith, WolverineFx Transactional Outbox, Flutter Cross-Platform Web & Mobile, and Multi-Engine Local OCR / Vision (Qwen 2.5-VL + Tesseract 5.5 + AWS Textract).

---

## 🎨 Dual-Theme Design System (Obsidian Dark & Clean SaaS White)

The platform features an adaptive, zero-flicker design system supporting both an **Obsidian Dark Palette** (optimized for operations centers and high-density telemetry dashboards) and a **Clean Minimalist White Theme** (inspired by Stripe and Linear, ideal for daytime business operations and executive reviews).

A global theme toggle is accessible from the sidebar footer on desktop and the app bar on mobile devices.

---

## 📸 Visual Tour & System Capabilities

### 1. Executive Logistics & Fiscal Dashboard

The Executive Dashboard consolidates real-time telemetry from across the modular monolith, including active fleet status, Brazilian electronic invoice metrics (SEFAZ protocols), 1st-attempt SLA compliance, custody clearance gates, and scheduled courier romaneios.

|                       Obsidian Dark Theme                        |                       Clean SaaS White Theme                       |
| :--------------------------------------------------------------: | :----------------------------------------------------------------: |
| ![Executive Dashboard - Dark](screenshots/01_dashboard_dark.png) | ![Executive Dashboard - White](screenshots/09_dashboard_white.png) |

**Key Capabilities:**
- **Live System Health & Telemetry Pulse**: Header status ribbon showing live connectivity and health metrics for `Core.API (Port 5000)`, `Qwen 2.5-VL Vision AI (Port 1234)`, `Digital Twin Simulator (Port 5050)`, `SEFAZ Protocol (cStat 100 Authorized)`, and `Wolverine Message Broker (InMemory Loopback)`.
- **7-Day Logistics Throughput & Delivery Capacity**: Interactive bar chart comparing daily parcels dispatched against 1st-attempt SLA completions, with daily capacity load factor percentages.
- **Real-Time Logistics KPIs**: Active courier count, transit stages, delivery velocity (km/h), and GPS coordinate streams.
- **Fiscal Compliance Gauge**: Live SEFAZ protocol authorization rates and state-level tax aggregates (SP, RJ, MG, PR, RS).
- **Logistics SLA & Fiscal Intelligence Tower**: Tracks first-attempt success rate (strict 3-attempt SLA policy), average custody dwell time, and automated return-to-sender (RTS) prevention.

---

### 2. Fleet Logistics & Live Radar Map

The Fleet Management screen provides dispatchers and fleet controllers with spatial awareness and package custody tracking across all metropolitan delivery sectors.

| Obsidian Dark Theme | Clean SaaS White Theme |
| :---: | :---: |
| ![Fleet Logistics - Dark](screenshots/03_fleet_logistics_dark.png) | ![Fleet Logistics - White](screenshots/10_fleet_logistics_white.png) |

**Key Capabilities:**
- **Custom Canvas `LiveRadarMap`**: Vector-rendered animated sonar radar with active GPS breadcrumbs and geographic delivery radius.
- **Shipment Lifecycle Filtering**: Instant segmented tab switching between *All*, *In Transit*, *Out for Delivery*, and *Delivered*.
- **Integrated Action Gateways**: Quick triggers for Custody Clearance, Fiscal Intake Verification, Delivery Ocorrências, and Recipient PIN Handover.

---

### 3. Interactive Real Street Cartography Map (Dark Matter & Positron)

In addition to the radar sweep, dispatchers can switch to an interactive OpenStreetMap cartography engine powered by `flutter_map` (v8) and `latlong2`. The map streams zero-latency high-DPI vector tiles from CartoDB with dynamic theme coordination.

| CartoDB Dark Matter (Obsidian Dark) | CartoDB Positron (SaaS White) |
| :---: | :---: |
| ![Real Street Map - Dark](screenshots/19_real_map_sp_dark.png) | ![Real Street Map - White](screenshots/22_real_map_sp_white.png) |

| Live Logistics Route Simulation & SP Traffic Corridors |
| :---: |
| ![Live Route Simulation & SP Traffic](screenshots/26_real_map_simulation_active_dark.png) |

**Key Capabilities:**
- **Tile Architecture**: Automatically switches between CartoDB Dark Matter (`https://basemaps.cartocdn.com/dark_all/{z}/{x}/{y}.png`) and CartoDB Positron (`https://basemaps.cartocdn.com/light_all/{z}/{x}/{y}.png`) matching the active theme without reload.
- **Real Geographic Routing**: Features actual São Paulo arterial corridors (Distribution Hub CD-01, Av. Paulista, Rua da Consolação, Rua Oscar Freire, Av. Brigadeiro Faria Lima, Av. Engenheiro Luís Carlos Berrini).
- **Live Courier Route Simulator**: `[▶ Play / ⏸ Pause]` and `[⏮ Reset]` controls interpolate vehicle movement along São Paulo GPS waypoints, dynamically calculating speed in km/h and vehicle compass heading angle.
- **Dynamic Waypoint Dispatch (`+ Dynamic Stop`)**: Allows dispatchers to inject ad-hoc pick-up or drop-off stops across São Paulo districts (Pinheiros, Vila Olímpia, Moema) on the fly with recipient and cargo weight metadata.
- **Live Arterial Traffic Flow Corridors**: Toggleable overlay displaying traffic congestion levels (Green/Amber/Red) across major São Paulo avenues (Marginal Pinheiros, 23 de Maio, Av. Rebouças).
- **Instant Search & Focus**: Dedicated search input bar filters and centers stops by street or recipient name in real time.
- **Interactive Waypoint Cards & Direct Handover**: Detailed stop cards featuring real street addresses, recipient name, contact phone, parcel weight, and a `[Confirm Handover]` action directly from the map.

---

### 4. 3D Logistics Digital Twin & Autonomous Telemetry Engine

The platform features a dedicated **3D Spatial Digital Twin** that models last-mile delivery operations across São Paulo in real-time isometric 3D space, powered by a decoupled **Node.js / Bun Microservice** (`services/digital-twin-simulator` running on port 5050).

| 3D Digital Twin Command Deck (Obsidian Dark) | 3D Digital Twin Command Deck (Architectural White) |
| :---: | :---: |
| ![3D Digital Twin - Dark](screenshots/28_digital_twin_3d_dark.png) | ![3D Digital Twin - White](screenshots/29_digital_twin_3d_white.png) |

**Key Capabilities:**
- **Mathematical 3D Isometric Coordinate Projection**: Transforms world coordinates $(x, y, z)$ into 2D canvas space with dynamic camera Pitch ($15^\circ$ to $75^\circ$) and Yaw azimuth rotation ($0^\circ$ to $360^\circ$).
- **São Paulo Financial Corridor 3D Landmark Meshes**: Extruded solid-shaded architectural blocks modeled after Avenida Paulista (MASP with elevated crystal box and iconic red pillars, FIESP pyramid), Faria Lima Financial Towers, and the CD-01 Brás Distribution Mega-Hub.
- **Elevated Neon Conduits & Flow Particles**: Renders 3D elevated delivery conduits with real-time energy flow pulses progressing along active corridors.
- **Articulated 3D Courier Van**: 3D vehicle avatar with cabin, windshield, rotating wheels, and a dynamic forward headlight cone illuminating the road grid.
- **Aerial Drone Delivery Layer (+120m Altitude)**: High-altitude autonomous drone flight path linking CD-01 Distribution Hub to rooftop helipads, featuring live altitude HUD badges and rotating rotor blade animations.
- **Volumetric Waypoint Light Beacons**: Vertical holographic laser beams rising from delivery stops with ground energy pulse rings and floating waypoint cards.
- **Autonomous Node.js / Bun Digital Twin Microservice (`port 5050`)**:
  - **Carrier GPS Telemetry Loop**: Emits real-time coordinates, speed (km/h), compass heading, and battery drain.
  - **Stock Replenishment & Procurement Cycles**: Autonomous inventory generator creating simulated POs (`RO-TWIN-XXXX`) with Brazilian suppliers (Dell, Cisco, Kingston, Schneider, Zebra).
  - **Wolverine Order Saga Simulator**: Advances customer checkouts across the 5 saga stages.
  - **Zero-Dependency Master Switch**: Has an instant toggle (`ENABLED` vs `DISABLED (STANDBY)`). When stopped or disabled, the entire platform runs completely normally with zero side-effects.
  - **Interactive HUD Control Bar**: Includes `[Auto-Orbit 360°]`, `[Toggle Drones]`, `[Toggle Landmarks]`, `[Zoom In/Out]`, `[Reset View]`, `[Pause/Resume Twin]`, and `[+ Seed Stock]`.

---

### 5. Orders Management & Wolverine Checkout Saga

The Orders Management hub provides end-to-end visibility into order fulfillment pipelines, commercial transaction status, and customer VIP segmentation ($10,000+ lifetime volume threshold).

| Obsidian Dark Theme | Clean SaaS White Theme |
| :---: | :---: |
| ![Orders & Saga - Dark](screenshots/15_orders_saga_dark.png) | ![Orders & Saga - White](screenshots/20_orders_saga_white.png) |

| Wolverine Checkout Saga Stepper & Itemized Drill-Down |
| :---: |
| ![Order Details Saga Modal](screenshots/16_order_details_saga_modal_dark.png) |

**Key Capabilities:**
- **Customer Initials Avatars & Payment Badges**: Each order row features a circular customer monogram avatar (with amber VIP highlight when applicable) and an explicit Brazilian payment method chip (`PIX`, `CreditCard`, `Boleto`) directly beside item counts.
- **Multi-Facet Search & VIP Filtering**: Instant query filtering by customer name, order number (`ORD-2026-9041`), status chip tabs, and a dedicated VIP Buyer toggle (`>= R$ 10.000,00`).
- **5-Stage Wolverine Checkout Saga Stepper**:
  1. *Cart Checkout Initiated* (Customer session initiated)
  2. *Stock Reservation Hold* (`StockReservedEvent` committed to transactional outbox)
  3. *Payment Authorization* (RFC 7519 JWT payment gateway clearance)
  4. *Fiscal NF-e Emission* (SEFAZ Modelo 55 XML authorization)
  5. *Courier Dispatch Handover* (Waybill generated and assigned to fleet)
- **Compensating Rollback Guard**: Order cancellation actions are guarded by strict permission policies (`ordersCancel`) that trigger stock release compensations.
- **SKU Item Breakdown**: Itemized list with thumbnail icons, SKU codes, unit prices, quantity multipliers, and line totals.

---

### 6. Finance & Treasury Control Management Hub

A unified back-office procurement and treasury control center empowering finance directors and inventory managers to govern corporate budgets, approve bulk purchase orders, monitor cash flow runway, and settle state and federal tax guides.

| Restock Procurement Authorizations (Dark) | Restock Procurement Authorizations (White) |
| :---: | :---: |
| ![Finance Stock Hub - Dark](screenshots/17_finance_stock_hub_dark.png) | ![Finance Stock Hub - White](screenshots/21_finance_stock_hub_white.png) |

| Departmental Budgets & Expenditure Allocation | Cash Flow & Treasury Projections (14-Day Runway) |
| :---: | :---: |
| ![Departmental Budgets](screenshots/18_finance_budgets_dark.png) | ![Cash Flow Projections](screenshots/25_finance_cash_flow_projections_dark.png) |

**Key Capabilities:**
- **Restock Procurement Clearances**: Governs inventory restock requests (`RESTOCK-PO-2026-081`) with instant `[Approve]` and `[Deny]` modal dialogues guarded by the `financeAuthorizeRestock` permission, plus a header `+ Requisition Restock PO` trigger.
- **Departmental Budget Allocation & Caps**: Real-time progress bars visualising budget utilization ratios across Logistics, Invoicing, IT Infrastructure, Marketing, and Operations with alert thresholds for over-allocation.
- **Accounts Payable & Vendor Invoices**: Vendor invoice settlement (`[Settle Payment]`) with Brazilian corporate tax withholding (IRRF, CSLL, PIS, COFINS) and automated audit ledger logging.
- **Cash Flow Ratio & Operating Health Meter**: Visual proportional split comparing receivables vs operating obligations (74.6% vs 25.4%), paired with liquidity safety buffer status badges.
- **Cash Flow & Treasury Projections**: 30-day inflow/outflow forecast (R$ 840.500,00 projected revenue vs R$ 512.200,00 committed expenses), a calculated 64-day cash runway metric, and a day-by-day chronological liquidity schedule with status badges (CONFIRMED vs PROJECTED).
- **Brazilian Fiscal Tax Settlement Ledger (GNRE & DARF)**: State-by-state interstate tax guides (GNRE DIFAL for SP, RJ, MG, RS, PR) and Federal tax vouchers (DARF PIS/COFINS) with direct `[Liquidar Guia]` action and barcode copy.

---

### 7. Human Resources & People Operations Hub (RH)

A dedicated operational hub for people operations, Brazilian labor compliance (CLT vs PJ), fleet driver shift rosters, and technical recruitment pipeline.

| Collaborators Directory (Dark) | Collaborators Directory (SaaS White) |
| :---: | :---: |
| ![RH Collaborators - Dark](screenshots/23_rh_collaborators_dark.png) | ![RH Collaborators - White](screenshots/27_rh_collaborators_white.png) |

| Brazilian Labor Payroll Ledger & Deductions |
| :---: |
| ![RH Contracts & Payroll](screenshots/24_rh_payroll_contracts_dark.png) |

**Key Capabilities:**
- **Departmental Headcount Allocation & Capacity Bar Gauge**: Segmented colored progress bar illustrating proportional staff distribution across Engineering, Logistics, Finance, HR, Invoicing, and Warehousing with live headcount counts and percentage pills.
- **Collaborators Directory**: Master list with department filters (Engineering, Logistics, Finance, Warehousing, Invoicing), search by name/CPF, active status indicators, and hiring contract model tags (CLT / PJ / Estágio).
- **Contracts & Brazilian Payroll Ledger**: Real-time salary disbursement overview tracking total monthly payroll (R$ 114.700,00), statutory Brazilian labor deductions (INSS, IRRF Retido na Fonte, FGTS provisions), individual collaborator net pay breakdowns, and an instant `[Settle Payroll]` action guarded by `hrManageContracts`.
- **Fleet Driver Rosters & Shifts (Escalas de Motoristas)**: Real-time driver duty toggles (`[On Duty / Off Duty]`), CNH categories (D, E, B) with expiry alerts, vehicle assignment tags (VUC, Furgao, Moto-Cargo), and overtime hour gauges.
- **Recruitment & Talent Pipeline**: 5-stage candidate funnel (*Applied -> Screening -> Tech Interview -> Offer -> Hired*) with candidate match percentage scores, experience years, and stage advancement buttons (`[Advance Stage]`).

---

### 8. Deep Role-Based Access Control (RBAC) System

The platform features a fine-grained enterprise permission system (`Core.Modules.UserAccess` / `PermissionService`) with an interactive profile switcher in the desktop sidebar and mobile shell. UI controls automatically adapt, disable, or gate actions based on the active role's security clearance.

| Role Profile | Identity | Key Permissions | Action Guardrails |
| :--- | :--- | :--- | :--- |
| **Super Admin** | Gabriel Medina | All 25 permissions | Unrestricted access to cancellations, restock approvals, budget alterations, HR staff management, and fiscal settings. |
| **HR Director** | Helena Soares | `hr*`, `auditView`, `ordersView` | Can manage collaborators, settle payroll, adjust driver shift schedules, and advance candidate stages. |
| **Finance Manager** | Elena Rostova | `finance*`, `hrRead`, `ordersView`, `auditView` | Can approve/deny restock orders, manage cash flow runway, and settle vendor payables and tax guides. |
| **Logistics Lead** | Lucas Silva | `shipping*`, `ordersView`, `auditView` | Can manage manifests, route waypoints, dynamic stops, and mark delivery exceptions; cannot approve budgets. |
| **Courier Driver** | Carlos Lima | `shippingView`, `shippingHandover` | Restricted to mobile cockpit, live GPS streaming, and recipient PIN confirmation. |
| **Warehouse Manager** | Roberto Souza | `stock*`, `shippingView`, `ordersView` | Can submit restock requisitions; cannot authorize own financial expenditures. |

---

### 9. Delivery Manifests (Romaneios de Carga)

Automates dispatch sequencing and stops itinerary for courier delivery runs.

|                           Obsidian Dark Theme                            |                           Clean SaaS White Theme                           |
| :----------------------------------------------------------------------: | :------------------------------------------------------------------------: |
| ![Delivery Manifests - Dark](screenshots/04_delivery_manifests_dark.png) | ![Delivery Manifests - White](screenshots/11_delivery_manifests_white.png) |

**Key Capabilities:**
- **Sequenced Delivery Stops**: Address verification, recipient name, contact details, and stop completion toggles.
- **Cargo Custody Status**: Real-time assignment to authorized couriers and cross-dock dispatch gates.

---

### 10. Brazilian Fiscal & Tax Engine (NF-e Modelo 55)

Full compliance with Brazilian Tax Authority (SEFAZ) regulations, electronic invoicing, and interstate tax distribution (DIFAL / FCP).

| Obsidian Dark Theme | Clean SaaS White Theme |
| :---: | :---: |
| ![Fiscal Invoices - Dark](screenshots/06_fiscal_invoices_dark.png) | ![Fiscal Invoices - White](screenshots/12_fiscal_invoices_white.png) |

**Key Capabilities:**
- **44-Digit Access Key & Modulo 11**: Real-time mathematical checksum verification.
- **Comprehensive Tax Breakdown**: Transparent calculation of ICMS, PIS, COFINS, and Interstate DIFAL.
- **Digital Transmission Records**: Protocol tracking (`cStat 100`) and authorized SEFAZ ledger entries.

---

### 11. Annual State Tax Rate Matrix (2026 CONFAZ Schedules)

Dynamic synchronization of Brazilian state tax rates across all 27 federative units.

| Obsidian Dark Theme | Clean SaaS White Theme |
| :---: | :---: |
| ![State Tax Matrix - Dark](screenshots/07_state_tax_matrix_dark.png) | ![State Tax Matrix - White](screenshots/13_state_tax_matrix_white.png) |

**Key Capabilities:**
- **State-Specific Strategies**: Dedicated tax calculation strategies for São Paulo (`SP`), Rio de Janeiro (`RJ`), Minas Gerais (`MG`), Paraná (`PR`), Rio Grande do Sul (`RS`), and CONFAZ fallback.
- **Automated Worker Sync**: Background `AnnualTaxRateSyncWorker` coupled with manual on-demand triggers.

---

### 12. Multi-Engine Document OCR & Local Vision (Qwen 2.5-VL)

Intelligent Document Processing (IDP) capable of operating entirely offline without cloud dependencies.

| Obsidian Dark Theme | Clean SaaS White Theme |
| :---: | :---: |
| ![Fiscal Intake OCR - Dark](screenshots/05_fiscal_intake_ocr_dark.png) | ![Fiscal Intake OCR - White](screenshots/14_fiscal_intake_ocr_white.png) |

**Supported Engines:**
1. **Local Vision-LLM (Qwen 2.5-VL)**: Direct integration with LM Studio (`http://localhost:1234/v1`) or Ollama (`http://localhost:11434`) using multimodal image tokens and structured JSON schema extraction.
2. **Local Native Tesseract 5.5**: Direct execution of system `/usr/bin/tesseract` for ultra-fast offline text extraction.
3. **AWS Textract Cloud SDK**: Cloud-managed document analysis for enterprise scale.
4. **Deterministic Modulo 11 Fallback**: Zero-dependency mathematical parser guaranteeing system uptime even when AI daemons are offline.

#### ⚡ Image Preprocessing & OCR Optimization Pipeline

Before feeding documents into Tesseract or Vision models, the platform executes an automated image optimization pipeline using native Linux ImageMagick (`/usr/bin/magick`):
- **Auto-Orientation**: Normalizes EXIF rotation from mobile camera captures.
- **Resolution Bounding**: Resizes oversized captures to 2048px long edge to prevent VLM token bloat.
- **Grayscale & Contrast Stretching**: Converts RGB scans to high-contrast monochrome (`-contrast-stretch 1%x1%`).
- **Unsharp Masking**: Sharpen small numeric characters and barcode text for near-100% check digit recognition.

---

### 13. Courier Mobile Cockpit & Proof of Delivery (POD)

Designed for mobile delivery drivers on motorcycles or vans, providing high-contrast telemetry and secure recipient confirmation.

|                        Mobile Cockpit View                         |                 Recipient PIN Handover Modal                  |
| :----------------------------------------------------------------: | :-----------------------------------------------------------: |
| ![Courier Cockpit](screenshots/08_courier_mobile_cockpit_dark.png) | ![PIN Verification](screenshots/02_pin_verification_dark.png) |

**Key Capabilities:**
- **Live Telemetry Gauges**: Real-time speedometer, bearing heading, and GPS coordinates.
- **Cryptographic PIN Handover**: Strict 6-digit confirmation PIN required before completing parcel custody transfer.
- **Real File Picker for POD**: Drivers can attach physical signed receipts or photos of the delivered parcel.

---

## 🧪 Automated Testing & Verification Suite

The entire platform is backed by comprehensive end-to-end and automated quality guardrails:

```bash
# Backend Test Suite (238 Tests - 100% Green across 11 assemblies)
dotnet test apis/OpenEcommerceCore/OpenEcommerceCore.sln

# Frontend Flutter Suite (57 Tests - 100% Green unit, widget, and E2E)
cd apps/open_ecommerce_front && flutter test

# Digital Twin Node.js / Bun Simulator (10 Tests - 100% Green)
cd services/digital-twin-simulator && bun test

# End-to-End Headless Visual Suite (Puppeteer + Brave / Chrome - 29 Retina Captures)
bun run scripts/capture_showcase.ts
```

- **Domain Isolation (`Core.Architecture.Tests`)**: Enforces clean DDD entity boundaries and module encapsulation.
- **End-to-End Business Journeys (`Core.Integration.Tests`)**: 34 scenarios covering simulated SEFAZ transmission, order fulfillment outbox choreography, and standalone DANFE OCR extraction.
- **Widget & Interaction Tests (`open_ecommerce_front`)**: Verifies responsive layout adapters, status badge variants, radar maps, real interactive map, 3D digital twin projection, order saga steppers, finance approval dialogs, and PIN input validation.
- **Digital Twin Simulator Integration (`services/digital-twin-simulator`)**: Verifies autonomous carrier telemetry loop, stock replenishment generation, and decoupled master switch toggle.
- **Comprehensive Quality Matrix**: **305 total automated tests** (238 .NET backend + 57 Flutter frontend + 10 Bun microservice) continuously verified with zero failures.

---

## 🚀 Running the Full System Locally

```bash
# 1. Start Backing Services (PostgreSQL, RabbitMQ, Azurite)
cd apis/OpenEcommerceCore
podman-compose up -d dev-postgres-db rabbit-mq azurite-emulator keycloak

# 2. Start Core API Backend
dotnet run --project Core.API

# 3. Start Local Vision Engine (LM Studio)
# Load Qwen2.5-VL-7B and start server on port 1234

# 4. Start Digital Twin Autonomous Simulator (Optional - Port 5050)
cd services/digital-twin-simulator
bun run src/index.ts

# 5. Launch Flutter Web Frontend
cd apps/open_ecommerce_front
flutter run -d chrome --web-port 8080
```

Normal browser sign-in requires `python scripts/security/configure-browser-sign-in.py` from the repository root. The optional demo profiles require their separate identity provisioning and explicit build flag described in [workspace profiles](security/workspace-profiles.md). Administrator is administration-only; the customer storefront and courier cockpit use separate roles.
