using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PagoPermiso.Datos;
using PagoPermiso.Models;
using PagoPermiso.Models.ModelViews;
using PagoPermiso.Utiles;

namespace PagoPermiso.Controllers
{
    public class ValidacionController : Controller
    {
        private readonly PermisosCirculacionServicios _permisosCirculacionServicios;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ValidacionController> _log;


        public ValidacionController(IConfiguration configuration, PermisosCirculacionServicios permisosCirculacionServicios, ILogger<ValidacionController> log)
        {
            _permisosCirculacionServicios = permisosCirculacionServicios;
            _configuration = configuration;
            _log = log;

        }

        private class SoapResultado
        {
            public bool Exito { get; set; }           // false = error de servicio → redirigir al inicio
            public bool Vigente { get; set; }          // false = sin vigencia → mostrar alerta y bloquear botón
            public string Aseguradora { get; set; }
            public string Vencimiento { get; set; }
            public string MensajeError { get; set; }
        }

        private async Task<SoapResultado> SoapAsync(string patente)
        {
            string errorGenerico = "Error al consultar SOAP<br><br>Por favor inténtelo más tarde|4";

            string codigo = _configuration.GetSection("SeguroObligatorioWS").GetValue<string>("Codigo");
            string usuario = _configuration.GetSection("SeguroObligatorioWS").GetValue<string>("Usuario");
            string password = _configuration.GetSection("SeguroObligatorioWS").GetValue<string>("Password");

            var patenteFormateado = "";

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            ServiceReference1.wsEsoapVM2SoapClient.EndpointConfiguration cfg = new ServiceReference1.wsEsoapVM2SoapClient.EndpointConfiguration();
            ServiceReference1.wsEsoapVM2SoapClient aach = new ServiceReference1.wsEsoapVM2SoapClient(cfg);

            Regex PatenteNueva = new Regex(@"^[a-zA-Z]{4}[0-9]{2}$");
            Regex PatenteAntigua = new Regex(@"^[a-zA-Z]{2}[0-9]{4}$");
            Regex Moto = new Regex(@"^[a-zA-Z]{3}[0-9]{3}$");

            if (PatenteAntigua.IsMatch(patente))
                patenteFormateado = patente.Substring(0, 2) + " " + patente.Substring(patente.Length - 4);

            if (PatenteNueva.IsMatch(patente))
                patenteFormateado = patente.Substring(0, 4) + " " + patente.Substring(patente.Length - 2);

            if (Moto.IsMatch(patente))
                patenteFormateado = patente.Substring(0, 3) + " " + patente.Substring(patente.Length - 3);

            var aachConsulta = await aach.Consulta_eSOAPAsync("", patenteFormateado, usuario, password, codigo);

            var res = Funciones.ArrayOfXElementToDataSet(aachConsulta);

            if (res.Tables[0].Rows.Count == 0)
            {
                _log.LogError($"patente = {patente} Error al conectar al WebService de validación SOAP... sin filas");
                return new SoapResultado { Exito = false, MensajeError = errorGenerico };
            }

            foreach (DataRow item in res.Tables[0].Rows)
            {
                if (item["Estado"].ToString() != "00")
                {
                    string glosa = "";
                    try { glosa = item["Glosa"].ToString(); } catch { }

                    _log.LogError($"patente = {patente} SOAP estado inválido... {glosa}");
                    return new SoapResultado { Exito = false, MensajeError = "Error al consultar SOAP:<br><br><code>" + glosa + "</code>|4" };
                }

                string fechaVencimiento = "";
                try
                {
                    DateTime dt;
                    DateTime.TryParseExact(item["FechaTermino"].ToString(), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
                    fechaVencimiento = dt.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    _log.LogError($"patente = {patente} SOAP error al convertir fecha... {ex}");
                    return new SoapResultado { Exito = false, MensajeError = errorGenerico };
                }

                DateTime fechaF = Convert.ToDateTime(fechaVencimiento).Date;
                DateTime fechaValida = Convert.ToDateTime(_configuration.GetSection("Soap").GetValue<string>("fechaValida")).Date;
                bool vigente = fechaF > fechaValida;

                if (vigente)
                    _log.LogError($"SOAP vigente... {fechaVencimiento} - {patente}");
                else
                    _log.LogError($"patente = {patente} SOAP no vigente. Fecha vencimiento: {fechaVencimiento}");

                return new SoapResultado
                {
                    Exito = true,
                    Vigente = vigente,
                    Aseguradora = item["NombreCompania"].ToString(),
                    Vencimiento = fechaVencimiento
                };
            }

            _log.LogError($"patente = {patente} SOAP sin datos del servicio");
            return new SoapResultado { Exito = false, MensajeError = errorGenerico };
        }
        private async Task<bool> RevisionTecnicaAsync(string patente)
        {
            string resultado = "";
            string fecha_ven = "";
            string errorGenerico = "Error al consultar RevisionTecnica<br><br>Por favor inténtelo más tarde|4";
            string usuario = _configuration.GetSection("RevisionTecnicaApi").GetValue<string>("Usuario");
            string pass = _configuration.GetSection("RevisionTecnicaApi").GetValue<string>("Password");

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                ServiceReference2.ServicioRevisionesTecnicasRemoteClient.EndpointConfiguration sr = new ServiceReference2.ServicioRevisionesTecnicasRemoteClient.EndpointConfiguration();
                ServiceReference2.ServicioRevisionesTecnicasRemoteClient rt = new ServiceReference2.ServicioRevisionesTecnicasRemoteClient(sr);

                var SRTrespuesta = await rt.consultaRevisionTecnicaAsync(usuario, pass, patente);

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(SRTrespuesta);

                string jsonText = JsonConvert.SerializeXmlNode(doc);

                XmlNodeList xPersonas = doc.GetElementsByTagName("VEHICULO");
                XmlNodeList xLista = ((XmlElement)xPersonas[0]).GetElementsByTagName("REVISION_TECNICA");

                foreach (XmlElement nodo in xLista)
                {
                    resultado = nodo.GetAttribute("MENSAJE_RESULTADO");
                    fecha_ven = nodo.GetAttribute("FECHA_VENCIMIENTO");
                }

                if (resultado == "Rechazada")
                {
                    _log.LogError($"patente = {patente} Su Revision Tecnica a sido Rechazada {errorGenerico}");
                    TempData["MensajeRespuesta"] = "Su Revision Tecnica a sido Rechazada";
                    return false;
                }
                if (resultado == "Revision vencida")
                {
                    _log.LogError($"patente = {patente} Su Revision Tecnica a sido Rechazada {errorGenerico}");
                    TempData["MensajeRespuesta"] = "Su Revision Tecnica a sido Rechazada";
                    return false;
                }
                ViewBag.resultadoRT = resultado;
                ViewBag.fecha_ven = fecha_ven;
            }
            catch (Exception ex)
            {
                _log.LogError($"patente = {patente} Su vehiculo esta homologado aun sin datos {errorGenerico}");
                ViewBag.resultadoRT = "HOMOLOGADO";
                ViewBag.fecha_ven = "";
            }

            return true;
        }

