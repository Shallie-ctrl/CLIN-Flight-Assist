#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
case "$(uname -m)" in
 x86_64|amd64) target=linux-x64 ;;
 aarch64|arm64) target=linux-arm64 ;;
 *) echo "Benötigt Linux x64 oder ARM64."; exit 1 ;;
esac
if [[ ${1:-} == --check ]];then
  echo "Architektur $target"
  sha256sum --check SHA256SUMS.txt --quiet
  "./$target/FlightAssist-CrewServer" --help
  exit
fi
if [[ ${1:-} == --dialog ]];then
  read -rp 'Jetzt die Einrichtung des eigenen Crew-Dienstes aufrufen? [j/N] ' start
  if [[ $start != j && $start != J ]]; then exit 0; fi
  if (( EUID != 0 ));then exec sudo bash ./installieren.sh --install-dialog;fi
  set -- --install-dialog
fi
if [[ $EUID -ne 0 || ! -d /run/systemd/system ]]; then echo "Im entpackten Ordner sudo bash installieren.sh mit systemd ausführen."; exit 1;fi
sha256sum --check SHA256SUMS.txt --quiet
folder=/opt/flightassist-crew
unit=/etc/systemd/system/flightassist-crew.service
envfile=/etc/flightassist-crew.env
if [[ -e "$unit" || -e "$envfile" || -e "$folder" || -e /var/lib/flightassist-crew ]] || id flightassist-crew &>/dev/null;then
 echo "Bereits eingerichtet oder Name belegt. Keine Dateien überschrieben."; exit 1
fi
for cmd in useradd install systemctl ss;do command -v "$cmd" >/dev/null || { echo "Werkzeug fehlt: $cmd";exit 1; };done
occupied=$(ss -H -ltn 'sport = :38441')
if [[ -n "$occupied" ]];then echo "TCP 38441 belegt. Keine Änderungen.";exit 1;fi
if getent group flightassist-crew >/dev/null;then echo "Gruppe belegt. Keine Änderungen.";exit 1;fi
read -rp 'Erreichbare IPv4, IPv6 oder DNS-Name ohne Port und ohne Klammern: ' server
[[ $server =~ ^[a-zA-Z0-9:][a-zA-Z0-9.:-]{0,252}$ && "$server" != *..* ]] || { echo "Ungültige Adresse"; exit 1; }
if [[ "$server" == *:* && "$server" != *:*:* ]];then echo "Bitte die Adresse ohne Port angeben.";exit 1;fi
read -rp 'Dienst flightassist-crew einrichten und auf TCP 38441 starten? [j/N] ' ok
[[ "$ok" == j || "$ok" == J ]] || exit 0
useradd --system --user-group --home-dir /var/lib/flightassist-crew --no-create-home --shell /usr/sbin/nologin flightassist-crew
install -d -m 755 "$folder"
install -m 755 "$target/FlightAssist-CrewServer" "$folder/FlightAssist-CrewServer"
install -m 644 flightassist-crew.service "$unit"
umask 077
printf 'CREW_NAME=Crew\nCREW_PORT=38441\nCREW_LIMIT=12\nCREW_ADDRESS=%s\n' "$server" > "$envfile"
systemctl daemon-reload
systemctl enable --now flightassist-crew.service
for ((i=0;i<30;i++)); do
  if [[ -s /var/lib/flightassist-crew/Leitung.txt ]] && systemctl is-active --quiet flightassist-crew; then
    echo 'Dienst aktiv. Firewall bleibt unverändert. Nur TCP 38441 für die Crew erreichbar machen.'
    echo 'Den Leitungscode nur selbst im Flight Assist eingeben. Nicht an Mitspieler schicken.'
    echo 'Bei Bedarf per sudo systemctl reload flightassist-crew erneuern und nach wenigen Sekunden abrufen.'
    echo 'sudo cat /var/lib/flightassist-crew/Leitung.txt'
    if [[ ${1:-} == --install-dialog ]];then
      read -rp 'Bist du allein am Bildschirm und möchtest den privaten Leitungscode jetzt sehen? [j/N] ' show
      if [[ $show == j || $show == J ]];then
        journalctl -u flightassist-crew --no-pager -n 25 -o cat | grep -F ' · TLS · ' | tail -1 || true
        cat /var/lib/flightassist-crew/Leitung.txt;echo
      fi
    fi
    exit 0
  fi
  sleep 1
done
echo 'Kein Leitungscode nach 30 Sekunden. Dienst mit sudo systemctl status flightassist-crew --no-pager prüfen.'
exit 1
