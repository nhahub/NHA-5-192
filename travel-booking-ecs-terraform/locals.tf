locals {
  prefix = "${var.project_name}-${var.environment}"
  azs    = slice(data.aws_availability_zones.available.names, 0, 2)
  common_tags = {
    Project     = var.project_name
    Environment = var.environment
    ManagedBy   = "Terraform"
  }
  app_secret_arns = distinct(values(var.app_secrets))
  use_https       = var.acm_certificate_arn != ""
}
