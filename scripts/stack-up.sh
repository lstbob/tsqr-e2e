#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
RUN_DIR="${BSHIP_RUN_DIR:?BSHIP_RUN_DIR is not set}"
RUN_ID="${BSHIP_RUN_ID:?BSHIP_RUN_ID is not set}"
DEPLOY_ENV="${BSHIP_DEPLOY_ENV:-$HOME/dev/tsqr/tsqr-deploy/.env}"

DEPLOY="$RUN_DIR/tsqr-deploy"
if [ "${BSHIP_REPO:-}" = "tsqr-deploy" ]; then
  DEPLOY="${BSHIP_WORKTREE:?BSHIP_WORKTREE is not set}"
fi

if [ ! -f "$DEPLOY/docker-compose.yml" ]; then
  echo "stack-up: no docker-compose.yml in $DEPLOY" >&2
  exit 1
fi
if [ ! -f "$DEPLOY_ENV" ]; then
  echo "stack-up: no deploy .env at $DEPLOY_ENV; set BSHIP_DEPLOY_ENV" >&2
  exit 1
fi

WITH_UI=0
if [ "${BSHIP_GATE:-}" = "e2e-ui" ] || [ "${E2E_UI:-}" = "1" ]; then
  WITH_UI=1
fi

P="bship-e2e-$RUN_ID"
DC=(docker compose -p "$P" -f "$DEPLOY/docker-compose.yml" -f "$SCRIPT_DIR/compose.e2e.yml" --env-file "$DEPLOY_ENV")

SERVICES=(postgres autheo identity tool-lib support soup-kitchen communities learning gateway)
if [ "$WITH_UI" = "1" ]; then
  SERVICES+=(ui)
fi

fail() {
  echo "stack-up: $1" >&2
  "${DC[@]}" ps -a >&2 || true
  "${DC[@]}" logs --no-color --tail 80 >&2 || true
  "${DC[@]}" down -v --remove-orphans >/dev/null 2>&1 || true
  exit 1
}

"${DC[@]}" up -d --build --wait --wait-timeout 900 "${SERVICES[@]}" >&2 || fail "docker compose up failed"

PORT="$("${DC[@]}" port gateway 8080 | sed 's/.*://')"
[ -n "$PORT" ] || fail "no gateway port"

UI_PORT=""
if [ "$WITH_UI" = "1" ]; then
  UI_PORT="$("${DC[@]}" port ui 3000 | sed 's/.*://')"
  [ -n "$UI_PORT" ] || fail "no ui port"
fi

healthy=0
for _ in $(seq 1 60); do
  if curl -fsS "http://127.0.0.1:$PORT/api/auth/health" >/dev/null 2>&1; then
    healthy=1
    break
  fi
  sleep 1
done
[ "$healthy" = "1" ] || fail "/api/auth/health not ready after 60 s"

echo "BSHIP_ENV TSQR_BASE_URL=http://127.0.0.1:$PORT"
if [ "$WITH_UI" = "1" ]; then
  echo "BSHIP_ENV TSQR_UI_URL=http://127.0.0.1:$UI_PORT"
fi
echo "BSHIP_ENV BSHIP_COMPOSE_PROJECT=$P"
echo "BSHIP_ENV BSHIP_DEPLOY_DIR=$DEPLOY"
echo "BSHIP_ENV BSHIP_DEPLOY_ENV=$DEPLOY_ENV"
