# Security Rules

Always loaded. Security is not optional to keep sample code short — a
shorter insecure example is a worse example, always.

- Never commit secrets, connection strings, API keys, or certificates.
  Local dev uses `dotnet user-secrets` or `.env` files that are gitignored;
  deployed environments use Azure Key Vault + managed identity.
- Authentication: OpenID Connect / JWT bearer tokens validated against a
  real identity provider. Never hand-roll password hashing, token
  generation, or session management.
- Authorization: explicit policy-based checks (`[Authorize(Policy = "...")]`
  or `.RequireAuthorization("...")`), not string role checks scattered
  through business logic.
- CORS: explicit origin allow-lists. Never `AllowAnyOrigin()` combined with
  `AllowCredentials()`.
- All user input is validated server-side regardless of client-side
  validation. Never trust the Angular form validators as the security boundary.
- SQL injection: parameterize everything (see `database.md`). XSS: rely on
  Angular's default sanitization; any `bypassSecurityTrust*` call needs a
  one-line comment justifying why the value is genuinely trusted.
- Log security-relevant events (auth failures, authorization denials) without
  logging the credentials/tokens involved.
- Rate-limit public-facing, unauthenticated endpoints.
- See `.claude/skills/security/SKILL.md` for the full OWASP-aligned checklist.
