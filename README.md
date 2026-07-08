# NHS Profile Editor — .NET Aspire Application

A modern, cloud-native Profile Editor for NHS.UK built with .NET Aspire, Azure Cosmos DB, and Microsoft Entra External ID.

## 🏗️ Architecture

This is a distributed application built with .NET Aspire consisting of:

- **ProfileEditor.Api** — ASP.NET Core Minimal API backend
- **ProfileEditor.Web** — Blazor WebAssembly frontend
- **ProfileEditor.Worker** — Background worker for change feed processing and notifications
- **ProfileEditor.Contracts** — Shared data models and DTOs
- **ProfileEditor.ServiceDefaults** — Shared OpenTelemetry and resilience configuration
- **ProfileEditor.AppHost** — Aspire orchestrator

### Key Features

✅ **Organisation Profile Management** — Edit opening times, contacts, services, and facilities  
✅ **Role-Based Access Control** — Fine-grained permissions with 7 role types  
✅ **Feature Flags** — Per-organisation-type capability gating  
✅ **Cosmos DB Change Feed** — Automatic audit trail and event publishing  
✅ **OpenTelemetry** — Distributed tracing, metrics, and logging  
✅ **Microsoft Entra External ID** — Secure authentication with JWT bearer tokens  
✅ **Azure Service Bus** — Event-driven architecture for downstream consumers  

---

## 🚀 Getting Started

### Prerequisites

