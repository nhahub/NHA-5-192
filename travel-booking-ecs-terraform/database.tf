resource "aws_db_subnet_group" "main" {
  name       = "${local.prefix}-db-subnets"
  subnet_ids = aws_subnet.db[*].id
  tags       = { Name = "${local.prefix}-db-subnets" }
}

resource "aws_db_instance" "main" {
  identifier                  = "${local.prefix}-sqlserver"
  engine                      = var.db_engine
  instance_class              = var.db_instance_class
  license_model               = "license-included"
  engine_version              = "16.00.4305.5.v1"
  allow_major_version_upgrade = true

  option_group_name = aws_db_option_group.sqlserver_restore.name

  allocated_storage = var.db_allocated_storage
  storage_type      = "gp2"
  storage_encrypted = true

  username                    = var.db_username
  manage_master_user_password = true

  port                   = 1433
  publicly_accessible    = false
  db_subnet_group_name   = aws_db_subnet_group.main.name
  vpc_security_group_ids = [aws_security_group.db.id]

  backup_retention_period    = var.db_backup_retention_days
  copy_tags_to_snapshot      = true
  multi_az                   = var.db_multi_az
  auto_minor_version_upgrade = true
  apply_immediately          = true

  deletion_protection       = var.environment == "production"
  skip_final_snapshot       = var.environment != "production"
  final_snapshot_identifier = var.environment == "production" ? "${local.prefix}-final-snapshot" : null

  tags = { Name = "${local.prefix}-sqlserver" }
}

resource "aws_db_option_group" "sqlserver_restore" {
  name                     = "${local.prefix}-sqlserver-restore-2022"
  option_group_description = "SQL Server 2022 native S3 backup and restore"
  engine_name              = var.db_engine
  major_engine_version     = "16.00"

  option {
    option_name = "SQLSERVER_BACKUP_RESTORE"

    option_settings {
      name  = "IAM_ROLE_ARN"
      value = aws_iam_role.rds_s3_restore.arn
    }
  }

  lifecycle {
    create_before_destroy = true
  }

  tags = {
    Name = "${local.prefix}-sqlserver-restore-2022"
  }
}
