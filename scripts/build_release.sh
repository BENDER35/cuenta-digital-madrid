#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DIST="$ROOT/dist"
VERSION="${VERSION:-1.0.0}"
NAME="cuenta-digital-madrid-$VERSION"
mkdir -p "$DIST/$NAME"

echo "[1/5] Building .NET (Windows/Linux/macOS self-contained)..."
dotnet publish "$ROOT/src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o "$DIST/$NAME/windows-dotnet-win-x64" >/dev/null
dotnet publish "$ROOT/src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o "$DIST/$NAME/linux-x64" >/dev/null
dotnet publish "$ROOT/src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj" -c Release -r osx-arm64 --self-contained true -p:PublishSingleFile=true -o "$DIST/$NAME/macos-arm64-dotnet" >/dev/null

echo "[2/5] Copying source projects for macOS / iOS / Android..."
mkdir -p "$DIST/$NAME/source"
cp -R "$ROOT/src/mac" "$DIST/$NAME/source/"
cp -R "$ROOT/src/ios" "$DIST/$NAME/source/"
cp -R "$ROOT/src/android" "$DIST/$NAME/source/"

echo "[3/5] Copying docs..."
cp "$ROOT/README.md" "$ROOT/GUIA_DIDACTICA.md" "$ROOT/PRESTACIONES_EMPLEO.md" "$ROOT/LICENSE" "$DIST/$NAME/"
cp -R "$ROOT/docs" "$DIST/$NAME/"

echo "[4/5] Self-check..."
dotnet run --project "$ROOT/src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj" -c Release -- --check

echo "[5/5] Packaging..."
cd "$DIST"
zip -qr "$NAME.zip" "$NAME"
zip -qr "$NAME-windows.zip" "$NAME/windows-dotnet-win-x64" "$NAME/README.md" "$NAME/GUIA_DIDACTICA.md" "$NAME/PRESTACIONES_EMPLEO.md" "$NAME/LICENSE"
zip -qr "$NAME-macos.zip" "$NAME/macos-arm64-dotnet" "$NAME/source/mac" "$NAME/README.md" "$NAME/GUIA_DIDACTICA.md" "$NAME/LICENSE"
zip -qr "$NAME-ios.zip" "$NAME/source/ios" "$NAME/README.md" "$NAME/GUIA_DIDACTICA.md" "$NAME/LICENSE"
zip -qr "$NAME-android.zip" "$NAME/source/android" "$NAME/README.md" "$NAME/GUIA_DIDACTICA.md" "$NAME/LICENSE"
echo "Created: $DIST/$NAME.zip"
echo "Created platform archives: $DIST/$NAME-{windows,macos,ios,android}.zip"
