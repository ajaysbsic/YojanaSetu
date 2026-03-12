# YojanaSetu Phase 1 Backend

## Stack
- .NET 8 Web API (Minimal APIs)
- Clean Architecture (API, Application, Domain, Infrastructure, Persistence)
- PostgreSQL + EF Core
- MediatR + FluentValidation + AutoMapper

## Run with Docker
```bash
docker compose up --build
```

API: http://localhost:5000

## Run locally
1. Start PostgreSQL on `localhost:5432`.
2. Update connection string in `src/YojanaSetu.API/appsettings.Development.json` if needed.
3. Run API:
```bash
dotnet run --project src/YojanaSetu.API
```

## Migrations
```bash
dotnet ef migrations add InitialCreate --project src/YojanaSetu.Persistence --startup-project src/YojanaSetu.API
dotnet ef database update --project src/YojanaSetu.Persistence --startup-project src/YojanaSetu.API
```

## Endpoints
- `GET /api/schemes`
- `GET /api/schemes/{id}`
- `POST /api/schemes/match`

## Sample Match Request
```json
{
  "age": 28,
  "income": 250000,
  "gender": "Female",
  "category": "OBC",
  "state": "Rajasthan",
  "isFarmer": false,
  "isStudent": false,
  "isDisabled": false,
  "isBusinessOwner": false
}
```

## Phase 2 Mobile (MAUI)

### Project
- `src/YojanaSetu.Mobile`
- MVVM using `CommunityToolkit.Mvvm`
- Targets Android + iOS (plus Windows/MacCatalyst from MAUI template)

### Implemented Features
- Dark theme with ResourceDictionary tokens:
  - Background `#0F172A`
  - Card `#1E293B`
  - Primary `#3B82F6`
  - Text `#FFFFFF`
  - Secondary Text `#CBD5E1`
- Runtime language switching with RESX (`Strings.en.resx`, `Strings.hi.resx`) + Preferences persistence
- Step-based eligibility form with progress bar, dropdowns, toggles, and input validation
- API service layer with `HttpClient`:
  - `MatchSchemesAsync`
  - `GetSchemeDetailsAsync`
- Results page with modern card layout, bookmark toggle, WhatsApp share hook, and fade animation
- Scheme detail page with description, benefits, required documents, and apply action
- SQLite offline cache for matched schemes + bookmark state
- Android notification scaffolding for FCM flow (placeholder `google-services.json` included)

### Mobile API Base URLs
- Config files:
  - `src/YojanaSetu.Mobile/appsettings.json`
  - `src/YojanaSetu.Mobile/appsettings.Development.json`
- Environment/platform-aware resolver in `ApiBaseUrlResolver`
  - Android emulator uses `10.0.2.2`

### FCM Note
- Replace `src/YojanaSetu.Mobile/Platforms/Android/google-services.json` placeholder with real Firebase config.
- Current implementation includes Android service/channel scaffolding and token placeholder flow.

## Phase 3 Production Readiness

### App Icon and Splash
- Updated with modern dark style + bridge motif + Indian tricolor accents:
  - `src/YojanaSetu.Mobile/Resources/AppIcon/appicon.svg`
  - `src/YojanaSetu.Mobile/Resources/AppIcon/appiconfg.svg`
  - `src/YojanaSetu.Mobile/Resources/Splash/splash.svg`

### Android Release Configuration
- Enabled in `src/YojanaSetu.Mobile/YojanaSetu.Mobile.csproj` for `Release|net10.0-android`:
  - ProGuard (`AndroidEnableProguard=true`)
  - R8 (`AndroidLinkTool=r8`)
  - AAB package (`AndroidPackageFormat=aab`)
- App versioning set as:
  - `ApplicationDisplayVersion=1.0.0`
  - `ApplicationVersion=10000`
- Signing is enabled automatically when keystore properties are provided:
  - `AndroidSigningKeyStore`
  - `AndroidSigningStorePass`
  - `AndroidSigningKeyAlias`
  - `AndroidSigningKeyPass`

## Phase 5B Admin Dashboard

- Project path: `admin-dashboard`
- Start locally:

```bash
cd admin-dashboard
npm install
npm run dev
```

- API routes are role-gated and require `x-admin-user-id` header.
- Bootstrap note: first created user is assigned `Admin` role.

## Phase 5C Observability + AI Profile Extraction

### Ingestion Observability
- Ingestion runs are logged in `ingestion_run_logs` with:
  - source/job name
  - fetched/inserted/updated/unchanged counts
  - schema drift and content drift flags
  - failure reason for unsuccessful runs
- Admin health endpoint now includes:
  - `recentRuns`
  - `schemaAlerts`
  - merged `crawlFailures` from stale sources and failed runs

### Free-text Eligibility
- New endpoint: `POST /api/schemes/eligible-text`
- Input:

```json
{
  "userId": "optional-guid",
  "profileText": "Age 29, annual income 250000, male farmer from Uttar Pradesh, category OBC"
}
```

- Output: same scored eligibility list as `/api/schemes/eligible`.
