#!/usr/bin/env bash
# Paketleri ve yerel araçları geri yükler, çözümü derler ve tüm testleri çalıştırır.
# Ek argümanlar "dotnet test" komutuna aktarılır, örn.:
#   ./scripts/build-and-test.sh --filter "FullyQualifiedName~PolymorphismTests"
set -euo pipefail
cd "$(dirname "$0")/.."

export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

echo "==> dotnet restore"
dotnet restore ApartmentManagement.sln
echo "==> dotnet tool restore"
dotnet tool restore
echo "==> dotnet build"
dotnet build ApartmentManagement.sln --no-restore
echo "==> dotnet test"
dotnet test ApartmentManagement.sln --no-build "$@"
echo "==> Tamamlandı: derleme ve testler başarılı."
