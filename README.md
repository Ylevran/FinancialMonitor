# FinancialMonitor

Real-time financial transaction monitoring system built with .NET 9 and React 19. Transactions are submitted via a REST
API, persisted to a database, and broadcast to connected clients in real time through SignalR.

## Architecture

```
┌─────────────┐       POST /api/transactions/add        ┌─────────────────────────┐
│  React SPA  │ ────────────────────────────────────▶   │  TransactionsController │
│  (Vite)     │                                         └──────────┬──────────────┘
│             │                                                    │
│             │                                         ┌──────────▼──────────────┐
│             │   SignalR (/monitor)                    │ TransactionProcessor    │
│             │ ◀───────────────────────────────────────│  1. Add to PendingStore │
│             │   • TransactionAdded                    │  2. Notify (Pending)    │
│             │   • TransactionStatusUpdated            │  3. Fire-and-forget:    │
└─────────────┘                                         │     persist → notify    │
                                                        └──────────┬──────────────┘
                                                                   │
                                              ┌────────────────────┼────────────────────┐
                                              │                    │                    │
                                   ┌──────────▼──────┐  ┌─────────▼────────┐   ┌────────▼────────┐
                                   │ PendingTxStore  │  │  Database        │   │  Channel →      │
                                   │ (in-memory)     │  │  SQLite / PG     │   │  NotificationSvc│
                                   └─────────────────┘  └──────────────────┘   │  → SignalR Hub  │
                                                                               └─────────────────┘
```

**Transaction lifecycle:**

1. Client sends `POST /api/transactions/add` with `{ amount, currency }`.
2. `TransactionProcessor` creates a `Pending` transaction, stores it in the in-memory `PendingTransactionStore`, and
   pushes a `TransactionAdded` notification through a `Channel<T>`.
3. `TransactionNotificationService` (a `BackgroundService`) reads from the channel and broadcasts to all SignalR
   clients.
4. In parallel (fire-and-forget), the transaction is persisted to the database. On success the status becomes
   `Completed`; on failure it becomes `Failed`. The pending store entry is removed and a `TransactionStatusUpdated`
   notification is sent.
5. `CompositeTransactionRepository` merges the pending store with the database so queries always include in-flight
   transactions.

## Tech Stack

| Layer     | Technology                                           |
|-----------|------------------------------------------------------|
| Backend   | .NET 9, ASP.NET Core, Entity Framework Core, SignalR |
| Frontend  | React 19, TypeScript, Vite, React Router             |
| Real-time | SignalR (WebSockets), optionally backed by Redis     |
| Database  | SQLite (local) or PostgreSQL (distributed)           |
| Testing   | xUnit, NSubstitute, FluentAssertions                 |

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js](https://nodejs.org/) (LTS recommended)
- Docker (optional, for containerized or distributed runs)

## Running Locally

The local setup uses SQLite for storage and in-process SignalR — no external dependencies required.

### 1. Start the backend

```bash
dotnet build FinancialMonitor.slnx
dotnet run --project src/FinancialMonitor
```

The API starts on `http://localhost:5000`.

### 2. Start the client

```bash
cd client
npm install
npm run dev
```

The dev server starts on `http://localhost:5173`. Open it in a browser to access:

- `/monitor` — live transaction dashboard (default route)
- `/add` — submit transactions (single or bulk)

### 3. Run the tests

```bash
dotnet test
```

## Running Distributed (PostgreSQL + Redis)

For production or multi-instance deployments, the backend supports PostgreSQL for durable storage and Redis as a SignalR
backplane (so notifications reach clients connected to any instance).

Both are activated via connection strings in `appsettings.json` or environment variables:

| Connection String            | Purpose                      | Fallback when empty               |
|------------------------------|------------------------------|-----------------------------------|
| `ConnectionStrings:Database` | PostgreSQL connection string | SQLite (`financialmonitor.db`)    |
| `ConnectionStrings:Redis`    | Redis connection string      | In-process SignalR (no backplane) |

### Option A: Environment variables

```bash
export ConnectionStrings__Database="Host=localhost;Database=financialmonitor;Username=fm;Password=secret"
export ConnectionStrings__Redis="localhost:6379"

dotnet run --project src/FinancialMonitor
```

### Option B: Docker

The included `Dockerfile` builds a production image for the backend only.

```bash
# Build the image
docker build -t financialmonitor .

# Run with SQLite (local mode)
docker run -p 8080:8080 financialmonitor

# Run with PostgreSQL + Redis (distributed mode)
docker run -p 8080:8080 \
  -e ConnectionStrings__Database="Host=db;Database=financialmonitor;Username=fm;Password=secret" \
  -e ConnectionStrings__Redis="redis:6379" \
  financialmonitor
```

> When running in Docker the API listens on port **8080**. The client dev server expects the API on port 5000, so for
> local development you will need to either adjust the client's `api/transactionApi.ts` or use a reverse proxy.

## API Reference

### `POST /api/transactions/add`

Create a new transaction.

**Request body:**

```json
{
  "amount": 150.00,
  "currency": "USD"
}
```

Supported currencies: `USD`, `EUR`, `GBP`, `JPY`, `CHF`.

**Response (201 Created):**

```json
{
  "transactionId": "d4f7e8a2-...",
  "amount": 150.00,
  "currency": "USD",
  "status": "Pending",
  "utcTimestamp": "2026-12-02T10:30:00Z"
}
```

### `GET /health`

Health check endpoint. Returns `200 OK`.

### SignalR Hub — `/monitor`

Connect via the SignalR client to receive real-time events:

| Event                      | Payload       | When                                    |
|----------------------------|---------------|-----------------------------------------|
| `TransactionAdded`         | `Transaction` | A new transaction is accepted (Pending) |
| `TransactionStatusUpdated` | `Transaction` | Status changes to Completed or Failed   |

## Project Structure

```
├── src/FinancialMonitor/
│   ├── Controllers/          # API endpoints
│   ├── DTOs/                 # Request/response records
│   ├── Domain/
│   │   ├── Enums/            # TransactionStatus, Currency, NotificationEventType
│   │   └── Models/           # Transaction, TransactionNotification
│   ├── Hubs/                 # SignalR TransactionHub
│   ├── Persistence/          # Repository pattern (SQLite/PG, in-memory, composite)
│   ├── Services/             # TransactionProcessor, TransactionNotificationService
│   └── Program.cs            # App startup and DI configuration
├── client/
│   └── src/
│       ├── api/              # REST client
│       ├── components/       # Reusable UI components
│       ├── hooks/            # useSignalR, useTransactions
│       ├── pages/            # AddPage, MonitorPage
│       └── types/            # TypeScript interfaces
├── tests/FinancialMonitor.Tests/
├── Dockerfile
└── FinancialMonitor.slnx     # Solution file
```
