---
name: security
description: OWASP-aligned security practices — authentication (JWT/OAuth2/OIDC), authorization, secrets management (Azure Key Vault), HTTPS/CORS/CSRF/XSS/SQL-injection prevention, input validation, secure headers, rate limiting, and sensitive-data handling. Use for any auth, data-handling, or security-review task.
user-invocable: true
---

# Security Skill

This is the canonical reference behind `.claude/rules/security.md`. The AI
must never generate insecure authentication/authorization/data-handling code
to keep an example shorter — see `SECURITY.md` at the repo root.

## Authentication

- Use OpenID Connect / OAuth 2.0 against a real identity provider (Microsoft
  Entra ID, Auth0, Okta, etc.). Configure via `AddJwtBearer()` /
  `Microsoft.Identity.Web` — never write custom token issuance/validation logic.
- Store refresh tokens server-side or in secure, `HttpOnly`, `SameSite=Strict`
  cookies — never in `localStorage`/`sessionStorage` on the Angular side,
  where they're exposed to any XSS.
- Multi-factor authentication is the identity provider's responsibility, not
  something to be reimplemented in application code.

## Authorization

- Policy-based (`[Authorize(Policy = "...")]`, `.RequireAuthorization("...")`),
  defined centrally, not scattered role-string comparisons through handlers.
- Enforce authorization server-side on every request — never rely on the
  Angular app hiding a button as the actual access control.
- Apply the principle of least privilege to service-to-service auth
  (managed identities scoped to only the resources they need).

## Secrets management

- Local dev: `dotnet user-secrets` / gitignored `.env`. Never in
  `appsettings.json` or source control.
- Deployed: Azure Key Vault, referenced via configuration providers, accessed
  by the app via a managed identity — not a Key Vault access key.
- Rotate secrets on a schedule and immediately on suspected exposure; a
  leaked secret found in git history must be treated as compromised even
  after removal from the current commit (rotate it, don't just delete the line).

## Transport & headers

- HTTPS-only; HSTS enabled in production (`UseHsts()`).
- Explicit CORS origin allow-lists — never `AllowAnyOrigin()` with
  `AllowCredentials()`.
- Set standard security headers (`X-Content-Type-Options: nosniff`,
  `Referrer-Policy`, a real `Content-Security-Policy` for the Angular app,
  not just default browser behavior).

## Injection & XSS prevention

- SQL: parameterize everything via EF Core LINQ or `FromSqlInterpolated`;
  never string-concatenate user input into SQL (see `.claude/rules/database.md`).
- XSS: rely on Angular's default output sanitization. Any use of
  `bypassSecurityTrustHtml`/`bypassSecurityTrustUrl` etc. needs a one-line
  comment justifying why the source is genuinely trusted (e.g., server-rendered,
  sanitized markdown from a controlled CMS) — never for raw user input.
- CSRF: for cookie-based auth, use ASP.NET Core's built-in antiforgery token
  support; token-based (`Authorization: Bearer`) auth is inherently less
  CSRF-exposed since the token isn't automatically sent by the browser.

## Input validation & output handling

- Validate every request DTO server-side (FluentValidation) regardless of
  client-side validation — see `.claude/skills/web-api/SKILL.md`.
- Never log full request/response bodies that may contain PII/secrets;
  redact known-sensitive fields before logging.

## Rate limiting

Apply `Microsoft.AspNetCore.RateLimiting` policies to public/unauthenticated
endpoints (login, password reset, public search) to blunt brute-force and
scraping.

## Sensitive data protection

- Encrypt sensitive data at rest where the platform doesn't already do so
  transparently (Azure SQL's Transparent Data Encryption covers the database
  file; column-level encryption is a separate decision for especially
  sensitive fields like national ID numbers).
- Apply data minimization: don't collect, log, or retain more personal data
  than the feature actually needs.
