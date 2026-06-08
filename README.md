# Advanced Full-Stack Flash Sale Platform ⚡

An enterprise-grade, event-driven distributed system designed to handle high-concurrency traffic spikes (e.g., flash sneaker drops). This project showcases an advanced microservices architecture built with .NET, React with TypeScript, Tailwind CSS, RabbitMQ via MassTransit, and Docker Orchestration, fully developed using Test-Driven Development (TDD).

---

## 🏗️ System Architecture

The application is built as a decoupled distributed system using a monorepository layout:

* **Frontend:** A responsive Single Page Application (SPA) built using React, TypeScript, and Tailwind CSS, featuring mobile-first responsive utility grids.
* **Catalog Service (.NET):** A high-performance microservice responsible for managing product availability and inventory metrics.
* **Ordering Service (.NET):** A transactional microservice that receives checkout requests and broadcasts state changes to the system.
* **Message Broker (RabbitMQ + MassTransit):** The asynchronous backbone that connects the microservices together using an Event-Driven model to guarantee eventual consistency and fault tolerance.

---

## 🛠️ Technical Highlights & Design Patterns

### 1. Event-Driven Architecture (Asynchronous Coupling)
To maintain peak system availability during high traffic, microservices never make direct, synchronous HTTP calls to each other. When an order is placed, the **Ordering Service** publishes a `ProductOrderedEvent` to **RabbitMQ**. The **Catalog Service** consumes this background message independently to decrease stock, ensuring zero lost orders even if services temporarily lose connectivity.

### 2. Test-Driven Development (TDD)
Core business logic and integration hooks were developed strictly using the **Red-Green-Refactor** pattern. Isolation was maintained by writing automated test suites using **xUnit**, **Moq** for repository abstractions, and the native **MassTransit TestHarness** to simulate virtual message broker pipelines.

### 3. Responsive UI with Tailwind CSS & TypeScript
The interface scales dynamically across mobile, tablet, and desktop viewports using Tailwind's mobile-first breakpoints (`sm:`, `md:`, `lg:`). Strict TypeScript interfaces ensure compiler-level data contract safety across the network bridge.

---

## 📦 Monorepository Structure

```text
flash-sale-platform/
├── apps/
│   └── frontend/              # React, TypeScript, Tailwind SPA
├── services/
│   ├── Contracts/             # Shared Event Models (Class Library)
│   ├── Catalog.Api/           # Inventory Service (API & Dockerfile)
│   ├── Catalog.Tests/         # xUnit Core & Consumer TDD Suites
│   ├── Ordering.Api/          # Orders Service (API & Dockerfile)
│   └── Ordering.Tests/        # xUnit Order Logic Test Suites
└── docker-compose.yml         # Local Infrastructure Conductor
```
## Prerequisites
- Docker Desktop
- Node.js & npm
- .NET 8 / 9

## Running the project
1. Boot the Microservices Cluster
- docker compose up --build
2. Boot the front-end
- cd apps/frontend
- npm install
- npm run dev
3. Verification and Observability
- dotnet test