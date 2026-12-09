resource "aws_security_group" "alb" {
  name        = "${local.prefix}-alb-sg"
  description = "Public HTTP and HTTPS ingress to ALB."
  vpc_id      = aws_vpc.main.id

  ingress {
    description = "HTTP"
    from_port   = 80
    to_port     = 80
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
  }
  ingress {
    description = "HTTPS"
    from_port   = 443
    to_port     = 443
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
  }
  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }
  tags = { Name = "${local.prefix}-alb-sg" }
}

resource "aws_security_group" "ecs" {
  name        = "${local.prefix}-ecs-sg"
  description = "Only ALB can connect to the application port."
  vpc_id      = aws_vpc.main.id

  ingress {
    description     = "Application from ALB"
    from_port       = var.app_port
    to_port         = var.app_port
    protocol        = "tcp"
    security_groups = [aws_security_group.alb.id]
  }
  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }
  tags = { Name = "${local.prefix}-ecs-sg" }
}

resource "aws_security_group" "db" {
  name        = "${local.prefix}-db-sg"
  description = "SQL Server only from ECS tasks."
  vpc_id      = aws_vpc.main.id

  # ingress {
  #   description     = "SQL Server from ECS"
  #   from_port       = 1433
  #   to_port         = 1433
  #   protocol        = "tcp"
  #   security_groups = [aws_security_group.ecs.id]
  # }
  tags = { Name = "${local.prefix}-db-sg" }
}
resource "aws_security_group_rule" "db_from_ecs" {
  type                     = "ingress"
  security_group_id        = aws_security_group.db.id
  source_security_group_id = aws_security_group.ecs.id
  protocol                 = "tcp"
  from_port                = 1433
  to_port                  = 1433
  description              = "SQL Server from ECS tasks"
}