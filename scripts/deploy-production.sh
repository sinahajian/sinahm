#!/usr/bin/env bash
# Deploy a tested release on the existing Linux Docker Compose host.
set -euo pipefail
project_directory=${1:?project directory required}
release=${2:?release required}
[[ "$release" =~ ^[0-9]+-[0-9]+$ ]]
archive="/tmp/sinahm-release-$release.tar.gz"
cd -- "$project_directory"
test -f .env
test -f docker-compose.yml
# Hosted ubuntu runners build linux/amd64 images.
[[ "$(docker info --format '{{.Architecture}}')" =~ ^(x86_64|amd64)$ ]] || {
  echo 'This workflow requires an amd64 Docker server.' >&2
  exit 1
}
exec 9>.seo-deploy.lock
flock -w 300 9
bundle=$(mktemp -d)
cleanup() { rm -f -- "$archive"; rm -rf -- "$bundle"; }
trap cleanup EXIT
tar -xzf "$archive" -C "$bundle" images.tar.gz docker-compose.yml
gzip -dc "$bundle/images.tar.gz" | docker load
files=(docker-compose.yml .production-api.override.yml .seo-web.override.yml)
for file in "${files[@]}"; do
  if [[ -f "$file" ]]; then cp -- "$file" "$bundle/previous-$file"; fi
done
previous_api=$(docker compose -f docker-compose.yml ps -q api)
previous_web=$(docker compose -f docker-compose.yml ps -q web)
previous_api_image=''
previous_web_image=''
if [[ -n "$previous_api" ]]; then previous_api_image=$(docker inspect --format '{{.Image}}' "$previous_api"); fi
if [[ -n "$previous_web" ]]; then previous_web_image=$(docker inspect --format '{{.Image}}' "$previous_web"); fi
compose=(docker compose -f docker-compose.yml -f .production-api.override.yml -f .seo-web.override.yml)
rollback() {
  local status=$?
  trap - ERR
  echo 'Deployment failed; restoring previous configuration and container images.' >&2
  for file in "${files[@]}"; do
    if [[ -f "$bundle/previous-$file" ]]; then
      cp -- "$bundle/previous-$file" "$file"
    else
      rm -f -- "$file"
    fi
  done
  if [[ -n "$previous_api_image" && -n "$previous_web_image" ]]; then
    printf 'services:\n  api:\n    image: %s\n' "$previous_api_image" > .production-api.override.yml
    printf 'services:\n  web:\n    image: %s\n' "$previous_web_image" > .seo-web.override.yml
    "${compose[@]}" up -d --no-build --wait --wait-timeout 180 api web || echo 'Rollback failed; inspect Docker logs.' >&2
  else
    echo 'No complete previous release available for automatic rollback.' >&2
  fi
  exit "$status"
}
trap rollback ERR
cp -- "$bundle/docker-compose.yml" docker-compose.yml
printf 'services:\n  api:\n    image: sinahm-api:release-%s\n' "$release" > .production-api.override.yml
printf 'services:\n  web:\n    image: sinahm-web:seo-%s\n' "$release" > .seo-web.override.yml
"${compose[@]}" config --quiet
# API healthcheck includes database connectivity. Recreate web to refresh nginx's API DNS.
"${compose[@]}" up -d --no-build --force-recreate --wait --wait-timeout 180 api web
"${compose[@]}" exec -T web sh -c 'nginx -t && wget -q -O /dev/null http://127.0.0.1/api/supported-languages && wget -q -O /dev/null http://127.0.0.1/llms.txt && wget -q -O /dev/null http://127.0.0.1/sitemap.xml'
trap - ERR
echo "Deployed release $release"
# Previous images remain available. Database migrations are never reversed automatically.
