output "cluster_id" {
  description = "ECS cluster identifier"
  value       = aws_ecs_cluster.main.id
}

output "cluster_name" {
  description = "ECS cluster name"
  value       = aws_ecs_cluster.main.name
}

output "service_name" {
  description = "ECS Fargate service name"
  value       = aws_ecs_service.api.name
}

output "task_definition_arn" {
  description = "ARN of the generated ECS task definition"
  value       = aws_ecs_task_definition.api.arn
}

output "security_group_id" {
  description = "Security group ID attached to ECS tasks"
  value       = aws_security_group.ecs_tasks.id
}
