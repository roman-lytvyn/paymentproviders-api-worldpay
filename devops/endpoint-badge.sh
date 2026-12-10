#!/bin/sh
# Usage: endpoint-badge.sh <endpoints.txt> <badge.json>
# Reads the report written by the integration tests and writes the data of a shields.io endpoint badge:
# all endpoints, endpoints a sandbox call succeeded for, endpoints covered but refused by the sandbox.
set -eu

report="$1"
out="$2"

total=$(grep -c -v '^#' "$report" || true)
ok=$(grep -c -E '^OK ' "$report" || true)
limited=$(grep -c -E '^(REFUSED|NOT-RUN) ' "$report" || true)

label="endpoints $total"
value="$ok passing | $limited sandbox-limited"

color="8957e5"

cat > "$out" <<JSON
{"schemaVersion": 1, "label": "$label", "message": "$value", "color": "$color"}
JSON
