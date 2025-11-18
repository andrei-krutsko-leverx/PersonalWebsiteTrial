# .NET 8.0 Upgrade: PersonalWebsiteTrial (Big Bang Strategy)

## Overview

This scenario upgrades the `PersonalWebsiteTrial` ASP.NET WebForms project from .NET Framework 4.8.1 to .NET 8.0 using the Big Bang strategy. All project file changes, package removals, and code migrations are performed atomically in a single operation. The upgrade includes converting the project to SDK-style, removing incompatible packages, porting the UI to ASP.NET Core, and validating the build and tests.

**Progress**: 0/3 tasks complete (0%) ![0%](https://progress-bar.xyz/0)

## Tasks

### [▶] TASK-001: Verify prerequisites and prepare environment
**References**: Plan §Phase 0

- [▶] (1) Ensure all pending changes are committed to the `modernization_vs_copilot` branch (per Plan §Phase 0)
- [ ] (2) Verify .NET 8.0 SDK is installed and available on build agents (per Plan §Phase 0)
- [ ] (3) Update `global.json` if present and incompatible (per Plan §Phase 0)
- [ ] (4) Prerequisites confirmed (**Verify**)

### [ ] TASK-002: Atomic upgrade to .NET 8.0 and ASP.NET Core
**References**: Plan §Phase 1, Plan §Project.0001, Plan §Project.0002, Plan §NuGet.0003, Plan §Breaking Changes Catalog, Plan §Package Update Reference

- [ ] (1) Convert `PersonalWebsiteTrial.csproj` to SDK-style and set `<TargetFramework>net8.0</TargetFramework>` (per Plan §Project.0001, §Project.0002)
- [ ] (2) Remove `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` package (per Plan §NuGet.0003, §Package Update Reference)
- [ ] (3) Port ASP.NET WebForms UI to ASP.NET Core (Razor Pages, MVC, or Blazor) as required (per Plan §Phase 1, §Breaking Changes Catalog)
- [ ] (4) Refactor or replace all usages of `System.Web`, `HttpContext.Current`, and WebForms-specific APIs (per Plan §Breaking Changes Catalog)
- [ ] (5) Migrate configuration from `web.config` to `appsettings.json` and update authentication/authorization to ASP.NET Core Identity or equivalent (per Plan §Breaking Changes Catalog)
- [ ] (6) Restore all dependencies and build the solution (per Plan §Phase 1)
- [ ] (7) Fix all compilation errors introduced by framework and package changes (per Plan §Breaking Changes Catalog)
- [ ] (8) Solution builds with 0 errors (**Verify**)
- [ ] (9) Commit all upgrade changes with message: `chore(upgrade): migrate solution to net8.0 — SDK-style project conversion, package updates, WebForms -> ASP.NET Core porting changes` (**Verify**)

### [ ] TASK-003: Validate build and tests
**References**: Plan §Phase 2, Plan §Testing and Validation Strategy

- [ ] (1) Run all automated unit and integration tests (if any exist) (per Plan §Phase 2)
- [ ] (2) Fix any test failures resulting from the upgrade (per Plan §Phase 2, §Breaking Changes Catalog)
- [ ] (3) Re-run tests after fixes (per Plan §Phase 2)
- [ ] (4) All tests passed with 0 failures (**Verify**)
- [ ] (5) Solution builds with 0 errors and 0 critical warnings (**Verify**)
- [ ] (6) Security scan shows no high severity vulnerabilities in NuGet dependencies (per Plan §Success Criteria) (**Verify**)