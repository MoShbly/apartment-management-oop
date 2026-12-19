#!/usr/bin/env bash
# DemoConsole ile sırasıyla: init (veritabanı + örnek veri), dashboard ve demo (uçtan uca senaryo).
# Ek argümanlar genel seçenek olarak DemoConsole'a aktarılır, örn. ayrı bir deneme veritabanı için:
#   ./scripts/run-demo.sh --db ./demo/demo.db --models ./demo/models
set -euo pipefail
cd "$(dirname "$0")/.."

export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
PROJECT=src/ApartmentManagement.DemoConsole

dotnet build "$PROJECT" --nologo -v quiet
for command in init dashboard demo; do
    echo "==> $command"
    dotnet run --no-build --project "$PROJECT" -- "$@" "$command"
done
