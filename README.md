# Demo: .NET desktop client and REST API

| Folder | What it is |
|--------|------------|
| [client](client) | Desktop app (C#, Avalonia), runs on Windows, macOS and Linux |
| [api](api) | REST API (C#, ASP.NET Core) with PostgreSQL in Docker |
| [requirements](requirements) | API specifications |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Docker with Docker Compose
- Free ports: `5432` (PostgreSQL) and `5080` (API)

## Run

Run every command from the root of this repository.

### 1. Start PostgreSQL

```sh
docker compose -f api/docker-compose.yml up -d --wait
```

The first start creates the tables and demo users from [api/db/init.sql](api/db/init.sql).

### 2. Start the API

```sh
dotnet run --project api
```

The API listens on <http://localhost:5080>. Keep this terminal open.

### 3. Start the desktop app

In a second terminal:

```sh
dotnet run --project client
```

To use an API at another address, set `API_BASE_URL` before starting the app:

```sh
# macOS / Linux
API_BASE_URL=http://localhost:8080 dotnet run --project client
```

```powershell
# Windows PowerShell
$env:API_BASE_URL = "http://localhost:8080"; dotnet run --project client
```

### 4. Log in

| Username | Password | Role in token | Area in token |
|----------|----------|---------------|---------------|
| `admin` | `admin123` | `admin` | none |
| `province` | `province123` | `user` | `province_id: 10` |
| `district` | `district123` | `user` | `district_id: 1001` |

After login, the app opens the parcel search. It currently shows the 24 sample records from
[search_parcels.html](requirements/search_parcels.html), because the search API does not exist yet.
To connect the API, implement [IParcelSearch](client/Services/IParcelSearch.cs) and use it in
[App.axaml.cs](client/App.axaml.cs) instead of `SampleParcelSearch`.

## Try the API without the desktop app

```sh
curl -i http://localhost:5080/api/v1/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

- Valid login: `200` with `{"token":"..."}`
- Wrong, unknown or missing credentials: `401` with `{"error":"Invalid username or password"}`

## Stop

Press `Ctrl+C` in the API terminal, then stop PostgreSQL:

```sh
docker compose -f api/docker-compose.yml down
```

To also delete the database, for example after changing `init.sql`, add `-v`:

```sh
docker compose -f api/docker-compose.yml down -v
```

## Configuration

`api/appsettings.Development.json` contains a database password and JWT key for local use only.
In other environments, set these environment variables:

| Variable | Description |
|----------|-------------|
| `ConnectionStrings__Default` | PostgreSQL connection string |
| `Jwt__Key` | Token signing key, at least 32 characters |

The specification requires SHA256 passwords. Unsalted SHA256 is easy to crack if the database leaks,
so use a password hash such as Argon2id or PBKDF2 for real users.
