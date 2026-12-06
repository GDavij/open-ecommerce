variable "environment" {
  type        = string
  description = "Deployment environment (e.g. prod, staging, dev)"
  default     = "prod"
}

variable "app_name" {
  type        = string
  description = "Application name identifier"
  default     = "open-ecommerce"
}

variable "vpc_id" {
  type        = string
  description = "Target VPC ID"
}

variable "vpc_cidr" {
  type        = string
  description = "CIDR block of the target VPC"
  default     = "10.0.0.0/16"
}

variable "private_subnet_ids" {
  type        = list(string)
  description = "List of private subnet IDs for Fargate container placement"
}

variable "alb_target_group_arn" {
  type        = string
  description = "ARN of the Application Load Balancer target group"
}

variable "container_image" {
  type        = string
  description = "ECR or public container image URI for Core API"
}

variable "container_port" {
  type        = number
  description = "Container port exposed by the application"
  default     = 8080
}

variable "cpu" {
  type        = number
  description = "Fargate CPU units (e.g. 1024 for 1 vCPU)"
  default     = 1024
}

variable "memory" {
  type        = number
  description = "Fargate memory allocation in MB (e.g. 2048 for 2 GB)"
  default     = 2048
}

variable "desired_count" {
  type        = number
  description = "Number of desired running task instances"
  default     = 2
}

variable "cloudwatch_log_group_name" {
  type        = string
  description = "CloudWatch log group name for application and ADOT logs"
  default     = "/aws/ecs/open-ecommerce-core-api"
}

variable "aws_region" {
  type        = string
  description = "AWS region"
  default     = "us-east-1"
}

variable "environment_variables" {
  type = list(object({
    name  = string
    value = string
  }))
  description = "Plain environment variables injected into the container"
  default     = []
}

variable "secrets" {
  type = list(object({
    name      = string
    valueFrom = string
  }))
  description = "AWS Secrets Manager or SSM Parameter Store secret ARNs injected into container"
  default     = []
}

variable "shared_ecr_account_id" {
  type        = string
  description = "Optional AWS Account ID hosting the central shared ECR registry across the AWS Organization"
  default     = null
}
