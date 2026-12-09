output "aws_account_id" { value = data.aws_caller_identity.current.account_id }
output "aws_region" {
  value = data.aws_region.current.region
}
output "vpc_id" { value = aws_vpc.main.id }
output "public_subnet_ids" { value = aws_subnet.public[*].id }
output "private_app_subnet_ids" { value = aws_subnet.app[*].id }
output "private_db_subnet_ids" { value = aws_subnet.db[*].id }

output "ecr_repository_url" { value = aws_ecr_repository.app.repository_url }
output "ecs_cluster_name" { value = aws_ecs_cluster.main.name }
output "ecs_service_name" { value = try(aws_ecs_service.app[0].name, null) }
output "rds_endpoint" { value = aws_db_instance.main.address }
output "rds_port" { value = aws_db_instance.main.port }
output "rds_master_secret_arn" {
  value     = aws_db_instance.main.master_user_secret[0].secret_arn
  sensitive = true
}
output "uploads_bucket_name" { value = aws_s3_bucket.uploads.bucket }
output "dataprotection_bucket_name" { value = aws_s3_bucket.dataprotection.bucket }
output "jenkins_deployment_policy_arn" { value = aws_iam_policy.jenkins_deploy.arn }

output "alb_dns_name" {
  value = try(aws_lb.app[0].dns_name, null)
}

output "application_url" {
  value = var.enable_alb ? (
    var.domain_name != "" ? (
      var.acm_certificate_arn != "" ?
      "https://${var.domain_name}" :
      "http://${var.domain_name}"
    ) :
    "http://${aws_lb.app[0].dns_name}"
  ) : null
}

output "target_group_arn" {
  value = try(aws_lb_target_group.app[0].arn, null)
}


output "jenkins_instance_id" {
  description = "Jenkins EC2 instance ID"
  value       = aws_instance.jenkins.id
}

output "jenkins_public_ip" {
  description = "Jenkins EC2 public IP"
  value       = aws_instance.jenkins.public_ip
}

output "jenkins_iam_role_name" {
  description = "Jenkins EC2 IAM role"
  value       = aws_iam_role.jenkins.name
}

output "alarm_topic_arn" {
  description = "SNS topic for CloudWatch application and infrastructure alarms."
  value       = aws_sns_topic.alarms.arn
}

output "cloudwatch_dashboard_name" {
  description = "CloudWatch dashboard for application infrastructure observability."
  value       = aws_cloudwatch_dashboard.observability.dashboard_name
}