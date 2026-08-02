pipeline {
    agent any

    environment {
        // ---------- Docker Image ----------
        IMAGE_NAME = "yogesh177/team-collab-notification-service"
        IMAGE_TAG  = "${BUILD_NUMBER}"

        // ---------- Dev Server ----------
        DEV_SERVER = "8.231.96.214"
        DEV_USER   = "yogeshbhatt"

        // ---------- Container ----------
        APP_NAME = "notification-service-dev"
        NETWORK  = "dev-net"

        // ---------- RabbitMQ ----------
        RABBITMQ_HOST = "rabbitmq-dev"
        RABBITMQ_USER = "guest"

        // ---------- Email ----------
        EMAIL_HOST = "smtp.gmail.com"
        EMAIL_USER = "laki950090@gmail.com"
        EMAIL_FROM = "laki......@gmail.com"
    }

    stages {

        stage('Checkout') {
            steps {
                checkout scm
            }
        }


        stage('Build Image') {
            steps {
                dir('NotificationService') {
                    sh """
                    docker build \
                      -t ${IMAGE_NAME}:${IMAGE_TAG} \
                      -t ${IMAGE_NAME}:develop-latest .
                    """
                }
            }
        }


        stage('Docker Login') {
            steps {
                withCredentials([
                    usernamePassword(
                        credentialsId: 'dockerhub-creds',
                        usernameVariable: 'DOCKER_USER',
                        passwordVariable: 'DOCKER_PASS'
                    )
                ]) {
                    sh '''
                    echo "$DOCKER_PASS" |
                    docker login \
                    -u "$DOCKER_USER" \
                    --password-stdin
                    '''
                }
            }
        }


        stage('Push Image') {
            steps {
                sh """
                docker push ${IMAGE_NAME}:${IMAGE_TAG}
                docker push ${IMAGE_NAME}:develop-latest
                """
            }
        }


        stage('Deploy To Dev') {
            steps {

                withCredentials([

                    string(
                        credentialsId: 'rabbitmq-dev-password',
                        variable: 'RABBITMQ_PASS'
                    ),

                    string(
                        credentialsId: 'smtp-password',
                        variable: 'EMAIL_PASS'
                    )

                ]) {

                    sshagent(['deploy-server-key']) {

                        sh """
                        ssh -o StrictHostKeyChecking=no \
                        ${DEV_USER}@${DEV_SERVER} '

                            docker network create ${NETWORK} || true

                            docker pull ${IMAGE_NAME}:develop-latest

                            docker stop ${APP_NAME} || true
                            docker rm ${APP_NAME} || true

                            docker run -d \
                              --name ${APP_NAME} \
                              --network ${NETWORK} \
                              --restart unless-stopped \
                              -e RabbitMQ__Host="${RABBITMQ_HOST}" \
                              -e RabbitMQ__Username="${RABBITMQ_USER}" \
                              -e RabbitMQ__Password="${RABBITMQ_PASS}" \
                              -e Email__Host="${EMAIL_HOST}" \
                              -e Email__Username="${EMAIL_USER}" \
                              -e Email__Password="${EMAIL_PASS}" \
                              -e Email__From="${EMAIL_FROM}" \
                              ${IMAGE_NAME}:develop-latest
                        '
                        """

                    }
                }
            }
        }
    }


    post {

        always {
            sh 'docker logout || true'
        }

        success {
            echo "notification-service ${BUILD_NUMBER} deployed to DEV."
        }

        failure {
            echo "notification-service ${BUILD_NUMBER} FAILED."
        }
    }
}