import Foundation

public enum AuthMethod: String, CaseIterable, Identifiable, Codable {
    case certificado = "Certificado digital (FNMT / Camerfirma / otros)"
    case dnie = "DNI electrónico (DNIe)"
    case clavePin = "Cl@ve PIN"
    case clavePermanente = "Cl@ve Permanente"

    public var id: String { rawValue }

    public var url: String {
        switch self {
        case .certificado, .dnie:
            return "https://sede.comunidad.madrid/acceso-certificado-digital"
        case .clavePin, .clavePermanente:
            return "https://sede.comunidad.madrid/acceso-clave"
        }
    }

    public var details: String {
        switch self {
        case .certificado:
            return "Acceso con certificado digital cualificado instalado en el dispositivo (FNMT, Camerfirma u otros prestadores)."
        case .dnie:
            return "Acceso con DNI electrónico. En iOS requiere lector compatible y configuración según el proveedor."
        case .clavePin:
            return "Acceso con PIN de un solo uso desde la app Cl@ve PIN o carta invitación."
        case .clavePermanente:
            return "Acceso con usuario y contraseña de Cl@ve Permanente (y OTP si se solicita)."
        }
    }
}

public struct ServiceItem: Identifiable, Codable, Equatable {
    public let id: String
    public let name: String
    public let desc: String
    public let url: String
    public let category: String

    public init(id: String, name: String, desc: String, url: String, category: String) {
        self.id = id; self.name = name; self.desc = desc; self.url = url; self.category = category
    }
}

public enum MadridCatalog {
    public static let cuentaDigitalHome = "https://sede.comunidad.madrid/cuenta-digital"
    public static let oficinaEmpleo = "https://www.comunidad.madrid/servicios/empleo/oficinas-empleo"
    public static let citaEmpleo = "https://www.comunidad.madrid/servicios/empleo/cita-previa-oficinas-empleo"
    public static let sepePrestaciones = "https://www.sepe.es/HomeSepe/prestaciones-desempleo.html"

    public static let services: [ServiceItem] = [
        ServiceItem(id: "cuenta", name: "Mi Cuenta Digital", desc: "Panel personal: datos, notificaciones y trámites.", url: cuentaDigitalHome, category: "Cuenta"),
        ServiceItem(id: "sede", name: "Sede electrónica", desc: "Catálogo general de trámites electrónicos.", url: "https://sede.comunidad.madrid/", category: "Trámites"),
        ServiceItem(id: "empleo", name: "Oficinas de Empleo", desc: "Información y localización de oficinas de empleo.", url: oficinaEmpleo, category: "Empleo"),
        ServiceItem(id: "cita-empleo", name: "Cita previa empleo", desc: "Solicitar o gestionar cita previa en oficinas de empleo.", url: citaEmpleo, category: "Empleo"),
        ServiceItem(id: "demandante", name: "Demanda de empleo (DARDE)", desc: "Alta, renovación o modificación de la demanda.", url: "https://www.comunidad.madrid/servicios/empleo/demanda-empleo", category: "Empleo"),
        ServiceItem(id: "prestaciones", name: "Prestaciones SEPE", desc: "Prestaciones y subsidios por desempleo (SEPE).", url: sepePrestaciones, category: "Empleo"),
        ServiceItem(id: "formacion", name: "Formación para el empleo", desc: "Cursos y certificados de profesionalidad.", url: "https://www.comunidad.madrid/servicios/empleo/formacion-empleo", category: "Empleo"),
        ServiceItem(id: "notificaciones", name: "Notificaciones electrónicas", desc: "Consulta y firma de notificaciones.", url: "https://sede.comunidad.madrid/notificaciones-electronicas", category: "Cuenta"),
        ServiceItem(id: "cita-sanitaria", name: "Cita sanitaria", desc: "Pedir y gestionar cita sanitaria.", url: "https://www.comunidad.madrid/servicios/salud/cita-sanitaria", category: "Sanidad"),
        ServiceItem(id: "tarjeta-sanitaria", name: "Tarjeta sanitaria", desc: "Trámites de la tarjeta sanitaria.", url: "https://www.comunidad.madrid/servicios/salud/tarjeta-sanitaria", category: "Sanidad"),
        ServiceItem(id: "educacion", name: "Trámites de educación", desc: "Admisión, becas y otros trámites educativos.", url: "https://www.comunidad.madrid/servicios/educacion", category: "Educación"),
        ServiceItem(id: "impuestos", name: "Impuestos y tasas (ATRIAN)", desc: "Consulta y pago de tributos y tasas.", url: "https://sede.comunidad.madrid/atencion-tributaria", category: "Tributos")
    ]

    public static func selfCheck() -> (ok: Bool, messages: [String]) {
        var ok = true
        var messages: [String] = []
        messages.append("Servicios: \(services.count)")
        messages.append("Métodos: \(AuthMethod.allCases.count)")
        if services.count < 5 { ok = false; messages.append("FAIL: pocos servicios") }
        if AuthMethod.allCases.count != 4 { ok = false; messages.append("FAIL: métodos incompletos") }
        for s in services {
            if URL(string: s.url) == nil { ok = false; messages.append("FAIL: URL inválida \(s.url)") }
        }
        messages.append(ok ? "RESULTADO: OK" : "RESULTADO: ERRORES")
        return (ok, messages)
    }
}
