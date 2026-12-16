# DeployBoard
One dashboard for deployment and pipeline health.

## Status: v0.1 demo
What works today:
- Static web demo (`src/deployboard-web/index.html`): health cards from demo data.
- ASP.NET Core 8 API (`src/DeployBoard.Api`): `GET /api/deployments` returns seed data.

Not built yet (roadmap): Angular UI, PostgreSQL, live Kubernetes client,
multi-tenant RBAC/login, audit log, Terraform/Helm, Grafana metrics.

## Run locally
docker compose up --build
Web: http://localhost:4200  API: http://localhost:5000/api/deployments

Built by Arhat Notey — Full Stack Developer (.NET | Angular | Azure DevOps)
