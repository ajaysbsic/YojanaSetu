## Plan: Phase 2 MAUI App Integration

This Phase‑2 plan builds YojanaSetu.Mobile as a production-ready MVP client for your completed Phase‑1 backend, preserving your MVVM direction and adding bilingual UX, eligibility flow, results/detail experiences, and offline cache. It links directly to live API contracts already implemented in [src/YojanaSetu.API/Contracts/MatchSchemesRequest.cs](src/YojanaSetu.API/Contracts/MatchSchemesRequest.cs), [src/YojanaSetu.API/Endpoints/SchemesEndpoints.cs](src/YojanaSetu.API/Endpoints/SchemesEndpoints.cs), and [src/YojanaSetu.Application/Features/Schemes/Dtos/SchemeDto.cs](src/YojanaSetu.Application/Features/Schemes/Dtos/SchemeDto.cs). Based on your decisions, the plan uses environment-switched base URLs, sqlite-net-pcl for caching, and includes Android FCM setup in this phase (with iOS notifications deferred).

**Steps**
1. Create MAUI project and solution wiring
- Add project at [src/YojanaSetu.Mobile/YojanaSetu.Mobile.csproj](src/YojanaSetu.Mobile/YojanaSetu.Mobile.csproj) targeting Android+iOS.
- Add to [YojanaSetu.sln](YojanaSetu.sln) and keep folder convention aligned with existing src layout.
- Install CommunityToolkit.Mvvm and enable MVVM scaffolding via viewmodels + DI in [src/YojanaSetu.Mobile/MauiProgram.cs](src/YojanaSetu.Mobile/MauiProgram.cs).

2. Establish app architecture linked to Phase‑1 contracts
- Create mobile API models mirroring backend request/response:
  - [src/YojanaSetu.Mobile/Models/Api/MatchSchemesRequest.cs](src/YojanaSetu.Mobile/Models/Api/MatchSchemesRequest.cs)
  - [src/YojanaSetu.Mobile/Models/Api/SchemeDto.cs](src/YojanaSetu.Mobile/Models/Api/SchemeDto.cs)
- Add app-level entities for local cache/bookmarks if needed:
  - [src/YojanaSetu.Mobile/Models/Cache/CachedScheme.cs](src/YojanaSetu.Mobile/Models/Cache/CachedScheme.cs)
- Define navigation and page/viewmodel mapping in [src/YojanaSetu.Mobile/AppShell.xaml](src/YojanaSetu.Mobile/AppShell.xaml).

3. Implement premium dark theme with ResourceDictionary
- Add color tokens in [src/YojanaSetu.Mobile/Resources/Styles/Colors.xaml](src/YojanaSetu.Mobile/Resources/Styles/Colors.xaml) using:
  - Background #0F172A, Card #1E293B, Primary #3B82F6, Text White, Secondary #CBD5E1.
- Add shared controls/card styling in [src/YojanaSetu.Mobile/Resources/Styles/Styles.xaml](src/YojanaSetu.Mobile/Resources/Styles/Styles.xaml).
- Merge dictionaries in [src/YojanaSetu.Mobile/App.xaml](src/YojanaSetu.Mobile/App.xaml) and default app theme to dark.
- Set Hindi font registration and usage via MAUI font config in [src/YojanaSetu.Mobile/MauiProgram.cs](src/YojanaSetu.Mobile/MauiProgram.cs).

4. Add localization (English/Hindi) with runtime switching + persistence
- Create RESX resources:
  - [src/YojanaSetu.Mobile/Resources/Strings/Strings.en.resx](src/YojanaSetu.Mobile/Resources/Strings/Strings.en.resx)
  - [src/YojanaSetu.Mobile/Resources/Strings/Strings.hi.resx](src/YojanaSetu.Mobile/Resources/Strings/Strings.hi.resx)
- Add localization service + culture switcher:
  - [src/YojanaSetu.Mobile/Services/Localization/ILocalizationService.cs](src/YojanaSetu.Mobile/Services/Localization/ILocalizationService.cs)
  - [src/YojanaSetu.Mobile/Services/Localization/LocalizationService.cs](src/YojanaSetu.Mobile/Services/Localization/LocalizationService.cs)
- Persist selected language using Preferences and apply at app startup in [src/YojanaSetu.Mobile/App.xaml.cs](src/YojanaSetu.Mobile/App.xaml.cs).
- Add language selection UI in onboarding/settings page:
  - [src/YojanaSetu.Mobile/Views/Pages/LanguagePage.xaml](src/YojanaSetu.Mobile/Views/Pages/LanguagePage.xaml)
  - [src/YojanaSetu.Mobile/ViewModels/LanguageViewModel.cs](src/YojanaSetu.Mobile/ViewModels/LanguageViewModel.cs).

5. Build eligibility questionnaire page (step-based)
- Create page + VM:
  - [src/YojanaSetu.Mobile/Views/Pages/EligibilityPage.xaml](src/YojanaSetu.Mobile/Views/Pages/EligibilityPage.xaml)
  - [src/YojanaSetu.Mobile/ViewModels/EligibilityViewModel.cs](src/YojanaSetu.Mobile/ViewModels/EligibilityViewModel.cs)
- Implement:
  - Step progress bar (question index/total),
  - State/category dropdowns,
  - Toggle controls for farmer/student/disabled/business owner,
  - Input validation mirroring backend constraints from [src/YojanaSetu.Application/Features/Schemes/Queries/MatchSchemes/MatchSchemesQueryValidator.cs](src/YojanaSetu.Application/Features/Schemes/Queries/MatchSchemes/MatchSchemesQueryValidator.cs).
- Use card layout and dark style tokens for all question cards.

