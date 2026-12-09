#!/usr/bin/env bash
set -Eeuo pipefail

# ============================================================
# Travel Booking - One-command ECS deployment
# ============================================================

TF_DIR="$HOME/travel-booking-ecs-terraform"
APP_DIR="/mnt/e/Travel-booking-site/Travel-booking-site_MVC"

REGION="eu-north-1"
EXPECTED_ACCOUNT="517849713996"
REPOSITORY="travel-booking/staging"

CLUSTER="travel-booking-staging-cluster"
SERVICE="travel-booking-staging-service"
ALB_NAME="travel-booking-staging-alb"
TARGET_GROUP_NAME="travel-booking-staging-tg"

TAG="$(date -u +%Y%m%dT%H%M%SZ)"
REGISTRY="${EXPECTED_ACCOUNT}.dkr.ecr.${REGION}.amazonaws.com"
IMAGE_URI="${REGISTRY}/${REPOSITORY}:${TAG}"

PLAN_DIR="$(mktemp -d)"
PLAN_FILE="${PLAN_DIR}/deployment.tfplan"
PLAN_JSON="${PLAN_DIR}/deployment.json"

cleanup() {
    rm -rf "$PLAN_DIR"
}
trap cleanup EXIT

fail() {
    echo
    echo "ERROR: $1"
    echo "Deployment stopped."
    exit 1
}

echo
echo "============================================================"
echo " PHASE 1 - Validate local tools and project"
echo "============================================================"

for cmd in aws docker terraform jq; do
    command -v "$cmd" >/dev/null 2>&1 || fail "$cmd is not installed."
done

[[ -d "$TF_DIR" ]] || fail "Terraform directory not found: $TF_DIR"
[[ -f "$TF_DIR/terraform.tfvars" ]] || fail "terraform.tfvars not found."
[[ -f "$APP_DIR/Dockerfile" ]] || fail "Dockerfile not found: $APP_DIR"

docker info >/dev/null 2>&1 || fail "Docker daemon is not running."

echo "Checking AWS identity..."

ACCOUNT_ID="$(aws sts get-caller-identity \
    --query Account --output text)"

[[ "$ACCOUNT_ID" == "$EXPECTED_ACCOUNT" ]] \
    || fail "Wrong AWS account. Expected $EXPECTED_ACCOUNT, got $ACCOUNT_ID."

echo "AWS account: $ACCOUNT_ID"
echo "AWS region:  $REGION"
echo "Image tag:   $TAG"

echo
echo "============================================================"
echo " PHASE 2 - Build ASP.NET Core application"
echo "============================================================"

cd "$APP_DIR"

dotnet publish Travel-booking-site.PL/Travel-booking-site.PL.csproj \
    --configuration Release

echo
echo "============================================================"
echo " PHASE 3 - Build Docker image"
echo "============================================================"

# The build context is the complete MVC solution directory.
docker build \
    --pull \
    --file "$APP_DIR/Dockerfile" \
    --tag "$IMAGE_URI" \
    "$APP_DIR"

echo
echo "============================================================"
echo " PHASE 4 - Push image to ECR"
echo "============================================================"

aws ecr describe-repositories \
    --repository-names "$REPOSITORY" \
    --region "$REGION" >/dev/null \
    || fail "ECR repository $REPOSITORY does not exist."

aws ecr get-login-password --region "$REGION" \
    | docker login \
        --username AWS \
        --password-stdin "$REGISTRY"

docker push "$IMAGE_URI"

echo "Image pushed: $IMAGE_URI"

echo
echo "============================================================"
echo " PHASE 5 - Generate a fresh Terraform plan"
echo "============================================================"

cd "$TF_DIR"

terraform plan \
    -input=false \
    -var-file="terraform.tfvars" \
    -var="container_image=$IMAGE_URI" \
    -var="enable_ecs_service=true" \
    -out="$PLAN_FILE"

echo
echo "============================================================"
echo " PHASE 6 - Check Terraform plan safety"
echo "============================================================"

terraform show -json "$PLAN_FILE" > "$PLAN_JSON"

# Permit only:
# 1. ECS service in-place update.
# 2. ECS task-definition replacement (new revision).
# All other managed-resource changes are rejected.

UNEXPECTED="$(jq -r '
    .resource_changes[]?
    | select(.mode == "managed")
    | select(.change.actions != ["no-op"])
    | select(
        (
          .address == "aws_ecs_service.app[0]"
          and .change.actions == ["update"]
        )
        or
        (
          .address == "aws_ecs_task_definition.app"
          and .change.actions == ["delete", "create"]
        )
      | not
    )
    | "\(.address) -> \(.change.actions | join(", "))"
' "$PLAN_JSON")"

if [[ -n "$UNEXPECTED" ]]; then
    echo
    echo "Unexpected Terraform changes detected:"
    echo "$UNEXPECTED"
    echo
    terraform show -no-color "$PLAN_FILE"
    fail "Only an ECS service update and ECS task-definition replacement are allowed."
fi

echo "Terraform plan passed the safety checks."

echo
echo "============================================================"
echo " PHASE 7 - Apply Terraform deployment"
echo "============================================================"

terraform apply \
    -input=false \
    -auto-approve \
    "$PLAN_FILE"

echo
echo "============================================================"
echo " PHASE 8 - Wait for ECS service stability"
echo "============================================================"

aws ecs wait services-stable \
    --cluster "$CLUSTER" \
    --services "$SERVICE" \
    --region "$REGION"

echo "ECS service is stable."

echo
echo "============================================================"
echo " PHASE 9 - Check ECS service"
echo "============================================================"

aws ecs describe-services \
    --cluster "$CLUSTER" \
    --services "$SERVICE" \
    --region "$REGION" \
    --query 'services[0].{
        Name:serviceName,
        Status:status,
        Desired:desiredCount,
        Running:runningCount,
        Pending:pendingCount,
        TaskDefinition:taskDefinition
    }' \
    --output table

echo
echo "============================================================"
echo " PHASE 10 - Check ALB and target health"
echo "============================================================"

ALB_DNS="$(aws elbv2 describe-load-balancers \
    --names "$ALB_NAME" \
    --region "$REGION" \
    --query 'LoadBalancers[0].DNSName' \
    --output text)"

TARGET_GROUP_ARN="$(aws elbv2 describe-target-groups \
    --names "$TARGET_GROUP_NAME" \
    --region "$REGION" \
    --query 'TargetGroups[0].TargetGroupArn' \
    --output text)"

echo "Target group health:"
aws elbv2 describe-target-health \
    --target-group-arn "$TARGET_GROUP_ARN" \
    --region "$REGION" \
    --query 'TargetHealthDescriptions[].{
        Target:Target.Id,
        Port:Target.Port,
        State:TargetHealth.State,
        Reason:TargetHealth.Reason
    }' \
    --output table

echo
echo "============================================================"
echo " DEPLOYMENT FINISHED"
echo "============================================================"
echo
echo "Image: $IMAGE_URI"
echo "Application URL: http://${ALB_DNS}"
echo
echo "If the target is not healthy yet, inspect ECS events and"
echo "CloudWatch application logs before troubleshooting."
echo
