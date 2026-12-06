provider "aws" {
  profile = var.aws_profile
  region  = var.aws_region

  dynamic "assume_role" {
    for_each = var.deployment_role_arn != null ? [var.deployment_role_arn] : []
    content {
      role_arn     = assume_role.value
      session_name = "TerraformOpenEcommerceDeployment"
    }
  }

  default_tags {
    tags = {
      Project     = "OpenEcommerce"
      Environment = var.environment
      ManagedBy   = "Terraform"
      OrgUnit     = "memento-sideprojects"
      Account     = "sideprojects-manager"
    }
  }
}

provider "random" {}
