# Open Ecommerce — Cloud Infrastructure (AWS Organizations & ECS Fargate)

This directory contains the production-grade Terraform codebase configured for Open Ecommerce, fully integrated with Gabriel's AWS Organizations landing zone and remote state pattern (`memento-sideprojects` OU / `sideprojects-manager` account).

```
                      +-------------------------------------+
                      |      AWS Organizations Root         |
                      |   homelab-ops-root-872232053147     |
                      +-------------------------------------+
                                         |
                   +---------------------+---------------------+
                   |                     |                     |
     +--------------------------+  +--------------------------+  +--------------------------+
     |   memento-homelab OU     |  |   memento-garibaldi OU   |  | memento-sideprojects OU  |
     |   - homelab-manager      |  |   - garibaldi-manager    |  | - sideprojects-manager   |
     +--------------------------+  +--------------------------+  +--------------------------+
                                                                               |
                                                                  [Open Ecommerce Target]
                                                                  - ALB (Edge ingress)
                                                                  - ECS Fargate + ADOT
                                                                  - Aurora Serverless v2 PG
                                                                  - SQS / SNS FIFO EventBus
                                                                  - DynamoDB Telemetry Table
```

---

## 1. Structure & Naming Convention

Following the homelab and serverless blog standard, all domain infrastructure files use the `aws.org.<project>.<domain>.<service>.<resource>.tf` schema:

| File | Purpose | Key Resources |
| :--- | :--- | :--- |
| `main.tf` | Terraform block & S3 remote backend | Bucket `organization-unit-state`, DynamoDB `organization_unit_state`, Key `open-ecommerce/terraform.tfstate`. |
| `providers.tf` | AWS & Random providers | Root SSO profile `homelab-ops-root-872232053147`, dynamic `assume_role`, default tags. |
| `variables.tf` | Global input definitions | Region, VPC CIDR, compute sizing, container image, Aurora ACUs. |
| `prod.tfvars` | Production parameter overrides | Tuned values for deployment into `sideprojects-manager`. |
| `outputs.tf` | Exported endpoints & IDs | ALB DNS, ECS Cluster/Service, Aurora endpoint, SNS ARN, SQS URL, DynamoDB table. |
| `aws.org.ecommerce.network.vpc.tf` | Network topology | VPC (`10.0.0.0/16`), 3 public subnets, 3 private subnets, IGW, Route Tables. |
| `aws.org.ecommerce.edge.alb.tf` | Ingress load balancing | Public ALB, target group with `/healthz` check, HTTP listener. |
| `aws.org.ecommerce.database.rds.aurora.tf` | Relational Core (PostgreSQL) | Aurora Serverless v2 cluster (`0.5`–`16` ACU), subnet group, security group. |
| `aws.org.ecommerce.events.sns.topics.tf` | Serverless EventBus | SNS FIFO topic for domain events (`open-ecommerce-prod-domain-events.fifo`). |
| `aws.org.ecommerce.events.sqs.queues.tf` | Distributed queueing | SQS FIFO primary queue, dead-letter queue (DLQ), SNS topic subscription & policy. |
| `aws.org.ecommerce.storage.dynamodb.telemetry.tf` | High-frequency telemetry | Amazon DynamoDB table for Courier shipment telemetry with automatic TTL expiration. |
| `aws.org.ecommerce.app.ecs.tf` | Compute & Orchestration | Invokes `modules/ecs_fargate` with environment injection and ADOT sidecar. |

---

## 2. Remote State & Multi-Account Deployment

### S3 State Backend
State is locked and versioned centrally:
```hcl
backend "s3" {
  bucket         = "organization-unit-state"
  key            = "open-ecommerce/terraform.tfstate"
  region         = "us-east-1"
  dynamodb_table = "organization_unit_state"
  encrypt        = true
}
```

### AWS Organizations Role Assumption
Deployments can target the `sideprojects-manager` account via dynamic role assumption:
```bash
# 1. Authenticate with AWS Organizations Root SSO profile
aws sso login --profile homelab-ops-root-872232053147

# 2. Initialize Terraform
terraform init

# 3. Plan deployment
terraform plan -var-file=prod.tfvars

# 4. Apply changes
terraform apply -var-file=prod.tfvars
```
