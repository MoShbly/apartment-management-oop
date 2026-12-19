#!/usr/bin/env bash
# Veritabanı dosyasını (ve -wal/-shm yardımcı dosyalarını) onay alarak siler.
# Uygulama veya DemoConsole bir sonraki açılışta veritabanını yeniden oluşturur ve örnek verileri ekler.
# Kullanım:
#   ./scripts/reset-database.sh                 # varsayılan konum (~/.local/share/ApartmentManagement)
#   ./scripts/reset-database.sh ./demo/demo.db  # başka bir dosya
#   ./scripts/reset-database.sh --yes [dosya]   # onay sormadan
# Not: ML model dosyalarına (MLModels klasörü) dokunulmaz.
set -euo pipefail

ASSUME_YES=false
if [[ "${1:-}" == "--yes" || "${1:-}" == "-y" ]]; then
    ASSUME_YES=true
    shift
fi

DEFAULT_DB="${XDG_DATA_HOME:-$HOME/.local/share}/ApartmentManagement/apartment_management.db"
DB="${1:-$DEFAULT_DB}"

if [[ ! -e "$DB" && ! -e "$DB-wal" && ! -e "$DB-shm" ]]; then
    echo "Silinecek veritabanı bulunamadı: $DB"
    exit 0
fi

echo "Silinecek dosya: $DB (varsa -wal ve -shm dosyalarıyla birlikte)"
echo "Uygulamanın ve DemoConsole'un kapalı olduğundan emin olun. TÜM kayıtlar silinecek."
if [[ "$ASSUME_YES" != true ]]; then
    read -r -p "Devam edilsin mi? (e/H): " answer
    if [[ ! "$answer" =~ ^([eE]|[eE][vV][eE][tT]|[yY])$ ]]; then
        echo "İptal edildi."
        exit 1
    fi
fi

rm -f -- "$DB" "$DB-wal" "$DB-shm"
echo "Veritabanı silindi. Yeniden oluşturmak için: dotnet run --project src/ApartmentManagement.DemoConsole -- init"
