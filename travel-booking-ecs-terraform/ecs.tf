resource "aws_cloudwatch_log_group" "app" {
  name              = "/aws/ecs/${local.prefix}"
  retention_in_days = var.log_retention_days
}

resource "aws_ecs_cluster" "main" {
  name = "${local.prefix}-cluster"
  setting {
    name  = "containerInsights"
    value = "enabled"
  }
  tags = { Name = "${local.prefix}-cluster" }
}

resource "aws_ecs_task_definition" "app" {
  family                   = "${local.prefix}-task" # 
  requires_compatibilities = ["FARGATE"]
  network_mode             = "awsvpc"
  cpu                      = tostring(var.task_cpu)
  memory                   = tostring(var.task_memory)
  execution_role_arn       = aws_iam_role.ecs_execution.arn
  task_role_arn            = aws_iam_role.ecs_task.arn

  container_definitions = jsonencode([{
    name      = "travel-booking"
    image     = var.container_image != "" ? var.container_image : "public.ecr.aws/docker/library/nginx:stable"
    essential = true
    portMappings = [{
      containerPort = var.app_port
      hostPort      = var.app_port
      protocol      = "tcp"
    }]
    environment = [
      { name = "ASPNETCORE_ENVIRONMENT", value = var.environment == "production" ? "Production" : "Staging" },
      { name = "ASPNETCORE_URLS", value = "http://+:${var.app_port}" },
      { name = "AWS_REGION", value = var.aws_region },
      { name = "UPLOADS_BUCKET", value = aws_s3_bucket.uploads.bucket },
      { name = "DATA_PROTECTION_BUCKET", value = aws_s3_bucket.dataprotection.bucket },
      { name = "DATA_PROTECTION_S3_PREFIX", value = "dataprotection-keys/" }
    ]
    secrets = [for env_name, secret_arn in var.app_secrets : {
      name      = env_name
      valueFrom = "${secret_arn}:${env_name}::"
    }]

    logConfiguration = {
      logDriver = "awslogs"
      options = {
        awslogs-group         = aws_cloudwatch_log_group.app.name
        awslogs-region        = var.aws_region
        awslogs-stream-prefix = "app"
      }
    }
  }])

  tags = { Name = "${local.prefix}-task" }
}

resource "aws_ecs_service" "app" {
  count            = var.enable_ecs_service && var.container_image != "" ? 1 : 0
  name             = "${local.prefix}-service"
  cluster          = aws_ecs_cluster.main.id
  task_definition  = aws_ecs_task_definition.app.arn
  desired_count    = var.desired_count
  launch_type      = "FARGATE"
  platform_version = "LATEST"

  deployment_circuit_breaker {
    enable   = true
    rollback = true
  }
  lifecycle {
    ignore_changes = [
      task_definition
    ]
  }
  network_configuration {
    subnets          = aws_subnet.app[*].id
    security_groups  = [aws_security_group.ecs.id]
    assign_public_ip = false
  }
  dynamic "load_balancer" {
    for_each = var.enable_alb ? [1] : []

    content {
      target_group_arn = aws_lb_target_group.app[0].arn
      container_name   = "travel-booking"
      container_port   = var.app_port
    }
  }
  health_check_grace_period_seconds = 90
  depends_on                        = [aws_lb_listener.http, aws_lb_listener.http_redirect, aws_lb_listener.https]
  tags                              = { Name = "${local.prefix}-service" }
}
