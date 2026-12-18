# Release v1.0.0

## Incluido

- Herramienta CLI .NET 10 para Windows/Linux/macOS (binarios self-contained).
- Cliente Swift para macOS (`swiftc` / Xcode Command Line Tools).
- Proyecto SwiftUI para iOS (código fuente para Xcode 15+; no se genera IPA sin firma/Xcode).
- Proyecto Kotlin/Gradle para Android (código fuente para Android Studio; no se genera APK sin SDK/firma configurada en este entorno).
- Documentación: README, guía didáctica, prestaciones de empleo y traducciones a 9 idiomas/variedades.

## Archivos de la release

- `cuenta-digital-madrid-1.0.0.zip` — paquete completo.
- `cuenta-digital-madrid-1.0.0-windows.zip` — ejecutable Windows x64 (`CuentaDigitalMadrid.exe`).
- `cuenta-digital-madrid-1.0.0-macos.zip` — binario .NET macOS arm64 + fuente Swift macOS.
- `cuenta-digital-madrid-1.0.0-ios.zip` — proyecto fuente iOS/SwiftUI.
- `cuenta-digital-madrid-1.0.0-android.zip` — proyecto fuente Android/Kotlin.

## Pruebas realizadas

- `dotnet build -c Release`: correcto (0 errores, 0 avisos).
- `dotnet run ... -- --check`: `RESULTADO: OK` (catálogo, URLs, métodos y almacén de certificados).
- Binario self-contained Linux ejecutado con `--check`: `RESULTADO: OK`.
- CI GitHub Actions: correcto.
- CI GitLab: configurado como no bloqueante porque la cuenta gitlab.com agotó los minutos compartidos (`ci_quota_exceeded`); GitHub Actions es la CI de referencia.
- Mirror GitHub → GitLab: verificado (mismo hash de commit en `main`).
- Mirror GitLab → GitHub: verificado (commit creado en GitLab apareció en GitHub mediante merge con marcador `[mirror-sync]`; hashes convergidos).

## Limitaciones

La autenticación real se realiza siempre en las sedes oficiales. La herramienta abre URLs y muestra/le metadatos de certificados, pero no sustituye al navegador ni almacena credenciales. Los paquetes iOS y Android son proyectos fuente para compilar y firmar en los entornos oficiales (Xcode / Android Studio).