        public IActionResult Index()
        {
            string errorGenerico = "Error al consultar datos<br><br>Por favor inténtelo más tarde|4";
            string rut = HttpContext.Session.GetString("rut");
            string patente = HttpContext.Session.GetString("patente");
            int? anio_pago = HttpContext.Session.GetInt32("anio_pago");
            string totalApagar = HttpContext.Session.GetString("valor");

            PatenteDatosVistaModel datosPatenteVita = _permisosCirculacionServicios.ValidarPatenteDatosPago_TMP_Vista(patente);

            ViewBag.Nombre = datosPatenteVita.nombre_propietario;
            ViewBag.Rut = datosPatenteVita.rut;
            ViewBag.Marca = datosPatenteVita.Marca;
            ViewBag.Chasis = datosPatenteVita.chasis;

            if (patente == null || rut == null || anio_pago == null)
            {
                TempData["MensajeRespuesta"] = errorGenerico;
                _log.LogError($"Se perdió la sesión... {errorGenerico}");

                return RedirectToAction("Index", "Inicio");
            }

            string Soap = _configuration.GetSection("Soap").GetValue<string>("Valor");
            if (Soap == "1")
            {
                Task<SoapResultado> resSoap = SoapAsync(patente);
                resSoap.Wait();
                SoapResultado soap = resSoap.Result;

                ViewBag.SoapAseguradora = soap.Aseguradora ?? "";
                ViewBag.SoapVencimiento = soap.Vencimiento ?? "";
                ViewBag.SoapVigente = soap.Exito && soap.Vigente;

                if (!soap.Exito)
                    _log.LogError($"patente = {patente} SOAP con error de servicio, se continúa a la vista con botón bloqueado.");
            }
            else
            {
                ViewBag.SoapVigente = true;
                ViewBag.SoapAseguradora = "";
                ViewBag.SoapVencimiento = "";
            }

            string RevisionTecnica = _configuration.GetSection("RevisionTecnica").GetValue<string>("Valor");

            if (RevisionTecnica == "1")
            {
                Task<bool> resRevTec = RevisionTecnicaAsync(patente);
                resRevTec.Wait();

                if (!resRevTec.Result)
                {
                    TempData["MensajeRespuesta"] = "Revisión Técnica no vigente|4";
                    return RedirectToAction("Index", "Inicio");
                }
            }

            PatenteDatosPagoModel datosPatente = _permisosCirculacionServicios.ValidarPatenteDatosPago_TMP(patente);
            if (datosPatente == null)
            {
                TempData["MensajeRespuesta"] = "Patente no registrada, favor tomar contacto con Municipalidad de Alhue|4";
                return RedirectToAction("Index", "Inicio");
            }

            int cuotaAnio = Int32.Parse(_configuration.GetSection("FechaCuotas").GetValue<string>("cuota1"));
            DateTime date_1 = DateTime.Now;
            DateTime date_2 = new DateTime(cuotaAnio, 08, 01);
            string cuota = datosPatente.cuota;
            string cuotaTotal = "0";
            string cuota1 = "0";
            string cuota2 = "0";
            string cuotaTotalCamion = "0";
            string cuotaTotalBuses = "0";


            if (cuota == "BUSES")
            {
                cuotaTotalBuses = "1";
            }
            else if (cuota == "CAMION")
            {
                cuotaTotalCamion = "1";
            }
            else if (cuota == "TOTAL")
            {
                cuotaTotal = "1";
            }
            else if (cuota == "CUOTA 1" && date_1 <= date_2)
            {
                cuota1 = "1";
            }
            else if (cuota == "CUOTA 2")
            {
                cuota2 = "1";
            }
            else if (cuota == "")
            {
                cuota1 = "1";
                cuotaTotal = "1";
            }

            var datosMulta = _permisosCirculacionServicios.ValidarPatenteDatosPagoMultaTMP(patente); 
            ViewBag.datosMulta = datosMulta;

            int totalMulta = 0;

            foreach (var item in datosMulta)
            {
                totalMulta = totalMulta + int.Parse(item.total);
            }

            ViewBag.totalMulta = totalMulta.ToString("N0");


            int valorPermisoConExtra = datosPatente.total_neto + datosPatente.ipc + datosPatente.interes;
            int valorPermisoSinExtra = datosPatente.total_neto;

            ViewBag.soloCuota1 = cuota1;
            ViewBag.soloCuota2 = cuota2;
            ViewBag.total = cuotaTotal;
            ViewBag.totalcamion = cuotaTotalCamion;
            ViewBag.totalbuses = cuotaTotalBuses;

            ViewBag.IPCCuota = (datosPatente.ipc / 2).ToString("N0");
            ViewBag.InteresCuota = (datosPatente.interes ).ToString("N0");

            ViewBag.IPCTotal = (datosPatente.ipc).ToString("N0");
            ViewBag.InteresTotal = (datosPatente.interes).ToString("N0");

            ViewBag.Permiso = (valorPermisoSinExtra).ToString("N0");
            ViewBag.ValorCuotasPermiso = (valorPermisoSinExtra / 2).ToString("N0");

            ViewBag.ValorCuota1 = (valorPermisoConExtra / 2 + datosPatente.ipc / 2 + datosPatente.interes / 2).ToString("N0");
            ViewBag.ValorCuota2 = (valorPermisoConExtra / 2).ToString("N0");
            ViewBag.ValorTotal = (valorPermisoConExtra).ToString("N0");

            HttpContext.Session.SetInt32("ValorCuota1", valorPermisoConExtra / 2 + datosPatente.ipc / 2 + datosPatente.interes / 2);
            HttpContext.Session.SetInt32("ValorCuota2", valorPermisoConExtra / 2);
            HttpContext.Session.SetInt32("ValorTotal", valorPermisoConExtra);
            HttpContext.Session.SetInt32("totalMulta", totalMulta);
            HttpContext.Session.SetInt32("IPC", datosPatente.ipc );
            HttpContext.Session.SetInt32("Interes", datosPatente.interes );
            HttpContext.Session.SetInt32("IPCTotal", datosPatente.ipc);
            HttpContext.Session.SetInt32("InteresTotal", datosPatente.interes);
            HttpContext.Session.SetInt32("Neto", datosPatente.total_neto / 2);
            HttpContext.Session.SetInt32("NetoTotal", datosPatente.total_neto);

            return View();
        }

