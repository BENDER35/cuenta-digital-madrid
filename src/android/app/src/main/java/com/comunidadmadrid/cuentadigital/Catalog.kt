package com.comunidadmadrid.cuentadigital

enum class AuthMethod(val label: String, val url: String, val details: String) {
    CERTIFICADO(
        "Certificado digital (FNMT / Camerfirma / otros)",
        "https://sede.comunidad.madrid/acceso-certificado-digital",
        "Acceso con certificado digital cualificado instalado en el dispositivo (FNMT, Camerfirma u otros prestadores)."
    ),
    DNIE(
        "DNI electrónico (DNIe)",
        "https://sede.comunidad.madrid/acceso-certificado-digital",
        "Acceso con DNI electrónico. Requiere lector compatible y certificados activos."
    ),
    CLAVE_PIN(
        "Cl@ve PIN",
        "https://sede.comunidad.madrid/acceso-clave",
        "Acceso con PIN de un solo uso desde la app Cl@ve PIN o carta invitación."
    ),
    CLAVE_PERMANENTE(
        "Cl@ve Permanente",
        "https://sede.comunidad.madrid/acceso-clave",
        "Acceso con usuario y contraseña de Cl@ve Permanente (OTP si se solicita)."
    )
}

data class ServiceItem(val id: String, val name: String, val desc: String, val url: String, val category: String)

object MadridCatalog {
    const val CUENTA_DIGITAL_HOME = "https://sede.comunidad.madrid/cuenta-digital"
    const val OFICINA_EMPLEO = "https://www.comunidad.madrid/servicios/empleo/oficinas-empleo"
    const val CITA_EMPLEO = "https://www.comunidad.madrid/servicios/empleo/cita-previa-oficinas-empleo"
    const val SEPE_PRESTACIONES = "https://www.sepe.es/HomeSepe/prestaciones-desempleo.html"

    val services = listOf(
        ServiceItem("cuenta", "Mi Cuenta Digital", "Panel personal: datos, notificaciones y trámites.", CUENTA_DIGITAL_HOME, "Cuenta"),
        ServiceItem("sede", "Sede electrónica", "Catálogo general de trámites electrónicos.", "https://sede.comunidad.madrid/", "Trámites"),
        ServiceItem("empleo", "Oficinas de Empleo", "Información y localización de oficinas de empleo.", OFICINA_EMPLEO, "Empleo"),
        ServiceItem("cita-empleo", "Cita previa empleo", "Solicitar o gestionar cita previa en oficinas de empleo.", CITA_EMPLEO, "Empleo"),
        ServiceItem("demandante", "Demanda de empleo (DARDE)", "Alta, renovación o modificación de la demanda.", "https://www.comunidad.madrid/servicios/empleo/demanda-empleo", "Empleo"),
        ServiceItem("prestaciones", "Prestaciones SEPE", "Prestaciones y subsidios por desempleo (SEPE).", SEPE_PRESTACIONES, "Empleo"),
        ServiceItem("formacion", "Formación para el empleo", "Cursos y certificados de profesionalidad.", "https://www.comunidad.madrid/servicios/empleo/formacion-empleo", "Empleo"),
        ServiceItem("notificaciones", "Notificaciones electrónicas", "Consulta y firma de notificaciones.", "https://sede.comunidad.madrid/notificaciones-electronicas", "Cuenta"),
        ServiceItem("cita-sanitaria", "Cita sanitaria", "Pedir y gestionar cita sanitaria.", "https://www.comunidad.madrid/servicios/salud/cita-sanitaria", "Sanidad"),
        ServiceItem("tarjeta-sanitaria", "Tarjeta sanitaria", "Trámites de la tarjeta sanitaria.", "https://www.comunidad.madrid/servicios/salud/tarjeta-sanitaria", "Sanidad"),
        ServiceItem("educacion", "Trámites de educación", "Admisión, becas y otros trámites educativos.", "https://www.comunidad.madrid/servicios/educacion", "Educación"),
        ServiceItem("impuestos", "Impuestos y tasas (ATRIAN)", "Consulta y pago de tributos y tasas.", "https://sede.comunidad.madrid/atencion-tributaria", "Tributos")
    )

    fun selfCheck(): Pair<Boolean, List<String>> {
        val messages = mutableListOf<String>()
        var ok = true
        messages += "Servicios: ${services.size}"
        messages += "Métodos: ${AuthMethod.values().size}"
        if (services.size < 5) { ok = false; messages += "FAIL: pocos servicios" }
        if (AuthMethod.values().size != 4) { ok = false; messages += "FAIL: métodos incompletos" }
        for (s in services) {
            if (!s.url.startsWith("http://") && !s.url.startsWith("https://")) {
                ok = false; messages += "FAIL: URL inválida ${s.url}"
            }
        }
        messages += if (ok) "RESULTADO: OK" else "RESULTADO: ERRORES"
        return ok to messages
    }
}
