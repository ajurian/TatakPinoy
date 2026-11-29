# app-configuration Specification

## Purpose

Keeps the database connection string in one config file beside the app, so moving to another SQL Server instance means editing one value and no code (NFR-02).

## Requirements

### Requirement: The connection string lives in one config file
The app SHALL read its connection string from one config file shipped beside the executable. Its default value SHALL be `Server=localhost;Database=TatakPinoy;Integrated Security=True;TrustServerCertificate=True`. No other file or class SHALL hold a connection string.

#### Scenario: Default config
- **WHEN** the app starts with the shipped config file
- **THEN** it connects to the `TatakPinoy` database on `localhost` with Windows authentication

#### Scenario: Edited config
- **WHEN** the server name in the config file is changed and the app restarted
- **THEN** the app connects to the new server, with no rebuild

### Requirement: A missing or broken config is reported clearly
When the config file is missing, unreadable or has no connection string, the app SHALL stop at startup with a message naming the file. It SHALL NOT crash later at the first query.

#### Scenario: Config missing
- **WHEN** the app starts and the config file is missing
- **THEN** it shows a message naming the missing config file and closes

### Requirement: The database is reachable at startup
At startup the app SHALL open one connection to check the database. If that fails, it SHALL show a message saying the database could not be reached and how to rebuild it with the create-and-seed script, then close.

#### Scenario: Database not built
- **WHEN** the app starts and the `TatakPinoy` database does not exist
- **THEN** it shows the could-not-reach message with the rebuild command and closes

### Requirement: Tests use their own database
The tests SHALL use the same connection string with the database name replaced by `TatakPinoy_Test`. They SHALL never connect to `TatakPinoy` (ADR-0005).

#### Scenario: Test connection
- **WHEN** an integration test opens a connection
- **THEN** the connection's database is `TatakPinoy_Test`
