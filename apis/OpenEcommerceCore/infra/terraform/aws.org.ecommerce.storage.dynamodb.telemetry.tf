# -----------------------------------------------------------------------------
# High-Frequency Courier Telemetry & Event Sinks: Amazon DynamoDB
# -----------------------------------------------------------------------------
resource "aws_dynamodb_table" "telemetry" {
  name         = "${var.app_name}-${var.environment}-courier-telemetry"
  billing_mode = "PAY_PER_REQUEST"
  hash_key     = "ShipmentId"
  range_key    = "RecordedAt"

  attribute {
    name = "ShipmentId"
    type = "S"
  }

  attribute {
    name = "RecordedAt"
    type = "S"
  }

  ttl {
    attribute_name = "ExpiresAt"
    enabled        = true
  }

  tags = {
    Name = "${var.app_name}-${var.environment}-courier-telemetry"
  }
}
