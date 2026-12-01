# Energy Prediction Application

A full-stack electricity consumption forecasting application built with ASP.NET Core, SQL Server, ML.NET, and React.

The system generates synthetic hourly building data, stores it in SQL Server, trains a FastTree regression model, exposes REST APIs, persists prediction history, and presents dashboards and forecasts in a React interface.

## Technology Stack

| Layer | Technology |
|---|---|
| Frontend | React 18, TypeScript, Material UI, Recharts, Axios |
| Backend | ASP.NET Core .NET 10, ASP.NET Core Controllers |
| Architecture | Domain, Application, Infrastructure, API |
| Database | SQL Server Express, Entity Framework Core |
| Machine learning | ML.NET FastTree regression |
| Testing | xUnit, Microsoft.NET.Test.Sdk |
| Data | Deterministic synthetic hourly dataset |

## Architecture

```mermaid
flowchart LR
    UI[React Dashboard] -->|HTTP JSON| API[ASP.NET Core API]
    API --> APP[Application Services]
    APP --> DOMAIN[Domain Entities and Rules]
    APP --> INFRA[Infrastructure Services]
    INFRA --> DB[(SQL Server)]
    INFRA --> ML[ML.NET FastTree Model]
    ML --> ART[Model Artifact .zip]
```

### Project Structure

```text
src/
  EnergyPrediction.Domain/       Entities and domain enumerations
  EnergyPrediction.Application/  DTOs, interfaces, and application services
  EnergyPrediction.Infrastructure/
                                EF Core, repositories, dataset and ML.NET code
  EnergyPrediction.API/         REST controllers and middleware

tools/
  EnergyPrediction.DataSeeder/  Synthetic data generation and database seeding
  EnergyPrediction.ModelTrainer/Model training and metrics persistence

client/
  src/api/                     Axios API client and TypeScript contracts
  src/components/              Shared application shell
  src/pages/                   Dashboard, prediction, history and performance pages

client/tests/
  EnergyPrediction.Tests/      xUnit unit tests

artifacts/
  energy-consumption-model.zip Saved ML.NET model

data/
  synthetic-energy-consumption.csv Synthetic hourly building readings
```

## Main Features

- Synthetic hourly energy dataset generation.
- EF Core migrations and SQL Server storage.
- Energy-record CRUD APIs.
- Consumption summaries and paginated history.
- Chronological train/holdout model split.
- Six direct model features: temperature, humidity, occupancy, hour, day of week, and weekend status.
- FastTree ML.NET training and model artifact persistence.
- Prediction and prediction-history APIs.
- Actual-consumption recording for completed forecasts.
- React dashboard, charts, prediction form, history table and performance page.
- JWT authentication, login validation and password visibility controls.
- Logged-in user registration with validated full name, email and password fields.

## Prerequisites

- Windows with SQL Server Express
- .NET 10 SDK
- Node.js and npm
- SQL Server `SQLEXPRESS` instance
- SQL Server Windows authentication enabled

## Database Configuration

The default connection is configured in `src/EnergyPrediction.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EnergyPrediction;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

The data seeder and model trainer use the same configuration. Override it with:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=EnergyPrediction;Trusted_Connection=True;TrustServerCertificate=True;"
```

## Setup and Run

### 1. Create and seed the database

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' run --project tools/EnergyPrediction.DataSeeder/EnergyPrediction.DataSeeder.csproj -- --seed-db
& 'C:\Program Files\dotnet\dotnet.exe' ef database update --project src/EnergyPrediction.Infrastructure --startup-project src/EnergyPrediction.API
```

Starting the API applies pending EF Core migrations and creates an initial administrator if no users exist:

- Email: `admin@energyprediction.local`
- Password: `Admin123!`

Change this demo password and move `Jwt:Key` to a secret/environment variable before production use.

### 2. Train the direct-hour model

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' run --project tools/EnergyPrediction.ModelTrainer/EnergyPrediction.ModelTrainer.csproj -- --building-id 1 --model artifacts/energy-consumption-model.zip
```

The model uses temperature, humidity, occupancy, hour of day, day of week and weekend status. It does not require previous-hour or previous-day consumption.

