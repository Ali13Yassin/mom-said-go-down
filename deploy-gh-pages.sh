#!/usr/bin/env bash
set -euo pipefail

# Publishes Builds/WebGL to the orphan `gh-pages` branch on origin
# without modifying your current branch or bloating its git history.
#
# Usage:
#   ./deploy-gh-pages.sh

BUILD_DIR="Builds/WebGL"
REMOTE="${REMOTE:-origin}"
BRANCH="gh-pages"

if [ ! -f "$BUILD_DIR/index.html" ]; then
  echo "Error: $BUILD_DIR/index.html not found. Run a WebGL build first." >&2
  exit 1
fi

TMP_DIR="$(mktemp -d)"
cleanup() {
  rm -rf "$TMP_DIR"
}
trap cleanup EXIT

cp -a "$BUILD_DIR/." "$TMP_DIR/"
touch "$TMP_DIR/.nojekyll"

cd "$TMP_DIR"
git init -q -b "$BRANCH"
git add -A
git commit -q -m "Deploy WebGL build ($(date -u '+%Y-%m-%d %H:%M UTC'))"

REPO_URL="$(git -C "$OLDPWD" remote get-url "$REMOTE")"
git push --force "$REPO_URL" "$BRANCH:$BRANCH"

echo "Published $BUILD_DIR to $REMOTE/$BRANCH."
echo "Enable GitHub Pages in repo Settings -> Pages -> Deploy from branch: $BRANCH / (root)."
