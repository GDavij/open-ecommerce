terraform {
  required_version = ">= 1.5.0"

  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 5.0"
    }
    random = {
      source  = "hashicorp/random"
      version = "~> 3.0"
    }
  }

  backend "s3" {
    bucket         = "organization-unit-state"
    key            = "open-ecommerce/terraform.tfstate"
    region         = "us-east-1"
    dynamodb_table = "organization_unit_state"
    encrypt        = true
  }
}

resource "aws_kms_key" "main" {
  description         = "${var.app_name}-${var.environment} customer-managed encryption key"
  enable_key_rotation = true

  tags = {
    Name = "${var.app_name}-${var.environment}-kms"
  }
}
