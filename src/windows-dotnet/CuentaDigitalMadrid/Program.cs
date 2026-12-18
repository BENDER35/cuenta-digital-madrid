using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace CuentaDigitalMadrid;

public static class Program
{
    public static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var app = new CuentaDigitalApp();
        if (args.Length > 0 && (args[0] == "--check" || args[0] == "--test"))
        {
            return app.RunSelfCheck() ? 0 : 1;
        }
        app.RunInteractive();
        return 0;
    }
}

public enum AuthMethod
{
    CertificadoDigital,
    DniElectronico,
    ClavePin,
    ClavePermanente
}

public sealed record ServiceInfo(string Id, string Name, string Description, string Url, string Category);

public sealed record AuthEndpoint(AuthMethod Method, string Name, string Description, string Url);

public static class MadridDigitalCatalog
{
    public const string CuentaDigitalHome = "https://sede.comunidad.madrid/cuenta-digital";
    public const string SedeHome = "https://sede.comunidad.madrid/";
    public const string OficinaEmpleoHome = "https://www.comunidad.madrid/servicios/empleo/oficinas-empleo";
    public const string CitaPreviaEmpleo = "https://www.comunidad.madrid/servicios/empleo/cita-previa-oficinas-empleo";
    public const string ClavePinInfo = "https://clave.gob.es/clave_Home/clave-pin.html";
    public const string ClavePermanenteInfo = "https://clave.gob.es/clave_Home/clave-permanente.html";
    public const string DnieInfo = "https://www.dnielectronico.es/PortalDNIe/";

    public static IReadOnlyList<AuthEndpoint> GetAuthEndpoints() => new List<AuthEndpoint>
    {
        new(AuthMethod.CertificadoDigital,
            "Certificado digital (FNMT / Camerfirma / otros)",
            "Acceso mediante certificado digital cualificado instalado en el navegador o en el almacén del sistema. Válido para certificados FNMT, Camerfirma y otros emitidos por prestadores cualificados.",
            "https://sede.comunidad.madrid/acceso-certificado-digital"),
        new(AuthMethod.DniElectronico,
            "DNI electrónico (DNIe)",
            "Acceso mediante DNI electrónico con lector compatible y certificados activos. Requiere el PIN del DNIe y drivers instalados.",
            "https://sede.comunidad.madrid/acceso-certificado-digital"),
        new(AuthMethod.ClavePin,
            "Cl@ve PIN",
            "Acceso mediante PIN de un solo uso obtenido desde la app Cl@ve PIN o por carta invitación. Ideal para trámites puntuales.",
            "https://sede.comunidad.madrid/acceso-clave"),
        new(AuthMethod.ClavePermanente,
            "Cl@ve Permanente",
            "Acceso mediante usuario y contraseña Cl@ve Permanente, con opción de OTP por SMS para trámites de nivel reforzado.",
            "https://sede.comunidad.madrid/acceso-clave")
    };

    public static IReadOnlyList<ServiceInfo> GetServices() => new List<ServiceInfo>
    {
        new("cuenta", "Mi Cuenta Digital", "Acceso al panel personal de la Cuenta Digital de la Comunidad de Madrid: datos personales, notificaciones y trámites.", CuentaDigitalHome, "Cuenta"),
        new("sede", "Sede electrónica", "Catálogo general de trámites y servicios electrónicos de la Comunidad de Madrid.", SedeHome, "Trámites"),
        new("empleo", "Oficinas de Empleo", "Información sobre oficinas públicas de empleo de la Comunidad de Madrid, servicios y localización.", OficinaEmpleoHome, "Empleo"),
        new("cita-empleo", "Cita previa empleo", "Solicitar o gestionar cita previa en las oficinas de empleo.", CitaPreviaEmpleo, "Empleo"),
        new("demandante", "Alta/renovación demanda de empleo (DARDE)", "Gestión de la demanda de empleo (alta, renovación, modificación) a través de los servicios autonómicos.", "https://www.comunidad.madrid/servicios/empleo/demanda-empleo", "Empleo"),
        new("prestaciones", "Prestaciones y subsidios por desempleo (SEPE)", "Información y acceso a prestaciones y subsidios gestionados por el SEPE (enlace oficial).", "https://www.sepe.es/HomeSepe/prestaciones-desempleo.html", "Empleo"),
        new("formacion", "Formación para el empleo", "Cursos y certificados de profesionalidad ofertados por la Comunidad de Madrid.", "https://www.comunidad.madrid/servicios/empleo/formacion-empleo", "Empleo"),
        new("notificaciones", "Notificaciones electrónicas", "Consulta y firma de notificaciones electrónicas de la Comunidad de Madrid.", "https://sede.comunidad.madrid/notificaciones-electronicas", "Cuenta"),
        new("cita-sanitaria", "Cita sanitaria", "Pedir y gestionar cita sanitaria en el sistema público madrileño.", "https://www.comunidad.madrid/servicios/salud/cita-sanitaria", "Sanidad"),
        new("tarjeta-sanitaria", "Tarjeta sanitaria", "Información y trámites relacionados con la tarjeta sanitaria.", "https://www.comunidad.madrid/servicios/salud/tarjeta-sanitaria", "Sanidad"),
        new("educacion", "Trámites de educación", "Admisión escolar, becas y otros trámites educativos.", "https://www.comunidad.madrid/servicios/educacion", "Educación"),
        new("impuestos", "Impuestos y tasas (ATRIAN)", "Consulta y pago de tributos propios y tasas de la Comunidad de Madrid.", "https://sede.comunidad.madrid/atencion-tributaria", "Tributos")
    };
}
