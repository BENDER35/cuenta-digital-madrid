using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace CuentaDigitalMadrid;

public sealed class CuentaDigitalApp
{
    private readonly IReadOnlyList<ServiceInfo> _services = MadridDigitalCatalog.GetServices();
    private readonly IReadOnlyList<AuthEndpoint> _authEndpoints = MadridDigitalCatalog.GetAuthEndpoints();
    private AuthMethod _selectedMethod = AuthMethod.CertificadoDigital;
    private CertificateInfo? _selectedCertificate;

    public void RunInteractive()
    {
        PrintBanner();
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("==============================================");
            Console.WriteLine("  CUENTA DIGITAL - COMUNIDAD DE MADRID");
            Console.WriteLine("==============================================");
            Console.WriteLine($"Método de acceso actual: {DescribeMethod(_selectedMethod)}");
            if (_selectedCertificate != null)
                Console.WriteLine($"Certificado seleccionado: {_selectedCertificate.SubjectCommonName}");
            Console.WriteLine();
            Console.WriteLine("1. Elegir método de acceso");
            Console.WriteLine("2. Detectar / seleccionar certificado (FNMT, Camerfirma, DNIe...)");
            Console.WriteLine("3. Abrir acceso a la Cuenta Digital");
            Console.WriteLine("4. Ver y abrir servicios (empleo, salud, impuestos...)");
            Console.WriteLine("5. Oficina de empleo: información y prestaciones");
            Console.WriteLine("6. Ver información de métodos (Cl@ve PIN / Permanente / DNIe)");
            Console.WriteLine("7. Diagnóstico / autocomprobación");
            Console.WriteLine("0. Salir");
            Console.Write("Selecciona una opción: ");

            var choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1": ChooseMethod(); break;
                case "2": DetectAndSelectCertificate(); break;
                case "3": OpenCuentaDigital(); break;
                case "4": BrowseServices(); break;
                case "5": ShowEmploymentInfo(); break;
                case "6": ShowMethodInfo(); break;
                case "7": RunDiagnosticsInteractive(); break;
                case "0":
                case "q":
                case "Q":
                    Console.WriteLine("Hasta luego.");
                    return;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }

