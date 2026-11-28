# Repository map

Monorepo: C# (.NET 10) + Python 3.12.

## Layout

- `src/dotnet/Company.slnx` - solution
  - `Company.Domain` - entities and invariants, no dependencies
  - `Company.Application` - use cases, interfaces for infrastructure
  - `Company.Infrastructure` - implementations (in-memory now, DB later)
  - `Company.Api` - minimal API endpoints, DI wiring
  - `Company.Tests` - xUnit tests
- `src/python` - package `company`, managed by uv
- `contracts` - shared schemas: proto, openapi, json schemas
- `deploy` - docker, k8s
- `docs/adr` - architecture decisions

## Rules

- Dependency direction: Domain <- Application <- Infrastructure <- Api. Never reverse.
- Contracts change first, then both language sides.
- Request/response records live next to endpoints.
- Domain invariants tested in Company.Tests; service logic tested with fake repositories.

## Commands

- Build: `dotnet build`
- Test: `dotnet test`
- Run API: `dotnet run --project src/dotnet/Company.Api --urls http://localhost:5080`
- Python: `cd src/python; uv sync; uv run pytest; uv run ruff check`
