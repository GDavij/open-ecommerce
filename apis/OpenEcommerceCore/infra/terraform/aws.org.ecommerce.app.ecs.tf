# -----------------------------------------------------------------------------
# Compute & Application Runtime: ECS Fargate Cluster & Service
# -----------------------------------------------------------------------------
module "ecs_fargate" {
  source = "./modules/ecs_fargate"

  environment           = var.environment
  app_name              = var.app_name
  vpc_id                = aws_vpc.main.id
  private_subnet_ids    = aws_subnet.private[*].id
  alb_target_group_arn  = aws_lb_target_group.api.arn
  container_image       = var.container_image
  container_port        = var.container_port
  cpu                   = var.fargate_cpu
  memory                = var.fargate_memory
  desired_count         = var.fargate_desired_count
  aws_region            = var.aws_region
  shared_ecr_account_id = var.shared_ecr_account_id

  environment_variables = [
    {
      name  = "STOCK_POSTGRES_DATABASE"
      value = "Host=${aws_rds_cluster.aurora.endpoint};Username=core_admin;Password=${var.db_master_password};Database=openecommerce;SearchPath=stock"
    },
    {
      name  = "USER_ACCESS_POSTGRES_DATABASE"
      value = "Host=${aws_rds_cluster.aurora.endpoint};Username=core_admin;Password=${var.db_master_password};Database=openecommerce;SearchPath=user_access"
    },
    {
      name  = "HUMAN_RESOURCES_POSTGRES_DATABASE"
      value = "Host=${aws_rds_cluster.aurora.endpoint};Username=core_admin;Password=${var.db_master_password};Database=openecommerce;SearchPath=human_resources"
    },
    {
      name  = "AWS_SQS_PREFIX"
      value = "${var.app_name}-${var.environment}"
    },
    {
      name  = "ENABLE_AWS_OBSERVABILITY"
      value = "true"
    }
  ]
}
