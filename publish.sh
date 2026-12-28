#!/bin/sh
# Builds the browser version on this computer and publishes it on GitHub Pages.
#   ./publish.sh             build, then publish
#   ./publish.sh --no-build  publish what is already in Builds/WebGL
# The "web" branch holds only the latest build (one commit, replaced each time), so the repository stays small.
set -e
cd "$(dirname "$0")"
if [ -n "$(git status --porcelain)" ]; then echo "Commit your changes first, so the site matches the code."; exit 1; fi
git fetch -q origin main
if ! git merge-base --is-ancestor HEAD origin/main; then echo "Push your commits first (git push)."; exit 1; fi
if [ "$1" != "--no-build" ]; then
  rm -rf Builds/WebGL
  ./build.sh WebGL
fi
[ -s Builds/WebGL/index.html ] || { echo "No browser build in Builds/WebGL."; exit 1; }

GIT_INDEX_FILE="$(git rev-parse --absolute-git-dir)/web.index"
export GIT_INDEX_FILE
rm -f "$GIT_INDEX_FILE"
git -c core.autocrlf=false --work-tree=Builds/WebGL add -A -f .
commit=$(git commit-tree "$(git write-tree)" -m "Browser build of $(git rev-parse --short HEAD)")
rm -f "$GIT_INDEX_FILE"
unset GIT_INDEX_FILE
git push -q --force origin "$commit:refs/heads/web"
gh workflow run pages.yml --ref main
echo "Publishing. Follow it with: gh run watch"
