resource "aws_db_subnet_group" "postgres" {
  name       = "${var.project}-${var.environment}-postgres"
  subnet_ids = aws_subnet.private[*].id
  tags       = local.default_tags
}

resource "aws_rds_cluster" "postgres" {
  cluster_identifier = "${var.project}-${var.environment}-postgres"
  engine             = "aurora-postgresql"
  engine_version     = var.aurora_engine_version
  database_name      = "openecommerce"
  master_username    = "openecommerce"
  master_password    = random_password.database.result

  db_subnet_group_name   = aws_db_subnet_group.postgres.name
  vpc_security_group_ids = [aws_security_group.database.id]

  storage_encrypted   = true
  skip_final_snapshot = true

  serverlessv2_scaling_configuration {
    min_capacity = 0.5
    max_capacity = 2
  }

  tags = local.default_tags
}

resource "aws_rds_cluster_instance" "postgres" {
  identifier         = "${var.project}-${var.environment}-postgres-1"
  cluster_identifier = aws_rds_cluster.postgres.id
  instance_class     = "db.serverless"
  engine             = aws_rds_cluster.postgres.engine
  engine_version     = aws_rds_cluster.postgres.engine_version

  tags = local.default_tags
}
