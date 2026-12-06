output "web_bucket" {
  value = aws_s3_bucket.web.bucket
}

output "cloudfront_domain" {
  value = aws_cloudfront_distribution.web.domain_name
}

output "ecs_cluster" {
  value = aws_ecs_cluster.api.name
}

output "ecs_service" {
  value = aws_ecs_service.api.name
}

output "aurora_endpoint" {
  value = aws_rds_cluster.postgres.endpoint
}

output "broker_id" {
  value = aws_mq_broker.rabbit.id
}

output "database_secret_arn" {
  value = aws_secretsmanager_secret.database.arn
}

output "broker_secret_arn" {
  value = aws_secretsmanager_secret.broker.arn
}
