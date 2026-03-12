## Plan: Phase 1 Backend Foundation

This draft plan sets up a complete .NET 8 backend for scheme discovery using Clean Architecture, PostgreSQL, MediatR, FluentValidation, and AutoMapper, then delivers matching endpoints, seed data, and Docker runtime. I incorporated your decisions: keep Infrastructure and Persistence separate, English required with Hindi optional, and seed data available in all environments. One constraint to note: the environment instruction requires Minimal APIs in the API layer, so I will implement controller-equivalent routes under /api/schemes using Minimal API route groups (same contract and behavior as your Prompt 6).

**Steps**
1. Scaffold solution and projects in [YojanaSetu.sln](YojanaSetu.sln) with:
- [src/YojanaSetu.API](src/YojanaSetu.API)
- [src/YojanaSetu.Application](src/YojanaSetu.Application)
- [src/YojanaSetu.Domain](src/YojanaSetu.Domain)
- [src/YojanaSetu.Infrastructure](src/YojanaSetu.Infrastructure)
- [src/YojanaSetu.Persistence](src/YojanaSetu.Persistence)
Then wire references with inward dependency flow (Domain ← Application ← Infrastructure/Persistence; API composes all).

2. Add NuGet dependencies and registrations:
- Application: MediatR, FluentValidation, AutoMapper.
- Persistence: EF Core + Npgsql + snake_case naming convention support.
- API: DI composition root, request validation pipeline, MediatR + AutoMapper scanning.

3. Create domain model for Scheme in [src/YojanaSetu.Domain](src/YojanaSetu.Domain):
- Add Scheme with requested fields (Id, bilingual fields, age/income bounds, eligibility booleans, state/category/gender, apply URL, CreatedAt).
- Add optional BaseEntity only for shared audit fields to keep model clean and extensible.

4. Implement persistence with EF Core in [src/YojanaSetu.Persistence](src/YojanaSetu.Persistence):
- Create ApplicationDbContext and DbSet<Scheme>.
- Add IEntityTypeConfiguration for Scheme with constraints, lengths, indexes, and snake_case table/column mapping.
- Add first migration and DB initialization strategy.

5. Build Application contracts and matching feature in [src/YojanaSetu.Application](src/YojanaSetu.Application):
- SchemeDto mapping profile.
- MatchSchemesQuery + validator + handler.
- LINQ eligibility rules:
  - Age and income within min/max bounds.
  - Gender/category/state exact or fallback Any/All.
  - Boolean flags enforced only when scheme requires true.
- Keep query SQL-translatable and efficient.

6. Expose API endpoints (controller-equivalent via Minimal APIs) in [src/YojanaSetu.API](src/YojanaSetu.API):
- POST /api/schemes/match
- GET /api/schemes/{id}
- GET /api/schemes
Include request/response models, validation, 200/400/404 status behavior, and consistent problem details payloads.

7. Add seed mechanism in Persistence/Infrastructure:
- Seed 20 schemes with bilingual data (English required, Hindi optional) including PM Kisan, PM Awas Yojana, Sukanya Samriddhi Yojana, Ayushman Bharat.
- Make seeding idempotent via unique business key and upsert-or-skip logic.
- Execute seed on startup in all environments as chosen.

8. Add Docker support:
- API Dockerfile at [src/YojanaSetu.API/Dockerfile](src/YojanaSetu.API/Dockerfile).
- Compose stack at [docker-compose.yml](docker-compose.yml) for API + PostgreSQL.
- Port mapping host 5000 to API container port, PostgreSQL healthcheck, persistent volume, and connection-string wiring.

9. Add baseline configuration/docs:
- appsettings + environment overrides for PostgreSQL.
- Quick run instructions in [README.md](README.md) for local and Docker startup, migrations, and sample API calls.

**Verification**
- Restore/build: `dotnet restore` and `dotnet build`.
- Migrations: `dotnet ef migrations add InitialCreate --project src/YojanaSetu.Persistence --startup-project src/YojanaSetu.API`.
- Run API locally: `dotnet run --project src/YojanaSetu.API`.
- Docker run: `docker compose up --build`.
- Endpoint checks:
  - GET /api/schemes returns seeded list.
  - GET /api/schemes/{id} returns 200 or 404.
  - POST /api/schemes/match returns filtered eligible schemes for test payloads.

**Decisions**
- Endpoint style: Minimal APIs (constraint-driven) with controller-equivalent routes and semantics.
- Layering: Infrastructure and Persistence remain separate projects.
- Localization: English mandatory, Hindi optional.
- Seed scope: enabled in all environments, idempotent.
- DB naming: snake_case globally for PostgreSQL consistency.

If you approve this draft, it is ready for implementation handoff exactly in this order.
