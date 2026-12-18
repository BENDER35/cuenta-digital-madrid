import Foundation
#if canImport(AppKit)
import AppKit
#endif

// CuentaDigitalMadrid - versión macOS (CLI)
// Abre los accesos oficiales de la Cuenta Digital de la Comunidad de Madrid.
// No recoge ni almacena credenciales.

enum AuthMethod: String, CaseIterable {
    case certificado = "Certificado digital (FNMT / Camerfirma / otros)"
    case dnie = "DNI electrónico (DNIe)"
    case clavePin = "Cl@ve PIN"
    case clavePermanente = "Cl@ve Permanente"

    var url: String {
        switch self {
        case .certificado, .dnie: return "https://sede.comunidad.madrid/acceso-certificado-digital"
        case .clavePin, .clavePermanente: return "https://sede.comunidad.madrid/acceso-clave"
        }
    }
}

struct Service {
    let id: String; let name: String; let desc: String; let url: String; let category: String
}

let services: [Service] = [
    Service(id: "cuenta", name: "Mi Cuenta Digital", desc: "Panel personal: datos, notificaciones y trámites.", url: "https://sede.comunidad.madrid/cuenta-digital", category: "Cuenta"),
    Service(id: "sede", name: "Sede electrónica", desc: "Catálogo general de trámites electrónicos.", url: "https://sede.comunidad.madrid/", category: "Trámites"),
    Service(id: "empleo", name: "Oficinas de Empleo", desc: "Información y localización de oficinas de empleo.", url: "https://www.comunidad.madrid/servicios/empleo/oficinas-empleo", category: "Empleo"),
    Service(id: "cita-empleo", name: "Cita previa empleo", desc: "Solicitar o gestionar cita previa en oficinas de empleo.", url: "https://www.comunidad.madrid/servicios/empleo/cita-previa-oficinas-empleo", category: "Empleo"),
    Service(id: "demandante", name: "Demanda de empleo (DARDE)", desc: "Alta, renovación o modificación de la demanda.", url: "https://www.comunidad.madrid/servicios/empleo/demanda-empleo", category: "Empleo"),
    Service(id: "prestaciones", name: "Prestaciones SEPE", desc: "Prestaciones y subsidios por desempleo (SEPE).", url: "https://www.sepe.es/HomeSepe/prestaciones-desempleo.html", category: "Empleo"),
    Service(id: "formacion", name: "Formación para el empleo", desc: "Cursos y certificados de profesionalidad.", url: "https://www.comunidad.madrid/servicios/empleo/formacion-empleo", category: "Empleo"),
    Service(id: "notificaciones", name: "Notificaciones electrónicas", desc: "Consulta y firma de notificaciones.", url: "https://sede.comunidad.madrid/notificaciones-electronicas", category: "Cuenta"),
    Service(id: "cita-sanitaria", name: "Cita sanitaria", desc: "Pedir y gestionar cita sanitaria.", url: "https://www.comunidad.madrid/servicios/salud/cita-sanitaria", category: "Sanidad"),
    Service(id: "tarjeta-sanitaria", name: "Tarjeta sanitaria", desc: "Trámites de la tarjeta sanitaria.", url: "https://www.comunidad.madrid/servicios/salud/tarjeta-sanitaria", category: "Sanidad"),
    Service(id: "educacion", name: "Trámites de educación", desc: "Admisión, becas y otros trámites educativos.", url: "https://www.comunidad.madrid/servicios/educacion", category: "Educación"),
    Service(id: "impuestos", name: "Impuestos y tasas (ATRIAN)", desc: "Consulta y pago de tributos y tasas.", url: "https://sede.comunidad.madrid/atencion-tributaria", category: "Tributos")
]

func openURL(_ url: String) {
    #if canImport(AppKit)
    if let u = URL(string: url) { NSWorkspace.shared.open(u); print("Navegador abierto: \(url)") ; return }
    #endif
    // Fallback for CLI use
    let p = Process()
    p.executableURL = URL(fileURLWithPath: "/usr/bin/open")
    p.arguments = [url]
    do { try p.run(); print("Navegador abierto: \(url)") }
    catch { print("Abre manualmente: \(url)") }
}

func listCertificates() -> [(name: String, issuer: String)] {
    // Use macOS `security` tool to list identities (certs with private key)
    let p = Process()
    p.executableURL = URL(fileURLWithPath: "/usr/bin/security")
    p.arguments = ["find-identity", "-v", "-p", "codesigning"]
    let pipe = Pipe(); p.standardOutput = pipe; p.standardError = Pipe()
    var results: [(String,String)] = []
    do {
        try p.run(); p.waitUntilExit()
        let data = pipe.fileHandleForReading.readDataToEndOfFile()
        let out = String(data: data, encoding: .utf8) ?? ""
        for line in out.split(separator: "\n") {
            let s = String(line)
            if s.contains(")") {
                // crude parse: extract quoted name
                if let r1 = s.range(of: "\""), let r2 = s[r1.upperBound...].range(of: "\"") {
                    let name = String(s[r1.upperBound..<r2.lowerBound])
                    let lower = name.lowercased()
                    if lower.contains("fnmt") || lower.contains("camerfirma") || lower.contains("dnie") || lower.contains("dni") {
                        results.append((name, "detectado por nombre"))
                    }
                }
            }
        }
    } catch { /* ignore */ }
    // Also try listing all identities (not just codesigning)
    let p2 = Process()
    p2.executableURL = URL(fileURLWithPath: "/usr/bin/security")
    p2.arguments = ["find-identity", "-v"]
    let pipe2 = Pipe(); p2.standardOutput = pipe2; p2.standardError = Pipe()
    do {
        try p2.run(); p2.waitUntilExit()
        let data = pipe2.fileHandleForReading.readDataToEndOfFile()
        let out = String(data: data, encoding: .utf8) ?? ""
        for line in out.split(separator: "\n") {
            let s = String(line)
            if let r1 = s.range(of: "\""), let r2 = s[r1.upperBound...].range(of: "\"") {
                let name = String(s[r1.upperBound..<r2.lowerBound])
                if !results.contains(where: { $0.name == name }) {
                    results.append((name, "identidad"))
                }
            }
        }
    } catch { }
    return results
}

