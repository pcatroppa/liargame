#!/usr/bin/env bash
set -euo pipefail

if [[ "$EUID" -ne 0 ]]; then
  echo "Run this script as root." >&2
  exit 1
fi

archive="${1:?Usage: liargame-deploy archive-path release-id}"
release_id="${2:?Usage: liargame-deploy archive-path release-id}"

if [[ ! "$release_id" =~ ^[a-f0-9]{40}-[0-9]+$ ]]; then
  echo "Invalid release ID." >&2
  exit 1
fi
if [[ "$archive" != /tmp/liargame-*.tar.gz || ! -f "$archive" ]]; then
  echo "Release archive must be a tar.gz file under /tmp/liargame-." >&2
  exit 1
fi

release_root=/opt/liargame/releases
release_directory="$release_root/$release_id"
current=/opt/liargame/current
next=/opt/liargame/current.next
previous="$(readlink -f "$current" 2>/dev/null || true)"

install -d -o root -g liargame -m 0750 "$release_directory"
tar -xzf "$archive" -C "$release_directory"
for executable in \
  "$release_directory/api/LiarGame.Api" \
  "$release_directory/web/LiarGame.Web"; do
  if [[ ! -x "$executable" ]]; then
    echo "Missing published executable: $executable" >&2
    exit 1
  fi
done

chown -R root:liargame "$release_directory"
find "$release_directory" -type d -exec chmod 0750 {} +
find "$release_directory" -type f -exec chmod 0640 {} +
chmod 0750 "$release_directory/api/LiarGame.Api" \
  "$release_directory/web/LiarGame.Web"
rm -f "$next"
ln -s "$release_directory" "$next"
mv -Tf "$next" "$current"

healthy() {
  for _ in {1..20}; do
    if curl --silent --fail http://127.0.0.1:5090/api/words >/dev/null \
      && curl --silent --fail http://127.0.0.1:5080/ >/dev/null; then
      return 0
    fi
    sleep 2
  done
  return 1
}

if ! systemctl restart liargame-api.service \
  || ! systemctl restart liargame-web.service \
  || ! healthy; then
  if [[ -n "$previous" ]]; then
    rm -f "$next"
    ln -s "$previous" "$next"
    mv -Tf "$next" "$current"
    systemctl restart liargame-api.service || true
    systemctl restart liargame-web.service || true
  else
    rm -f "$current"
    systemctl stop liargame-api.service liargame-web.service || true
  fi
  journalctl -u liargame-api.service -u liargame-web.service \
    --no-pager -n 40 >&2
  exit 1
fi

rm -f "$archive"
find "$release_root" -mindepth 1 -maxdepth 1 -type d -printf '%T@ %p\n' \
  | sort -rn \
  | tail -n +6 \
  | cut -d' ' -f2- \
  | while IFS= read -r old_release; do
      rm -rf -- "$old_release"
    done
echo "Deployed release $release_id."
