---
name: docker
description: Dockerfiles and Docker Compose for .NET 10 and Angular 22 apps — multi-stage builds, image size/security, and local multi-container development. Use for containerizing an app or reviewing a Dockerfile/compose file.
user-invocable: true
---

# Docker Skill

## .NET multi-stage Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Api/Api.csproj", "src/Api/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
RUN dotnet restore "src/Api/Api.csproj"
COPY . .
RUN dotnet publish "src/Api/Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN adduser --disabled-password --gecos "" appuser
USER appuser
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Api.dll"]
```

- Copy `.csproj` files and `restore` before copying the rest of the source —
  maximizes Docker layer caching so dependency restore isn't re-run on every
  code change.
- Use the `aspnet` runtime image (not `sdk`) for the final stage — smaller
  attack surface, no build tools shipped to production.
- Run as a non-root user in the final image.
- Pin the exact major version (`10.0`) rather than `latest`.

## Angular multi-stage Dockerfile

```dockerfile
FROM node:22-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build -- --configuration production

FROM nginx:alpine AS final
COPY --from=build /app/dist/*/browser /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
```

- `npm ci` (not `npm install`) in CI/Docker builds for reproducible,
  lockfile-exact installs.
- Serve the built static output via `nginx` rather than `ng serve` in any
  non-local environment.

## Docker Compose for local development

```yaml
services:
  api:
    build: { context: ., dockerfile: src/Api/Dockerfile }
    ports: ["8080:8080"]
    environment:
      - ConnectionStrings__Default=Server=db;Database=Acme;User Id=sa;Password=${DB_PASSWORD};TrustServerCertificate=True
    depends_on:
      db: { condition: service_healthy }

  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - MSSQL_SA_PASSWORD=${DB_PASSWORD}
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P \"$$MSSQL_SA_PASSWORD\" -Q 'SELECT 1' || exit 1"]
      interval: 10s
      retries: 10

  frontend:
    build: { context: ./frontend }
    ports: ["4200:80"]
```

- Pass secrets (`DB_PASSWORD`) via a local `.env` file (gitignored), never
  hard-coded in `compose.yaml`.
- Use `depends_on` with a real `healthcheck`, not just a startup-order hint —
  the API shouldn't start migrating/connecting before SQL Server is actually
  ready to accept connections.

## Container security

- Scan images in CI (`docker scout`, Trivy, or your registry's built-in
  scanning) and fail the build on critical CVEs in base images.
- Never bake secrets into an image layer, even temporarily (a `COPY secret.txt`
  followed by `RUN rm secret.txt` still leaves it in an earlier layer).
