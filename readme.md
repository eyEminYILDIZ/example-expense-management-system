# Example - Enterprise Expense Management System

`docker-compose.yaml` starts the whole system: both APIs and the infrastructure services they depend on. Only Docker is required.

```bash
docker compose up --build
```

`--build` rebuilds the API images, so code changes are not left out.

- Expense API: http://localhost:5001/swagger
- Notification API: http://localhost:5002/swagger

## Services

| Service                                      | Address                                            | Credentials                                                         |
| -------------------------------------------- | -------------------------------------------------- | ------------------------------------------------------------------- |
| **postgres** (16-alpine)                     | `localhost:5432`                                   | user `expense_user`, password `expense_pass`, database `expense_db` |
| **pgadmin**                                  | http://localhost:5050                              | `admin@example.com` / `admin`                                       |
| **rabbitmq** (management image, UI included) | AMQP: `localhost:5672`, UI: http://localhost:15672 | `guest` / `guest`                                                   |

## Databases

Postgres creates two databases, each with its own dedicated user:

| Database          | User                | Password            | Created by                                      |
| ----------------- | ------------------- | ------------------- | ----------------------------------------------- |
| `expense_db`      | `expense_user`      | `expense_pass`      | `POSTGRES_*` variables in `docker-compose.yaml` |
| `notification_db` | `notification_user` | `notification_pass` | `scripts/01-create-databases.sql`               |

Each user can connect only to its own database. To add or rename databases and users, edit the SQL file.

> Scripts in `scripts/` run only when the Postgres volume is first created. After changing them, recreate the volume with `docker compose down -v` and then `docker compose up -d`.

## Getting Started

```bash
docker compose up -d --build
```

Use `--build` after changing the code, otherwise the existing API images are reused.

To stop the services:

```bash
docker compose down
```

To remove everything, including volumes:

```bash
docker compose down -v
```

## APIs

Swagger UI is available only in the `Development` environment:

| API              | Swagger UI                    | Run without Docker                                     |
| ---------------- | ----------------------------- | ------------------------------------------------------ |
| Expense API      | http://localhost:5001/swagger | `dotnet run --project expense/EEMS.Expense.API`        |
| Notification API | http://localhost:5002/swagger | `dotnet run --project notification/EEMS.Notification.API` |

The APIs serve plain HTTP and run in the `Development` environment in Docker too.

To run an API with `dotnet run`, start only the dependencies first, so the ports 5001 and 5002 stay free:

```bash
docker compose up -d postgres rabbitmq pgadmin
```

To call protected endpoints, click **Authorize** and paste the JWT without the `Bearer` prefix.

## Notes

- Each service has a persistent volume, so data is kept even if the containers are removed.
- Postgres and RabbitMQ have healthchecks. pgAdmin starts after Postgres is healthy.
- The usernames and passwords are example values. In a real environment, move them to a `.env` file and change them.
- When adding a server in pgAdmin, use `postgres` as the host, not `localhost`. Both run on the same Docker network, so they reach each other by service name.

## Messaging

The Expense service reads pending domain events from its outbox table and publishes them to RabbitMQ. The Notification service consumes them and records each `eventId` in its `ProcessedDomainEvents` table (inbox pattern). Settings are in the `MessageBusParameters` section of each API's `appsettings.Development.json`.

| Item     | Value                                                                  |
| -------- | ---------------------------------------------------------------------- |
| Exchange | `eems.expense.events` (topic, durable)                                 |
| Queue    | `eems.notification.expense-events` (durable, bound with `expense.*`)   |
| Routing  | `expense.submitted`, `expense.approved`, `expense.rejected`            |
| Body     | JSON: `eventId`, `eventName`, `expenseId`, `approvalId`, `userMessage`, `triggeredById`, `occurredAt` |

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
