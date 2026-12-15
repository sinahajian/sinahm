# Automatic SEO publishing

Admin content save → PostgreSQL content-published outbox → GitHub Actions → API snapshot build → web deployment.

## Behavior

When `ContentPublishing:Enabled` is true, successful content writes and their outbox entry
commit in the same PostgreSQL transaction. This covers creating, editing, hiding, deleting,
sorting, translations and project-skill relationships. User accounts and passwords do not
trigger builds. Hidden content changes may trigger an extra build; this is intentional so
unpublishing and translation changes cannot leave old static pages behind. Failed or
rolled-back saves produce no committed event. Initial portfolio seeding also queues an event
when publishing is enabled.

A background worker waits for 30 seconds without content edits (configurable), then sends
one `repository_dispatch` event of type `content-published` for the pending batch. It polls
every 10 seconds. GitHub/network failures keep the events in PostgreSQL and retry after
60 seconds, including after an API restart. Multiple API replicas coordinate with a
PostgreSQL advisory lock. Events arriving during delivery remain pending. Delivery is
at least once: a lost HTTP acknowledgment can create duplicate workflow runs. The payload
contains an event ID and source only, without content or credentials.

The workflow reads published public API content in all three languages. Tests and the
snapshot build must succeed before deployment; an unreachable or invalid API fails the
build instead of publishing editorial fallback pages. It rebuilds HTML, canonical/social
metadata, JSON-LD, the sitemap, robots.txt and llms.txt. A fresh image replaces the web
container on the existing Compose host. PostgreSQL and the API remain running. Removing
or hiding a project/book removes it from the fresh snapshot. Concurrent deployments are
serialized, with a pending run rebuilding the latest API state.

## One-time setup (Docker Compose server over SSH)

The implementation is ready in the repository. It is not active until these settings and
the updated API are deployed. Do not send tokens or SSH private keys in chat.

1. Commit and push the updated API, frontend, migrations, workflow and scripts to the repository's
   **default branch**. `repository_dispatch` uses the workflow on that branch. Ensure the
   code deployed on the API and the default branch have compatible contracts.
2. In GitHub, create an environment named `production`. For fully automatic deployment,
   do not configure required reviewer approval on this environment.
3. Set these **environment variables**:

   | Variable | Value |
   | --- | --- |
   | `SITE_URL` | `https://sinahm.de` |
   | `SEO_API_BASE_URL` | `https://sinahm.de/api` (public production API reachable from GitHub runners) |
   | `DEPLOY_PATH` | Absolute server directory containing `docker-compose.yml` and its `.env` |

4. Set these **environment secrets**:

   | Secret | Purpose |
   | --- | --- |
   | `DEPLOY_HOST` | SSH hostname or IPv4 address, port 22 |
   | `DEPLOY_USER` | SSH deployment account |
   | `DEPLOY_SSH_KEY` | Private key for that account (dedicated key recommended) |
   | `DEPLOY_KNOWN_HOSTS` | Verified SSH host-key entry for the server |

   The account needs Docker Compose v2, Docker access, bash, gzip, `flock`, and write
   permission in `DEPLOY_PATH`. Provision and verify the host key independently; the
   workflow never disables SSH host-key verification. The existing Compose services must
   be running, with production secrets in the server `.env`. No container registry or
   registry token is needed: the workflow sends a compressed Docker image over SSH.

5. Create a GitHub fine-grained token scoped to **only this repository**, with **Contents:
   Read and write** permission (required by repository dispatch). Store it only on the API
   host, for example in its `.env`:

   ```dotenv
   CONTENT_PUBLISHING_ENABLED=true
   CONTENT_PUBLISHING_REPOSITORY=sinahajian/sinahm
   CONTENT_PUBLISHING_GITHUB_TOKEN=<repository-scoped-token>
   CONTENT_PUBLISHING_QUIET_SECONDS=30
   ```

   Rotate the token when necessary. Token configuration is server-only; it is never passed
   into the frontend build or included in event payloads.
6. Deploy the updated API once and apply the `AddContentPublishedOutbox` migration. With
   Compose, API startup already applies migrations:

   ```sh
   docker compose up -d --build api
   ```

7. Run **Publish content SEO** once using GitHub Actions → Run workflow. Verify the public
   sitemap and `/llms.txt`. Then edit a book or project through the admin API: after the
   quiet period, a new Actions run should build and deploy automatically.

The API defaults to publishing disabled, so local editing does not deploy production.
If the token or repository is missing/invalid while enabled, startup validation fails.

## Operation and recovery

- API logs record successful dispatches and failed delivery attempts. The outbox contains
  only undelivered changes. Do not manually clear it to fix a delivery failure.
- GitHub Actions shows build/deployment status. Event delivery confirms GitHub accepted
  the workflow trigger; it does **not** confirm the build or deployment succeeded.
- Failed CI builds leave the current web container untouched. A failed container start or
  local artifact check attempts to restore the previous image. A failed public/CDN check
  fails the workflow and needs inspection; it does not automatically roll back an otherwise
  healthy container. Re-run the workflow after fixing the cause, or use Run workflow.
- Deployment stores `.seo-web.override.yml` on the host. For later manual Compose operations
  that should retain the CI image, use:

  ```sh
  docker compose -f docker-compose.yml -f .production-api.override.yml -f .seo-web.override.yml up -d --no-build web
  ```

  Include `.production-api.override.yml` when the main-push production workflow has
  deployed the API; omit that argument on an SEO-only host.

  A later manual `docker compose up --build web` intentionally rebuilds from local source;
  configure its `SEO_API_BASE_URL` or rerun the content workflow afterward.
- Previous images are retained for recovery; manage disk retention on the host. Each run
  removes its uploaded archive after the remote deployment script runs. An interrupted
  connection before that script starts can leave a `/tmp/sinahm-seo-*.tar.gz` archive.
- DNS, TLS and CDN/firewall access must already work. Allow the public API from GitHub
  runners and allow crawlers to fetch the generated files. Search/AI providers still
  choose when to revisit and index the site.

## Verification

PostgreSQL integration checks create and delete their own random database on an isolated
PostgreSQL server. They use a fake GitHub HTTP handler and never trigger a real workflow:

```sh
PUBLISH_TEST_CONNECTION='Host=127.0.0.1;Port=5432;Username=postgres;Password=...' \
  dotnet run --project tests/ContentPublishingChecks
python3 -m unittest discover -s tests/deployment -p 'test_*.py'
```

References: [GitHub repository dispatch](https://docs.github.com/en/rest/repos/repos#create-a-repository-dispatch-event)
and [workflow concurrency](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency).
