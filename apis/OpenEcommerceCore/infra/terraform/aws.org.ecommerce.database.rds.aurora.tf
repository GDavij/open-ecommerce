# -----------------------------------------------------------------------------
# Relational Database: Aurora Serverless v2 (PostgreSQL)
# -----------------------------------------------------------------------------
resource "aws_security_group" "aurora" {
  name        = "${var.app_name}-${var.environment}-aurora-sg"
  description = "Inbound PostgreSQL from ECS Fargate"
  vpc_id      = aws_vpc.main.id

  ingress {
    description     = "PostgreSQL from ECS Tasks"
    from_port       = 5432
    to_port         = 5432
    protocol        = "tcp"
    security_groups = [module.ecs_fargate.security_group_id]
  }

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }

  tags = {
    Name = "${var.app_name}-${var.environment}-aurora-sg"
  }
}

resource "aws_db_subnet_group" "aurora" {
  name       = "${var.app_name}-${var.environment}-aurora-subnets"
  subnet_ids = aws_subnet.private[*].id

  tags = {
    Name = "${var.app_name}-${var.environment}-aurora-subnets"
  }
}

resource "aws_rds_cluster" "aurora" {
  cluster_identifier     = "${var.app_name}-${var.environment}-aurora"
  engine                 = "aurora-postgresql"
  engine_mode            = "provisioned"
  engine_version         = "16.1"
  database_name          = "openecommerce"
  master_username        = "core_admin"
  master_password        = "P@ssw0rdSecureProd123!" # Replace with AWS Secrets Manager in production
  db_subnet_group_name   = aws_db_subnet_group.aurora.name
  vpc_security_group_ids = [aws_security_group.aurora.id]
  skip_final_snapshot    = true

  serverlessv2_scaling_configuration {
    min_capacity = var.aurora_min_capacity
    max_capacity = var.aurora_max_capacity
  }

  tags = {
    Name = "${var.app_name}-${var.environment}-aurora"
  }
}

resource "aws_rds_cluster_instance" "aurora_instance" {
  cluster_identifier = aws_rds_cluster.aurora.id
  instance_class     = "db.serverless"
  engine             = aws_rds_cluster.aurora.engine
  engine_version     = aws_rds_cluster.aurora.engine_version

  tags = {
    Name = "${var.app_name}-${var.environment}-aurora-instance"
  }
}
