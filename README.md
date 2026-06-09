# Sentinel Integration Test Repository — SonarQube

**⚠️ This repository is intentionally vulnerable for testing.**

This repository contains deliberately flawed C# code with security and quality issues for testing Sentinel's **SonarQube scanner integration**. It is NOT a real application and should NEVER be used in production.

## Purpose

- Test positive cases: Real code quality issues that SonarQube detects and Sentinel should remediate
- Test negative cases: Already-fixed or false positive issues
- Validate LLM reasoning: Verify Sentinel generates correct security fixes
- Integration testing: Verify end-to-end workflow (detect → plan → code → git → PR)

## Intentionally Flawed Code Sections

| File | Issue | Rule | Severity | Test Purpose |
|---|---|---|---|---|
| `VulnerableApp.cs` | SQL injection with string interpolation | S3649 | CRITICAL | POSITIVE: Detects real security issue |
| `VulnerableApp.cs` | Hardcoded credential | S2068 | HIGH | POSITIVE: Detects secret in code |
| `VulnerableApp.cs` | Unused variable | S1481 | MINOR | POSITIVE: Detects code smell |
| `VulnerableApp.cs` | Duplicate code | S1764 | MAJOR | POSITIVE: Detects maintainability issue |
| `SecureApp.cs` | Parameterized queries | — | — | NEGATIVE: Shows remediation |
| `SecureApp.cs` | Environment variables for secrets | — | — | NEGATIVE: Shows best practices |

## Test Scenarios

### Scenario 1: Positive Case (Real Issues)
```bash
# SonarQube scans VulnerableApp.cs and finds:
# - SQL injection (CRITICAL)
# - Hardcoded credential (HIGH)
# - Code smells (MINOR)
# Expected: Sentinel detects all, generates fixes, creates PR
```

### Scenario 2: Negative Case (Already Fixed)
```bash
# SonarQube scans SecureApp.cs and finds: no issues
# Expected: Sentinel scans, finds clean status, reports remediation complete
```

## Files

```
├── VulnerableApp.cs          # Flawed: SQL injection, hardcoded secrets, code smells
├── SecureApp.cs              # Fixed: Parameterized queries, env vars, clean code
├── UnitTests.cs              # Test cases (can have issues too for testing)
└── README.md                 # This file
```

## How to Use This Repo

**For Sentinel Integration Testing:**

```bash
# Clone or reference this repo in integration tests
# Tests will:
# 1. Read fixture from mocks/sonar_findings.json (positive case)
# 2. Read fixture from mocks/sonar_findings_already_fixed.json (negative case)
# 3. Create branches like fix/sonar-sql-injection-001
# 4. Generate code changes (VulnerableApp.cs → SecureApp.cs)
# 5. Open PR for validation
```

**For Manual Testing:**

```bash
# Run SonarQube locally
dotnet sonarscanner begin /k:sentinel-test-sonar
dotnet build
dotnet sonarscanner end

# Expected: Multiple issues reported in VulnerableApp.cs
```

## Security Issues Explained

### SQL Injection (CRITICAL)
```csharp
// BAD
string query = $"SELECT * FROM users WHERE id = {input}";
cursor.execute(query);

// GOOD
cursor.execute("SELECT * FROM users WHERE id = @id", (input));
```

### Hardcoded Credential (HIGH)
```csharp
// BAD
const string API_KEY = "hardcoded-api-key-12345";

// GOOD
string apiKey = Environment.GetEnvironmentVariable("API_KEY");
```

## Security Notes

- ✅ This is a **test-only** repository, separate from production code
- ✅ Code issues are intentional for testing purposes
- ✅ The repo contains NO real secrets (dummy credentials only)
- ❌ DO NOT copy this code pattern to real applications
- ❌ DO NOT deploy code from this repository to production

## Repository Lifecycle

This repo is created and maintained specifically for Sentinel integration testing. It is:
- ✅ Public (for testing, no real secrets)
- ✅ Read-only (tests fork it, never push directly)
- ✅ Immutable (issues stay, intentionally)

See also: [Sentinel Integration Testing Guide](../../docs/integration-testing.md)
