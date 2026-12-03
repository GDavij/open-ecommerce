resource "aws_mq_broker" "rabbit" {
  broker_name         = "${var.project}-${var.environment}-rabbit"
  engine_type         = "RabbitMQ"
  engine_version      = var.mq_engine_version
  host_instance_type  = "mq.t3.micro"
  deployment_mode     = "SINGLE_INSTANCE"
  subnet_ids          = [aws_subnet.private[0].id]
  security_groups     = [aws_security_group.broker.id]
  publicly_accessible = false

  user {
    username = "openecommerce"
    password = random_password.broker.result
  }

  tags = local.default_tags
}
