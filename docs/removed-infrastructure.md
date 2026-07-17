# Removed infrastructure — rollback reference

The Docker / Nginx / IaC implementation inherited from the project this repo was
duplicated from was removed before the first commit, so it can be re-implemented
from scratch. This file records everything that was removed, so any piece can be
restored or used as a reference later.

## Files and folders deleted

| Path | What it was |
|---|---|
| `docker-compose.yml` | App stack: `oes/site` (frontend), `oes/main`, `oes/order`, `oes/identity`, `oes/health-checker` services |
| `docker-compose.workers.yml` | Worker stack: `oes/invoice`, `oes/notificator` |
| `docker-compose.infra.yml` | Infra stack: LocalStack, Terraform (`hashicorp/terraform:1.15`, applying `./iac`), Postgres (`postgres:18-alpine`), Nginx reverse proxy (`nginx:1.29-alpine`) |
| `docker-compose.dcproj` | Visual Studio docker-compose project (was also referenced in `OverEngineeredShop.sln`) |
| `nginx/nginx.conf` | Reverse proxy config: routed `overengineeredshop.internal:44300` to the services under path prefixes (`/main`, `/order`, `/identity`, `/healthchecks`, `/invoice`, `/notificator`) with TLS |
| `src/services/*/Dockerfile`, `src/workers/*/Dockerfile` | Multi-stage builds: `mcr.microsoft.com/dotnet/sdk:10.0-alpine` (build) → `mcr.microsoft.com/dotnet/aspnet:10.0-alpine` (runtime), non-root `dotnet` user, curl healthcheck against `/<service>/health`, `EXPOSE 443` |
| `src/frontend/Dockerfile` | `node:24-alpine` build (`npm ci` + `vite build`) → `nginxinc/nginx-unprivileged:1.29-alpine` serving `dist/` on port 3000 |
| `src/frontend/nginx/` | Nginx config for the frontend container |
| `certificates/` | `mongo-ca.pem` (AWS RDS root CA bundle), `config.ext` (SAN config: `overengineeredshop.internal`, `localhost`), generated kestrel/nginx certs |
| `cli/generate-certs.sh` | OpenSSL script: generated root CA, signing request (`CN=overengineeredshop.internal`), nginx cert, and `kestrel-certificate.pfx` (password used in `ASPNETCORE_KESTREL__CERTIFICATES__DEFAULT__PASSWORD`) |
| `iac/` | Terraform for LocalStack: SQS queues (`EmailNotificationQueue`, `ProductStockQueue`, `InvoiceQueue`), S3 bucket (`oes-bucket`), SES template (`order-confirmed-template`) |
| `.dockerignore` (root) | Standard .NET dockerignore |

## References removed from kept files

- **`OverEngineeredShop.sln`** — `docker-compose.dcproj` project entry (GUID `BC3BE590-5519-4D12-BAD0-B3A507592AE0`) and its build-config lines.
- **Service/worker `.csproj` files** (Main, Order, IdentityServer, HealthChecker, InvoiceGenerator, Notificator) — removed:
  - `<DockerDefaultTargetOS>Linux</DockerDefaultTargetOS>`
  - `<DockerfileContext>..\..\..</DockerfileContext>`
  - `<DockerComposeProjectPath>..\docker-compose.dcproj</DockerComposeProjectPath>` (HealthChecker)
  - `<PackageReference Include="Microsoft.VisualStudio.Azure.Containers.Tools.Targets" Version="1.23.0" />`
  - `<Content Include="..\.dockerignore">` link item groups
- **`Properties/launchSettings.json`** (all 6 services/workers) — the `"Docker"` launch profile (`"commandName": "Docker"`, launch URL `{Scheme}://{ServiceHost}:5000/<service>/swagger`).
- **`README.md`** — the run instructions based on the old compose stacks and certificate setup.

## Kept on purpose (docker-ready, no implementation)

- `.env` — still contains the compose-oriented variables (`COMPOSE_PROJECT_NAME`, `NGINX_*`, `TERRAFORM_*`, `*_HOST_PATH`/`*_CONTAINER_PATH`, connection strings). Not committed to git.
- `src/frontend/.dockerignore`.
- `MONGO_CERTIFICATE_CONTAINER_PATH` is read by `src/services/OverEngineeredShop.Main/Program.cs` at startup — the new compose file must mount the Mongo CA bundle at that path (previously `/certificates/mongo-ca.pem`).
- Kestrel expects `ASPNETCORE_KESTREL__CERTIFICATES__DEFAULT__PATH` (previously `/certificates/kestrel-certificate.pfx`) when running with HTTPS in containers.

## Old port / URL map (for the new reverse proxy)

- Public entrypoint: `https://overengineeredshop.internal:44300` (nginx, TLS)
- Internal hosts: `oes.main.internal`, `oes.order.internal`, `oes.identity.internal`, `oes.notificator.internal`, `oes.invoice.internal`, `oes.health-checker.internal`, `oes.database.internal` (Postgres 5432), `oes.localstack.internal:4566`
- Frontend container listened on 3000; backend containers on 443 (Kestrel HTTPS) / 80.
