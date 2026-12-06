# -----------------------------------------------------------------------------
# Serverless Messaging: AWS SNS Topics (Pub/Sub Event Bus)
# -----------------------------------------------------------------------------
resource "aws_sns_topic" "events" {
  name                        = "${var.app_name}-${var.environment}-domain-events.fifo"
  fifo_topic                  = true
  content_based_deduplication = true
  kms_master_key_id           = aws_kms_key.main.arn

  tags = {
    Name = "${var.app_name}-${var.environment}-domain-events"
  }
}