    public bool RunSelfCheck()
    {
        Console.WriteLine("== Autocomprobación de CuentaDigitalMadrid ==");
        bool ok = true;

        // Catalog checks
        var services = MadridDigitalCatalog.GetServices();
        var auth = MadridDigitalCatalog.GetAuthEndpoints();
        Console.WriteLine($"[OK] Servicios cargados: {services.Count}");
        Console.WriteLine($"[OK] Métodos de acceso cargados: {auth.Count}");

        if (services.Count < 5) { Console.WriteLine("[FAIL] Pocos servicios en catálogo."); ok = false; }
        if (auth.Count != 4) { Console.WriteLine("[FAIL] Se esperaban 4 métodos de acceso."); ok = false; }

        // URL format checks
        foreach (var s in services)
        {
            if (!Uri.TryCreate(s.Url, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && uri.Scheme != "http"))
            {
                Console.WriteLine($"[FAIL] URL inválida en servicio {s.Id}: {s.Url}");
                ok = false;
            }
        }
        foreach (var a in auth)
        {
            if (!Uri.TryCreate(a.Url, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && uri.Scheme != "http"))
            {
                Console.WriteLine($"[FAIL] URL inválida en auth {a.Method}: {a.Url}");
                ok = false;
            }
        }
        if (ok) Console.WriteLine("[OK] Todas las URLs tienen formato válido.");

        // Required methods present
        var required = new[] { AuthMethod.CertificadoDigital, AuthMethod.DniElectronico, AuthMethod.ClavePin, AuthMethod.ClavePermanente };
        foreach (var r in required)
        {
            if (!auth.Any(a => a.Method == r)) { Console.WriteLine($"[FAIL] Falta método: {r}"); ok = false; }
        }
        if (ok) Console.WriteLine("[OK] Métodos requeridos presentes (certificado, DNIe, Cl@ve PIN, Cl@ve Permanente).");

        // Certificate store access (non-fatal, just report)
        try
        {
            var certs = CertificateService.ListPersonalCertificates();
            Console.WriteLine($"[OK] Acceso al almacén de certificados: {certs.Count} certificado(s) relevante(s) detectado(s).");
            foreach (var c in certs.Take(5))
            {
                Console.WriteLine($"     - {c.SubjectCommonName} (emisor: {c.IssuerCommonName}, caduca: {c.NotAfter:yyyy-MM-dd})");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARN] No se pudo leer el almacén de certificados: {ex.Message}");
        }

        // Browser launcher sanity (we don't actually open)
        Console.WriteLine($"[OK] Plataforma: {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
        Console.WriteLine($"[OK] .NET: {RuntimeInformation.FrameworkDescription}");

        Console.WriteLine();
        Console.WriteLine(ok ? "RESULTADO: OK" : "RESULTADO: ERRORES DETECTADOS");
        return ok;
    }

    private void PrintBanner()
    {
        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║   Cuenta Digital - Comunidad de Madrid (herramienta CLI)     ║");
        Console.WriteLine("║   Acceso con: Certificado (FNMT/Camerfirma), DNIe,           ║");
        Console.WriteLine("║               Cl@ve PIN y Cl@ve Permanente                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.WriteLine("Aviso: esta herramienta abre los accesos oficiales de la Sede");
        Console.WriteLine("de la Comunidad de Madrid. No recoge ni almacena credenciales.");
    }

    private void ChooseMethod()
    {
        Console.WriteLine();
        Console.WriteLine("Métodos de acceso disponibles:");
        var methods = Enum.GetValues<AuthMethod>();
        for (int i = 0; i < methods.Length; i++)
        {
            var m = methods[i];
            var marker = m == _selectedMethod ? "*" : " ";
            Console.WriteLine($" {marker} {i + 1}. {DescribeMethod(m)}");
        }
        Console.Write("Elige método (número): ");
        var input = Console.ReadLine()?.Trim();
        if (int.TryParse(input, out int n) && n >= 1 && n <= methods.Length)
        {
            _selectedMethod = methods[n - 1];
            Console.WriteLine($"Método seleccionado: {DescribeMethod(_selectedMethod)}");

            if (_selectedMethod == AuthMethod.CertificadoDigital || _selectedMethod == AuthMethod.DniElectronico)
            {
                Console.Write("¿Quieres buscar un certificado ahora? (s/N): ");
                var yn = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (yn == "s" || yn == "si" || yn == "sí" || yn == "y" || yn == "yes")
                    DetectAndSelectCertificate();
            }
        }
        else
        {
            Console.WriteLine("Selección no válida.");
        }
    }

    private void DetectAndSelectCertificate()
    {
        Console.WriteLine();
        Console.WriteLine("Buscando certificados personales en el almacén del usuario...");
        var certs = CertificateService.ListPersonalCertificates();
        if (certs.Count == 0)
        {
            Console.WriteLine("No se han encontrado certificados personales relevantes.");
            Console.WriteLine("Sugerencias:");
            Console.WriteLine(" - FNMT: solicita/instala tu certificado desde https://www.sede.fnmt.gob.es/");
            Console.WriteLine(" - Camerfirma: https://www.camerfirma.com/");
            Console.WriteLine(" - DNIe: instala los drivers y usa un lector compatible (https://www.dnielectronico.es/).");
            Console.WriteLine(" - En Windows, los certificados deben estar en 'Certificados - Usuario actual > Personal'.");
            return;
        }

        Console.WriteLine($"Se han encontrado {certs.Count} certificado(s):");
        foreach (var c in certs)
        {
            var tags = new List<string>();
            if (c.IsLikelyDniE) tags.Add("DNIe");
            if (c.IsLikelyFnmt) tags.Add("FNMT");
            if (c.IsLikelyCamerfirma) tags.Add("Camerfirma");
            var tagStr = tags.Count > 0 ? $" [{string.Join(", ", tags)}]" : "";
            var expiry = c.NotAfter < DateTime.Now ? " (CADUCADO)" : "";
            Console.WriteLine($" - {c.SubjectCommonName}{tagStr}{expiry}");
            Console.WriteLine($"   Emisor: {c.IssuerCommonName} | Válido: {c.NotBefore:yyyy-MM-dd} -> {c.NotAfter:yyyy-MM-dd}");
        }

        var picked = CertificateService.PickCertificateInteractive(certs);
        if (picked != null)
        {
            _selectedCertificate = picked;
            Console.WriteLine($"Certificado seleccionado: {_selectedCertificate.SubjectCommonName}");
            if (_selectedCertificate.NotAfter < DateTime.Now)
                Console.WriteLine("ATENCIÓN: el certificado seleccionado está caducado.");
            else if (_selectedCertificate.NotAfter < DateTime.Now.AddDays(30))
                Console.WriteLine($"ATENCIÓN: el certificado caduca pronto ({_selectedCertificate.NotAfter:yyyy-MM-dd}).");
        }
    }

    private void OpenCuentaDigital()
    {
        var endpoint = _authEndpoints.First(a => a.Method == _selectedMethod);
        Console.WriteLine();
        Console.WriteLine($"Abriendo: {endpoint.Name}");
        Console.WriteLine($"URL: {endpoint.Url}");
        if ((_selectedMethod == AuthMethod.CertificadoDigital || _selectedMethod == AuthMethod.DniElectronico) && _selectedCertificate != null)
        {
            Console.WriteLine($"Certificado a usar en el navegador: {_selectedCertificate.SubjectCommonName}");
            Console.WriteLine("Nota: el navegador te pedirá que confirmes el certificado (o lo elegirá si solo hay uno).");
        }
        if (_selectedMethod == AuthMethod.ClavePin)
        {
            Console.WriteLine("Nota: necesitarás la app Cl@ve PIN o tu carta invitación para obtener el PIN de un solo uso.");
        }
        if (_selectedMethod == AuthMethod.ClavePermanente)
        {
            Console.WriteLine("Nota: necesitarás tu usuario y contraseña Cl@ve Permanente (y OTP si se solicita).");
        }
        OpenUrl(endpoint.Url);
    }

    private void BrowseServices()
    {
        Console.WriteLine();
        Console.WriteLine("Servicios disponibles:");
        for (int i = 0; i < _services.Count; i++)
        {
            var s = _services[i];
            Console.WriteLine($"  {i + 1,2}. [{s.Category}] {s.Name}");
            Console.WriteLine($"      {s.Description}");
        }
        Console.WriteLine("   0. Volver");
        Console.Write("Elige un servicio para abrir (número): ");
        var input = Console.ReadLine()?.Trim();
        if (input == "0" || string.IsNullOrEmpty(input)) return;
        if (int.TryParse(input, out int n) && n >= 1 && n <= _services.Count)
        {
            var s = _services[n - 1];
            Console.WriteLine($"Abriendo: {s.Name}");
            Console.WriteLine($"URL: {s.Url}");
            OpenUrl(s.Url);
        }
        else
        {
            Console.WriteLine("Selección no válida.");
        }
    }

    private void ShowEmploymentInfo()
    {
        Console.WriteLine();
        Console.WriteLine("=== OFICINA DE EMPLEO - COMUNIDAD DE MADRID ===");
        Console.WriteLine();
        Console.WriteLine("Servicios principales en las Oficinas de Empleo:");
        Console.WriteLine(" - Inscripción como demandante de empleo (alta, renovación, modificación).");
        Console.WriteLine(" - Emisión y renovación de la DARDE (Documento de Alta y Renovación de la Demanda de Empleo).");
        Console.WriteLine(" - Orientación laboral e información sobre ofertas.");
        Console.WriteLine(" - Derivación a acciones formativas y talleres.");
        Console.WriteLine(" - Información sobre programas de empleo y autoempleo.");
        Console.WriteLine(" - Atención a empresas (gestión de ofertas).");
        Console.WriteLine();
        Console.WriteLine("Prestaciones y subsidios (gestionados por el SEPE, con requisitos de demanda):");
        Console.WriteLine(" - Prestación contributiva por desempleo (paro).");
        Console.WriteLine(" - Subsidio por desempleo (agotamiento de paro, insuficiencia de cotización, etc.).");
        Console.WriteLine(" - Renta Activa de Inserción (RAI).");
        Console.WriteLine(" - Subsidio para mayores de 52 años.");
        Console.WriteLine(" - Ingreso Mínimo Vital (gestión con la Seguridad Social, compatible según casos).");
        Console.WriteLine(" - Ayudas extraordinarias y programas específicos (consultar convocatoria vigente).");
        Console.WriteLine();
        Console.WriteLine("Notas importantes:");
        Console.WriteLine(" - Para cobrar prestaciones normalmente debes mantener la demanda de empleo al día (sellar/renovar).");
        Console.WriteLine(" - Muchas gestiones requieren cita previa.");
        Console.WriteLine(" - Lleva DNI/NIE y documentación justificativa cuando acudas.");
        Console.WriteLine();
        Console.WriteLine("Enlaces útiles:");
        Console.WriteLine($" - Oficinas de Empleo (CM): {MadridDigitalCatalog.OficinaEmpleoHome}");
        Console.WriteLine($" - Cita previa empleo (CM): {MadridDigitalCatalog.CitaPreviaEmpleo}");
        Console.WriteLine($" - Prestaciones SEPE: https://www.sepe.es/HomeSepe/prestaciones-desempleo.html");
        Console.WriteLine($" - Cita previa SEPE: https://www.sepe.es/HomeSepe/Cita-previa.html");
        Console.WriteLine();
        Console.Write("¿Abrir la página de Oficinas de Empleo? (s/N): ");
        var yn = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (yn == "s" || yn == "si" || yn == "sí" || yn == "y" || yn == "yes")
            OpenUrl(MadridDigitalCatalog.OficinaEmpleoHome);
    }

    private void ShowMethodInfo()
    {
        Console.WriteLine();
        Console.WriteLine("=== INFORMACIÓN DE MÉTODOS DE ACCESO ===");
        foreach (var a in _authEndpoints)
        {
            Console.WriteLine();
            Console.WriteLine($"- {a.Name}");
            Console.WriteLine($"  {a.Description}");
            Console.WriteLine($"  URL acceso: {a.Url}");
        }
        Console.WriteLine();
        Console.WriteLine("Más información oficial:");
        Console.WriteLine($" - Cl@ve PIN: {MadridDigitalCatalog.ClavePinInfo}");
        Console.WriteLine($" - Cl@ve Permanente: {MadridDigitalCatalog.ClavePermanenteInfo}");
        Console.WriteLine($" - DNIe: {MadridDigitalCatalog.DnieInfo}");
        Console.WriteLine($" - Certificados FNMT: https://www.sede.fnmt.gob.es/");
        Console.WriteLine($" - Camerfirma: https://www.camerfirma.com/");
    }

    private void RunDiagnosticsInteractive()
    {
        Console.WriteLine();
        RunSelfCheck();
        Console.WriteLine();
        Console.WriteLine("Pulsa Enter para continuar...");
        Console.ReadLine();
    }

    private static string DescribeMethod(AuthMethod method) => method switch
    {
        AuthMethod.CertificadoDigital => "Certificado digital (FNMT / Camerfirma / otros)",
        AuthMethod.DniElectronico => "DNI electrónico (DNIe)",
        AuthMethod.ClavePin => "Cl@ve PIN",
        AuthMethod.ClavePermanente => "Cl@ve Permanente",
        _ => method.ToString()
    };

    public static void OpenUrl(string url)
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Process.Start(new ProcessStartInfo("cmd", $"/c start \"\" \"{url}\"") { CreateNoWindow = true });
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Process.Start("open", url);
            }
            else
            {
                // Linux / other
                Process.Start("xdg-open", url);
            }
            Console.WriteLine("Navegador abierto (o solicitado al sistema).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo abrir el navegador automáticamente: {ex.Message}");
            Console.WriteLine($"Abre manualmente esta URL: {url}");
        }
    }
}
