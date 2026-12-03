# Planned production architecture

Status: planned. Recorded 2026-11-18 from Gabriel's infrastructure direction. Nothing in this note is deployed, and this folder does not contain infrastructure code.

The local modular monolith stays the application. This page only records the AWS shape intended for a later production cut.

Terraform for this shape is in `infra/terraform/`. File names use the dotted Homelab working default. No load balancer resource. Nothing here has been applied.

## Edge and static web

CloudFront is the edge in front of the Flutter web app. The web build is static and is stored in S3. CloudFront serves that origin. Viewers do not talk to the bucket directly.

## Application containers

The API and its companion containers run on ECS using Fargate. The service is intended to scale to zero while idle, so an idle environment does not keep tasks running. There is no load balancer in this plan. CloudFront remains the only edge named here.

## Data and messaging

Aurora Serverless Postgres is the database. Amazon MQ, with the RabbitMQ engine, is the broker. That matches the local PostgreSQL and RabbitMQ roles. Wolverine stays the messaging library inside the process. Amazon MQ replaces the local broker, not Wolverine.

## Pipeline gates

The delivery pipeline has two gates before a build is treated as released.

Code validation runs on the change itself: the solution builds, and the automated suites pass. That includes the .NET suite, the architecture guards, and the scenario-flag tests for the payment, logistics, and finance doubles.

Delivery validation runs against the candidate as a running system: the Flutter web flows are exercised, including logistics, and the payment, logistics, and finance behaviour is checked with the feature-flag mocks. A candidate that fails either gate is not released.

## Shape

```text
viewers
  -> CloudFront
       -> S3 (Flutter web static assets)
       -> ECS on Fargate (API containers, scale to zero when idle, no load balancer)
            -> Aurora Serverless Postgres
            -> Amazon MQ (RabbitMQ engine)
```

## Open constraints

These are limits of the shape above, not extra services.

A Fargate service does not start itself from zero tasks. With no load balancer, CloudFront also needs a concrete origin for the API. How an idle environment wakes, and which address CloudFront uses for that origin, is still undecided.

Aurora Serverless v2 scales capacity down and does not pause to zero. This plan names Aurora Serverless. It does not assume the database bill reaches zero.

The digital twin on port 5050 is a local simulator. It is not part of this production shape.
