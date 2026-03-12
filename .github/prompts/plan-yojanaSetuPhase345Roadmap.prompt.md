## Plan: Phase 3–5 Product Expansion

This draft plan maps directly to your current implementation and prioritizes eligibility outcomes over generic listing. Existing assets to preserve and enhance include the current matching endpoint and handler in [src/YojanaSetu.API/Endpoints/SchemesEndpoints.cs](src/YojanaSetu.API/Endpoints/SchemesEndpoints.cs) and [src/YojanaSetu.Application/Features/Schemes/Queries/MatchSchemes/MatchSchemesQueryHandler.cs](src/YojanaSetu.Application/Features/Schemes/Queries/MatchSchemes/MatchSchemesQueryHandler.cs), ingestion metadata in [src/YojanaSetu.Domain/Entities/Scheme.cs](src/YojanaSetu.Domain/Entities/Scheme.cs), and mobile eligibility/results/favorites flows under [src/YojanaSetu.Mobile/Views/Pages](src/YojanaSetu.Mobile/Views/Pages). The roadmap below upgrades what exists, fills the missing backend personalization/search/discovery layers, and then extends UX, notifications, and admin operations in dependency order.

**Steps**
1. Phase 3A: Harden and formalize the Eligibility Engine (most important)
   - Extract scoring/rules from MatchSchemesQueryHandler into a dedicated service in Application/Services/Eligibility as SchemeEligibilityService.
   - Introduce explicit request/response contracts: UserProfile input and EligibleSchemes output with MatchScore and WhyEligible.
   - Keep current endpoint behavior backward compatible while adding dedicated POST eligible API route in [src/YojanaSetu.API/Endpoints/SchemesEndpoints.cs](src/YojanaSetu.API/Endpoints/SchemesEndpoints.cs).
   - Enhance logic with weighted scoring and structured reject reasons; persist no user data yet in this sub-step.
   - Add unit tests for core rule scenarios in the Application test project location used by your repo conventions.

2. Phase 3B: Add minimal user/profile foundation required by eligibility and favorites
   - Add domain entities User and UserProfile in [src/YojanaSetu.Domain/Entities](src/YojanaSetu.Domain/Entities).
   - Extend DbContext and configurations in [src/YojanaSetu.Persistence/ApplicationDbContext.cs](src/YojanaSetu.Persistence/ApplicationDbContext.cs) and [src/YojanaSetu.Persistence/Configurations](src/YojanaSetu.Persistence/Configurations).
   - Create migration for Users and UserProfiles in [src/YojanaSetu.Persistence/Migrations](src/YojanaSetu.Persistence/Migrations).
   - Add minimal user/profile APIs (create/update/get profile) in API endpoints and corresponding MediatR handlers in Application.
   - Align eligibility API to optionally consume saved profile by UserId, with request override support.

3. Phase 3C: Implement backend Favorites (upgrade existing mobile-local favorites)
   - Add UserFavorite entity/table and mapping with unique constraint UserId + SchemeId.
   - Implement POST favorite, GET favorites, DELETE favorite by scheme id endpoints.
   - Add Application commands/queries for favorites CRUD and profile-linked retrieval.
   - Update mobile service layer to call backend favorites first, with existing SQLite bookmark in [src/YojanaSetu.Mobile/Data/Cache/SchemeCacheRepository.cs](src/YojanaSetu.Mobile/Data/Cache/SchemeCacheRepository.cs) as offline fallback.
   - Add one-time reconciliation strategy: merge local bookmarks to backend when user profile is established.

4. Phase 4A: Search + Categories discovery APIs
   - Add PostgreSQL full-text search support on schemes (NameEnglish, DescriptionEnglish, BenefitsEnglish, Ministry, Category) via migration and indexed tsvector strategy.
   - Implement GET search API with ranking and pagination in Schemes endpoints and Application query handlers.
   - Add categories endpoints: GET categories and GET schemes by category.
   - Normalize category presentation while preserving existing scheme Category field from ingestion.
   - Update mobile API service and cache contracts to consume new search/categories endpoints.