### 3. Start the API and frontend

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' run --no-launch-profile --project src/EnergyPrediction.API/EnergyPrediction.API.csproj --urls http://localhost:5120
npm --prefix client start
```

Open `http://localhost:3000/login`, sign in, and then open the dashboard.

## Authentication API

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/auth/login` | Login and receive a JWT bearer token |
| POST | `/api/auth/register` | Register a user; requires authentication |
| GET | `/api/auth/me` | Return the current authenticated user |

Prediction and energy-record endpoints require `Authorization: Bearer <token>`.

## Energy and Prediction API

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/energy-records/summary?buildingId=1` | Consumption summary |
| GET | `/api/energy-records/{id}` | Record by ID |
| POST | `/api/energy-records` | Create record |
| PUT | `/api/energy-records/{id}` | Update record |
| DELETE | `/api/energy-records/{id}` | Delete record |

### Predictions

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/prediction/predict` | Generate and persist a prediction |
| POST | `/api/prediction/train` | Train a building model |
| GET | `/api/prediction/metrics` | Latest persisted evaluation |
| GET | `/api/prediction/history?buildingId=1&page=1&pageSize=20` | Prediction history |
| GET | `/api/prediction/latest?buildingId=1` | Latest prediction |
| PUT | `/api/prediction/{id}/actual` | Record an actual value |

### Example prediction request

```json
{
  "buildingId": 1,
  "predictionTimestamp": "2026-12-01T12:00:00Z",
  "temperature": 24.5,
  "humidity": 50,
  "occupancy": 75
}
```

Use a UTC timestamp aligned to the start of an hour that is still in the future when you send the request. Temperature must be between -80 and 80 °C, humidity between 0 and 100 percent, and occupancy between 0 and 100,000.

PowerShell smoke test:

```powershell
$nextHourUtc = [DateTime]::UtcNow
$nextHourUtc = [DateTime]::new($nextHourUtc.Year, $nextHourUtc.Month, $nextHourUtc.Day, $nextHourUtc.Hour, 0, 0, [DateTimeKind]::Utc).AddHours(1)

$body = @{
  buildingId = 1
  predictionTimestamp = $nextHourUtc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'")
  temperature = 24.5
  humidity = 50
  occupancy = 75
} | ConvertTo-Json -Compress

Invoke-RestMethod 'http://localhost:5120/api/prediction/predict' `
  -Method Post -ContentType 'application/json' -Body $body
```

## Tests

Run the backend unit tests:

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' test client/tests/EnergyPrediction.Tests/EnergyPrediction.Tests.csproj --no-restore
```

Current tests verify that the training-data builder:

- Produces one training example for each supplied record, including records that are not 24 hours apart.
- Copies target energy consumption into the label and creates a six-value model feature vector.

## React Production Build

```powershell
npm --prefix client run build
```

The production bundle is generated in `client/build`.

## Model Evaluation Metrics

The metric values are persisted in SQL Server and displayed in the dashboard and performance page.

The application currently verifies an 80/20 chronological holdout rather than random splitting. This prevents future readings from leaking into model training.

Interpretation:

- **MAE**: average absolute prediction error in kWh.
- **RMSE**: error score that gives more weight to larger mistakes.
- **R-squared**: proportion of variation explained by the model.
- **Baseline MAE/RMSE**: comparison against predicting the training-segment mean consumption for every holdout row.

## Frontend Routes

| Route | Purpose |
|---|---|
| `/` | Dashboard, consumption chart and model metrics |
| `/prediction` | Next-hour consumption prediction form |
| `/history` | Persisted prediction history |
| `/performance` | Detailed model metrics and actual-versus-predicted chart |

## Interview Explanation

This application demonstrates a complete machine-learning product pipeline rather than isolated model training. It covers data generation, EF Core persistence, REST APIs, chronological preprocessing, ML.NET model training, holdout evaluation, model artifact loading, prediction history, React API integration, charts, and unit testing.

The strongest architectural decision is the separation of domain, application, infrastructure and API layers. For example, controllers do not access EF Core directly; application interfaces and infrastructure implementations keep persistence and ML concerns outside the API surface.

## Demonstration Notes

Synthetic data is explicitly demonstration data. It is not measured or validated against a real building. When deploying or presenting, clearly label it as a synthetic dataset and avoid claiming real-world operational accuracy.
