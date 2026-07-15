#!/usr/bin/env bash
# Updates vendored browser assets from npm with integrity verification.
# Usage: ./scripts/update-vendor-assets.sh [package@version]
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
VENDOR="$ROOT/themes/default/assets/vendor"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

update_mermaid() {
  local version="${1:-11.15.0}"
  echo "Fetching mermaid@${version} from npm registry..."
  cd "$WORK"
  npm pack "mermaid@${version}" --silent
  tar -xzf mermaid-"${version}".tgz

  local src="package/dist/mermaid.min.js"
  local dest="$VENDOR/mermaid.min.js"
  [[ -f "$src" ]] || { echo "mermaid.min.js not found in package"; exit 1; }

  local npm_integrity
  npm_integrity="$(npm view "mermaid@${version}" dist.integrity --json | tr -d '"')"
  local sri_sha384
  sri_sha384="sha384-$(openssl dgst -sha384 -binary "$src" | openssl base64 -A)"

  cp "$src" "$dest"
  echo "Installed mermaid@${version} -> $dest"
  echo "  npm integrity: $npm_integrity"
  echo "  SRI sha384:    $sri_sha384"
  echo ""
  echo "Verify on Socket.dev: https://socket.dev/npm/package/mermaid/overview/${version}"
  echo "Update manifest.json and layout.scriban integrity attribute if the SRI hash changed."
}

case "${1:-mermaid}" in
  mermaid|mermaid@*)
    ver="${1#mermaid@}"
    [[ "$1" == "mermaid" ]] && ver="11.15.0"
    update_mermaid "$ver"
    ;;
  *)
    echo "Unknown package: $1"
    echo "Supported: mermaid (default: 11.15.0)"
    exit 1
    ;;
esac
