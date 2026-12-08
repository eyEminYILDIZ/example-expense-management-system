# Example - Enterprise Expense Management System

A multi-tenant expense approval system built with .NET 10: an Expense API and a Notification API, each with its own database, communicating through RabbitMQ and HTTP. The original requirements are in [`_docs/backend_case.md`](_docs/backend_case.md) (Turkish).

## Technologies and Approaches

- .NET 10
- Onion Architecture / Clean Architecture
- 2 APIs (Expense API, Notification API)
- Database per Service
- Minimal API
- MediatR Pattern (CQRS-style commands and queries)
- Validation with FluentValidation, run as a MediatR pipeline behavior
- Repository (generic) and Unit of Work Patterns
- Entity Framework Core with PostgreSQL, Code-First Migrations
- Multi-Tenancy with Global Query Filters
- Soft Delete and Audit Trails
- JWT Bearer Authentication, Role-Based Authorization
- API Key for Internal Endpoints
- Domain Events
- Outbox Pattern
- Inbox Pattern
- Async Communication via RabbitMQ
- Sync Communication via HTTP, with a Resilience Handler (retries)
- Background Services
- Global Exception Handling
- Pagination and Filtering
- Central Package Version Management (`Directory.Packages.props`)
- Central Build Management (`Directory.Build.props`)
- OpenAPI Documentation, Swagger UI
- Docker Support (Docker Compose)
- Shared Classes / Contracts

## Topology

![Topology](_docs/diagrams/topology.png)

| Folder          | Contents                                                          |
| --------------- | ----------------------------------------------------------------- |
| `expense/`      | Expense service: `API`, `Application`, `Domain`, `Infrastructure` |
| `notification/` | Notification service, with the same layers                        |
| `common/`       | Contracts shared by both services                                 |
| `scripts/`      | Database initialization SQL                                       |

## Approval Flow

![Expense state machine](_docs/diagrams/expense-states.png)

An expense moves from `Draft` to `Pending` on submit, and then to `Approved` or `Rejected`. Only drafts can be updated.

- Up to 5,000 TRY: HR approval.
- Over 5,000 TRY: HR approval, then Admin approval.

Other currencies are converted with fixed example rates (1 USD = 50 TRY, 1 EUR = 55 TRY). A rejection at either level rejects the expense.

## Quick Start - Running and Testing

Just run the docker compose:

```bash
docker compose up --build
```

