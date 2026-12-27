#!/usr/bin/env bash
set -euo pipefail

if [[ "$EUID" -ne 0 ]]; then
  echo "Run this script as root." >&2
  exit 1
fi

site_hostname="${1:?Usage: bootstrap-vm.sh site-hostname ops-directory}"
ops_directory="${2:?Usage: bootstrap-vm.sh site-hostname ops-directory}"

if [[ ! "$site_hostname" =~ ^([a-z0-9]([a-z0-9-]*[a-z0-9])?\.)+[a-z]{2,}$ ]]; then
  echo "Provide a lowercase DNS hostname, such as liarchallenge.com." >&2
  exit 1
fi

if [[ ! -f /etc/os-release ]]; then
  echo "Cannot identify the operating system." >&2
  exit 1
fi

# shellcheck disable=SC1091
source /etc/os-release
if [[ "${ID:-}" != "ubuntu" ]]; then
  echo "This bootstrap script supports Ubuntu." >&2
  exit 1
fi

apt-get update
apt-get install -y ca-certificates curl gnupg libicu-dev libssl-dev zlib1g

if ! command -v caddy >/dev/null 2>&1; then
  apt-get install -y debian-archive-keyring debian-keyring apt-transport-https
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' \
    | gpg --dearmor --yes -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' \
    | tee /etc/apt/sources.list.d/caddy-stable.list >/dev/null
  chmod o+r /usr/share/keyrings/caddy-stable-archive-keyring.gpg
  chmod o+r /etc/apt/sources.list.d/caddy-stable.list
  apt-get update
  apt-get install -y caddy
fi

if ! id liargame >/dev/null 2>&1; then
  useradd --system --home-dir /var/lib/liargame --create-home \
    --shell /usr/sbin/nologin liargame
fi

install -d -o root -g liargame -m 0750 /opt/liargame/releases
install -d -o liargame -g liargame -m 0750 /var/lib/liargame
install -m 0644 "$ops_directory/liargame-api.service" \
  /etc/systemd/system/liargame-api.service
install -m 0644 "$ops_directory/liargame-web.service" \
  /etc/systemd/system/liargame-web.service
install -m 0755 "$ops_directory/deploy-release.sh" \
  /usr/local/sbin/liargame-deploy

sed "s/__SITE_HOSTNAME__/${site_hostname}/g" \
  "$ops_directory/Caddyfile.template" >/etc/caddy/Caddyfile
chmod 0644 /etc/caddy/Caddyfile

systemctl daemon-reload
systemctl enable liargame-api.service liargame-web.service caddy.service
systemctl reload-or-restart caddy.service
