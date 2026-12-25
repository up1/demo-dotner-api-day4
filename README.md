# Demo: .NET desktop client and REST API

| Folder | What it is |
|--------|------------|
| [client](client) | Desktop app (C#, Avalonia), runs on Windows, macOS and Linux |
| [api](api) | REST API (C#, ASP.NET Core) with PostgreSQL in Docker |
| [requirements](requirements) | API specifications |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Docker with Docker Compose
- Free ports: `5432` (PostgreSQL), `5080` (API), `9090` (Prometheus) and `3000` (Grafana)

## Run

Run every command from the root of this repository.

### 1. Start PostgreSQL, Prometheus and Grafana

```sh
docker compose -f api/docker-compose.yml up -d --wait
```

The first start creates the tables, demo users and sample parcels from [api/db](api/db).

### 2. Start the API

```sh
dotnet run --project api
```

The API listens on <http://localhost:5080>. Keep this terminal open.

On Linux, Prometheus in Docker cannot reach an API that listens only on `localhost`. Use this command
instead, which also opens the API to your network:

```sh
dotnet run --project api --urls http://0.0.0.0:5080
```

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

After login, the app opens the parcel search. Enter both a parcel number and a cadastre map number;
part of each is enough. `P-` and `CM-` match every sample parcel the user may see:

| Username | Parcels |
|----------|---------|
| `admin` | all 10 |
| `province` | 7 in province 10 |
| `district` | 4 in district 1001 |

If your database was created before the parcel table existed, add the table once:

```sh
docker compose -f api/docker-compose.yml exec -T db psql -U demo -d demo -v ON_ERROR_STOP=1 -1 < api/db/parcel.sql
```

### 5. See the metrics

1. Log in and search in the desktop app, or [use curl](#try-the-api-without-the-desktop-app), to create some requests.
   Try a wrong password too, to create a failure.
2. Open <http://localhost:9090/targets> and check that `api` is **UP**. If it is **DOWN**, check that the API
   from step 2 is running.
3. Open Grafana at <http://localhost:3000> and log in with `admin` / `admin`. You can skip the password change.
4. Go to **Explore**, select the **Prometheus** data source, switch the query editor to **Code** and run:

   ```promql
   sum by (endpoint, status, result) (api_request_duration_seconds_count)
   ```

You should see one line for each endpoint and status. More queries are in [Metrics](#metrics).

## Try the API without the desktop app

```sh
curl -i http://localhost:5080/api/v1/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

- Valid login: `200` with `{"token":"..."}`
- Wrong, unknown or missing credentials: `401` with `{"error":"Invalid username or password"}`

Search parcels with the token from the login response:

```sh
curl -i http://localhost:5080/api/parcels/search \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"page":1,"pageSize":20,"queryParams":{"parcel_no":"P-204","cadastremap_no":"CM-14B"},"fields_to_return":["cadastremapno","ownername","location","parcel_info"]}'
```

- `parcel_no` and `cadastremap_no` are required and match any part of the number, ignoring case
- Invalid parameters: `400`; missing or invalid token: `401`; token without an area: `403`

Additions to [the specification](requirements/api_2_search_parcel.md), needed by the desktop app's table:

- The response has `total`, the number of matches on all pages
- `fields_to_return` also accepts `road`, `purpose` and `updated`
- Optional `"sort": {"field": "area", "direction": "desc"}`; fields are `parcel_no`, `cadastremap_no`,
  `district`, `purpose`, `area`, `ownername` and `updated`

## Metrics

The API exposes metrics for every endpoint at <http://localhost:5080/metrics>. Prometheus reads them every 5 seconds.

| Service | URL | Login |
|---------|-----|-------|
| Prometheus | <http://localhost:9090> | none |
| Grafana | <http://localhost:3000> | `admin` / `admin` |

Prometheus is already set up as the data source in Grafana. The metric is the histogram
`api_request_duration_seconds`, with these labels:

| Label | Example |
|-------|---------|
| `method` | `POST`, or `other` when the endpoint is `unmatched` |
| `endpoint` | `/api/parcels/search`, or `unmatched` for an unknown URL or wrong method |
| `status` | `200`, `401`, `500` |
| `result` | `success` (status below 400) or `failure` (400 and above) |

Queries to try in Grafana (Explore) or Prometheus:

```promql
# Requests per second, by endpoint and result
sum by (endpoint, result) (rate(api_request_duration_seconds_count[1m]))

# Server errors only
sum by (endpoint) (rate(api_request_duration_seconds_count{status=~"5.."}[1m]))

# 95th percentile duration in seconds, by endpoint
histogram_quantile(0.95, sum by (endpoint, le) (rate(api_request_duration_seconds_bucket[5m])))
```

`/metrics` has no authentication. Do not make it public when you deploy the API.

## Stop

Press `Ctrl+C` in the API terminal, then stop the Docker services:

```sh
docker compose -f api/docker-compose.yml down
```

To also delete the database, metrics and Grafana data, for example after changing a file in `api/db`, add `-v`:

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
