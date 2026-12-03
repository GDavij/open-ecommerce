resource "aws_security_group" "api" {
  name        = "${var.project}-${var.environment}-api"
  description = "API tasks. No load balancer is attached."
  vpc_id      = aws_vpc.main.id

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }

  tags = local.default_tags
}

resource "aws_security_group" "database" {
  name        = "${var.project}-${var.environment}-database"
  description = "Aurora Postgres from the API tasks"
  vpc_id      = aws_vpc.main.id

  ingress {
    from_port       = 5432
    to_port         = 5432
    protocol        = "tcp"
    security_groups = [aws_security_group.api.id]
  }

  tags = local.default_tags
}

resource "aws_security_group" "broker" {
  name        = "${var.project}-${var.environment}-broker"
  description = "Amazon MQ RabbitMQ from the API tasks"
  vpc_id      = aws_vpc.main.id

  ingress {
    from_port       = 5671
    to_port         = 5671
    protocol        = "tcp"
    security_groups = [aws_security_group.api.id]
  }

  tags = local.default_tags
}
