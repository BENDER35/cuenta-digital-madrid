# Guía didáctica — Cuenta Digital de la Comunidad de Madrid

Esta guía explica, paso a paso, cómo usar la herramienta multiplataforma para acceder a la Cuenta Digital y a los servicios de la Comunidad de Madrid.

## 1. Preparación previa

Antes de empezar, ten a mano uno de estos métodos de identificación:

1. **Certificado digital** (FNMT, Camerfirma u otro prestador cualificado) instalado en tu navegador/sistema.
2. **DNI electrónico** con lector compatible, drivers instalados y PIN activo.
3. **Cl@ve PIN** (app oficial o carta invitación).
4. **Cl@ve Permanente** (usuario y contraseña dados de alta en Cl@ve).

Consejo: comprueba que tu certificado no esté caducado. La herramienta muestra la fecha de validez al detectarlo.

## 2. Ejecutar la herramienta

### Windows / Linux / macOS (.NET)
```bash
dotnet run --project src/windows-dotnet/CuentaDigitalMadrid/CuentaDigitalMadrid.csproj -c Release
```
En Windows, si tienes el `.exe` publicado, haz doble clic.

### macOS (Swift CLI)
```bash
cd src/mac
./build.sh
./dist/CuentaDigitalMadrid
```

### iOS
Abre `src/ios/CuentaDigitalApp/iOSApp` con Xcode 15+ y ejecuta en simulador o dispositivo.

### Android
Abre `src/android` con Android Studio y ejecuta en un dispositivo con API 26+.

## 3. Elegir el método de acceso

En el menú principal, selecciona **1. Elegir método de acceso** y elige el que prefieras:

- **Certificado digital**: la herramienta puede detectar los certificados del usuario. Selecciona el correcto (FNMT, Camerfirma, otros) y pulsa **3** para abrir el acceso. El navegador te pedirá confirmar el certificado.
- **DNIe**: asegúrate de tener el lector conectado. El acceso se realiza igual que con certificado; el navegador solicitará el PIN del DNIe.
- **Cl@ve PIN**: al abrir el acceso, introduce el PIN de un solo uso que obtienes desde la app Cl@ve PIN o tu carta invitación.
- **Cl@ve Permanente**: introduce tu usuario y contraseña; si se solicita, completa el OTP recibido por SMS.

> La herramienta **nunca** te pedirá estos datos: los introduces siempre en la página oficial.

## 4. Servicios disponibles (opción 4)

El catálogo incluye:

- Mi Cuenta Digital (datos personales, notificaciones y trámites).
- Sede electrónica (todos los trámites).
- Oficinas de Empleo y Cita previa.
- Demanda de empleo (DARDE): alta, renovación y modificación.
- Prestaciones y subsidios del SEPE.
- Formación para el empleo.
- Notificaciones electrónicas.
- Cita sanitaria y tarjeta sanitaria.
- Trámites de educación.
- Impuestos y tasas (ATRIAN).

## 5. Oficina de empleo (opción 5)

Muestra un resumen de gestiones y prestaciones. Puntos clave:

- Mantén la demanda de empleo actualizada (renovación/sellado) para poder cobrar prestaciones.
- Muchas gestiones requieren **cita previa**.
- Lleva tu DNI/NIE y documentación justificativa.
- Las prestaciones económicas las gestiona el **SEPE**; la Comunidad de Madrid gestiona las oficinas de empleo y los servicios de orientación/formación.

Consulta `PRESTACIONES_EMPLEO.md` para el detalle completo.

## 6. Comprobaciones y resolución de problemas

### Autocomprobación
```bash
dotnet run --project ... -- --check
```
Verifica que el catálogo y las URLs sean correctos y que se pueda leer el almacén de certificados.

### No aparece mi certificado
- Windows: revisa **Certificados → Usuario actual → Personal** (`certmgr.msc`).
- macOS: revisa el **Llavero (Keychain Access)** y que el certificado tenga clave privada.
- iOS/Android: instala el certificado como perfil desde Ajustes y asegúrate de que sea de tipo PKCS#12.

### El navegador no abre
La herramienta usa el navegador predeterminado. Si falla, abre manualmente la URL que muestra en pantalla.

### Errores de DNIe
- Comprueba los drivers del lector y que el PIN esté activo.
- Usa un navegador compatible (Chrome, Edge, Firefox con soporte de DNIe).
- Visita `https://www.dnielectronico.es/` para diagnosticar.

## 7. Buenos hábitos

- Cierra la sesión cuando termines.
- No compartas tu PIN, contraseña ni certificado.
- Usa dispositivos y redes de confianza.
- Revisa periódicamente las notificaciones electrónicas de tu Cuenta Digital.
