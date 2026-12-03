# -----------------------------------------------------------------------------
# Serverless Messaging: AWS SNS Topics (Pub/Sub Event Bus)
# -----------------------------------------------------------------------------
resource "aws_sns_topic" "events" {
  name                        = "${var.app_name}-${var.environment}-domain-events.fifo"
  fifo_topic                  = true
  content_based_deduplication = true

  tags = {
    Name = "${var.app_name}-${var.environment}-domain-events"
  }
}
