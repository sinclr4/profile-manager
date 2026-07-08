# Architecture Overview

## System Design

The NHS Profile Editor is a distributed application built on .NET Aspire, following a microservices-inspired architecture with clean separation of concerns.

```mermaid
graph TB
    User[NHS Staff User] --> Web[Blazor WASM Frontend]
    Web --> APIM[Azure APIM - Optional]
    APIM --> API[ASP.NET Core API]
    
    API --> Cosmos[(Azure Cosmos DB)]
    API --> ServiceBus[Azure Service Bus]
    API --> AppConfig[Azure App Configuration]
    API --> KeyVault[Azure Key Vault]
    
    Worker[Background Worker] --> Cosmos
    Worker --> ServiceBus
    
    Cosmos -->|Change Feed| Worker
    Worker -->|Events| ServiceBus
    
    ServiceBus -->|nhsukupdates| ADF[Azure Data Factory]
    ServiceBus -->|uecupdates| UEC[UEC Team]
    
    ADF --> AISearch[Azure AI Search]
    AISearch --> PublicWeb[NHS.UK Website]
    
    EntraID[Microsoft Entra External ID] --> API
    EntraID --> Web
```

---

## Application Components

### 1. ProfileEditor.Api (Backend)

**Technology:** ASP.NET Core 10 Minimal API

**Responsibilities:**
- Expose HTTP endpoints for profile CRUD operations
- Enforce authentication via JWT bearer tokens (Entra External ID)
- Resource-based authorization (per-organisation RBAC)
- Input validation with FluentValidation (future)
- Optimistic concurrency via Cosmos ETags
- Correlation ID propagation for distributed tracing

**Layered Architecture:**

```
Endpoints (Minimal API)
    ↓
Services (Business Logic)
    ↓
Repositories (Data Access)
    ↓
Cosmos DB
```

**Key Patterns:**
- **Repository Pattern** — Data access abstraction over Cosmos SDK
- **Service Layer** — Domain logic, feature flag evaluation, cross-cutting concerns
- **Dependency Injection** — All services registered in Program.cs
- **Options Pattern** — Configuration via IConfiguration
- **Problem Details (RFC 7807)** — Standardized error responses

---

### 2. ProfileEditor.Web (Frontend)

**Technology:** Blazor WebAssembly (Standalone)

**Responsibilities:**
- Render NHS.UK design system components
- Authenticate users via MSAL.js (Entra External ID)
- Consume API endpoints with HttpClient
- Client-side routing and state management
- Form validation (NHS.UK patterns)

**Key Libraries:**
- `Microsoft.Authentication.WebAssembly.Msal` — Authentication
- `System.Net.Http.Json` — API client
- Custom NHS.UK design system CSS (from `nhsuk-frontend`)

---

### 3. ProfileEditor.Worker (Background Worker)

**Technology:** .NET Worker Service

**Responsibilities:**
- **Change Feed Processor** — Listen to Cosmos DB changes, publish Service Bus messages
- **Notification Worker** — Daily scheduled emails for dentist verification
- **Cleanup Worker** — Remove expired temporary changes

**Scheduled Jobs:**

| Job | Trigger | Purpose |
|-----|---------|---------|
| Change Feed | Real-time | Publish `nhsukupdates` for search indexer |
| Notifications | 05:30 UTC daily | Send dentist "accepting patients" reminders |
| Cleanup | Daily | Remove expired temporary opening time changes |

**Event Publishing:**

```csharp
// Change feed → Service Bus
await serviceBusClient.CreateSender("nhsukupdates")
    .SendMessageAsync(new ServiceBusMessage(JsonSerializer.Serialize(new {
        OdsCode = "V1234",
        ChangeType = "ProfileUpdated",
        Timestamp = DateTime.UtcNow
    })));
```

---

### 4. ProfileEditor.Contracts (Shared Models)

**Purpose:** Shared data models and DTOs between API, Web, and Worker

**Structure:**
- `Models/` — Domain entities (OrganisationProfile, User, etc.)
- `Dtos/` — API request/response DTOs