        public IActionResult Pagar(CuotasPermisoCirculacionModelView pago)
        {
            string errorGenerico = "Error al consultar datos<br><br>Por favor inténtelo más tarde|4";
            int? valor = null;
            int? multa = null;
            int? total = null;
            int? interes = null;
            int? ipc = null;
            int? interestotal = null;
            int? ipctotal = null;
            int? neto = null;

            if (pago.TipoPago == null)
            {
                TempData["MensajeRespuesta"] = "Debe seleccionar el tipo de cuota|4";
                _log.LogError($"Se perdió la sesión... {errorGenerico}");

                return RedirectToAction("Index", "Validacion");
            }

            switch (pago.TipoPago)
            {
                case "1": //Cuota 1            
                    interes = HttpContext.Session.GetInt32("Interes");
                    ipc = HttpContext.Session.GetInt32("IPC");
                    neto = HttpContext.Session.GetInt32("Neto");
                    valor = HttpContext.Session.GetInt32("ValorCuota1");
                    multa = HttpContext.Session.GetInt32("totalMulta");
                    total = HttpContext.Session.GetInt32("ValorTotal");

                    HttpContext.Session.SetInt32("cuota", 1);
                    HttpContext.Session.SetInt32("valor", valor ?? 0);
                    HttpContext.Session.SetInt32("multa", multa ?? 0);
                    HttpContext.Session.SetInt32("total", total ?? 0);
                    HttpContext.Session.SetInt32("interes", interes ?? 0);
                    HttpContext.Session.SetInt32("ipc", ipc ?? 0);
                    HttpContext.Session.SetInt32("neto", neto ?? 0);

                    break;
                case "2": //Cuota 2
                    ipc = HttpContext.Session.GetInt32("IPC");
                    interes = HttpContext.Session.GetInt32("Interes");
                    neto = HttpContext.Session.GetInt32("Neto");
                    valor = HttpContext.Session.GetInt32("ValorCuota2");
                    multa = HttpContext.Session.GetInt32("totalMulta");
                    total = HttpContext.Session.GetInt32("ValorTotal");

                    HttpContext.Session.SetInt32("cuota", 2);
                    HttpContext.Session.SetInt32("valor", valor ?? 0);
                    HttpContext.Session.SetInt32("multa", multa ?? 0);
                    HttpContext.Session.SetInt32("total", total ?? 0);
                    HttpContext.Session.SetInt32("interes", interes ?? 0);
                    HttpContext.Session.SetInt32("ipc", ipc ?? 0);
                    HttpContext.Session.SetInt32("neto", neto ?? 0);

                    break;
                case "0": //Pago Total             
                    interestotal = HttpContext.Session.GetInt32("InteresTotal");
                    ipctotal = HttpContext.Session.GetInt32("IPCTotal");
                    neto = HttpContext.Session.GetInt32("NetoTotal");
                    valor = HttpContext.Session.GetInt32("ValorTotal");
                    multa = HttpContext.Session.GetInt32("totalMulta");
                    total = HttpContext.Session.GetInt32("ValorTotal");

                    HttpContext.Session.SetInt32("cuota", 0);
                    HttpContext.Session.SetInt32("valor", valor ?? 0);
                    HttpContext.Session.SetInt32("multa", multa ?? 0);
                    HttpContext.Session.SetInt32("total", total ?? 0);
                    HttpContext.Session.SetInt32("interes", interestotal ?? 0);
                    HttpContext.Session.SetInt32("ipc", ipctotal ?? 0);
                    HttpContext.Session.SetInt32("neto", neto ?? 0);

                    break;
                case "3": //Pago Total camion       
                    interestotal = HttpContext.Session.GetInt32("InteresTotal");
                    ipctotal = HttpContext.Session.GetInt32("IPCTotal");
                    neto = HttpContext.Session.GetInt32("NetoTotal");
                    valor = HttpContext.Session.GetInt32("ValorTotal");
                    multa = HttpContext.Session.GetInt32("totalMulta");
                    total = HttpContext.Session.GetInt32("ValorTotal");

                    HttpContext.Session.SetInt32("cuota", 3);
                    HttpContext.Session.SetInt32("valor", valor ?? 0);
                    HttpContext.Session.SetInt32("multa", multa ?? 0);
                    HttpContext.Session.SetInt32("total", total ?? 0);
                    HttpContext.Session.SetInt32("interes", interestotal ?? 0);
                    HttpContext.Session.SetInt32("ipc", ipctotal ?? 0);
                    HttpContext.Session.SetInt32("neto", neto ?? 0);

                    break;

                case "4": //Pago Total buses       
                    interestotal = HttpContext.Session.GetInt32("InteresTotal");
                    ipctotal = HttpContext.Session.GetInt32("IPCTotal");
                    neto = HttpContext.Session.GetInt32("NetoTotal");
                    valor = HttpContext.Session.GetInt32("ValorTotal");
                    multa = HttpContext.Session.GetInt32("totalMulta");
                    total = HttpContext.Session.GetInt32("ValorTotal");

                    HttpContext.Session.SetInt32("cuota", 3);
                    HttpContext.Session.SetInt32("valor", valor ?? 0);
                    HttpContext.Session.SetInt32("multa", multa ?? 0);
                    HttpContext.Session.SetInt32("total", total ?? 0);
                    HttpContext.Session.SetInt32("interes", interestotal ?? 0);
                    HttpContext.Session.SetInt32("ipc", ipctotal ?? 0);
                    HttpContext.Session.SetInt32("neto", neto ?? 0);

                    break;
            }

            if (valor == null || valor == 0)
            {
                TempData["MensajeRespuesta"] = errorGenerico;
                _log.LogError($"Se perdió la sesión... {errorGenerico}");

                return RedirectToAction("Index", "Inicio");
            }

            return RedirectToAction("PagarPermisoCirculacion", "Pago");
        }

    }
}
