# Practice 4 


## Theme

**Cafeteria delivery:** A catalog of **menu items** (`CoreItem`). With ability to add new items and change their availability(`InStock`)

## `InStock`


`true`: item is available  
`false`: item i sold out


## Domain rules

- **Title** cannot be empty (`CoreItem` constructor)  
- **Price** cannot be negative (`CoreItem` constructor)  
- **In stock** requires positive price (`CoreItem` constructor)


## Why modular monolith first? 

We keep Domain, Application, Infrastructure, API inside one unit. If a module grows or needs independent scaling, it can be extracted as separate services. Modular monolith first approach is better because if we miss with domain boundaries, it's way easier to fix in modular monoluth architecture than in full-fledged microservice system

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


