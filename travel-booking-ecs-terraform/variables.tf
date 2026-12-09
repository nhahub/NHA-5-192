variable "aws_region" {
  type    = string
  default = "eu-north-1"
}
variable "project_name" {
  type    = string
  default = "travel-booking"
}
variable "environment" {
  type    = string
  default = "staging"
  validation {
    condition     = contains(["staging", "production"], var.environment)
    error_message = "Use staging or production."
  }
}
variable "vpc_cidr" {
  type    = string
  default = "10.0.0.0/16"
}
variable "app_port" {
  type    = number
  default = 8080
}
variable "health_check_path" {
  type    = string
  default = "/health"
}
variable "container_image" {
  description = "Full ECR image URI including immutable git tag. Empty until first image push."
  type        = string
  default     = ""
}
variable "enable_ecs_service" {
  description = "Enable only after container_image references a real image in ECR."
  type        = bool
  default     = false
}
variable "desired_count" {
  type    = number
  default = 1
}
variable "task_cpu" {
  type    = number
  default = 512
}
variable "task_memory" {
  type    = number
  default = 1024
}
variable "app_secrets" {
  description = "Container environment variable => Secrets Manager secret ARN."
  type        = map(string)
  default     = {}
}
variable "db_engine" {
  description = "SQL Server engine identifier; verify edition support and pricing before apply."
  type        = string
  default     = "sqlserver-ex"
}
variable "db_instance_class" {
  type    = string
  default = "db.t3.small"
}
variable "db_allocated_storage" {
  type    = number
  default = 20
}
variable "db_username" {
  type    = string
  default = "tbadmin"
}
variable "db_backup_retention_days" {
  type    = number
  default = 7
}
variable "db_multi_az" {
  type    = bool
  default = false
}
variable "acm_certificate_arn" {
  description = "Optional ACM certificate ARN in eu-north-1. Leave empty for HTTP bootstrap."
  type        = string
  default     = ""
}
variable "domain_name" {
  description = "Optional DNS name, e.g. booking.example.com."
  type        = string
  default     = ""
}
variable "route53_zone_id" {
  description = "Optional hosted zone ID for domain_name."
  type        = string
  default     = ""
}

variable "log_retention_days" {
  type    = number
  default = 14
}
variable "alert_emails" {
  description = "Email addresses that receive CloudWatch alarm notifications."
  type        = list(string)
  default     = []
}
variable "ecs_cpu_alarm_threshold" {
  type    = number
  default = 80
}
variable "ecs_memory_alarm_threshold" {
  type    = number
  default = 80
}
variable "rds_cpu_alarm_threshold" {
  type    = number
  default = 80
}
variable "rds_free_storage_alarm_bytes" {
  type    = number
  default = 5368709120
}
variable "force_destroy_buckets" {
  description = "Keep false for any environment with data."
  type        = bool
  default     = false
}


variable "enable_nat_gateway" {
  description = "Create NAT Gateway and application default route."
  type        = bool
  default     = true
}

variable "enable_alb" {
  description = "Create the Application Load Balancer and listeners."
  type        = bool
  default     = true
}
