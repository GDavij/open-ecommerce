# Open Ecommerce production Terraform

Planned stack only. Do not apply this from an agent session.

File names follow the dotted Homelab working default: `aws.org.openecommerce.<area>.<concern>.tf`, with `main.tf`, `variables.tf`, and `outputs.tf` at the root.

Included: CloudFront, private S3 for the Flutter web build, ECS Fargate with minimum capacity 0, Aurora Serverless v2 PostgreSQL, Amazon MQ for RabbitMQ.

Not included: a load balancer. CloudFront serves the S3 origin only. The API has no CloudFront origin yet, because a Fargate service at zero tasks has no address to wake on. That limit is recorded in `docs/infrastructure/production-architecture.md`.

Aurora Serverless v2 scales down to 0.5 ACU. It does not pause to zero.

`api_image` has no default. Set it before any plan that should be applied. Pass credentials with the ambient AWS profile. Do not put an account id in these files.

```bash
terraform fmt -recursive
terraform init -backend=false
terraform validate
```
