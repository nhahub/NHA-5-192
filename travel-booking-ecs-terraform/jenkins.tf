
# ---------------------------------------------------------
# Jenkins EC2 IAM Role
# ---------------------------------------------------------

resource "aws_iam_role" "jenkins" {
  name = "${local.prefix}-jenkins"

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

  tags = merge(local.common_tags, {
    Name = "${local.prefix}-jenkins"
  })
}

# Allow Jenkins EC2 to communicate with AWS Systems Manager.
resource "aws_iam_role_policy_attachment" "jenkins_ssm" {
  role       = aws_iam_role.jenkins.name
  policy_arn = "arn:aws:iam::aws:policy/AmazonSSMManagedInstanceCore"
}

# Reuse the existing Jenkins deployment policy.
resource "aws_iam_role_policy_attachment" "jenkins_deploy" {
  role       = aws_iam_role.jenkins.name
  policy_arn = aws_iam_policy.jenkins_deploy.arn
}

resource "aws_iam_instance_profile" "jenkins" {
  name = "${local.prefix}-jenkins"
  role = aws_iam_role.jenkins.name
}

# ---------------------------------------------------------
# Jenkins Security Group
# ---------------------------------------------------------

resource "aws_security_group" "jenkins" {
  name        = "${local.prefix}-jenkins"
  description = "Jenkins EC2 - no inbound access; administer through SSM"
  vpc_id      = aws_vpc.main.id

  # No ingress rules.
  # Jenkins UI (8080) and SSH (22) are NOT publicly accessible.

  egress {
    description = "Allow outbound internet and AWS API access"
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }

  tags = merge(local.common_tags, {
    Name = "${local.prefix}-jenkins"
  })
}

# ---------------------------------------------------------
# Jenkins EC2 Instance
# ---------------------------------------------------------

resource "aws_instance" "jenkins" {
  ami                    = sensitive("ami-07fc49651f62c2488") # Amazon Linux 2023 AMI in eu-north-1
  instance_type          = "t3.small"
  subnet_id              = aws_subnet.public[0].id
  vpc_security_group_ids = [aws_security_group.jenkins.id]

  iam_instance_profile        = aws_iam_instance_profile.jenkins.name
  associate_public_ip_address = true

  # Require IMDSv2 for instance metadata access.
  metadata_options {
    http_endpoint = "enabled"
    http_tokens   = "required"
  }

  root_block_device {
    volume_type           = "gp3"
    volume_size           = 50
    encrypted             = true
    delete_on_termination = true
  }

  user_data = <<-EOF
    #!/bin/bash
    set -euxo pipefail

    exec > >(tee /var/log/jenkins-bootstrap.log | logger -t jenkins-bootstrap -s 2>/dev/console) 2>&1

    # Install Java 21, Docker, Git, and AWS CLI.
    dnf install -y fontconfig java-21-amazon-corretto docker git awscli-2 wget

    # Configure the official Jenkins LTS RPM repository.
    wget -O /etc/yum.repos.d/jenkins.repo \
      https://pkg.jenkins.io/rpm-stable/jenkins.repo

    rpm --import https://pkg.jenkins.io/rpm-stable/jenkins.io-2026.key

    # Install Jenkins.
    dnf install -y jenkins

    # Start Docker.
    systemctl enable docker
    systemctl start docker

    # Allow Jenkins to execute Docker commands.
    usermod -aG docker jenkins

    # Start Jenkins automatically after reboot.
    systemctl daemon-reload
    systemctl enable jenkins
    systemctl start jenkins
  EOF

  depends_on = [
    aws_iam_role_policy_attachment.jenkins_ssm,
    aws_iam_role_policy_attachment.jenkins_deploy
  ]

  tags = merge(local.common_tags, {
    Name = "${local.prefix}-jenkins"
    Role = "CI-CD"
  })
}