Then open the vscode and send http requests via rest client.
Open [`EEMS_FLOW_TESTS.http`](EEMS_FLOW_TESTS.http) in VS Code and use the REST Client extension to send the requests.
You can install [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension in vscode if you haven't already.

## Docker Compose

`docker-compose.yaml` starts the whole system: both APIs and the infrastructure services they depend on. Only Docker is required.

```bash
docker compose up --build
```

`--build` rebuilds the API images, so code changes are not left out.

To run in the background, add `-d`. To stop the services:

```bash
docker compose down
```

To remove everything, including volumes:

```bash
docker compose down -v
```

## HTTP Tests

All testing is done with the `.http` files, using the [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension for VS Code. To install it:

```bash
code --install-extension humao.rest-client
```

Start the services, open [`EEMS_FLOW_TESTS.http`](EEMS_FLOW_TESTS.http) and send the requests in order. It logs in the test users and walks through the flows end to end. See also [`_http-tests/`](_http-tests/readme.md).

## Services

| Service                                      | Address                                            | Credentials                                                                                                                                               |
| -------------------------------------------- | -------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **postgres** (16-alpine)                     | `localhost:5432`                                   | user `expense_user`, password `expense_pass`, database `expense_db`<br>user `notification_user`, password `notification_pass`, database `notification_db` |
| **pgadmin**                                  | http://localhost:5050                              | `admin@example.com` / `admin`                                                                                                                             |
| **rabbitmq** (management image, UI included) | AMQP: `localhost:5672`, UI: http://localhost:15672 | `guest` / `guest`                                                                                                                                         |

## Databases

Postgres creates two databases, each with its own dedicated user:

| Database          | User                | Password            | Created by                                      |
| ----------------- | ------------------- | ------------------- | ----------------------------------------------- |
| `expense_db`      | `expense_user`      | `expense_pass`      | `POSTGRES_*` variables in `docker-compose.yaml` |
| `notification_db` | `notification_user` | `notification_pass` | `scripts/01-create-databases.sql`               |

Each user can connect only to its own database. To add or rename databases and users, edit the SQL file.

> Scripts in `scripts/` run only when the Postgres volume is first created. After changing them, recreate the volume with `docker compose down -v` and then `docker compose up -d`.

## APIs

API documentation (Swagger UI) is available only in the `Development` environment:

| API              | Swagger UI                    | Run without Docker                                        |
| ---------------- | ----------------------------- | --------------------------------------------------------- |
| Expense API      | http://localhost:5001/swagger | `dotnet run --project expense/EEMS.Expense.API`           |
| Notification API | http://localhost:5002/swagger | `dotnet run --project notification/EEMS.Notification.API` |

The APIs serve plain HTTP and run in the `Development` environment in Docker too.

To run an API with `dotnet run`, start only the dependencies first, so the ports 5001 and 5002 stay free:

```bash
docker compose up -d postgres rabbitmq pgadmin
```

## Test Users

These are seeded when the Expense API starts. Login takes only an email, with no password, so it is for demonstration only.

| Tenant          | Email                          | Roles            |
| --------------- | ------------------------------ | ---------------- |
| Commercial Bank | `admin@commercialbank.com`     | Admin, Personnel |
| Commercial Bank | `hr@commercialbank.com`        | HR, Personnel    |
| Commercial Bank | `personnel@commercialbank.com` | Personnel        |
| Textile Factory | `admin@textilefactory.com`     | Admin, Personnel |
| Textile Factory | `hr@textilefactory.com`        | HR, Personnel    |
| Textile Factory | `personnel@textilefactory.com` | Personnel        |

## Endpoints

| Method | Path                              | Access    |
| ------ | --------------------------------- | --------- |
| POST   | `/users/login`                    | Anonymous |
| POST   | `/users/list`                     | Admin     |
| POST   | `/expenses`                       | Any role  |
| POST   | `/expenses/list`                  | Any role  |
| GET    | `/expenses/{id}`                  | Any role  |
| PUT    | `/expenses/{expenseId}`           | Any role  |
| DELETE | `/expenses/{id}`                  | Any role  |
| POST   | `/expenses/{expenseId}/submit`    | Any role  |
| POST   | `/expenses/pendings/list`         | Admin, HR |
| PUT    | `/expenses/{expenseId}/approve`   | Admin, HR |
| PUT    | `/expenses/{expenseId}/reject`    | Admin, HR |
| POST   | `/notifications/list` (port 5002) | Anonymous |

The Expense API also has `GET` endpoints for the Notification service (tagged `Internal` in Swagger), protected by an API key.

Data is isolated per tenant. In expense lists, Admin and HR see all expenses of their tenant, while Personnel see only their own.

## Notes

- Each service has a persistent volume, so data is kept even if the containers are removed.
- Postgres and RabbitMQ have healthchecks. pgAdmin starts after Postgres is healthy.
- When adding a server in pgAdmin, use `postgres` as the host, not `localhost`. Both run on the same Docker network, so they reach each other by service name.

## Messaging

The Expense service reads pending domain events from its outbox table and publishes them to RabbitMQ. The Notification service consumes them and records each `eventId` in its `ProcessedDomainEvents` table (inbox pattern). Settings are in the `MessageBusParameters` section of each API's `appsettings.Development.json`.

| Item     | Value                                                                                                             |
| -------- | ----------------------------------------------------------------------------------------------------------------- |
| Exchange | `eems.expense.events` (topic, durable)                                                                            |
| Queue    | `eems.notification.expense-events` (durable, bound with `expense.*`)                                              |
| Routing  | `expense.submitted`, `expense.approved`, `expense.rejected`                                                       |
| Body     | JSON: `eventId`, `eventName`, `tenantId`, `expenseId`, `approvalId`, `userMessage`, `triggeredById`, `occurredAt` |

Delivery is at least once, so an already processed `eventId` is skipped.

## Migrations

Programs apply automatically the necessary database migrations for each service. This ensures that the database schema is up-to-date with the application's requirements.

Manual migration create/apply in Expense service:

```sh
cd expense/EEMS.Expense.Infrastructure
dotnet ef migrations add Initial_Migration -s ../EEMS.Expense.API
dotnet ef database update -s ../EEMS.Expense.API
```

Manual migration create/apply in Notification service:

```sh
cd notification/EEMS.Notification.Infrastructure
dotnet ef migrations add Initial_Migration -s ../EEMS.Notification.API -o Persistence/Migrations
dotnet ef database update -s ../EEMS.Notification.API
```
