# Cuenta Digital — Comunidad de Madrid (multiplataforma)

Herramienta multiplataforma para acceder y gestionar la **Cuenta Digital de la Comunidad de Madrid** y servicios relacionados (empleo, salud, educación, tributos). Soporta todos los métodos de identificación usuales:

- **Certificado digital**: FNMT-RCM, Camerfirma y cualquier otro prestador cualificado instalado en el navegador/sistema.
- **DNI electrónico (DNIe)**: con lector compatible y certificados activos.
- **Cl@ve PIN**: PIN de un solo uso vía app Cl@ve PIN o carta invitación.
- **Cl@ve Permanente**: usuario/contraseña con OTP opcional.

> **Aviso importante:** esta herramienta **no recoge, no almacena ni transmite** credenciales, PINs, contraseñas ni claves privadas. Abre los accesos **oficiales** de la Comunidad de Madrid y del SEPE en el navegador del dispositivo. La autenticación real ocurre siempre en las sedes oficiales.

## Plataformas

| Plataforma | Ruta | Tecnología | Estado |
|---|---|---|---|
| Windows / Linux / macOS | `src/windows-dotnet/CuentaDigitalMadrid/` | .NET 10 (CLI) | ✅ Compila y probado (`--check`) |
| macOS | `src/mac/` | Swift CLI (`swiftc`) + AppKit | ✅ Código listo (compilar con Xcode CLT) |
| iOS | `src/ios/CuentaDigitalApp/` | SwiftUI + SwiftPM | ✅ Código listo (Xcode 15+) |
| Android | `src/android/` | Kotlin + Gradle (API 26+) | ✅ Código listo (Android Studio) |

Las cuatro versiones comparten el mismo catálogo de servicios y métodos de acceso, por lo que la experiencia es equivalente.

## Uso rápido (.NET CLI)

```bash
# Compilar
dotnet build src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj -c Release

# Autocomprobación
dotnet run --project src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj -c Release -- --check

# Modo interactivo
dotnet run --project src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj -c Release
```

En Windows también puedes ejecutar directamente el `.exe` publicado (ver `scripts/build_release.sh`).

## Funcionalidades

- Menú interactivo con selección de método de acceso.
- Detección y listado de certificados personales del usuario (FNMT, Camerfirma, DNIe u otros) con fecha de caducidad.
- Apertura controlada de los accesos oficiales de la sede electrónica.
- Catálogo de 12 servicios: Cuenta Digital, Sede, Oficinas de Empleo, Cita previa, DARDE, Prestaciones SEPE, Formación, Notificaciones, Cita sanitaria, Tarjeta sanitaria, Educación y Tributos (ATRIAN).
- Información detallada sobre prestaciones, subsidios y gestiones de la oficina de empleo.
- Autocomprobación (`--check`) que valida catálogo, URLs y acceso al almacén de certificados.
- Documentación traducida a 9 idiomas/variedades (ver `docs/`).

## Seguridad y privacidad

- No se solicitan contraseñas, PINs ni números de DNI.
- No se accede a claves privadas de certificados; solo se leen metadatos públicos del almacén de certificados para mostrarlos al usuario.
- Todas las URLs son HTTPS y apuntan a dominios oficiales (`comunidad.madrid`, `sede.comunidad.madrid`, `sepe.es`, `clave.gob.es`, `fnmt.gob.es`, `dnielectronico.es`).
- El código es auditable y está pensado para abrir el navegador del sistema.

## Estructura del repositorio

```
.
├── README.md
├── GUIA_DIDACTICA.md
├── PRESTACIONES_EMPLEO.md
├── LICENSE
├── src/
│   ├── windows-dotnet/CuentaDigitalMadrid/   # .NET CLI
│   ├── mac/                                  # Swift CLI macOS
│   ├── ios/CuentaDigitalApp/                 # SwiftUI iOS
│   └── android/                              # Kotlin Android
├── docs/                                     # Traducciones (9 idiomas)
├── scripts/                                  # Build + release
└── .github/workflows/                        # CI + mirror
```

## Licencia

MIT. Consulta `LICENSE`.

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada **`v2026.12.20-lowres`** pensada para equipos con pocos recursos o hardware antiguo.

### Artefactos (según el proyecto)
- `*-linux-portable.zip` / `.tar.gz`: paquete portable para Linux (scripts/JAR/binarios incluidos cuando aplica).
- `*_all.deb` / `*_amd64.deb`: paquete Debian/Ubuntu.
- `*-windows-x64.zip`: ejecutable/paquete para Windows x64 (cuando aplica).
- `*-linux-x64.zip`, `*-linux-arm64.zip`, `*-linux-armhf.zip`: binarios Linux (cuando aplica).
- `*.jar`: ejecutable Java (requiere JRE 8+), opción ligera para equipos antiguos.

### Recomendaciones para equipos antiguos / bajos recursos
- Preferir el binario/script/ JAR más simple (menor RAM/CPU).
- En Linux usar `.deb` o el paquete portable `.tar.gz`.
- Evitar modos con historial completo o ejecución paralela masiva; usar opciones de límite cuando existan.
- No requiere GPU ni servicios en segundo plano.