**Key Design Decisions:**
- **Immutable Records** — All models use C# `record` types with `init` accessors
- **Nullable Reference Types** — Enabled project-wide (`<Nullable>enable</Nullable>`)
- **No Validation Attributes** — Validation logic in service layer (future: FluentValidation)

---

### 5. ProfileEditor.ServiceDefaults (Shared Configuration)

**Purpose:** Centralized OpenTelemetry, health checks, and resilience configuration

**What it provides:**
- OpenTelemetry tracing (AspNetCore, HttpClient, Runtime)
- OpenTelemetry metrics (AspNetCore, HttpClient)
- Structured logging with OpenTelemetry
- OTLP exporter for Aspire Dashboard
- Azure Monitor exporter for production
- Default health checks (`/health/ready`, `/health/live`)
- Standard HTTP resilience policies (retry, circuit breaker, timeout)

**Usage:**

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults(); // ✨ Magic happens here
```

---

### 6. ProfileEditor.AppHost (Aspire Orchestrator)

**Purpose:** Orchestrate all services and Azure resources

**What it does:**
- Define Aspire app model (`builder.AddProject<Projects.ProfileEditor_Api>()`)
- Inject connection strings into services (`WithReference(cosmosDb)`)
- Launch Aspire Dashboard for local development
- Generate deployment manifests for Azure Container Apps (future)

**Connection Management:**

```csharp
var cosmosDb = builder.AddConnectionString("cosmosdb");
var api = builder.AddProject<Projects.ProfileEditor_Api>("api")
    .WithReference(cosmosDb);
```

This injects the `cosmosdb` connection string into the API's configuration automatically.

---

## Data Architecture

### Cosmos DB Container Design

| Container | Partition Key | Indexed Properties | TTL |
|-----------|---------------|-------------------|-----|
| `organisations` | `/odsCode` | `organisationType.id`, `status`, `country` | None |
| `users` | `/userId` | `email`, `organisationAssignments[].odsCode` | None |
| `reference-data` | `/type` | `code`, `name` | None |
| `audit` | `/odsCode` | `timestamp`, `changedBy.userId` | None |
| `notifications` | `/odsCode` | `status`, `expiresAt` | 7 days |
| `leases` | `/id` | None | None |

### Document Design Principles

1. **Document-per-organisation** — All org data in a single document (1 RU read)
2. **Denormalization** — Service names duplicated in Published Services for fast reads
3. **GeoJSON** — Location stored as `{ type: "Point", coordinates: [lon, lat] }` for geo-queries
4. **ETags for OCC** — Optimistic concurrency with `If-Match` headers
5. **Change Feed** — Automatic audit trail without app code changes

---

## Authentication & Authorization

### Authentication Flow

```mermaid
sequenceDiagram
    User->>+Web: Click "Sign In"
    Web->>+Entra: Redirect to login
    Entra->>+User: Enter credentials
    User->>+Entra: Submit
    Entra->>+Web: Redirect with ID token + access token
    Web->>+API: GET /api/users/me (Bearer token)
    API->>+Entra: Validate JWT signature
    Entra->>+API: Token valid ✓
    API->>+Cosmos: Read user document
    Cosmos->>+API: User data
    API->>+Web: User profile + org assignments
```

### Claims Mapping

| Entra Claim | Purpose |
|-------------|---------|
| `oid` | User ID (primary key in `users` container) |
| `email` | User email address |
| `name` | Display name |
| `idp` | Identity provider (NHSMailADFS / local) |
| `extension_ODSCode` | Primary ODS code (custom attribute) |

### Authorization Patterns

**Resource-based authorization:**

```csharp
var result = await authz.AuthorizeAsync(user, odsCode, new OrgEditorRequirement());
if (!result.Succeeded) return Results.Forbid();
```

**Role hierarchy:**

```
Editor → CommentResponder → ProfileManager
                             ↓
                        ServiceDesk ← SuperUser
