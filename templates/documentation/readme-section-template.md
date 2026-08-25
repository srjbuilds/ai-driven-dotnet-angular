<!-- TEMPLATE — one section of a real project README. See
     .claude/skills/documentation/SKILL.md for the full README structure. -->

## <Service Name>

<Two to three sentences: what this service does and who/what depends on it.>

### Stack

See [`VERSION-MATRIX.md`](../VERSION-MATRIX.md) for exact versions.

### Local setup

```bash
docker compose up -d db
dotnet ef database update -p src/Infrastructure -s src/Api
dotnet run --project src/Api
```

### Running tests

```bash
dotnet test
```

### Architecture

<One paragraph + a Mermaid diagram if helpful. Link to `docs/architectures/`
for the full picture rather than re-explaining it here.>
