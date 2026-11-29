#!/usr/bin/env bash
set -uo pipefail

RELEASE="${1:?Usage: run-release.sh <YYYY.MM.MICRO>}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
WORK="$ROOT/work/$RELEASE"
ORG="${TSQR_GIT_ORG:-lstbob}"
BRANCH="release/$RELEASE"
REPOS=$(python3 -c 'import json,sys; print(" ".join(s["repo"] for s in json.load(open(sys.argv[1]))["suites"]))' "$ROOT/suites.json")
REPOS="$REPOS tsqr-common tsqr-support-ui"

CLONE_AUTH=""
if [ -n "${GITHUB_PACKAGES_TOKEN:-}" ] && [ "${CI:-}" = "true" ]; then
  CLONE_AUTH="x-access-token:${GITHUB_PACKAGES_TOKEN}@"
fi

mkdir -p "$WORK"

for repo in $REPOS; do
  dir="$WORK/$repo"
  if [ -d "$dir/.git" ]; then
    git -C "$dir" fetch --quiet origin || { echo "fetch failed for $repo" >&2; exit 1; }
  else
    git clone --quiet "https://${CLONE_AUTH}github.com/$ORG/$repo.git" "$dir" || { echo "clone failed for $repo" >&2; exit 1; }
  fi
  if git -C "$dir" show-ref --verify --quiet "refs/remotes/origin/$BRANCH"; then
    ref="$BRANCH"
  else
    ref="main"
  fi
  git -C "$dir" checkout --quiet -B "$ref" "origin/$ref" || { echo "checkout failed for $repo" >&2; exit 1; }
  echo "$repo uses $ref"
done

export BISHOP_RUN_DIR="$WORK"
export BISHOP_RUN_ID="release-${RELEASE//./-}"
export E2E_UI=1
export BISHOP_DEPLOY_ENV="${BISHOP_DEPLOY_ENV:-$WORK/tsqr-deploy/.env}"

if [ "${CI:-}" = "true" ] && [ ! -f "$BISHOP_DEPLOY_ENV" ]; then
  bash "$ROOT/ci-env.sh" "$WORK/tsqr-deploy/.env.example" "$BISHOP_DEPLOY_ENV" || exit 1
fi

stack_down() {
  BISHOP_COMPOSE_PROJECT="bishop-e2e-$BISHOP_RUN_ID" bash "$WORK/tsqr-deploy/e2e/stack-down.sh"
}
trap stack_down EXIT

OUT="$(mktemp)"
if ! bash "$WORK/tsqr-deploy/e2e/stack-up.sh" | tee "$OUT"; then
  rm -f "$OUT"
  echo "run-release: the stack did not start" >&2
  exit 1
fi
while read -r _ assignment; do
  export "${assignment?}"
done < <(grep '^BISHOP_ENV ' "$OUT")
rm -f "$OUT"

has_suite() {
  local dir="$1" kind="$2"
  case "$kind" in
    dotnet) [ -n "$(find "$dir" -name '*E2E*.csproj' -not -path '*/node_modules/*' -print -quit 2>/dev/null)" ] ;;
    node) [ -f "$dir/playwright.config.ts" ] ;;
    *) [ -d "$dir/e2e" ] ;;
  esac
}

ROWS=()
failed=0
COUNT=$(python3 -c 'import json,sys; print(len(json.load(open(sys.argv[1]))["suites"]))' "$ROOT/suites.json")
for i in $(seq 0 $((COUNT - 1))); do
  repo=$(python3 -c 'import json,sys; print(json.load(open(sys.argv[1]))["suites"][int(sys.argv[2])]["repo"])' "$ROOT/suites.json" "$i")
  kind=$(python3 -c 'import json,sys; print(json.load(open(sys.argv[1]))["suites"][int(sys.argv[2])]["kind"])' "$ROOT/suites.json" "$i")
  cmd=$(python3 -c 'import json,sys; print(json.load(open(sys.argv[1]))["suites"][int(sys.argv[2])]["command"])' "$ROOT/suites.json" "$i")
  dir="$WORK/$repo"

  if ! has_suite "$dir" "$kind"; then
    echo "SKIP $repo: no e2e suite yet"
    ROWS+=("$repo | skip | 0")
    continue
  fi

  echo "RUN $repo"
  start=$SECONDS
  if (cd "$dir" && bash -c "$cmd"); then
    result="pass"
  else
    result="FAIL"
    failed=1
  fi
  ROWS+=("$repo | $result | $((SECONDS - start))")
done

echo
echo "repo | result | seconds"
for row in "${ROWS[@]}"; do
  echo "$row"
done
exit "$failed"
