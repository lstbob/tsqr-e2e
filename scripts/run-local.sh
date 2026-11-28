#!/usr/bin/env bash
set -euo pipefail

# Usage: scripts/run-local.sh [--filter "Category=api"]
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"

FILTER=""
if [ "${1:-}" = "--filter" ]; then
  FILTER="${2:?--filter needs a value}"
fi

export BSHIP_RUN_DIR="${BSHIP_RUN_DIR:-$HOME/dev/tsqr}"
export BSHIP_RUN_ID="${BSHIP_RUN_ID:-local-$$}"
export BSHIP_DEPLOY_ENV="${BSHIP_DEPLOY_ENV:-$HOME/dev/tsqr/tsqr-deploy/.env}"
export E2E_UI="${E2E_UI:-1}"

OUT="$(mktemp)"
cleanup() {
  BSHIP_COMPOSE_PROJECT="bship-e2e-$BSHIP_RUN_ID" "$SCRIPT_DIR/stack-down.sh"
  rm -f "$OUT"
}
trap cleanup EXIT

"$SCRIPT_DIR/stack-up.sh" | tee "$OUT"

while read -r _ assignment; do
  export "${assignment?}"
done < <(grep '^BSHIP_ENV ' "$OUT")

ARGS=("$ROOT/TSQR.E2E.sln" --nologo)
if [ -n "$FILTER" ]; then
  ARGS+=(--filter "$FILTER")
fi
dotnet test "${ARGS[@]}"
