---
name: azure
description: Azure hosting and platform services for .NET/Angular apps — App Service, Container Apps, AKS, Azure Functions, Azure SQL, Key Vault, Storage, Service Bus, Application Insights, Managed Identity, and Azure DevOps. Use for deployment architecture or Azure-service selection questions.
user-invocable: true
---

# Azure Skill

## Hosting: which compute service

| Service | Best for | Notes |
|---|---|---|
| Azure App Service | Simple, single-container or code-deploy web apps/APIs | Easiest operational model; good default for most APIs |
| Azure Container Apps | Containerized apps needing scale-to-zero, revisions, Dapr/microservices patterns | Good default for a Modular Monolith or small set of services |
| Azure Kubernetes Service (AKS) | Complex multi-service systems needing fine-grained orchestration control | Only justified once you have enough services/operational maturity to need it — don't reach for AKS for a single API + SPA |
| Azure Functions | Event-driven, short-lived, bursty workloads (webhooks, queue processing, scheduled jobs) | Not a fit for a stateful, always-on API |

Default recommendation for this baseline: **Azure App Service** for a simple
API + static-hosted Angular SPA, **Azure Container Apps** once you have
multiple deployable modules/services.

## Data & storage

- **Azure SQL Database** — primary relational store (see
  `.claude/skills/database/SKILL.md`).
- **Azure Key Vault** — secrets, connection strings, certificates. Access via
  Managed Identity, not a Key Vault access key stored elsewhere (that just
  moves the secret problem).
- **Azure Blob Storage** — files/binary content; use SAS tokens with short
  expiry for client-direct upload/download rather than proxying large files
  through the API.
- **Azure Service Bus** — durable async messaging between modules/services
  (integration events, background processing).

## Identity & security

- **Managed Identity** for every Azure-to-Azure connection (App Service →
  Key Vault, App Service → Azure SQL, Function → Storage) instead of
  connection-string secrets, wherever the target service supports it.
- **Microsoft Entra ID** as the identity provider for user authentication in
  enterprise contexts.

## Observability

- **Application Insights** for distributed tracing, request/dependency
  telemetry, and exceptions — wire it in via
  `builder.Services.AddOpenTelemetry().UseAzureMonitor()` (OpenTelemetry is
  the current recommended integration path).
- **Azure Monitor** alerts on error rate, latency, and availability
  thresholds — don't rely on someone noticing a dashboard.
- Propagate the OpenTelemetry trace context end-to-end so a single user
  request can be followed across the Angular SPA → API → downstream services.

## Azure DevOps vs. GitHub Actions

Use GitHub Actions by default if the repo is on GitHub (see the DevOps
section of this repository's commands/CI templates); use Azure DevOps
Pipelines specifically when the organization already standardizes on Azure
Boards/Repos or has compliance tooling built around it. Don't run both for
the same pipeline redundantly.

## Deployment architecture checklist

- Managed Identity wired for every Azure resource-to-resource connection.
- Key Vault references resolved at startup, validated
  (`.ValidateOnStart()` on bound options).
- Health check endpoints wired to the hosting platform's probe configuration.
- Autoscale rules based on real metrics (CPU, queue depth, request rate),
  not a fixed guess at instance count.
