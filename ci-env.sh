#!/usr/bin/env bash
set -euo pipefail

# Usage: ci-env.sh <path to .env.example> <path to .env>
EXAMPLE="${1:?path to .env.example}"
TARGET="${2:?path to .env}"

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
openssl genpkey -algorithm RSA -pkeyopt rsa_keygen_bits:2048 -out "$TMP/private.pem" 2>/dev/null
openssl rsa -in "$TMP/private.pem" -pubout -out "$TMP/public.pem" 2>/dev/null

DB_PASSWORD="$(openssl rand -hex 16)"
INTERNAL_KEY="$(openssl rand -hex 32)"
PRIVATE_B64="$(base64 -w0 "$TMP/private.pem")"
PUBLIC_B64="$(base64 -w0 "$TMP/public.pem")"

sed \
  -e "s|^GITHUB_PACKAGES_TOKEN=.*|GITHUB_PACKAGES_TOKEN=${GITHUB_PACKAGES_TOKEN:-}|" \
  -e "s|^JWT_PRIVATE_KEY_BASE64=.*|JWT_PRIVATE_KEY_BASE64=$PRIVATE_B64|" \
  -e "s|^JWT_PUBLIC_KEY_BASE64=.*|JWT_PUBLIC_KEY_BASE64=$PUBLIC_B64|" \
  -e "s|^INTERNAL_API_KEY=.*|INTERNAL_API_KEY=$INTERNAL_KEY|" \
  -e "s|CHANGE_ME_strong_db_password|$DB_PASSWORD|g" \
  "$EXAMPLE" > "$TARGET"

if grep -v '^#' "$TARGET" | grep -q 'CHANGE_ME'; then
  echo "ci-env: a CHANGE_ME value is left in $TARGET" >&2
  exit 1
fi
