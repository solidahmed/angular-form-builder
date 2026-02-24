# Angular Form Builder

A full-stack form builder application with an **Angular 17** frontend and a **.NET 10** ASP.NET Core backend.

## Architecture

```
angular-form-builder/
├── Angular/          # Angular 17 frontend (Material UI + NgRx)
├── Backend/
│   └── FormBuilder.Api/  # .NET 10 ASP.NET Core Web API
└── src/              # Legacy React prototype (not used)
```

## Backend – .NET 10 ASP.NET Core

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Running the API

```bash
cd Backend/FormBuilder.Api
dotnet run
```

The API starts on `http://localhost:5000` by default.

- **Scalar API Explorer**: http://localhost:5000/scalar/v1
- **OpenAPI JSON**: http://localhost:5000/openapi/v1.json

The SQLite database (`formbuilder-dev.db`) is created and seeded automatically on first run.

### API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/forms` | List all forms |
| GET | `/api/forms/{id}` | Get a form by ID |
| POST | `/api/forms` | Create a new form |
| PUT | `/api/forms/{id}` | Update a form |
| DELETE | `/api/forms/{id}` | Delete a form |
| POST | `/api/forms/{id}/publish` | Publish a form |
| POST | `/api/forms/{id}/draft` | Move form to draft |
| GET | `/api/forms/{formId}/fields` | List form fields |
| POST | `/api/forms/{formId}/fields` | Add a field |
| PUT | `/api/forms/{formId}/fields/{fieldId}` | Update a field |
| DELETE | `/api/forms/{formId}/fields/{fieldId}` | Delete a field |
| PUT | `/api/forms/{formId}/fields/reorder` | Reorder fields |
| GET | `/api/forms/templates` | List form templates |
| GET | `/api/forms/templates/{id}` | Get a template |
| GET | `/api/submissions` | List submissions (filterable) |
| GET | `/api/submissions/{id}` | Get a submission |
| POST | `/api/submissions` | Submit a form response |
| PUT | `/api/submissions/{id}` | Update a submission |
| PATCH | `/api/submissions/{id}/status` | Update submission status |
| DELETE | `/api/submissions/{id}` | Delete a submission |
| GET | `/api/analytics` | Overall analytics dashboard data |
| GET | `/api/analytics/forms/{formId}` | Per-form analytics |

### Configuration

`appsettings.Development.json` controls the dev database path and CORS origins:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=formbuilder-dev.db"
  },
  "AllowedOrigins": [
    "http://localhost:4200",
    "http://localhost:5173"
  ]
}
```

### Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core 10 (controllers) |
| ORM | Entity Framework Core 9 |
| Database | SQLite (swappable via connection string) |
| API Docs | Native .NET OpenAPI + Scalar |
| Serialization | System.Text.Json (camelCase) |

---

## Frontend – Angular 17

### Prerequisites
- Node.js 18+
- npm or bun

### Running the Angular app

```bash
cd Angular
npm install
npm start
```

The Angular dev server starts on `http://localhost:4200` and proxies API calls to the .NET backend.

### Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | Angular 17 |
| UI | Angular Material |
| State | NgRx Store + Effects |
| Charts | Chart.js / ng2-charts |
| HTTP | Angular HttpClient |

---

## Running both together

1. Start the .NET backend:
   ```bash
   cd Backend/FormBuilder.Api && dotnet run
   ```

2. In a separate terminal, start Angular:
   ```bash
   cd Angular && npm start
   ```

3. Open http://localhost:4200
