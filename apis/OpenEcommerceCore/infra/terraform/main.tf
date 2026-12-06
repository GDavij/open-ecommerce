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
