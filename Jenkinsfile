
pipeline {
    agent any

    triggers {
        githubPush()
    }

    options {
        timestamps()
        disableConcurrentBuilds()
        timeout(time: 60, unit: 'MINUTES')
        buildDiscarder(logRotator(
            numToKeepStr: '30',
            artifactNumToKeepStr: '10'
        ))
    }

    environment {
        AWS_REGION       = 'eu-north-1'
        AWS_ACCOUNT_ID   = '517849713996'
        ECR_REGISTRY     = '517849713996.dkr.ecr.eu-north-1.amazonaws.com'
        ECR_REPOSITORY   = 'travel-booking/staging'

        ECS_CLUSTER      = 'travel-booking-staging-cluster'
        ECS_SERVICE      = 'travel-booking-staging-service'
        ECS_CONTAINER    = 'travel-booking'

        APP_SOLUTION     = 'Travel-booking-site_MVC.sln'
        DOTNET_SDK_IMAGE = 'mcr.microsoft.com/dotnet/sdk:10.0'

        // Set this to your real staging URL to enable HTTP verification.
        STAGING_HEALTH_URL = 'https://bookingdotcomasp.duckdns.org/health/live'
    }

    stages {

        stage('Verify Jenkins Environment') {
            steps {
                sh '''
                    set -eu

                    echo "Checking required tools..."
                    git --version
                    docker --version
                    aws --version
                    curl --version
                    jq --version
                    trivy --version

                    echo "Checking AWS identity..."
                    ACTUAL_ACCOUNT=$(aws sts get-caller-identity \
                        --region "$AWS_REGION" \
                        --query Account \
                        --output text)

                    if [ "$ACTUAL_ACCOUNT" != "$AWS_ACCOUNT_ID" ]; then
                        echo "Incorrect AWS account: $ACTUAL_ACCOUNT"
                        exit 1
                    fi

                    aws sts get-caller-identity \
                        --region "$AWS_REGION" \
                        --query '{Account:Account,Arn:Arn}' \
                        --output table

                    echo "Environment verification passed."
                '''
            }
        }

        stage('Build and Test .NET') {
            steps {
                sh '''
                    set -eu

                    echo "Preparing NuGet cache..."
                    mkdir -p "$HOME/.nuget/packages" TestResults

                    echo "Building .NET solution..."

                    docker run --rm \
                        --user "$(id -u):$(id -g)" \
                        --env HOME=/tmp \
                        --env NUGET_PACKAGES=/nuget/packages \
                        --volume "$WORKSPACE:/src" \
                        --volume "$HOME/.nuget/packages:/nuget/packages" \
                        --workdir /src \
                        "$DOTNET_SDK_IMAGE" \
                        dotnet build "$APP_SOLUTION" \
                            --configuration Release

                    echo "Searching for test projects..."

                    TEST_PROJECTS=$(find . -type f \
                        \\( -name '*Tests.csproj' -o -name '*Test.csproj' \\) \
                        ! -path '*/bin/*' \
                        ! -path '*/obj/*' \
                        -print)

                    if [ -n "$TEST_PROJECTS" ]; then
                        printf '%s\\n' "$TEST_PROJECTS" |
                        while IFS= read -r project; do
                            test_name=$(basename "$project" .csproj)

                            echo "Running tests: $project"

                            docker run --rm \
                                --user "$(id -u):$(id -g)" \
                                --env HOME=/tmp \
                                --env NUGET_PACKAGES=/nuget/packages \
                                --volume "$WORKSPACE:/src" \
                                --volume "$HOME/.nuget/packages:/nuget/packages" \
                                --workdir /src \
                                "$DOTNET_SDK_IMAGE" \
                                dotnet test "$project" \
                                    --configuration Release \
                                    --logger "trx;LogFileName=${test_name}.trx" \
                                    --results-directory TestResults
                        done
                    else
                        echo "WARNING: No test projects found."
                        echo "Solution build passed; automated tests are not configured yet."
                    fi
                    find . -type d \\( -name bin -o -name obj \\) -prune -exec rm -rf {} +
                    echo ".NET build and available tests completed."
                '''
            }
        }

        stage('Build Docker Image') {
            steps {
                script {
                    def gitSha = sh(
                        script: 'git rev-parse --short=12 HEAD',
                        returnStdout: true
                    ).trim()

                    env.GIT_SHA = gitSha
                    env.IMAGE_TAG = "${env.BUILD_NUMBER}-${gitSha}"
                    env.IMAGE_URI =
                        "${env.ECR_REGISTRY}/${env.ECR_REPOSITORY}:${env.IMAGE_TAG}"

                    env.SMOKE_CONTAINER =
                        "travel-booking-smoke-${env.BUILD_NUMBER}"
                }

                sh '''
                    set -eu

                    echo "Building: $IMAGE_URI"

                    docker build \
                        --pull \
                        --progress=plain \
                        --label "org.opencontainers.image.source=https://github.com/YoussefAbuHelw/Travel-booking-site" \
                        --label "org.opencontainers.image.revision=$(git rev-parse HEAD)" \
                        --label "org.opencontainers.image.created=$(date -u +%Y-%m-%dT%H:%M:%SZ)" \
                        --label "org.opencontainers.image.version=$IMAGE_TAG" \
                        --tag "$IMAGE_URI" \
                        .

                    echo "Docker image built successfully."
                '''
            }
        }

        stage('Smoke Test Container') {
            steps {
                sh '''
                    set -eu

                    echo "Starting smoke-test container..."

                    docker run \
                        --detach \
                        --name "$SMOKE_CONTAINER" \
                        --env ASPNETCORE_ENVIRONMENT=Staging \
                        --env Authentication__Google__ClientId=ci-smoke-client \
                        --env Authentication__Google__ClientSecret=ci-smoke-secret \
                        --publish 127.0.0.1::8080 \
                        "$IMAGE_URI" >/dev/null

                    HOST_PORT=$(docker port "$SMOKE_CONTAINER" 8080/tcp |
                        sed 's/.*://')

                    if [ -z "$HOST_PORT" ]; then
                        echo "Could not obtain container host port."
                        docker logs "$SMOKE_CONTAINER"
                        exit 1
                    fi

                    ATTEMPT=0

                    while [ "$ATTEMPT" -lt 30 ]; do
                        STATUS=$(curl \
                            --silent \
                            --output /dev/null \
                            --max-time 3 \
                            --write-out '%{http_code}' \
                            "http://127.0.0.1:$HOST_PORT/health/live" || true)

                        if [ "$STATUS" = "200" ]; then
                            echo "Smoke test passed."
                            exit 0
                        fi

                        RUNNING=$(docker inspect \
                            --format '{{.State.Running}}' \
                            "$SMOKE_CONTAINER" 2>/dev/null || echo false)

                        if [ "$RUNNING" != "true" ]; then
                            echo "Container stopped unexpectedly."
                            docker logs "$SMOKE_CONTAINER"
                            exit 1
                        fi

                        ATTEMPT=$((ATTEMPT + 1))
                        sleep 2
                    done

                    echo "Smoke test timed out."
                    docker logs "$SMOKE_CONTAINER"
                    exit 1
                '''
            }
        }

        stage('Scan Docker Image') {
            steps {
                sh '''
                    set -eu

                    echo "Scanning image for HIGH and CRITICAL vulnerabilities..."

                    trivy image \
                        --scanners vuln \
                        --ignore-unfixed \
                        --severity HIGH,CRITICAL \
                        --format json \
                        --output trivy-report.json \
                        "$IMAGE_URI"

                    HIGH_CRITICAL_COUNT=$(jq \
                        '[.Results[]?.Vulnerabilities[]? |
                          select(.Severity == "HIGH" or .Severity == "CRITICAL")] |
                         length' \
                        trivy-report.json)

                    echo "HIGH/CRITICAL vulnerabilities: $HIGH_CRITICAL_COUNT"

                    if [ "$HIGH_CRITICAL_COUNT" -gt 0 ]; then
                        echo "Security gate failed. Image will not be pushed."
                        exit 1
                    fi

                    echo "Image security scan passed."
                '''
            }
        }

        stage('Login to Amazon ECR') {
            steps {
                sh '''
                    set -eu

                    aws ecr get-login-password \
                        --region "$AWS_REGION" |
                    docker login \
                        --username AWS \
                        --password-stdin "$ECR_REGISTRY"
                '''
            }
        }

        stage('Push Image to ECR') {
            steps {
                sh '''
                    set -eu

                    docker push "$IMAGE_URI"

                    echo "Image pushed: $IMAGE_URI"
                '''
            }
        }

        stage('Verify Image in ECR') {
            steps {
                script {
                    env.IMAGE_DIGEST = sh(
                        script: '''
                            aws ecr describe-images \
                                --region "$AWS_REGION" \
                                --repository-name "$ECR_REPOSITORY" \
                                --image-ids imageTag="$IMAGE_TAG" \
                                --query 'imageDetails[0].imageDigest' \
                                --output text
                        ''',
                        returnStdout: true
                    ).trim()

                    if (!env.IMAGE_DIGEST ||
                        env.IMAGE_DIGEST == 'None') {
                        error("ECR image digest verification failed.")
                    }

                    env.DEPLOY_IMAGE_URI =
                        "${env.ECR_REGISTRY}/${env.ECR_REPOSITORY}@${env.IMAGE_DIGEST}"

                    echo "Verified immutable image: ${env.DEPLOY_IMAGE_URI}"
                }
            }
        }

        stage('Approve Staging Deployment') {
            steps {
                timeout(time: 15, unit: 'MINUTES') {
                    input(
                        message: """Deploy this image to STAGING?

                    Image: ${env.DEPLOY_IMAGE_URI}
                    Commit: ${env.GIT_SHA}""",
                        ok: 'Deploy to Staging'
                    )
                }
            }
        }

        stage('Deploy to Amazon ECS') {
            steps {
                sh '''
                    set -eu

                    echo "Reading current ECS service..."

                    CURRENT_TASK_DEFINITION=$(aws ecs describe-services \
                        --region "$AWS_REGION" \
                        --cluster "$ECS_CLUSTER" \
                        --services "$ECS_SERVICE" \
                        --query 'services[0].taskDefinition' \
                        --output text)

                    if [ -z "$CURRENT_TASK_DEFINITION" ] ||
                       [ "$CURRENT_TASK_DEFINITION" = "None" ]; then
                        echo "ECS service or task definition not found."
                        exit 1
                    fi

                    echo "Current task definition: $CURRENT_TASK_DEFINITION"

                    echo "Preparing updated task definition..."

                    aws ecs describe-task-definition \
                        --region "$AWS_REGION" \
                        --task-definition "$CURRENT_TASK_DEFINITION" \
                        --query 'taskDefinition' \
                        --output json |
                    jq --arg IMAGE "$DEPLOY_IMAGE_URI" \
                       --arg CONTAINER "$ECS_CONTAINER" '
                        if ([.containerDefinitions[] |
                             select(.name == $CONTAINER)] | length) != 1
                        then error("Expected exactly one matching container")
                        else
                            .containerDefinitions |=
                            map(
                                if .name == $CONTAINER
                                then .image = $IMAGE
                                else .
                                end
                            )
                        end
                        | del(
                            .taskDefinitionArn,
                            .revision,
                            .status,
                            .requiresAttributes,
                            .compatibilities,
                            .registeredAt,
                            .registeredBy,
                            .deregisteredAt
                        )
                    ' > task-definition.json

                    jq -e '.containerDefinitions | length > 0' \
                        task-definition.json >/dev/null

                    echo "Registering new ECS task definition..."

                    NEW_TASK_DEFINITION=$(aws ecs register-task-definition \
                        --region "$AWS_REGION" \
                        --cli-input-json file://task-definition.json \
                        --query 'taskDefinition.taskDefinitionArn' \
                        --output text)

                    if [ -z "$NEW_TASK_DEFINITION" ] ||
                       [ "$NEW_TASK_DEFINITION" = "None" ]; then
                        echo "Task definition registration failed."
                        exit 1
                    fi

                    echo "New task definition: $NEW_TASK_DEFINITION"

                    echo "Updating ECS service..."

                    aws ecs update-service \
                        --region "$AWS_REGION" \
                        --cluster "$ECS_CLUSTER" \
                        --service "$ECS_SERVICE" \
                        --task-definition "$NEW_TASK_DEFINITION" \
                        --output json >/dev/null

                    echo "Waiting for ECS service stability..."

                    aws ecs wait services-stable \
                        --region "$AWS_REGION" \
                        --cluster "$ECS_CLUSTER" \
                        --services "$ECS_SERVICE"

                    echo "Checking deployed service..."

                    SERVICE_JSON=$(aws ecs describe-services \
                        --region "$AWS_REGION" \
                        --cluster "$ECS_CLUSTER" \
                        --services "$ECS_SERVICE" \
                        --output json)

                    DEPLOYED_TASK_DEFINITION=$(printf '%s' "$SERVICE_JSON" |
                        jq -r '.services[0].taskDefinition')

                    RUNNING_COUNT=$(printf '%s' "$SERVICE_JSON" |
                        jq -r '.services[0].runningCount')

                    DESIRED_COUNT=$(printf '%s' "$SERVICE_JSON" |
                        jq -r '.services[0].desiredCount')

                    ROLLOUT_STATE=$(printf '%s' "$SERVICE_JSON" |
                        jq -r '[.services[0].deployments[] |
                            select(.status == "PRIMARY")][0].rolloutState // "UNKNOWN"')

                    if [ "$DEPLOYED_TASK_DEFINITION" != "$NEW_TASK_DEFINITION" ]; then
                        echo "Deployment did not retain the requested task definition."
                        echo "Expected: $NEW_TASK_DEFINITION"
                        echo "Actual: $DEPLOYED_TASK_DEFINITION"
                        exit 1
                    fi

                    if [ "$ROLLOUT_STATE" != "COMPLETED" ]; then
                        echo "ECS rollout state: $ROLLOUT_STATE"
                        exit 1
                    fi

                    if [ "$DESIRED_COUNT" -le 0 ] ||
                       [ "$RUNNING_COUNT" -lt "$DESIRED_COUNT" ]; then
                        echo "ECS tasks are not all running."
                        echo "Running: $RUNNING_COUNT / Desired: $DESIRED_COUNT"
                        exit 1
                    fi

                    DEPLOYED_IMAGE=$(aws ecs describe-task-definition \
                        --region "$AWS_REGION" \
                        --task-definition "$DEPLOYED_TASK_DEFINITION" \
                        --output json |
                        jq -r --arg CONTAINER "$ECS_CONTAINER" \
                        '.taskDefinition.containerDefinitions[] |
                         select(.name == $CONTAINER) | .image')

                    if [ "$DEPLOYED_IMAGE" != "$DEPLOY_IMAGE_URI" ]; then
                        echo "Deployed image does not match the approved image."
                        echo "Expected: $DEPLOY_IMAGE_URI"
                        echo "Actual: $DEPLOYED_IMAGE"
                        exit 1
                    fi

                    echo "ECS deployment verified successfully."
                    echo "Task definition: $DEPLOYED_TASK_DEFINITION"
                    echo "Image: $DEPLOYED_IMAGE"

                    if [ -n "${STAGING_HEALTH_URL:-}" ]; then
                        echo "Running external health check..."

                        ATTEMPT=0
                        HEALTH_OK=false

                        while [ "$ATTEMPT" -lt 12 ]; do
                            if curl --fail --silent --show-error \
                                --max-time 10 "$STAGING_HEALTH_URL" >/dev/null; then
                                HEALTH_OK=true
                                break
                            fi

                            ATTEMPT=$((ATTEMPT + 1))
                            sleep 5
                        done

                        if [ "$HEALTH_OK" != "true" ]; then
                            echo "External staging health check failed."
                            exit 1
                        fi

                        echo "External staging health check passed."
                    else
                        echo "External HTTP check skipped: STAGING_HEALTH_URL is empty."
                    fi
                '''
            }
        }
    }

    post {
        always {
            archiveArtifacts(
                artifacts: 'trivy-report.json,TestResults/**/*.trx',
                allowEmptyArchive: true,
                fingerprint: true
            )

            sh '''
                set +e

                if [ -n "${SMOKE_CONTAINER:-}" ]; then
                    docker rm --force "$SMOKE_CONTAINER" >/dev/null 2>&1
                fi

                if [ -n "${IMAGE_URI:-}" ]; then
                    docker image rm --force "$IMAGE_URI" >/dev/null 2>&1
                fi

                docker logout "$ECR_REGISTRY" >/dev/null 2>&1

                rm -f task-definition.json
            '''
        }

        success {
            echo """
            PIPELINE SUCCESS
            Image: ${env.DEPLOY_IMAGE_URI}
            Digest: ${env.IMAGE_DIGEST}
            Build: ${env.BUILD_URL}
            """
        }

        failure {
            echo """
            PIPELINE FAILED
            Review the failed stage and archived reports.
            Build: ${env.BUILD_URL}
            """
        }

        aborted {
            echo "Pipeline was aborted or deployment approval timed out."
        }
    }
}
