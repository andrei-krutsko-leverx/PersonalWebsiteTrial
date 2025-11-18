# .NET 8.0 Upgrade: Big Bang Migration Tasks

## Overview

This scenario upgrades a single ASP.NET Web Application project (`PersonalWebsiteTrial.csproj`) from .NET Framework 4.8.1 to .NET 8.0 using the **Big Bang Strategy**. All migration operations are performed atomically in one coordinated task, followed by comprehensive validation and a single commit.

**Progress**: 0/3 tasks complete (0%) ![0%](https://progress-bar.xyz/0)

## Tasks

### [▶] TASK-001: Verify prerequisites
**References**: Plan §Phase 0

- [▶] (1) Verify .NET 8.0 SDK is installed
- [ ] (2) Confirm no global.json restricts SDK version
- [ ] (3) Development environment is ready for migration (**Verify**)

### [ ] TASK-002: Perform atomic migration to .NET 8.0
**References**: Plan §Phase 1, Plan §Project-by-Project Migration Plans, Plan §Breaking Changes

- [ ] (1) Convert `PersonalWebsiteTrial.csproj` to SDK-style format per Plan §Project-by-Project Migration Plans
- [ ] (2) Update TargetFramework to `net8.0` in project file
- [ ] (3) Remove `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` package reference
- [ ] (4) Retain compatible packages: bootstrap 5.3.3, jQuery 3.7.1
- [ ] (5) Migrate configuration from Web.config to appsettings.json
- [ ] (6) Create Program.cs and configure ASP.NET Core hosting model
- [ ] (7) Update code for ASP.NET Core patterns and resolve all breaking changes per Plan §Breaking Changes
- [ ] (8) Restore dependencies and build project
- [ ] (9) Project builds with 0 errors and warnings (**Verify**)
- [ ] (10) Application starts successfully and home page loads (**Verify**)
- [ ] (11) All static resources (CSS, JS, images) load correctly (**Verify**)
- [ ] (12) All routes/endpoints are accessible (**Verify**)
- [ ] (13) Configuration values read correctly from appsettings.json (**Verify**)
- [ ] (14) No security vulnerabilities or deprecated packages (**Verify**)

### [ ] TASK-003: Commit migration changes
**References**: Plan §Source Control Strategy

- [ ] (1) Commit all migration changes with message: "Upgrade to .NET 8.0 (atomic migration, all changes applied and validated)"
- [ ] (2) Changes committed successfully (**Verify**)