func showEmployment() {
    print("""
    
    === OFICINA DE EMPLEO - COMUNIDAD DE MADRID ===
    Servicios: alta/renovación/modificación de demanda (DARDE), orientación laboral,
    información de ofertas, derivación a formación, programas de empleo y autoempleo.
    
    Prestaciones y subsidios (SEPE, con requisitos de demanda):
     - Prestación contributiva por desempleo (paro)
     - Subsidio por desempleo
     - Renta Activa de Inserción (RAI)
     - Subsidio para mayores de 52 años
     - Ingreso Mínimo Vital (Seguridad Social)
    
    Notas: mantén la demanda al día; muchas gestiones requieren cita previa; lleva DNI/NIE.
    Oficinas CM: https://www.comunidad.madrid/servicios/empleo/oficinas-empleo
    Cita previa: https://www.comunidad.madrid/servicios/empleo/cita-previa-oficinas-empleo
    SEPE: https://www.sepe.es/HomeSepe/prestaciones-desempleo.html
    """)
}

func selfCheck() -> Bool {
    print("== Autocomprobación CuentaDigitalMadrid (macOS) ==")
    var ok = true
    print("[OK] Servicios cargados: \(services.count)")
    print("[OK] Métodos de acceso: \(AuthMethod.allCases.count)")
    if services.count < 5 { print("[FAIL] Pocos servicios"); ok = false }
    for s in services {
        if URL(string: s.url) == nil { print("[FAIL] URL inválida: \(s.url)"); ok = false }
    }
    print("[OK] URLs válidas")
    print("[OK] Métodos: certificado (FNMT/Camerfirma), DNIe, Cl@ve PIN, Cl@ve Permanente")
    let certs = listCertificates()
    print("[INFO] Certificados/identidades detectados: \(certs.count)")
    for c in certs.prefix(5) { print("     - \(c.name)") }
    print(ok ? "RESULTADO: OK" : "RESULTADO: ERRORES")
    return ok
}

func main() {
    let args = CommandLine.arguments
    if args.contains("--check") || args.contains("--test") {
        exit(selfCheck() ? 0 : 1)
    }
    var selected: AuthMethod = .certificado
    print("Cuenta Digital - Comunidad de Madrid (macOS)")
    print("Aviso: abre accesos oficiales. No recoge ni almacena credenciales.\n")
    while true {
        print("\n==============================================")
        print("  CUENTA DIGITAL - COMUNIDAD DE MADRID (macOS)")
        print("==============================================")
        print("Método actual: \(selected.rawValue)")
        print("1. Elegir método de acceso")
        print("2. Detectar certificados/identidades")
        print("3. Abrir acceso a la Cuenta Digital")
        print("4. Ver y abrir servicios")
        print("5. Oficina de empleo: info y prestaciones")
        print("0. Salir")
        print("Opción: ", terminator: "")
        guard let line = readLine()?.trimmingCharacters(in: .whitespaces) else { break }
        switch line {
        case "1":
            for (i,m) in AuthMethod.allCases.enumerated() { print("  \(i+1). \(m.rawValue)") }
            print("Elige: ", terminator: "")
            if let l = readLine(), let n = Int(l), n>=1, n<=AuthMethod.allCases.count { selected = AuthMethod.allCases[n-1]; print("Seleccionado: \(selected.rawValue)") }
        case "2":
            let certs = listCertificates()
            if certs.isEmpty { print("No se detectaron identidades. Comprueba Llavero de macOS / certificado FNMT / Camerfirma / DNIe.") }
            else { print("Identidades encontradas:"); for c in certs { print(" - \(c.name)") } }
            print("Nota: el navegador usará el certificado instalado en tu Llavero al acceder a la sede.")
        case "3":
            print("Abriendo \(selected.rawValue): \(selected.url)")
            openURL(selected.url)
        case "4":
            for (i,s) in services.enumerated() { print("  \(i+1). [\(s.category)] \(s.name) - \(s.desc)") }
            print("Elige (0 volver): ", terminator: "")
            if let l = readLine(), let n = Int(l), n>=1, n<=services.count { openURL(services[n-1].url) }
        case "5":
            showEmployment()
            print("¿Abrir Oficinas de Empleo? (s/N): ", terminator: "")
            if let l = readLine()?.lowercased(), ["s","si","sí","y","yes"].contains(l) { openURL("https://www.comunidad.madrid/servicios/empleo/oficinas-empleo") }
        case "0","q","Q": print("Hasta luego."); return
        default: print("Opción no válida.")
        }
    }
}

main()
