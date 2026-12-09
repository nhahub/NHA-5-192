resource "aws_lb" "app" {
  count = var.enable_alb ? 1 : 0

  name                       = substr("${local.prefix}-alb", 0, 32)
  internal                   = false
  load_balancer_type         = "application"
  security_groups            = [aws_security_group.alb.id]
  subnets                    = aws_subnet.public[*].id
  enable_deletion_protection = var.environment == "production"
  idle_timeout               = 60
  tags                       = { Name = "${local.prefix}-alb" }
}

resource "aws_lb_target_group" "app" {
  count = var.enable_alb ? 1 : 0

  name                 = substr("${local.prefix}-tg", 0, 32)
  port                 = var.app_port
  protocol             = "HTTP"
  target_type          = "ip"
  vpc_id               = aws_vpc.main.id
  deregistration_delay = 30

  health_check {
    enabled             = true
    protocol            = "HTTP"
    path                = var.health_check_path
    matcher             = "200-399"
    interval            = 30
    timeout             = 5
    healthy_threshold   = 2
    unhealthy_threshold = 3
  }
  tags = { Name = "${local.prefix}-tg" }
}

resource "aws_lb_listener" "http" {
  count             = var.enable_alb && var.acm_certificate_arn == "" ? 1 : 0
  load_balancer_arn = aws_lb.app[0].arn
  port              = 80
  protocol          = "HTTP"
  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app[0].arn
  }
}
resource "aws_lb_listener" "http_redirect" {
  count             = var.enable_alb && var.acm_certificate_arn == "" ? 1 : 0
  load_balancer_arn = aws_lb.app[0].arn
  port              = 80
  protocol          = "HTTP"
  default_action {
    type = "redirect"
    redirect {
      port        = "443"
      protocol    = "HTTPS"
      status_code = "HTTP_301"
    }
  }
}
resource "aws_lb_listener" "https" {
  count             = var.enable_alb && var.acm_certificate_arn != "" ? 1 : 0
  load_balancer_arn = aws_lb.app[0].arn
  port              = 443
  protocol          = "HTTPS"
  certificate_arn   = var.acm_certificate_arn
  ssl_policy        = "ELBSecurityPolicy-TLS13-1-2-2021-06"
  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app[0].arn
  }
}

resource "aws_route53_zone" "main" {
  name = var.domain_name
}


resource "aws_route53_record" "app" {
  count   = var.enable_alb && var.domain_name != "" ? 1 : 0
  zone_id = aws_route53_zone.main.id
  name    = var.domain_name
  type    = "A"
  alias {
    name                   = aws_lb.app[0].dns_name
    zone_id                = aws_lb.app[0].zone_id
    evaluate_target_health = true
  }

  depends_on = [aws_route53_zone.main]
}
