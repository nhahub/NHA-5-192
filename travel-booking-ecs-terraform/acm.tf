resource "aws_acm_certificate" "app" {
  count = var.acm_certificate_arn != "" ? 1 : 0

  domain_name = var.domain_name

  lifecycle {
    prevent_destroy = true
  }
}

import {
  for_each = var.acm_certificate_arn != "" ? toset([var.acm_certificate_arn]) : toset([])

  to = aws_acm_certificate.app[0]
  id = each.value
}
