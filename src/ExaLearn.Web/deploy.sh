#!/usr/bin/env bash
# Publishes ExaLearn and deploys it to Azure App Service.
#
#   ./deploy.sh              # check content, publish, confirm, deploy
#   ./deploy.sh -y           # deploy without the confirmation prompt
#   ./deploy.sh --skip-check # skip the lesson/quiz content check (not recommended)
#
# Defaults come from the README; override them with environment variables:
#   RESOURCE_GROUP=rg-exalearn-prod APP_NAME=app-exalearn-prod CONFIGURATION=Release ./deploy.sh
#
# Needs: .NET 10 SDK, Azure CLI (signed in with `az login`), zip.
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
project="$here/ExaLearn.Web.csproj"
resource_group="${RESOURCE_GROUP:-rg-exalearn-prod}"
app_name="${APP_NAME:-app-exalearn-prod}"
configuration="${CONFIGURATION:-Release}"

assume_yes=false
skip_check=false
for arg in "$@"; do
  case "$arg" in
    -y|--yes) assume_yes=true ;;
    --skip-check) skip_check=true ;;
    -h|--help) sed -n '2,11p' "$0" | sed 's/^# \{0,1\}//'; exit 0 ;;
    *) echo "Unknown option: $arg (try --help)" >&2; exit 2 ;;
  esac
done

for tool in dotnet az zip; do
  command -v "$tool" >/dev/null 2>&1 || { echo "Missing '$tool'. Install it and try again." >&2; exit 1; }
done

if ! az account show >/dev/null 2>&1; then
  echo "Not signed in to Azure. Run 'az login' and try again." >&2
  exit 1
fi

work="$(mktemp -d "${TMPDIR:-/tmp}/exalearn-deploy.XXXXXX")"
trap 'rm -rf "$work"' EXIT
publish_dir="$work/publish"
package="$work/exalearn.zip"

echo "==> Publishing ($configuration)"
dotnet publish "$project" -c "$configuration" -o "$publish_dir" -nologo

if [[ "$skip_check" == false ]]; then
  # Azure SQL enforces field lengths that local SQLite does not, so check content before it reaches production.
  echo "==> Checking lessons, quizzes and IQ questions"
  dotnet "$publish_dir/ExaLearn.Web.dll" --check-content
fi

echo "==> Packaging"
# Leave out local databases and development settings so they never reach the server.
(cd "$publish_dir" && zip -rq "$package" . -x '*.db' '*.db-shm' '*.db-wal' 'appsettings.Development.json')
echo "    $(du -h "$package" | cut -f1) package"

subscription="$(az account show --query name -o tsv)"
echo
echo "Ready to deploy to: $app_name (resource group $resource_group, subscription \"$subscription\")"
if [[ "$assume_yes" == false ]]; then
  read -r -p "Deploy now? [y/N] " reply
  [[ "$reply" =~ ^[Yy]$ ]] || { echo "Cancelled. Nothing was deployed."; exit 0; }
fi

echo "==> Deploying"
az webapp deploy -g "$resource_group" -n "$app_name" --src-path "$package" --type zip --restart true

host="$(az webapp show -g "$resource_group" -n "$app_name" --query defaultHostName -o tsv)"
# The site answers /health straight away with "initializing" while it sets up the database and seeds
# lessons (several minutes on Azure SQL), then reports "healthy" or "error".
echo "==> Waiting for the site to finish setting up (https://$host/health)"
last=""
for _ in $(seq 1 90); do
  body="$(curl -fsS --max-time 10 "https://$host/health" 2>/dev/null || true)"
  case "$body" in
    *'"status":"healthy"'*)
      echo "    $body"
      echo "Deployed: https://$host"
      exit 0 ;;
    *'"status":"error"'*)
      echo "    $body" >&2
      echo "Deployed, but the site failed to set up its database (see the error above and the app's log stream)." >&2
      exit 1 ;;
    *'"status":"initializing"'*)
      [[ "$body" != "$last" ]] && echo "    still setting up: $body" ;;
  esac
  last="$body"
  sleep 10
done
echo "Deployed, but https://$host/health was not healthy after 15 minutes. Last reply: ${last:-none}. Check the app's log stream in the Azure Portal." >&2
exit 1
