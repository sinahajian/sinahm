# Deploy production on a main push

`.github/workflows/ci.yml` checks pull requests and pushes to `main`. It builds the
solution, executes both PostgreSQL check programs and seed unit checks, runs frontend
tests/build, and builds both Docker images. Only a successful `main` run deploys.
Manual runs also deploy only when `main` is selected.

## One-time setup

1. In GitHub Settings → Environments create `production`. Add variables:
   - `SITE_URL`: `https://sinahm.de`
   - `SEO_API_BASE_URL`: `https://sinahm.de/api`
   - `DEPLOY_PATH`: absolute server directory containing `docker-compose.yml` and `.env`.
2. Add environment secrets: `DEPLOY_HOST`, `DEPLOY_USER`, `DEPLOY_SSH_KEY`,
   `DEPLOY_KNOWN_HOSTS`. Verify the server host key independently. SSH uses port 22.
   Required environment reviewers pause deployment until approval; omit that rule
   if every successful main push should deploy automatically.
3. Prepare an existing Linux amd64 Docker server with Compose v2 supporting
   `up --wait`, bash, gzip, tar and flock. The SSH user needs Docker access and write
   permission in `DEPLOY_PATH`. Both SSH and the public HTTPS API must be reachable
   from GitHub runners. No registry account is needed.
4. Provision PostgreSQL with persistent storage on the external `backend-network`;
   its network hostname must be `postgres`. Compose does not create the database.
   Fill the server `.env` using `.env.example`, including database credentials,
   JWT key and initial admin credentials. Set `SITE_URL` to the production origin.
5. The existing API must already serve published content in en/de/fa through
   `SEO_API_BASE_URL`. Production web builds snapshot this live API and stop on
   missing/unreachable content. This workflow updates an existing deployment;
   bootstrap the API and reverse proxy first for a fresh server.
6. Configure DNS, HTTPS and an external reverse proxy forwarding to
   `127.0.0.1:${WEB_PORT:-8080}`. Keep the `.env` on the server; it is never uploaded
   from CI. Configure PostgreSQL backups before deploying schema changes.
7. Push to main, then inspect Actions → SinaHM CI → Deploy production Docker.

## Deployment behavior

The tested API image and production web image are transferred over SSH, together
with the committed Compose configuration. The server keeps its `.env` and replaces
only the API and web services. PostgreSQL is external and stays in place. API startup
runs migrations. Brief downtime is possible during recreation.

The full deployment and `publish-seo.yml` share a GitHub concurrency group and a
server lock. GitHub may replace a pending deployment with a newer pending run.
SEO-only deployment retains the API image selected by the full deployment.

A failed container deployment or internal HTTP check attempts to restore the previous
Compose configuration and images. Database migrations are **not** rolled back; schema
changes must remain compatible with the previous API or need manual recovery. A failed
public crawler check marks the workflow failed but does not roll back containers.
The web snapshot uses the API running before the release, so API contract changes must
remain compatible with that snapshot build. Rerun Publish content SEO after deployment
if the new API/migrations change published content.

For manual operations retaining deployed images, include both overrides:

```sh
docker compose -f docker-compose.yml -f .production-api.override.yml -f .seo-web.override.yml up -d --no-build
```

A plain `docker compose up --build` rebuilds from server-local source instead. This
workflow updates the deployed Compose file and images, not the server's Git checkout.
Previous images are retained for recovery; monitor disk usage and manage retention.
Automatic content-triggered SEO publishing is optional and requires the additional
API token configuration in [AUTOMATIC-SEO.md](AUTOMATIC-SEO.md).
