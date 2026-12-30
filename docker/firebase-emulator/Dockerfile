FROM node:20-alpine

RUN apk add --no-cache openjdk21-jre-headless bash curl \
    && npm install -g firebase-tools@13 \
    && npm cache clean --force

ENV CI=true \
    FIREBASE_CLI_EXPERIMENTS=""

WORKDIR /firebase

EXPOSE 9199 4000
