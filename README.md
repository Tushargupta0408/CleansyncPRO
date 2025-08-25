# CleanSync Pro - Enterprise Cleaning Service Management Platform

<div align="center">

![CleanSync Pro Logo](https://img.shields.io/badge/CleanSync-Pro-667eea?style=for-the-badge&logo=sparkles&logoColor=white)
![Build Status](https://img.shields.io/badge/build-passing-success?style=for-the-badge)
![Coverage](https://img.shields.io/badge/coverage-85%25-green?style=for-the-badge)
![License](https://img.shields.io/badge/license-MIT-blue?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

**A comprehensive, microservices-based platform for managing cleaning service operations at enterprise scale**

[🚀 Quick Start](#-quick-start) • [📚 Documentation](#-documentation) • [🏗️ Architecture](#️-architecture) • [🤝 Contributing](#-contributing)

</div>

---

## 📋 Table of Contents

- [🌟 Overview](#-overview)
- [✨ Features](#-features)
- [🏗️ Architecture](#-architecture)
- [🛠 Technology Stack](#-technology-stack)
- [🚀 Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Quick Start](#quick-start)
- [📁 Project Structure](#-project-structure)
- [🔧 Services](#-services)
- [💻 Development](#-development)
  - [Local Development](#local-development)
  - [Testing](#testing)
  - [Code Standards](#code-standards)
- [🚢 Deployment](#-deployment)
- [📖 API Documentation](#-api-documentation)
- [🤝 Contributing](#-contributing)
- [🔐 Security](#-security)
- [📄 License](#-license)
- [📬 Support](#-support)

---

## 🌟 Overview

CleanSync Pro is an enterprise-grade cleaning service management platform built with microservices architecture. It provides comprehensive solutions for managing workers, bookings, payments, and analytics in the cleaning service industry.

### 🎯 Key Benefits

- Scalable microservices-based architecture
- Real-time operations tracking
- Intelligent worker scheduling
- Integrated Stripe payments
- Data-driven insights and dashboards
- Enterprise-grade security

---

## ✨ Features

### 🔐 Identity & Access Management
- MFA, RBAC, JWT, OAuth 2.0
- Audit logging

### 👷 Worker Management
- Onboarding, verification, skill tracking
- Scheduling and performance analytics

### 📅 Intelligent Booking Engine
- Real-time slot availability, auto-assignment
- Dynamic pricing and route optimization

### 💳 Payment & Subscription
- Stripe, subscriptions, invoicing, refunds
- Financial reporting

### 📊 Analytics & Reporting
- Real-time dashboards and predictive analytics

---

## 🏗️ Architecture

### System Overview

Client Apps (Web/React, Mobile/RN) ──► API Gateway (Ocelot) ──► Microservices
│
┌─────────────┬─────────────┬─────────────┬──────────────┬──────────────┐
│ Identity │ Worker │ Booking │ Payment │ Analytics │
│ Service │ Service │ Service │ Service │ Service │
└─────────────┴─────────────┴─────────────┴──────────────┴──────────────┘
│
Message Bus (RabbitMQ)
│
┌────────────┬──────────────┬──────────────┬──────────────┐
│ SQL Server │ Redis Cache │ Azure Blob │ Monitoring │
│ Databases │ │ Storage │ & Logging │
└────────────┴──────────────┴──────────────┴──────────────┘


### Design Principles

- Microservices & DDD
- CQRS and event-driven communication
- API Gateway pattern

---

## 🛠 Technology Stack

### Backend
- ASP.NET Core 6, C# 10
- REST APIs with Swagger
- Entity Framework Core

### Infrastructure
- SQL Server, Redis, RabbitMQ
- Azure Blob Storage

### DevOps
- Docker, Kubernetes, GitLab CI/CD
- Application Insights, Serilog

### Testing
- xUnit, TestContainers, Selenium, JMeter

---

## 🚀 Getting Started

### Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/downloads)
- SQL Server, Redis, RabbitMQ (via Docker or native)

### Installation

```bash
# Clone the repository
git clone https://gitlab.com/your-org/cleansync-pro.git
cd cleansync-pro

# Set up infrastructure
docker-compose -f docker-compose.infrastructure.yml up -d

# Set environment variables
cp .env.example .env
# Edit .env as needed

# Run migrations
./scripts/run-migrations.sh

# Build and start services
docker-compose up -d

### Quick Start
./scripts/quick-start.sh
# Access:
# API Gateway: http://localhost:5000
# Web App: http://localhost:3000
# Swagger UI: http://localhost:5000/swagger

###📁 Project Structure

CleanSyncPro/
├── .gitlab/              # GitLab CI/CD configs
│   └── ci/
├── docs/                 # Documentation
│   ├── api/
│   ├── architecture/
│   └── guides/
├── scripts/              # Utility scripts
│   ├── build.sh
│   ├── test.sh
│   └── deploy.sh
├── src/
│   ├── ApiGateway/
│   ├── BuildingBlocks/
│   │   ├── EventBus/
│   │   ├── Common/
│   │   └── Logging/
│   ├── Services/
│   │   ├── Identity/
│   │   ├── Worker/
│   │   ├── Booking/
│   │   ├── Payment/
│   │   └── Analytics/
│   └── Web/
│       ├── AdminPortal/
│       └── CustomerApp/
├── tests/
│   ├── UnitTests/
│   ├── IntegrationTests/
│   └── E2ETests/
├── deploy/
│   ├── docker/
│   ├── kubernetes/
│   └── terraform/
├── .env.example
├── .gitignore
├── .gitlab-ci.yml
├── docker-compose.yml
├── docker-compose.prod.yml
└── README.md
🔧 Services
Identity Service
Handles authentication and user management.

Key Features

Registration/Login

JWT tokens & MFA

RBAC

Endpoints

POST /api/v1/identity/register

POST /api/v1/identity/login

GET /api/v1/identity/user/{id}

Worker Service
Manages worker profiles, skills, and availability.

Key Features

Onboarding, documents, skills

Scheduling, tracking

Endpoints

POST /api/v1/workers

GET /api/v1/workers/{id}

PUT /api/v1/workers/{id}/availability

Booking Service
Handles service bookings and dynamic scheduling.

Key Features

Smart booking engine

Real-time updates

Endpoints

POST /api/v1/bookings

GET /api/v1/bookings/{id}

GET /api/v1/bookings/available-slots

Payment Service
Integrates Stripe for payments and invoicing.

Key Features

Subscriptions & refunds

Invoicing and reporting

Endpoints

POST /api/v1/payments

POST /api/v1/refunds

Analytics Service
Delivers dashboards and custom reports.

Key Features

Real-time BI tools

Predictive analytics

Endpoints

GET /api/v1/analytics/dashboard

POST /api/v1/analytics/reports

💻 Development
Local Development
bash
Copy
Edit
# Restore dependencies
dotnet restore

# Run a service (example: Identity)
cd src/Services/Identity/CleanSync.Identity.API
dotnet run

# Hot reload
dotnet watch run
Testing
bash
Copy
Edit
# Run all tests
dotnet test

# Unit tests only
dotnet test --filter Category=Unit

# Integration tests
dotnet test --filter Category=Integration

# With coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
Code Standards
Microsoft C# conventions

Tools: Roslyn analyzers, StyleCop, Husky.NET