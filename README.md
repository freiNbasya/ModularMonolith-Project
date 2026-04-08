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

# Practice 6

### Asynchronous messaging 

- **AMQP**: `localhost:5672`
- **Management UI**: `http://localhost:15672` (login **`guest`** / **`guest`**)

Core publishes `core-item.created` after a successful Core Item creation. Notification Service consumes the event and stores it in `practice4_notifications` in table `notifications`

#### How to verify messages

- **RabbitMQ UI**:
  - Open queue `notification-service-core-item-created` and check: message rates increase when you create core items
- Each processed event becomes a row in `notifications` with `event_id` and JSON payload
- Call `POST /core/core-items`, you should see a new row in `notifications`

#### Event payload example

Event name: `core-item.created`  
Contract: `Practice4.Shared.Contracts.CoreItemCreatedEvent`

Example JSON:

```json
{
  "eventId": "8f5d4f56-5f41-4c27-8a6a-7b41b6b3c7b7",
  "occurredAt": "2026-04-06T13:45:12.123Z",
  "correlationId": "3f3a1f5d-6b1b-4d7d-a4c8-7d2d4b2c3b4a",
  "coreItemId": "0d5d2db8-5f1b-4e7b-a6d6-9c7c2aa4f8c1",
  "ownerUserId": "4e0f7e8a-2f2b-4af3-8f39-1c2b3a4d5e6f",
  "summary": "Core item 'Borsch' created."
}
```

#### Troubleshooting tips

- **Cannot login to UI**: if you did not set `RABBITMQ_DEFAULT_USER/PASS`, the default is `guest/guest`.
- **No Consumers** on Overview:
  - check `docker compose logs notification-service`
  - verify `RabbitMQ__Host=rabbitmq` env var is set 
- **Queue backlog grows**: consumer may be failing on DB writes, check `notification-service` logs and `notification-db` health
- **No rows in `notifications`**:
  - verify you are creating Core Items successfully
  - check `core-service` logs for publish/connect errors
  - ensure RabbitMQ is healthy before services start


