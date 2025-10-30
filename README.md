# Insurance Platform — Hexagonal Architecture (C#/.NET 8)

Two microservices following Ports & Adapters (Hexagonal):

- **PropostaService**: create/list/change status of insurance proposals.
- **ContratacaoService**: hire (contract) an approved proposal, storing the contract.

## How to run (Docker)

```bash
docker compose up --build
```

APIs:
- PropostaService: http://localhost:5001/swagger
- ContratacaoService: http://localhost:5002/swagger

## Local dev (no Docker)

Ensure PostgreSQL is running and update connection strings from `Program.cs` via env vars:
- `PROPOSTA_DB`, `CONTRATACAO_DB`

Run:
```bash
dotnet build
dotnet test
dotnet run --project src/Propostas/PropostaService.Api
dotnet run --project src/Contratacoes/ContratacaoService.Api
```

## Endpoints

### PropostaService
- `POST /propostas` — create proposal
- `GET /propostas` — list proposals
- `GET /propostas/{id}` — get proposal by id
- `GET /propostas/{id}/status` — get status
- `PATCH /propostas/{id}/status` — change status (EmAnalise|Aprovada|Rejeitada)

### ContratacaoService
- `POST /contratacoes` — create a contract for an **approved** proposal
- `GET /contratacoes` — list contracts
- `GET /contratacoes/{id}` — get by id

## Architecture

- Domain: entities + ports (repositories, gateways)
- Application: use cases (services) depending only on ports
- Infrastructure: EF Core and HTTP adapters for the ports
- Api: minimal APIs, DTOs in **Contracts**

## Tests

`dotnet test` runs MSTest unit tests covering critical paths.

## Notes

- DB: PostgreSQL via EF Core (Npgsql). Seed/migrations are omitted for brevity; run `db/sql/postgres_init.sql` to create dbs or use EF migrations.
- Idempotency: Contratacao forbids duplicate contracts per proposal using unique index and application check.