```

**Global roles:**

- `SuperUser` — All organisations, all permissions
- `ServiceDesk` — All organisations, user management
- `DataManager.Editor` — CRUD on reference data
- `DataManager.Viewer` — Read-only reference data

---

## Feature Flags

### Azure App Configuration Integration

Feature flags are stored in Azure App Configuration with custom **OrgType filters**.

**Example flag definition:**

```json
{
  "id": "ProfileEditor.EditPublishedServices",
  "enabled": true,
  "conditions": {
    "clientFilters": [
      {
        "name": "OrgType",
        "parameters": {
          "GPB": "ENG,WALES",
          "DEN": "ANY",
          "PHA.Community": "ENG",
          "PHA.DistanceSelling": "DISABLED"
        }
      }
    ]
  }
}
```

**Evaluation logic:**

```csharp
var enabled = await featureService.IsFeatureEnabledAsync(
    "EditPublishedServices", 
    orgType.Id, 
    orgType.SubType, 
    country);
```

---

## Event-Driven Architecture

### Change Feed → Service Bus Pipeline

```
Cosmos DB Change Feed
    ↓
Worker.ChangeFeedProcessor
    ↓
Service Bus Message
    ↓
Downstream Consumers:
    - Azure Data Factory (search indexing)
    - UEC team (pharmacy updates)
    - Internal dashboards
```

### Message Contracts

**nhsukupdates queue:**

```json
{
  "OdsCode": "V1234",
  "ChangeType": "ProfileUpdated",
  "Timestamp": "2026-07-07T10:30:00Z"
}
```

**uecupdates queue:**

```json
{
  "OdsCode": "V1234",
  "ChangeType": "PharmacyUpdated",
  "Services": [ "SRV001" ]
}
```

---

## Observability

### OpenTelemetry Integration

**Traces:**
- HTTP requests (inbound/outbound)
- Cosmos DB operations (via SDK instrumentation)
- Service Bus send/receive
- Custom spans for business operations

**Metrics:**
- Request rate, latency (p50, p90, p99)
- Error rate
- Cosmos RU consumption
- Service Bus queue depth

**Logs:**
- Structured JSON logs
- Correlation ID in every log entry
- Scoped logging per request

**Exporter targets:**
- **Development:** OTLP → Aspire Dashboard
- **Production:** OTLP → Azure Monitor

---

## Deployment

### Azure Container Apps Target

| Component | Service | Scaling |
|-----------|---------|---------|
| API | Azure Container Apps | HTTP autoscale (10-100 replicas) |
| Web | Azure Static Web Apps | Global CDN |
| Worker | Azure Container Apps | KEDA (Service Bus queue depth) |
| Cosmos DB | Azure Cosmos DB | Autoscale RU/s |

### Deployment Flow

```bash
azd init               # Initialize Aspire project
azd provision          # Create Azure resources (Bicep)
azd deploy             # Deploy containers
```

**Generated resources:**
- Resource Group
- Cosmos DB account + containers
- Service Bus namespace + queues
- App Configuration store
- Key Vault
- Container Apps environment
- Container Apps (API, Worker)
- Static Web App (Web)
- Application Insights

---

## Performance Targets

| Metric | Target |
|--------|--------|
| API p50 latency | < 100ms |
| API p99 latency | < 500ms |
| Cosmos point-read | < 10ms |
| Cosmos query (filtered) | < 50ms |
| Change feed lag | < 5 seconds |
| Notification delivery | < 1 minute |

---

## Security Considerations

1. **No secrets in code** — All secrets in Azure Key Vault
2. **Managed Identity** — App uses Azure Managed Identity to access Cosmos, Service Bus, Key Vault
3. **TLS everywhere** — All HTTP traffic over HTTPS
4. **Input validation** — All request DTOs validated (future: FluentValidation)
5. **Rate limiting** — ASP.NET Core rate limiting middleware (future)
6. **CORS** — Configured per environment (strict in production)
7. **Audit trail** — Immutable change feed records every mutation

---

## Future Enhancements

- [ ] FluentValidation for request DTOs
- [ ] Rate limiting (per-user, per-IP)
- [ ] Blazor Server option for low-bandwidth users
- [ ] GraphQL API (Hot Chocolate)
- [ ] Redis cache for reference data
- [ ] Azure Front Door for global load balancing
- [ ] Playwright E2E tests
- [ ] Performance budgets (Lighthouse CI)

---

**Maintained by the NHS.UK Platform Engineering team**
