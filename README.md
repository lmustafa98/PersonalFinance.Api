# Personal Finance API

An ASP.NET Core Web API for recording income and expenses. Users sign in with a JWT and can create and list their own transactions. EF Core stores accounts and transactions in a local SQLite file.

## Run locally

Install the .NET 8 SDK and run these PowerShell commands from the directory containing `PersonalFinance.Api.sln`.

```powershell
dotnet restore
dotnet tool restore

$keyBytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($keyBytes)
$rng.Dispose()
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($keyBytes)) --project PersonalFinance.Api

$env:ASPNETCORE_ENVIRONMENT = "Development"
Push-Location PersonalFinance.Api
dotnet ef database update
dotnet run --launch-profile http
Pop-Location
```

The migration creates `PersonalFinance.Api/PersonalFinance.db`. Run the migration again after pulling schema changes. Back up the file if it contains data you want to keep. Data from a previous SQL Server database requires a separate export and import.

Open [Swagger](http://localhost:5054/swagger). Register with a demo email and password, then log in and paste the returned token into Swagger's **Authorize** dialog. The [HTTP examples](PersonalFinance.Api/PersonalFinance.Api.http) cover the same flow.

## Endpoints

| Method | Path | Description |
| --- | --- | --- |
| POST | `/api/auth/register` | Create an account with an email and password. |
| POST | `/api/auth/login` | Get a bearer token. |
| POST | `/api/auth/logout` | Acknowledge sign-out. The client discards the token, which expires on its original schedule. |
| POST | `/api/transactions` | Create a transaction for the signed-in user. |
| GET | `/api/transactions/mine` | List that user's transactions, newest first. |

Transactions use `1` for income and `2` for expenses.

## Configuration

The HTTP launch profile is for local development. If you host the API, use HTTPS, set `Jwt__Key` through your host's secret store, and set `ConnectionStrings__DefaultConnection` to a SQLite connection string pointing to a writable, persistent location. Apply migrations against that file before starting the API.
