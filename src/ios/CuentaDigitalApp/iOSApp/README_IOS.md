# iOS (SwiftUI)

Esta carpeta contiene una app SwiftUI mínima (`CuentaDigitalMadridApp.swift` + `ContentView.swift`) que abre los accesos oficiales de la Cuenta Digital de la Comunidad de Madrid.

## Cómo compilar
1. En macOS, abre Xcode y crea un proyecto **App** (iOS) llamado `CuentaDigitalMadrid`.
2. Sustituye los archivos generados por `CuentaDigitalMadridApp.swift` y `ContentView.swift` de esta carpeta.
3. (Opcional) En lugar de copiar los modelos duplicados, añade el paquete SwiftPM local `../` y usa `import CuentaDigitalAppCore`.
4. Ejecuta en un simulador o dispositivo.

## Autenticación
- **Certificado digital (FNMT / Camerfirma)**: instala el certificado en el dispositivo (perfil .p12/.pfx) desde Ajustes.
- **DNIe**: requiere lector compatible y la app/soporte correspondiente.
- **Cl@ve PIN / Cl@ve Permanente**: se completan en la web oficial; puedes usar la app Cl@ve PIN para obtener el PIN.

La app no recoge ni almacena credenciales: solo abre las URLs oficiales.
