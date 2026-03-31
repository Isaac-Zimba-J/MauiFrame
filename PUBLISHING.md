# Publishing MauiFrame to NuGet.org

## Prerequisites

1. **.NET 10 SDK** — [download](https://dotnet.microsoft.com/download/dotnet/10.0)
2. **MAUI workload** (for `MauiFrame` only — not needed for `MauiFrame.Core`):
   ```bash
   dotnet workload install maui
   ```
3. **NuGet.org account** — [register](https://www.nuget.org/users/account/LogOn)
4. **NuGet API key** — [generate](https://www.nuget.org/account/apikeys)
   - Key name: `MauiFrame-publish`
   - Package owner: your username
   - Glob pattern: `MauiFrame*`
   - Expiry: 365 days

---

## Option A — Automated via GitHub Actions (Recommended)

### One-time setup

1. Push this repo to GitHub.
2. Go to **Settings → Secrets and variables → Actions → New repository secret**.
3. Add secret: `NUGET_API_KEY` = your NuGet API key.

### Release process

```bash
# 1. Bump versions in both csproj files
#    src/MauiFrame.Core/MauiFrame.Core.csproj  → <Version>1.0.1</Version>
#    src/MauiFrame/MauiFrame.csproj            → <Version>1.0.1</Version>

# 2. Commit and push
git add .
git commit -m "chore: bump to v1.0.1"
git push origin main

# 3. Create a GitHub Release
#    - Go to: https://github.com/Isaac-Zimba-J/MauiFrame/releases/new
#    - Tag: v1.0.1  (must match the version in csproj)
#    - Title: v1.0.1
#    - Describe changes from CHANGELOG.md
#    - Click "Publish release"

# The publish.yml workflow fires automatically:
#   ✓ Runs all 35 tests
#   ✓ Packs MauiFrame.Core.1.0.1.nupkg + .snupkg
#   ✓ Pushes both to NuGet.org
#   ✓ Attaches .nupkg as a release asset
```

---

## Option B — Manual publish from local machine

```bash
# 1. Clone and restore
git https://github.com/Isaac-Zimba-J/MauiFrame.git
cd MauiFrame
dotnet restore src/MauiFrame.Core/MauiFrame.Core.csproj

# 2. Run tests (no MAUI workload needed)
dotnet restore tests/MauiFrame.Core.Tests/MauiFrame.Core.Tests.csproj
dotnet run --project tests/MauiFrame.Core.Tests -c Release
# Expected: 35 passed, 0 failed

# 3. Build MauiFrame.Core
dotnet build src/MauiFrame.Core/MauiFrame.Core.csproj -c Release

# 4. Build MauiFrame (needs MAUI workload)
dotnet workload install maui
dotnet build src/MauiFrame/MauiFrame.csproj -c Release

# 5. Pack
dotnet pack src/MauiFrame.Core/MauiFrame.Core.csproj -c Release -o ./nupkgs
dotnet pack src/MauiFrame/MauiFrame.csproj           -c Release -o ./nupkgs

# 6. (Optional) Test your package locally before publishing
mkdir -p ~/local-nuget
cp ./nupkgs/*.nupkg ~/local-nuget/
dotnet nuget add source ~/local-nuget --name local

# In a test app: dotnet add package MauiFrame.Core --source local

# 7. Publish to NuGet.org
dotnet nuget push ./nupkgs/MauiFrame.Core.1.0.0.nupkg \
  --api-key YOUR_NUGET_API_KEY \
  --source https://api.nuget.org/v3/index.json

dotnet nuget push ./nupkgs/MauiFrame.1.0.0.nupkg \
  --api-key YOUR_NUGET_API_KEY \
  --source https://api.nuget.org/v3/index.json

# Push symbols too (enables source-stepping in debugger)
dotnet nuget push ./nupkgs/MauiFrame.Core.1.0.0.snupkg \
  --api-key YOUR_NUGET_API_KEY \
  --source https://api.nuget.org/v3/index.json
```

---

## Package validation checklist

Before publishing a new version, verify:

- [ ] Version bumped in **both** `.csproj` files
- [ ] `CHANGELOG.md` updated with release notes
- [ ] All 35 tests pass: `dotnet run --project tests/MauiFrame.Core.Tests`
- [ ] `MauiFrame.Core` builds: `dotnet build src/MauiFrame.Core -c Release`
- [ ] `MauiFrame` builds: `dotnet build src/MauiFrame -c Release` (needs MAUI workload)
- [ ] Package inspected: `unzip -l ./nupkgs/MauiFrame.Core.*.nupkg`

---

## Versioning rules (SemVer)

| Change type | Example | Version bump |
|---|---|---|
| New optional feature / new service | Add IAnalyticsService | **Minor** 1.0.0 → 1.1.0 |
| Bug fix, internal refactor | Fix RetryAsync token bug | **Patch** 1.0.0 → 1.0.1 |
| Interface method added | New param on INavigationService | **Major** 1.0.0 → 2.0.0 |
| BaseViewModel ctor param added | New required service | **Major** 1.0.0 → 2.0.0 |
| Existing behaviour changed | Error swallowing logic | **Major** 1.0.0 → 2.0.0 |

---

## Consumer install (once published)

```bash
# Core only (no MAUI UI dependency — for shared/test projects)
dotnet add package MauiFrame.Core

# Full package (MAUI app projects)
dotnet add package MauiFrame
```

```csharp
// MauiProgram.cs
builder
    .UseMauiApp<App>()
    .UseMauiFrame(options =>
    {
        options.ShowErrorsToUser  = true;
        options.DefaultErrorTitle = "Oops!";
        options.InitializeOnce    = true;
    });
```
