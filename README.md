# Practice 4 


## Theme

**Cafeteria delivery:** A catalog of **menu items** (`CoreItem`). With ability to add new items and change their availability(`InStock`)

## InStock


`true`: item is available  
`false`: item i sold out


## Domain rules

- **Title** cannot be empty 
- **Price** cannot be negative 
- **In stock** requires positive price 


## Why modular monolith first? 

Currently Domain, Application, Infrastructure, API are inside one unit. If a module needs independent scaling, it can be extracted as separate service. Modular monolith first approach is better because if we miss with domain boundaries, it's way easier to fix in modular monoluth architecture than in full-fledged microservice system

## Run locally

Start only the postgres database container from the repo root:

```bash
docker compose up -d db
```
container name **`practice4-postgres`**, image **`postgres:16`**, database **`practice4_core`**

Apply migrations (also auto-apply on api start up):

   ```bash
   dotnet ef database update --project Modules.Core.Infrastructure
   ```

Run the API:

   ```bash
   dotnet run --project Api
   ```

URL: `http://localhost:5240` 

## Run with Docker

Container names: **`practice4-postgres`**, **`practice4-api`**.

```bash
docker compose build
docker compose up
```

The API listens on `http://localhost:8080`

## API examples (curl)

**Health**

```bash
curl -s http://localhost:8080/health
```

**Create a core item**

```bash
curl -s -X POST http://localhost:8080/core-items \
  -H "Content-Type: application/json" \
  -d "{\"title\":\"Borsch\",\"price\":6.50}"
```

**Get by id**

```bash
curl -s http://localhost:8080/core-items/<id>
```

**Update in-stock**:

```bash
curl -s -X PATCH http://localhost:8080/core-items/<id> \
  -H "Content-Type: application/json" \
  -d "{\"inStock\":true}"
```

```bash
curl -s -X PATCH http://localhost:8080/core-items/<id>/status \
  -H "Content-Type: application/json" \
  -d "{\"inStock\":true}"
```

## Tests

```bash
dotnet test
```

# Practice 5 

Practice 5 splits the system into **Gateway**, **Core Service**, and **Users Service**. Clients should use only the Gateway on the host

### Run instructions

From the repository root:

```bash
docker compose build
docker compose up
```

Migrations run automatically when Core Service and Users Service start

### URLs


**Gateway**:`http://localhost:8080`   
**Core**:`http://localhost:8080/core/...`  Prefix `/core` is stripped before Core sees the path 
**Users**:`http://localhost:8080/users/...` 

**Health**

```bash
curl -s http://localhost:8080/health
curl -s http://localhost:8080/core/health
curl -s http://localhost:8080/users/health
```

**Create a user**

```bash
curl -s -X POST http://localhost:8080/users \
  -H "Content-Type: application/json" \
  -d '{"displayName":"Alice"}'
```

**Get user by id**

```bash
curl -s http://localhost:8080/users/USER_ID_HERE
```

**Create a core item** (requires an existing user)

```bash
curl -s -X POST http://localhost:8080/core/core-items \
  -H "Content-Type: application/json" \
  -d '{"title":"Borsch","price":6.50,"ownerUserId":"USER_ID_HERE"}'
```

**Get core item by id**

```bash
curl -s http://localhost:8080/core/core-items/ITEM_ID_HERE
```

**Update in-stock**

```bash
curl -s -X PATCH http://localhost:8080/core/core-items/ITEM_ID_HERE \
  -H "Content-Type: application/json" \
  -d '{"inStock":true}'
```

### Expected behavior when Users is down

If Users is unreachable, Core maps that to `UsersServiceUnavailableException` and responds with: **HTTP 503 Service Unavailable**

