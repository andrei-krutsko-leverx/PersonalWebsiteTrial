# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NET 9.0.

## Table of Contents

- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [PersonalWebsiteTrial.csproj](#personalwebsitetrialcsproj)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)


## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>⚙️&nbsp;PersonalWebsiteTrial.csproj</b><br/><small>.NETFramework,Version=v4.8.1</small>"]
    click P1 "#personalwebsitetrialcsproj"

```

## Project Details

<a id="personalwebsitetrialcsproj"></a>
### PersonalWebsiteTrial.csproj

#### Project Info

- **Current Target Framework:** .NETFramework,Version=v4.8.1
- **Proposed Target Framework:** net8.0
- **SDK-style**: False
- **Project Kind:** Wap
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 77
- **Lines of Code**: 551

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["PersonalWebsiteTrial.csproj"]
        MAIN["<b>⚙️&nbsp;PersonalWebsiteTrial.csproj</b><br/><small>.NETFramework,Version=v4.8.1</small>"]
        click MAIN "#personalwebsitetrialcsproj"
    end

```

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| bootstrap | Explicit | 5.3.3 |  | ✅Compatible |
| jQuery | Explicit | 3.7.1 |  | ✅Compatible |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | Explicit | 2.0.1 |  | NuGet package functionality is included with framework reference |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| bootstrap | 5.3.3 |  | [PersonalWebsiteTrial.csproj](#personalwebsitetrialcsproj) | ✅Compatible |
| jQuery | 3.7.1 |  | [PersonalWebsiteTrial.csproj](#personalwebsitetrialcsproj) | ✅Compatible |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 2.0.1 |  | [PersonalWebsiteTrial.csproj](#personalwebsitetrialcsproj) | NuGet package functionality is included with framework reference |

