# IAM role for the SSM-managed EC2 instance
resource "aws_iam_role" "ssm_host" {
  name = "${local.prefix}-ssm-host"

  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect = "Allow"
      Principal = {
        Service = "ec2.amazonaws.com"
      }
      Action = "sts:AssumeRole"
    }]
  })
}

resource "aws_iam_role_policy_attachment" "ssm_host_core" {
  role       = aws_iam_role.ssm_host.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}

resource "aws_iam_instance_profile" "ssm_host" {
  name = "${local.prefix}-ssm-host"
  role = aws_iam_role.ssm_host.name
}

# SSM host can make outbound connections; no inbound access is required
resource "aws_security_group" "ssm_host" {
  name        = "${local.prefix}-ssm-host-sg"
  description = "SSM tunnel host to private RDS"
  vpc_id      = aws_vpc.main.id

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }

  tags = {
    Name = "${local.prefix}-ssm-host-sg"
  }
}

# Permit SQL Server traffic from the SSM host to RDS
resource "aws_security_group_rule" "db_from_ssm" {
  type                     = "ingress"
  security_group_id        = aws_security_group.db.id
  source_security_group_id = aws_security_group.ssm_host.id
  protocol                 = "tcp"
  from_port                = 1433
  to_port                  = 1433
  description              = "SQL Server from SSM tunnel host"
}

# Latest Amazon Linux 2023 x86_64 AMI
data "aws_ssm_parameter" "al2023_ami" {
  name = "/aws/service/ami-amazon-linux-latest/al2023-ami-kernel-default-x86_64"
}

resource "aws_instance" "ssm_host" {
  ami                         = sensitive("ami-083dedce92603a2ad") # data.aws_ssm_parameter.al2023_ami.value
  instance_type               = "t3.micro"
  subnet_id                   = aws_subnet.app[0].id
  vpc_security_group_ids      = [aws_security_group.ssm_host.id]
  iam_instance_profile        = aws_iam_instance_profile.ssm_host.name
  associate_public_ip_address = false

  depends_on = [
    aws_iam_role_policy_attachment.ssm_host_core
  ]

  tags = {
    Name = "${local.prefix}-ssm-host"
  }
}
