output "alb_dns_name" {
  description = "Public DNS hostname of the Application Load Balancer"
  value       = aws_lb.main.dns_name
}

output "ecs_cluster_name" {
  description = "ECS Fargate Cluster name"
  value       = module.ecs_fargate.cluster_name
}

output "ecs_service_name" {
  description = "ECS Fargate Service name"
  value       = module.ecs_fargate.service_name
}

output "aurora_cluster_endpoint" {
  description = "Writer endpoint for Aurora Serverless v2 PostgreSQL"
  value       = aws_rds_cluster.aurora.endpoint
}

output "sns_events_topic_arn" {
  description = "ARN of the domain events SNS FIFO topic"
  value       = aws_sns_topic.events.arn
}

output "sqs_core_queue_url" {
  description = "URL of the primary SQS FIFO queue"
  value       = aws_sqs_queue.core.id
}

output "dynamodb_telemetry_table" {
  description = "Name of the DynamoDB courier telemetry table"
  value       = aws_dynamodb_table.telemetry.name
}
