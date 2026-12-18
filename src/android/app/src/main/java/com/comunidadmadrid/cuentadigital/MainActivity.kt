package com.comunidadmadrid.cuentadigital

import android.content.Intent
import android.net.Uri
import android.os.Bundle
import android.view.View
import android.widget.*
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity

class MainActivity : AppCompatActivity() {
    private var selectedMethod: AuthMethod = AuthMethod.CERTIFICADO

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        val spinner = findViewById<Spinner>(R.id.spinnerMethod)
        spinner.adapter = ArrayAdapter(
            this,
            android.R.layout.simple_spinner_item,
            AuthMethod.values().map { it.label }
        ).also { it.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item) }
        spinner.onItemSelectedListener = object : AdapterView.OnItemSelectedListener {
            override fun onItemSelected(parent: AdapterView<*>?, view: View?, position: Int, id: Long) {
                selectedMethod = AuthMethod.values()[position]
                findViewById<TextView>(R.id.textMethodDetails).text = selectedMethod.details
            }
            override fun onNothingSelected(parent: AdapterView<*>?) {}
        }

        findViewById<Button>(R.id.buttonOpenCuenta).setOnClickListener { openUrl(selectedMethod.url) }
        findViewById<Button>(R.id.buttonServices).setOnClickListener { showServices() }
        findViewById<Button>(R.id.buttonEmpleo).setOnClickListener { showEmpleo() }
        findViewById<Button>(R.id.buttonCheck).setOnClickListener {
            val r = MadridCatalog.selfCheck()
            AlertDialog.Builder(this)
                .setTitle(if (r.first) "Autocomprobación OK" else "Autocomprobación con errores")
                .setMessage(r.second.joinToString("\n"))
                .setPositiveButton("Aceptar", null)
                .show()
        }
    }

    private fun openUrl(url: String) {
        startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(url)))
    }

    private fun showServices() {
        val names = MadridCatalog.services.map { "[${it.category}] ${it.name}\n${it.desc}" }.toTypedArray()
        AlertDialog.Builder(this)
            .setTitle("Servicios de la Comunidad de Madrid")
            .setItems(names) { _, which -> openUrl(MadridCatalog.services[which].url) }
            .setPositiveButton("Cerrar", null)
            .show()
    }

    private fun showEmpleo() {
        val msg = """
            Servicios en Oficinas de Empleo:
            - Alta/renovación/modificación de demanda (DARDE)
            - Orientación laboral e información de ofertas
            - Derivación a formación y programas de empleo/autoempleo

            Prestaciones y subsidios (SEPE):
            - Prestación contributiva (paro)
            - Subsidio por desempleo
            - Renta Activa de Inserción (RAI)
            - Subsidio para mayores de 52 años
            - Ingreso Mínimo Vital (según caso)

            Notas: mantén la demanda al día; muchas gestiones requieren cita previa; lleva DNI/NIE.
        """.trimIndent()
        AlertDialog.Builder(this)
            .setTitle("Oficina de Empleo")
            .setMessage(msg)
            .setPositiveButton("Ver oficinas") { _, _ -> openUrl(MadridCatalog.OFICINA_EMPLEO) }
            .setNeutralButton("Cita previa") { _, _ -> openUrl(MadridCatalog.CITA_EMPLEO) }
            .setNegativeButton("Prestaciones SEPE") { _, _ -> openUrl(MadridCatalog.SEPE_PRESTACIONES) }
            .show()
    }
}
