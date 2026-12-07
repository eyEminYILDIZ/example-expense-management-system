-- The first database (expense_db) and its user (expense_user) are created by
-- POSTGRES_DB / POSTGRES_USER in docker-compose.yaml.
-- The second database gets its own dedicated user, isolated from the first one.

CREATE USER notification_user WITH PASSWORD 'notification_pass';
CREATE DATABASE notification_db OWNER notification_user;

-- Only the owner may connect to each database.
REVOKE CONNECT ON DATABASE notification_db FROM PUBLIC;
REVOKE CONNECT ON DATABASE expense_db FROM PUBLIC;
GRANT CONNECT ON DATABASE expense_db TO expense_user;
