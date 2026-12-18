# Android (Kotlin)

App Android mínima que abre los accesos oficiales de la Cuenta Digital de la Comunidad de Madrid. Incluye catálogo de servicios y autocomprobación.

## Compilar
1. Abre `src/android` con Android Studio (o usa `./gradlew assembleDebug` si tienes el Gradle wrapper).
2. Para generar el wrapper: `gradle wrapper --gradle-version 8.7` (requiere Gradle instalado).
3. Compila y instala en un dispositivo con API 26+.

## Autenticación
- Certificado FNMT/Camerfirma/DNIe: los certificados se gestionan desde el sistema y se seleccionan en la web oficial al acceder.
- Cl@ve PIN / Permanente: se completan en la web oficial; para Cl@ve PIN puedes usar la app oficial Cl@ve PIN.

La app no recoge ni almacena credenciales.
