# Open Ecommerce — AWS Production Cloud Architecture

This directory outlines the production cloud deployment for OpenEcommerceCore on Amazon Web Services (AWS), running as a **Modular Monolith on ECS Fargate** with an incremental decomposition path to microservices.

```
                            [ AWS Application Load Balancer ]
                               /              |             \
                              /               |              \
                    [ HTTPS REST ]     [ WSS SignalR ]    [ SSE /stream ]
                            \                 |              /
                             v                v             v
                       +---------------------------------------+
                       |       ECS Fargate (Single Task)       |
                       |        OpenEcommerceCore API          |
                       |    - WolverineFx In-Process Bus       |
                       |    - ADOT Sidecar (OTLP gRPC 4317)    |
                       +---------------------------------------+
                              /               |              \
                             /                |               \
     [ Relational Data & Outbox ]      [ Broker Event ]    [ Telemetry Ingestion ]
                            v                 v               v
                +-----------------------+ +----------+   +------------------------+
                |  Aurora Serverless v2 | |Amazon SQS|   |  Amazon DynamoDB       |
                |      (PostgreSQL)     | |  / SNS   |   |  - PK: ShipmentId      |
                | - user_access schema  | +----------+   |  - SK: RecordedAt      |
                | - stock schema        |                |  - 30-day native TTL   |
                | - ordering schema     |                +------------------------+
                | - finance / nfe schema|
                +-----------------------+
```

---

## 1. Compute & Networking

- **Compute Service:** AWS ECS with **AWS Fargate** (Serverless container execution, 1024 CPU units / 2048 MB memory).
- **Networking:** AWS VPC across 3 Availability Zones with private subnets for ECS tasks and Aurora, and public subnets for the Application Load Balancer (ALB).
- **Load Balancer (ALB):**
  - **HTTP/HTTPS (Port 443):** Routes standard REST requests to port 8080.
  - **WebSocket Support:** Enabled by default for full-duplex SignalR courier tracking (`/hubs/tracking`).
  - **Server-Sent Events (SSE):** Idle timeout tuned to `300s` for `/api/shipping/v1/Shipments/{trackingNumber}/stream`.

---

## 2. Relational Core & Outbox: Aurora Serverless v2 (PostgreSQL)

- **Engine:** PostgreSQL 16+ on Aurora Serverless v2.
- **Scaling:** Dynamic Aurora Capacity Units (0.5 to 16 ACUs based on demand).
- **Schema-per-Module Isolation:**
  - Each bounded context owns its PostgreSQL schema (`stock`, `ordering`, `customers`, `invoicing`, `user_access`, `audit`).
  - WolverineFx transactional outbox table (`wolverine_messages`) runs directly within the transactional boundary.

---

## 3. Distributed Messaging: Serverless AWS SQS & SNS vs. Local RabbitMQ

OpenEcommerceCore enforces a clear separation between **local developer velocity** and **production serverless efficiency** via `Core.Modules.Shared.Messaging.Brokers`:

### Why AWS SQS + SNS is Preferred over Amazon MQ in Production
1. **True Serverless Cost Profile:** 
   - Amazon MQ charges fixed hourly rates for provisioned broker instances (m5/t3 instances) running 24/7 even when idle (~$30–$150+/month per active broker).
   - AWS SQS and SNS are strictly **pay-per-request** with generous free tiers (first 1M requests/month free, then ~$0.40/million). Zero traffic = $0 cost.
2. **Zero Maintenance & Unlimited Scale:**
   - No cluster patching, Erlang version upgrades, or disk volume resizing required.
   - Automatically handles massive holiday spikes (Black Friday) with sub-second scaling.
3. **Enterprise Fan-Out Pattern:**
   - High-throughput events (e.g. `OrderPlacedIntegrationEvent`) publish to an **SNS Topic**, which fans out into dedicated **SQS queues** for each interested bounded context (`Finance`, `Stock`, `Shipping`).
   - WolverineFx automatically unwraps incoming SNS envelopes via `ReceiveSnsTopicMessage()`.

### Local Development: RabbitMQ
- For local runs and developer machines, **RabbitMQ** remains the default via Podman (`podman compose up -d rabbit-mq`). It provides instant local feedback, web management UI at `http://localhost:15672`, and zero cloud IAM dependency.

### Operational Modes
1. **AWS Cloud Production:** `MESSAGE_BROKER_PROVIDER="AmazonSqs"` (or `"AwsSqsSns"`) using `WolverineFx.AmazonSqs`.
2. **Local / Podman / Docker:** `MESSAGE_BROKER_PROVIDER="RabbitMQ"` using `WolverineFx.RabbitMQ`.
3. **Unit / Integration Tests:** `MESSAGE_BROKER_PROVIDER="InMemory"` for fast, isolated in-process testing.

---

## 4. Observability: CloudWatch Logs & AWS X-Ray APM (Azure AppInsights Equivalent)

- **Structured Logging:** `AWS.Logger.AspNetCore` streams structured logs directly into AWS CloudWatch Log Group `/aws/ecs/open-ecommerce-core-api`.
- **Distributed Tracing:** 
  - AWS X-Ray compliant trace IDs generated via `OpenTelemetry.Contrib.Extensions.AWSXRay`.
  - Composite text map propagation (`TraceContextPropagator` + `AWSXRayPropagator`).
  - Traces exported via OTLP to the **AWS Distro for OpenTelemetry (ADOT)** sidecar (`public.ecr.aws/aws-observability/aws-otel-collector:v0.40.0`).
- **Health Checks:** Container health verified via `GET /healthz`.

---

## 5. High-Frequency Courier Telemetry: Amazon DynamoDB

- **Table:** `CourierShipmentTelemetry`
- **Partition Key (PK):** `ShipmentId` (UUID string)
- **Sort Key (SK):** `RecordedAt` (ISO 8601 UTC timestamp)
- **Time-to-Live (TTL):** Attribute `ExpiresAt` (epoch timestamp, 30 days retention). Waypoints expire automatically at \$0 batch maintenance cost after parcel delivery PIN handover.