- **.NET 10 SDK** — [Download](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Azure Subscription** — For Cosmos DB, Service Bus, App Configuration, Key Vault
- **Docker Desktop** — For local Cosmos DB emulator (optional)
- **Visual Studio 2025** or **VS Code** with C# Dev Kit

### Local Development

1. **Clone the repository**
   ```bash
   git clone https://github.com/nhs-uk/profile-editor.git
   cd profile-editor
   ```

2. **Set up Azure resources** (or use emulators for local dev)
   
   **Option A: Use Cosmos DB Emulator (local)**
   ```bash
   docker run -p 8081:8081 -p 10251:10251 mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:latest
   ```

   **Option B: Use Azure resources**
   - Create Cosmos DB account (NoSQL API)
   - Create Service Bus namespace
   - Create App Configuration store
   - Create Key Vault

3. **Configure connection strings**
   
   Edit `src/ProfileEditor.AppHost/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "cosmosdb": "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5...",
       "servicebus": "Endpoint=sb://yournamespace.servicebus.windows.net/;...",
       "appconfig": "Endpoint=https://yourconfig.azconfig.io;...",
       "keyvault": "https://yourkeyvault.vault.azure.net/",
       "blobstorage": "DefaultEndpointsProtocol=https;AccountName=..."
     }
   }
   ```

4. **Run the application**
   ```bash
   cd src/ProfileEditor.AppHost
   dotnet run
   ```

   The Aspire Dashboard will open at `http://localhost:15888` showing:
   - API running on `https://localhost:7001`
   - Web app running on `https://localhost:7002`
   - Worker running (no HTTP endpoint)

5. **Explore the API**
   - Swagger UI: `https://localhost:7001/swagger`
   - Health checks: `https://localhost:7001/health`

---

## 📁 Project Structure

```
src/
├── ProfileEditor.AppHost/              # Aspire orchestrator
│   └── Program.cs                      # Service configuration
├── ProfileEditor.Api/                  # API backend
│   ├── Data/                           # Cosmos DB repositories
│   ├── Services/                       # Business logic layer
│   ├── Endpoints/                      # Minimal API endpoints
│   └── Program.cs                      # API startup
├── ProfileEditor.Web/                  # Blazor WASM frontend
│   ├── Pages/                          # Razor pages
│   ├── Services/                       # API clients
│   └── Program.cs                      # Frontend startup
├── ProfileEditor.Worker/               # Background worker
│   ├── ChangeFeedProcessor.cs          # Cosmos change feed handler
│   ├── NotificationWorker.cs           # Dentist email notifications
│   └── CleanupWorker.cs                # Temporary changes cleanup
├── ProfileEditor.Contracts/            # Shared models
│   ├── Models/                         # Domain models
│   └── Dtos/                           # API request/response DTOs
└── ProfileEditor.ServiceDefaults/      # Shared configuration
    └── Extensions.cs                   # OpenTelemetry setup
```

---

## 🗄️ Data Model

### Cosmos DB Containers

| Container | Partition Key | Purpose |
|-----------|---------------|---------|
| `organisations` | `/odsCode` | Organisation profiles |
| `users` | `/userId` | User records + role assignments |
| `reference-data` | `/type` | Service/facility catalogues |
| `audit` | `/odsCode` | Immutable audit entries |
| `notifications` | `/odsCode` | Notification tokens |
| `leases` | `/id` | Change feed leases |

### Key Models

- **OrganisationProfile** — Full organisation document with opening times, contacts, services
- **User** — User record with organisation assignments and roles
- **ServiceCatalogueEntry** — Reference data for services
- **AuditEntry** — Change feed audit trail
- **Notification** — Dentist verification tokens

---

## 🔐 Authentication

### Microsoft Entra External ID Setup

1. **Register the API in Entra**
   - Navigate to Azure Portal → Entra ID → App registrations → New registration
   - Name: `NHS Profile Editor API`
   - Redirect URI: (none for API)
   - Expose an API: Add scope `api://nhs-profile-editor/ProfileEditor.Access`

2. **Register the Web App in Entra**
   - Name: `NHS Profile Editor Web`
   - Redirect URI: `https://localhost:7002/authentication/login-callback` (SPA)
   - API permissions: Add `ProfileEditor.Access` scope from step 1

3. **Configure NHSMail Federation** (optional)
   - Set up OIDC/SAML federation with NHSMail as external IdP
   - Map claims: `email`, `given_name`, `family_name`

4. **Update appsettings**
   ```json
   {
     "AzureAd": {
       "Instance": "https://login.microsoftonline.com/",
       "TenantId": "YOUR-TENANT-ID",
       "ClientId": "YOUR-CLIENT-ID"
     }
   }
   ```

---

## 🧪 Testing

Run all tests:
```bash
dotnet test
```

Run specific test project:
```bash
dotnet test tests/ProfileEditor.Api.Tests
```

---

## 📊 Observability

### Aspire Dashboard (Development)

The Aspire Dashboard provides real-time observability during development:

- **Distributed Traces** — End-to-end request tracing across API, Worker, and Cosmos
- **Metrics** — HTTP request rates, latency, Cosmos RU consumption
- **Logs** — Structured logs with correlation IDs
- **Resource Status** — Health of API, Worker, Cosmos, Service Bus

Access at `http://localhost:15888` when running the AppHost.

### Azure Monitor (Production)

In production, telemetry flows to Azure Application Insights:

```bash
export APPLICATIONINSIGHTS_CONNECTION_STRING="InstrumentationKey=..."
dotnet run
```

---

## 🚢 Deployment

### Deploy to Azure Container Apps

1. **Build and publish**
   ```bash
   dotnet publish -c Release
   ```

2. **Deploy with Azure Developer CLI** (recommended)
   ```bash
   azd init
   azd up
   ```

3. **Or deploy with Bicep/Terraform**
   - See `infra/` folder for IaC templates

---

## 📋 API Endpoints

### Organisations

- `GET /api/organisations` — List user's organisations
- `GET /api/organisations/{odsCode}` — Get organisation profile
- `GET /api/organisations/{odsCode}/dashboard` — Get dashboard state
- `PUT /api/organisations/{odsCode}/contacts/{contactType}` — Update contacts
- `PUT /api/organisations/{odsCode}/opening-times/standard-hours` — Update opening times
- `PUT /api/organisations/{odsCode}/opening-times/gp-surgery-hours` — Update GP surgery hours

### Users

- `GET /api/users/me` — Get current user profile
- `GET /api/users/me/organisations` — List user's organisations
- `POST /api/organisations/{odsCode}/users` — Assign user to organisation
- `PUT /api/organisations/{odsCode}/users/{userId}/role` — Update user role
- `DELETE /api/organisations/{odsCode}/users/{userId}` — Remove user

### Reference Data

- `GET /api/reference-data/services` — List service catalogue
- `GET /api/reference-data/facilities` — List facility catalogue
- `GET /api/reference-data/organisation-types` — List organisation types
- `GET /api/reference-data/bank-holidays` — Get bank holidays (GOV.UK)

---

## 🎨 NHS.UK Design System

The Blazor Web app uses the NHS.UK design system:

- **NHS Frontend v8.x** — CSS/JS from `nhsuk-frontend`
- **Typography** — Frutiger font family
- **Colors** — NHS Blue (#005EB8), NHS Green (#007F3B)
- **Components** — Buttons, forms, cards, tables per NHS guidelines

See [NHS Digital Service Manual](https://service-manual.nhs.uk/) for full guidelines.

---

## 🛠️ Development Tools

- **Aspire Dashboard** — `http://localhost:15888`
- **Swagger UI** — `https://localhost:7001/swagger`
- **Cosmos DB Data Explorer** — Azure Portal
- **Service Bus Explorer** — Azure Portal or [Service Bus Explorer](https://github.com/paolosalvatori/ServiceBusExplorer)

---

## 📚 Further Reading

- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [Azure Cosmos DB for NoSQL](https://learn.microsoft.com/azure/cosmos-db/)
- [Microsoft Entra External ID](https://learn.microsoft.com/entra/external-id/)
- [NHS Digital Service Manual](https://service-manual.nhs.uk/)
- [OpenTelemetry for .NET](https://opentelemetry.io/docs/languages/net/)

---

## 📝 License

Crown Copyright © 2026. Licensed under the [MIT License](LICENSE).

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## 💬 Support

For questions or issues:
- **GitHub Issues** — [Report a bug](https://github.com/nhs-uk/profile-editor/issues)
- **NHS Service Desk** — `servicedesk@nhs.uk`

---

**Built with ❤️ for the NHS by the NHS.UK team**
