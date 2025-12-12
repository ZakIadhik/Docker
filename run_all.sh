#!/bin/bash

# Простой скрипт для запуска всего приложения для ДЗ

# ВАЖНО: запускать этот скрипт нужно из корня проекта (где он лежит)

# 1. Создаём сеть
docker network create app-network

# 2. Запускаем Postgres с init.sql
docker run -d --name postgres-container --network app-network \
  -e POSTGRES_DB=mydb \
  -e POSTGRES_USER=myuser \
  -e POSTGRES_PASSWORD=mypassword \
  -v "./db/init.sql:/docker-entrypoint-initdb.d/init.sql" \
  -p 5432:5432 postgres:16

# 3. Собираем и запускаем Web API
cd ./webapi
docker build -t webapi-image -f dockerfile .

docker run -d --name webapi-container --network app-network -p 5000:8080 \
  -e "ASPNETCORE_ENVIRONMENT=Development" \
  -e "ConnectionStrings__DefaultConnection=Host=postgres-container;Port=5432;Database=mydb;Username=myuser;Password=mypassword" \
  webapi-image

# 4. Собираем и запускаем MVC
cd ../mvc
docker build -t mvc-image -f dockerfile .

docker run -d --name mvc-container --network app-network -p 8080:80 mvc-image

# 5. Информация
echo "Запущены контейнеры: postgres-container, webapi-container, mvc-container."