5. Phase 4B: Trending schemes and view tracking
   - Add SchemeView aggregate/table with SchemeId, Date, Count.
   - Record a view event when detail is opened (API endpoint invoked by mobile detail page).
   - Add GET trending API returning top schemes by recent window.
   - Connect mobile result/home modules to show trending list and cache it offline.

6. Phase 4C: Mobile UX enhancement aligned to new backend capabilities
   - Add dedicated Home screen with requested cards and navigation entry in [src/YojanaSetu.Mobile/AppShell.xaml](src/YojanaSetu.Mobile/AppShell.xaml) and route wiring in [src/YojanaSetu.Mobile/AppShell.xaml.cs](src/YojanaSetu.Mobile/AppShell.xaml.cs).
   - Reuse existing EligibilityPage and ResultsPage, but bind to new eligibility response model (score + reason + apply + favorite).
   - Extend SQLite cache models for top schemes, categories, and last eligibility results in [src/YojanaSetu.Mobile/Models/Cache](src/YojanaSetu.Mobile/Models/Cache).
   - Implement stale-while-revalidate behavior for low-connectivity scenarios.

7. Phase 5A: Notification pipeline (FCM end-to-end)
   - Keep current Android notification scaffolding in [src/YojanaSetu.Mobile/Platforms/Android/FirebaseMessagingService.cs](src/YojanaSetu.Mobile/Platforms/Android/FirebaseMessagingService.cs), but add backend device token registration linked to UserId.
   - Add backend notification trigger jobs for new scheme, deadline nearing, and state-specific release.
   - Ensure NotificationService initialization is invoked in app startup flow and token refresh is persisted.

8. Phase 5B: Admin dashboard (React + .NET API)
   - Add new admin frontend project at repository root (admin app) and admin API endpoints in existing backend.
   - Build screens for scheme verification, parser correction, manual scheme add/edit, and approval workflow.
   - Gate admin endpoints via role-based checks on the minimal user model extension.
   - Surface ingestion health, crawl failures, and pending approvals from DataIngestion metadata.

9. Phase 5C: Later enhancements placeholders (crawl intelligence + AI assist)
   - Add crawler observability hooks for content diff, schema-change alerts, and crawl-failure alerts in DataIngestion jobs/services.
   - Add AI parsing/matching extension point (no heavy model integration yet) that converts free text profile into UserProfile attributes before eligibility scoring.
   - Keep this as non-blocking extension after admin and notifications are stable.

**Verification**
- Backend compile and migration
  - dotnet build YojanaSetu.sln -c Debug
  - dotnet ef database update --project src/YojanaSetu.Persistence/YojanaSetu.Persistence.csproj --startup-project src/YojanaSetu.API/YojanaSetu.API.csproj --context ApplicationDbContext
- API contract smoke tests
  - eligible API returns scored reasons
  - favorites CRUD returns user-bound list
  - search API returns ranked results for category/ministry keywords
  - categories API returns expected canonical set
  - trending API reflects detail-open events
- Mobile smoke tests
  - home cards navigation works
  - eligibility results show score/reason/apply/favorite
  - offline cache serves top schemes/categories/last eligibility when network is off
  - favorites sync between local cache and backend
- Notifications/admin
  - token registration and push send path validated in dev
  - admin can approve/edit a crawled scheme and see change reflected in mobile/API

**Decisions**
- Decision: treat existing eligibility query as baseline and enhance it rather than replacing it, to avoid breaking current mobile flow.
- Decision: introduce minimal user/profile first, before backend favorites/search personalization, because favorites, push tokens, and profile-based eligibility all depend on user identity.
- Decision: keep mobile local favorites/cache as offline fallback and progressively sync to backend to protect existing user experience.
- Decision: build search/categories/trending before admin dashboard so admin has stable domain and analytics surfaces to manage.
