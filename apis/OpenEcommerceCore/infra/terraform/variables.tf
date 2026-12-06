variable "aws_profile" {
  type        = string
  description = "AWS CLI profile name for AWS Organizations root/SSO credential"
  default     = "homelab-ops-root-872232053147"
}

variable "aws_region" {
  type        = string
  description = "AWS deployment region"
  default     = "us-east-1"
}

variable "environment" {
  type        = string
  description = "Deployment stage name (prod, staging, dev)"
  default     = "prod"
}

variable "app_name" {
  type        = string
  description = "Application name"
  default     = "open-ecommerce"
}

variable "deployment_role_arn" {
  type        = string
  description = "Optional IAM Role ARN in the target AWS Organization member account to assume during deployment (e.g. arn:aws:iam::123456789012:role/OrganizationAccountAccessRole)"
  default     = null
}

variable "shared_ecr_account_id" {
  type        = string
  description = "Optional AWS Account ID hosting the central shared ECR container registry across the AWS Organization"
  default     = null
}

variable "vpc_cidr" {
  type        = string
  description = "VPC CIDR block"
  default     = "10.0.0.0/16"
}

variable "container_image" {
  type        = string
  description = "Full Docker/ECR container image URI for OpenEcommerceCore"
  default     = "123456789012.dkr.ecr.us-east-1.amazonaws.com/open-ecommerce-core-api:latest"
}

variable "container_port" {
  type        = number
  description = "Port exposed by the API container"
  default     = 8080
}

variable "fargate_cpu" {
  type        = number
  description = "Fargate CPU units"
  default     = 1024
}

variable "fargate_memory" {
  type        = number
  description = "Fargate memory in MB"
  default     = 2048
}

variable "fargate_desired_count" {
  type        = number
  description = "Desired number of running ECS task replicas"
  default     = 2
}

variable "aurora_min_capacity" {
  type        = number
  description = "Aurora Serverless v2 minimum ACU capacity"
  default     = 0.5
}

variable "aurora_max_capacity" {
  type        = number
  description = "Aurora Serverless v2 maximum ACU capacity"
  default     = 16.0
}

variable "db_master_password" {
  type        = string
  description = "Master password for the Aurora PostgreSQL cluster"
  sensitive   = true
}
