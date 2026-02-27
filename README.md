# URL Shortener API (.NET)

A minimal URL shortening service built with ASP.NET Core, EF Core, and SQL Server.

This API accepts a long URL, generates a unique short code, stores the association in a database, and redirects users to the original URL when the short link is accessed.

---

## Features

- `POST /api/shorten` – Create a shortened URL
- `GET /{code}` – Redirect to the original long URL
- EF Core integration
- SQL Server persistence
- Unique index on short code (database-level guarantee)
- Basic URI validation

---

## Tech Stack

- .NET (ASP.NET Core Minimal API)
- Entity Framework Core
- SQL Server
- Docker (for local database)

---

## How It Works

1. A client sends a long URL to `POST /api/shorten`.
2. The API:
    - Validates the URL
    - Generates a 7-character unique code
    - Stores the mapping in SQL Server

3. The API returns a fully qualified shortened URL.
4. When a user visits `GET /{code}`, the API:
    - Looks up the code in the database
    - Redirects to the original long URL
    - Returns `404` if the code does not exist

---

## Project Structure

```
/Entities          → EF Core entities (ShortenedUrl)
/Data              → ApplicationDbContext
/Services          → UrlShorteningService (code generation)
/Extensions        → Migration helpers
Program.cs         → Minimal API endpoints
```

---

## Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd <repository-folder>
dotnet restore
```

---

### 2. Start SQL Server (Docker)

If a `docker-compose.yml` file is included:

```bash
docker compose up -d
```

---

### 3. Configure Connection String

You can configure the database connection via:

#### Option A – `appsettings.Development.json`

```json
{
	"ConnectionStrings": {
		"DefaultConnection": "Server=localhost,1433;Database=UrlShortenerDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True"
	}
}
```

#### Option B – Environment Variable (recommended)

**Windows (PowerShell)**

```powershell
$env:ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=UrlShortenerDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True"
```

**macOS / Linux**

```bash
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=UrlShortenerDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True"
```

---

### 4. Apply Migrations

If migrations are not applied automatically:

```bash
dotnet ef database update
```

---

### 5. Run the API

```bash
dotnet run
```

Swagger UI is typically available at:

```
https://localhost:<port>/swagger
```

---

## API Usage

### Create Short URL

```bash
curl -X POST "https://localhost:<port>/api/shorten" \
  -H "Content-Type: application/json" \
  -d '{ "url": "https://example.com/very/long/path" }'
```

Example response:

```json
"https://localhost:5001/aZ83KpQ"
```

---

### Redirect

Open in your browser:

```
https://localhost:5001/aZ83KpQ
```

You will be redirected to the original URL.

---

## Database Model

**ShortenedUrl**

- `Id` (Guid)
- `LongUrl` (string)
- `Code` (string, 7 characters, unique index)
- `ShortUrl` (optional string)
- `CreatedOnUtc` (DateTime)

---

## Design Considerations

- **Uniqueness Guarantee**
  Enforced both at application level (collision check) and database level (unique index).

- **Performance**
  The redirect endpoint performs a database lookup per request.
  In a production environment, adding caching (e.g., Redis) would significantly improve scalability.

- **Collision Handling**
  Random code generation may theoretically produce duplicates.
  A database constraint ensures integrity even in concurrent scenarios.

---

## Possible Improvements

- Distributed caching (Redis)
- Rate limiting for abuse protection
- Expiration support for short links
- Analytics (click tracking)
- User-scoped links (multi-tenant design)
- Deterministic code generation (Base62 encoding of sequence IDs)

---

## License

MIT (or specify your license)
