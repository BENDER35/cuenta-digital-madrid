import SwiftUI

struct ContentView: View {
    @State private var selectedMethod: AuthMethod = .certificado
    @State private var status: String = "Selecciona un método y abre el acceso oficial."
    @Environment(\.openURL) private var openURL

    var body: some View {
        NavigationStack {
            List {
                Section("Método de acceso") {
                    Picker("Método", selection: $selectedMethod) {
                        ForEach(AuthMethod.allCases) { m in
                            Text(m.rawValue).tag(m)
                        }
                    }
                    .pickerStyle(.navigationLink)

                    Text(selectedMethod.details)
                        .font(.footnote)
                        .foregroundStyle(.secondary)

                    Button {
                        if let url = URL(string: selectedMethod.url) {
                            openURL(url)
                            status = "Abierto: \(selectedMethod.rawValue)"
                        }
                    } label: {
                        Label("Abrir acceso a la Cuenta Digital", systemImage: "person.badge.key")
                    }
                }

                Section("Servicios de la Comunidad de Madrid") {
                    ForEach(MadridCatalog.services) { s in
                        Button {
                            if let url = URL(string: s.url) { openURL(url) }
                        } label: {
                            VStack(alignment: .leading, spacing: 4) {
                                Text(s.name).font(.body)
                                Text("[\(s.category)] \(s.desc)")
                                    .font(.caption)
                                    .foregroundStyle(.secondary)
                            }
                        }
                    }
                }

                Section("Oficina de empleo: prestaciones y subsidios") {
                    VStack(alignment: .leading, spacing: 8) {
                        Text("Servicios principales").font(.headline)
                        Text("• Alta/renovación/modificación de demanda (DARDE)\n• Orientación laboral y ofertas\n• Derivación a formación\n• Programas de empleo y autoempleo")
                            .font(.caption)
                        Text("Prestaciones/subsidios (SEPE)").font(.headline)
                        Text("• Prestación contributiva (paro)\n• Subsidio por desempleo\n• Renta Activa de Inserción (RAI)\n• Subsidio para mayores de 52 años\n• Ingreso Mínimo Vital (según caso)")
                            .font(.caption)
                        Text("Importante: mantén la demanda al día; muchas gestiones requieren cita previa; lleva DNI/NIE.")
                            .font(.caption)
                            .foregroundStyle(.secondary)
                    }
                    Button("Abrir Oficinas de Empleo") {
                        if let url = URL(string: MadridCatalog.oficinaEmpleo) { openURL(url) }
                    }
                    Button("Abrir prestaciones SEPE") {
                        if let url = URL(string: MadridCatalog.sepePrestaciones) { openURL(url) }
                    }
                }

                Section("Aviso") {
                    Text("Esta app abre los accesos oficiales de la Comunidad de Madrid. No recoge ni almacena credenciales. La autenticación se realiza en la sede oficial (certificado FNMT/Camerfirma, DNIe, Cl@ve PIN o Cl@ve Permanente).")
                        .font(.footnote)
                        .foregroundStyle(.secondary)
                    Text(status).font(.footnote)
                }
            }
            .navigationTitle("Cuenta Digital Madrid")
        }
    }
}

// Duplicated minimal models for the standalone iOSApp folder (when not using the SPM package).
// When building with the SPM package, remove these and import CuentaDigitalAppCore.
#if !canImport(CuentaDigitalAppCore)
enum AuthMethod: String, CaseIterable, Identifiable, Codable {
    case certificado = "Certificado digital (FNMT / Camerfirma / otros)"
    case dnie = "DNI electrónico (DNIe)"
    case clavePin = "Cl@ve PIN"
    case clavePermanente = "Cl@ve Permanente"
    var id: String { rawValue }
    var url: String {
        switch self {
        case .certificado, .dnie: return "https://sede.comunidad.madrid/acceso-certificado-digital"
        case .clavePin, .clavePermanente: return "https://sede.comunidad.madrid/acceso-clave"
        }
    }
    var details: String {
        switch self {
        case .certificado: return "Certificado digital cualificado instalado (FNMT, Camerfirma u otros)."
        case .dnie: return "DNI electrónico con lector compatible y certificados activos."
        case .clavePin: return "PIN de un solo uso desde la app Cl@ve PIN o carta invitación."
        case .clavePermanente: return "Usuario y contraseña Cl@ve Permanente (OTP si se solicita)."
        }
    }
}
struct ServiceItem: Identifiable { let id: String; let name: String; let desc: String; let url: String; let category: String }
enum MadridCatalog {
    static let cuentaDigitalHome = "https://sede.comunidad.madrid/cuenta-digital"
    static let oficinaEmpleo = "https://www.comunidad.madrid/servicios/empleo/oficinas-empleo"
    static let sepePrestaciones = "https://www.sepe.es/HomeSepe/prestaciones-desempleo.html"
    static let services: [ServiceItem] = [
        ServiceItem(id:"cuenta", name:"Mi Cuenta Digital", desc:"Panel personal: datos, notificaciones y trámites.", url:cuentaDigitalHome, category:"Cuenta"),
        ServiceItem(id:"sede", name:"Sede electrónica", desc:"Catálogo general de trámites electrónicos.", url:"https://sede.comunidad.madrid/", category:"Trámites"),
        ServiceItem(id:"empleo", name:"Oficinas de Empleo", desc:"Información y localización de oficinas de empleo.", url:oficinaEmpleo, category:"Empleo"),
        ServiceItem(id:"cita-empleo", name:"Cita previa empleo", desc:"Solicitar o gestionar cita previa.", url:"https://www.comunidad.madrid/servicios/empleo/cita-previa-oficinas-empleo", category:"Empleo"),
        ServiceItem(id:"demandante", name:"Demanda de empleo (DARDE)", desc:"Alta, renovación o modificación.", url:"https://www.comunidad.madrid/servicios/empleo/demanda-empleo", category:"Empleo"),
        ServiceItem(id:"prestaciones", name:"Prestaciones SEPE", desc:"Prestaciones y subsidios por desempleo.", url:sepePrestaciones, category:"Empleo"),
        ServiceItem(id:"formacion", name:"Formación para el empleo", desc:"Cursos y certificados de profesionalidad.", url:"https://www.comunidad.madrid/servicios/empleo/formacion-empleo", category:"Empleo"),
        ServiceItem(id:"notificaciones", name:"Notificaciones electrónicas", desc:"Consulta y firma de notificaciones.", url:"https://sede.comunidad.madrid/notificaciones-electronicas", category:"Cuenta"),
        ServiceItem(id:"cita-sanitaria", name:"Cita sanitaria", desc:"Pedir y gestionar cita sanitaria.", url:"https://www.comunidad.madrid/servicios/salud/cita-sanitaria", category:"Sanidad"),
        ServiceItem(id:"educacion", name:"Trámites de educación", desc:"Admisión, becas y otros.", url:"https://www.comunidad.madrid/servicios/educacion", category:"Educación"),
        ServiceItem(id:"impuestos", name:"Impuestos y tasas (ATRIAN)", desc:"Consulta y pago de tributos.", url:"https://sede.comunidad.madrid/atencion-tributaria", category:"Tributos")
    ]
}
#endif
