#!/usr/bin/env bash
# Runs on the existing Docker Compose host; the database and API stay in place.
set -euo pipefail
project_directory=${1:?project directory required}
image=${2:?image tag required}
archive=${3:?archive required}
[[ "$image" =~ ^sinahm-web:seo-[0-9]+-[0-9]+$ ]]
[[ "$archive" =~ ^/tmp/sinahm-seo-[0-9]+-[0-9]+\.tar\.gz$ ]]
trap 'rm -f -- "$archive"' EXIT
cd -- "$project_directory"
test -f docker-compose.yml
# Also protects against a manual deployment overlapping another invocation of this script.
exec 9>.seo-deploy.lock
flock -w 300 9
previous=$(docker compose -f docker-compose.yml ps -q web)
previous_image=''
if [[ -n "$previous" ]]; then previous_image=$(docker inspect --format '{{.Image}}' "$previous"); fi
gzip -dc -- "$archive" | docker load
printf 'services:\n  web:\n    image: %s\n' "$image" > .seo-web.override.yml
compose=(docker compose -f docker-compose.yml)
# Preserve the API image selected by the full production deployment.
if [[ -f .production-api.override.yml ]]; then compose+=(-f .production-api.override.yml); fi
compose+=(-f .seo-web.override.yml)
rollback() {
  if [[ -n "$previous_image" ]]; then
    printf 'services:\n  web:\n    image: %s\n' "$previous_image" > .seo-web.override.yml
    "${compose[@]}" up -d --no-deps --no-build web
  fi
}
if ! "${compose[@]}" up -d --no-deps --no-build --force-recreate web; then
  rollback
  exit 1
fi
# Check nginx and actual generated artifacts inside the new container; rollback on failure.
ready=false
for attempt in {1..15}; do
  if "${compose[@]}" exec -T web sh -c 'nginx -t && wget -q -O /dev/null http://127.0.0.1/llms.txt && wget -q -O /dev/null http://127.0.0.1/sitemap.xml && wget -q -O /dev/null http://127.0.0.1/en/books'; then
    ready=true
    break
  fi
  sleep 2
done
if [[ "$ready" != true ]]; then rollback; exit 1; fi
# Retain the previous image for recovery. No database or image pruning is performed here.
