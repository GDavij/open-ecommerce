# -----------------------------------------------------------------------------
# Serverless Messaging: AWS SQS Queues & SNS Subscriptions
# -----------------------------------------------------------------------------
resource "aws_sqs_queue" "dlq" {
  name              = "${var.app_name}-${var.environment}-dlq.fifo"
  fifo_queue        = true
  kms_master_key_id = aws_kms_key.main.arn

  tags = {
    Name = "${var.app_name}-${var.environment}-dlq"
  }
}

resource "aws_sqs_queue" "core" {
  name                        = "${var.app_name}-${var.environment}-core-messages.fifo"
  fifo_queue                  = true
  content_based_deduplication = true
  kms_master_key_id           = aws_kms_key.main.arn

  redrive_policy = jsonencode({
    deadLetterTargetArn = aws_sqs_queue.dlq.arn
    maxReceiveCount     = 5
  })

  tags = {
    Name = "${var.app_name}-${var.environment}-core-messages"
  }
}

resource "aws_sns_topic_subscription" "core_sub" {
  topic_arn = aws_sns_topic.events.arn
  protocol  = "sqs"
  endpoint  = aws_sqs_queue.core.arn
}

resource "aws_sqs_queue_policy" "core_allow_sns" {
  queue_url = aws_sqs_queue.core.id

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Sid       = "AllowSnsPublishToSqs"
        Effect    = "Allow"
        Principal = "*"
        Action    = "sqs:SendMessage"
        Resource  = aws_sqs_queue.core.arn
        Condition = {
          ArnEquals = {
            "aws:SourceArn" = aws_sns_topic.events.arn
          }
        }
      }
    ]
  })
}