6. Implement API service layer with configurable base URL
- Add options and env-aware resolver:
  - [src/YojanaSetu.Mobile/Configuration/ApiOptions.cs](src/YojanaSetu.Mobile/Configuration/ApiOptions.cs)
  - [src/YojanaSetu.Mobile/appsettings.json](src/YojanaSetu.Mobile/appsettings.json)
  - [src/YojanaSetu.Mobile/appsettings.Development.json](src/YojanaSetu.Mobile/appsettings.Development.json)
- Implement service:
  - [src/YojanaSetu.Mobile/Services/Api/ISchemeService.cs](src/YojanaSetu.Mobile/Services/Api/ISchemeService.cs)
  - [src/YojanaSetu.Mobile/Services/Api/SchemeService.cs](src/YojanaSetu.Mobile/Services/Api/SchemeService.cs)
- Include methods:
  - MatchSchemesAsync -> POST /api/schemes/match
  - GetSchemeDetailsAsync -> GET /api/schemes/{id}
- Add per-platform base URL policy (Android emulator, iOS simulator, local desktop) and timeout/error mapping.

7. Build results page with card UI + animation + bookmark/share
- Add:
  - [src/YojanaSetu.Mobile/Views/Pages/ResultsPage.xaml](src/YojanaSetu.Mobile/Views/Pages/ResultsPage.xaml)
  - [src/YojanaSetu.Mobile/ViewModels/ResultsViewModel.cs](src/YojanaSetu.Mobile/ViewModels/ResultsViewModel.cs)
- Card includes Name, short description, View Details action, bookmark icon.
- Add fade-in animation on result card appearance.
- Add WhatsApp share action hook from each scheme card (platform launcher intent/deeplink abstraction).

8. Build scheme detail page
- Add:
  - [src/YojanaSetu.Mobile/Views/Pages/SchemeDetailPage.xaml](src/YojanaSetu.Mobile/Views/Pages/SchemeDetailPage.xaml)
  - [src/YojanaSetu.Mobile/ViewModels/SchemeDetailViewModel.cs](src/YojanaSetu.Mobile/ViewModels/SchemeDetailViewModel.cs)
- Display full description, benefits, required documents (fallback text if not provided by API), and Apply button opening scheme ApplyUrl in system browser.

9. Integrate SQLite offline cache (sqlite-net-pcl)
- Add cache layer:
  - [src/YojanaSetu.Mobile/Data/Cache/ISchemeCacheRepository.cs](src/YojanaSetu.Mobile/Data/Cache/ISchemeCacheRepository.cs)
  - [src/YojanaSetu.Mobile/Data/Cache/SchemeCacheRepository.cs](src/YojanaSetu.Mobile/Data/Cache/SchemeCacheRepository.cs)
  - [src/YojanaSetu.Mobile/Data/Cache/CacheConstants.cs](src/YojanaSetu.Mobile/Data/Cache/CacheConstants.cs)
- Store last matched results + bookmarked schemes for offline retrieval.
- Results page should load cached data when network fails and clearly indicate cached mode.

10. Add Android FCM integration (Phase‑2 scope per your decision)
- Add Firebase config + packages for Android target:
  - [src/YojanaSetu.Mobile/Platforms/Android/google-services.json](src/YojanaSetu.Mobile/Platforms/Android/google-services.json)
  - [src/YojanaSetu.Mobile/Platforms/Android/MainApplication.cs](src/YojanaSetu.Mobile/Platforms/Android/MainApplication.cs)
  - [src/YojanaSetu.Mobile/Platforms/Android/FirebaseMessagingService.cs](src/YojanaSetu.Mobile/Platforms/Android/FirebaseMessagingService.cs)
- Add notification abstraction for cross-platform-safe usage:
  - [src/YojanaSetu.Mobile/Services/Notifications/INotificationService.cs](src/YojanaSetu.Mobile/Services/Notifications/INotificationService.cs)
  - [src/YojanaSetu.Mobile/Services/Notifications/AndroidNotificationService.cs](src/YojanaSetu.Mobile/Services/Notifications/AndroidNotificationService.cs)
- Implement token capture and local notification display for “new scheme added” events; backend-trigger integration can be finalized in Phase‑3.

11. End-to-end polish and documentation
- Update [README.md](README.md) with mobile setup (emulator base URLs, localization usage, offline behavior, Firebase setup prerequisites).
- Add quick manual test checklist for Android+iOS flows and API dependency expectations.

**Verification**
- Build and restore:
  - dotnet restore YojanaSetu.sln
  - dotnet build YojanaSetu.sln -c Debug
- Mobile functional checks:
  - Language switch EN/HI persists after app restart.
  - Eligibility validation blocks invalid inputs and submits valid payload.
  - MatchSchemesAsync calls backend and displays cards.
  - GetSchemeDetailsAsync opens detail page correctly.
  - Bookmark persists and cached results visible offline (airplane mode test).
  - WhatsApp share opens compose with scheme text/link.
  - Android FCM token is generated and test notification appears.
- Backend compatibility checks:
  - Payloads match [src/YojanaSetu.API/Contracts/MatchSchemesRequest.cs](src/YojanaSetu.API/Contracts/MatchSchemesRequest.cs).
  - Responses bind to mirrored DTO from [src/YojanaSetu.Application/Features/Schemes/Dtos/SchemeDto.cs](src/YojanaSetu.Application/Features/Schemes/Dtos/SchemeDto.cs).

**Decisions**
- Base URL: environment-switched (support Docker and local API profiles).
- Offline cache: sqlite-net-pcl.
- Notifications: include Android FCM setup in Phase‑2; iOS push stays out of MVP scope.

If you approve this draft, I’ll use it as the exact execution blueprint for Phase‑2 implementation.
