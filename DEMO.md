# Energy Prediction Application — Demonstration Guide

## Purpose

Use this guide to demonstrate the complete energy forecasting workflow: data seeding, model training, API integration, prediction, history persistence and frontend visualization.

> The application uses synthetic demonstration data, not real measured building consumption.

## Preparation

1. Confirm SQL Server Express is running.
2. Confirm the database connection in `src/EnergyPrediction.API/appsettings.json` works.
3. Confirm .NET 10 and Node.js are installed.
4. Build the solution.

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' build EnergyPrediction.sln
```

## Demonstration Setup

Run these commands from the repository root.

### Step 1: Seed the database

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' run --project tools/EnergyPrediction.DataSeeder/EnergyPrediction.DataSeeder.csproj -- --seed-db
```

Expected result:

- EF Core migrations run.
- The `Sample Commercial Building` record exists.
- Hourly synthetic rows are added without duplicating timestamps.
- `data/synthetic-energy-consumption.csv` is regenerated.

### Step 2: Train and evaluate the model

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' run --project tools/EnergyPrediction.ModelTrainer/EnergyPrediction.ModelTrainer.csproj -- --building-id 1 --model artifacts/energy-consumption-model.zip
```

Expected result:

- A chronological 80/20 split is created.
- ML.NET trains `FastTree Regression`.
- `artifacts/energy-consumption-model.zip` is saved.
- MAE, RMSE and R-squared are printed.
- Metrics are stored in SQL Server.

### Step 3: Start the API

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' run --no-build --no-launch-profile --project src/EnergyPrediction.API/EnergyPrediction.API.csproj --urls http://localhost:5120
```

Leave this terminal running.

Verify the API:

```powershell
Invoke-RestMethod 'http://localhost:5120/api/energy-records/summary?buildingId=1' -Method Get
Invoke-RestMethod 'http://localhost:5120/api/prediction/metrics' -Method Get
```

### Step 4: Start the React frontend

In a second terminal:

```powershell
npm --prefix client start
```

Open `http://localhost:3000`.

## Live Demonstration Sequence

### 1. Login and user registration

Open `http://localhost:3000/login`.

Use:

- Email: `admin@energyprediction.local`
- Password: `Admin123!`

After login, open **Register User** and demonstrate inline validation, password show/hide controls, role selection and logout.

### 2. Dashboard

Open `http://localhost:3000`.

Explain:

- The summary cards come from `EnergyRecordsController` and EF Core repositories.
- The chart uses hourly energy records.
- The model-metrics card comes from the latest persisted metrics.
- Data is synthetic and building ID `1` is used for the demonstration.

### 3. Prediction page

Open `http://localhost:3000/prediction`.

Demonstrate the default values or enter:

- Building ID: `1`
- Date and hour: choose a future UTC hour
- Temperature: `24.5 °C`
- Humidity: `50%`
- Occupancy: `75`

Submit the form.

Explain:

- The React page sends a JSON request through Axios.
- CORS allows the React origin `http://localhost:3000`.
- `PredictionController` delegates to `IEnergyPredictionService`.
- The service validates the request and building.
- ML.NET loads the saved model artifact.
- The predicted value is persisted as prediction history.

### 4. Prediction history

Open `http://localhost:3000/history`.

Explain:

- The most recent prediction appears in the table.
- `Actual kWh` is blank until the real value is recorded.
- History is paginated and persisted in SQL Server.

### 5. Model performance

Open `http://localhost:3000/performance`.

Explain:

- MAE is average absolute error.
- RMSE penalizes larger prediction errors more heavily.
- R-squared shows how much variation the model explains.
- The holdout is chronological rather than random, preventing future data leakage.
- The direct-hour baseline compares against mean training consumption.

### 6. API verification

Show the following endpoint in PowerShell or Swagger/OpenAPI if available:

```powershell
Invoke-RestMethod 'http://localhost:5120/api/prediction/history?buildingId=1&page=1&pageSize=20' -Method Get
```

This confirms the UI prediction and database history are integrated.

## Expected Presentation Values

The exact forecast varies only if the model or data is retrained. The previously verified demonstration produced:

- MAE: approximately `6.860 kWh`
- RMSE: approximately `8.605 kWh`
- R-squared: approximately `0.7411`
- Baseline MAE: approximately `6.504 kWh`
- Smoke-test prediction: approximately `69.260 kWh` for the browser's default prediction request

Use the latest metrics endpoint when presenting so values come from the current database rather than memorized numbers.

- The authenticated API uses JWT bearer tokens stored by the React application in local storage.
- The performance chart compares predictions with actual values only after the user records them.

## Clean Verification

Run unit tests:

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' test client/tests/EnergyPrediction.Tests/EnergyPrediction.Tests.csproj --no-restore
```

Run the React production build:

```powershell
npm --prefix client run build
```

## Troubleshooting

### SQL Server connection fails

- Confirm `SQLEXPRESS` is running.
- Confirm Windows authentication is available.
- Confirm `TrustServerCertificate=True` is present.
- Override `ConnectionStrings__DefaultConnection` if SQL Server is named or hosted differently.

### Model artifact is unavailable

Run the model trainer again after seeding database rows.

### React cannot reach the API

- Confirm the API is running at `http://localhost:5120`.
- Confirm CORS includes `http://localhost:3000`.
- Confirm no port conflict exists.

### Build reports locked DLL files

Stop the running API process before rebuilding the solution.

## Interview Talking Points

1. The project follows a four-layer architecture: Domain, Application, Infrastructure and API.
2. EF Core repositories keep database access outside controllers.
3. The feature builder uses target-hour temperature, humidity, occupancy and derived calendar features.
4. The 80/20 split is chronological to emulate future prediction.
5. ML.NET FastTree is suitable for tabular regression.
6. The model is serialized and loaded for prediction.
7. Prediction requests are validated and persisted for audit/history.
8. React uses typed API contracts, Axios intercept-style error handling and routed pages.
9. Synthetic data is clearly identified and not presented as real-world evidence.

## Notes

The latest values should be retrieved from `/api/prediction/metrics` rather than copied from a previous demonstration. The direct-hour model no longer uses previous-hour or previous-day consumption.
