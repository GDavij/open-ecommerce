variable "aws_region" {
  description = "AWS region. Matches the Homelab working default of us-east-1."
  type        = string
  default     = "us-east-1"
}

variable "project" {
  description = "Tag and name prefix."
  type        = string
  default     = "open-ecommerce"
}

variable "environment" {
  description = "Environment name used in tags and resource names."
  type        = string
  default     = "prod"
}

variable "api_image" {
  description = "API container image. Required before any apply. This stack does not choose one."
  type        = string
}

variable "aurora_engine_version" {
  description = "Aurora PostgreSQL engine version. Confirm against the current AWS default before apply."
  type        = string
  default     = "16.4"
}

variable "mq_engine_version" {
  description = "Amazon MQ RabbitMQ engine version. Confirm before apply."
  type        = string
  default     = "3.13"
}

variable "vpc_cidr" {
  type    = string
  default = "10.42.0.0/16"
}
