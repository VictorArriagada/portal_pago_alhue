using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PagoPermiso.Datos;
using PagoPermiso.Models;
using PagoPermiso.Utiles;

namespace PagoPermiso.Controllers
{
    public class InicioController : Controller
    {
        private readonly PermisosCirculacionServicios _permisosCirculacionServicios;
        private readonly ILogger<InicioController> _log;
        private readonly IConfiguration _configuration;

        public InicioController(PermisosCirculacionServicios permisosCirculacionServicios, ILogger<InicioController> log, IConfiguration configuration)
        {
            _configuration = configuration;
            _permisosCirculacionServicios = permisosCirculacionServicios;
            _log = log;
        }

        public IActionResult Index()
        {
            string dato = _configuration.GetSection("HabilitarPagina").GetValue<string>("dato");
            string mensajeHabilitacion = _configuration.GetSection("HabilitarPagina").GetValue<string>("mensaje");

            if (dato == "1" && !string.IsNullOrWhiteSpace(mensajeHabilitacion))
            {
                TempData["MensajeRespuesta"] = $"{mensajeHabilitacion}|4";
            }

            return View();
        }

        public IActionResult Consultar(Models.ModelViews.ConsultaRutPatenteModelView vehiculo)
        {
            string dato = _configuration.GetSection("HabilitarPagina").GetValue<string>("dato");
            string mensajeHabilitacion = _configuration.GetSection("HabilitarPagina").GetValue<string>("mensaje");

            if (dato == "1" && !string.IsNullOrWhiteSpace(mensajeHabilitacion))
            {
                TempData["MensajeRespuesta"] = $"{mensajeHabilitacion}|4";
                return RedirectToAction("Index");
            }

            int anio = DateTime.Now.Year;
            string patente = vehiculo.Patente.ToUpper();
            string correo = vehiculo.Correo;

            if (!Funciones.validaPatente(patente) && !Funciones.validaPatente1(patente) && !Funciones.validaPatente2(patente))
            {
                TempData["MensajeRespuesta"] = "La Patente no es válida, verifique que sea escrita correctamente (ejemplo AABB15, AB1234, ABC123 )|4";
                return RedirectToAction("Index");
            }

            anio = 2022;
            PatenteDatosPagoModel datosPatente = _permisosCirculacionServicios.ValidarPatenteDatosPago_TMP(patente);

            if (datosPatente == null)
            {
                if (_permisosCirculacionServicios.ValidarPatentePagadaAnio(patente, anio.ToString()) > 0)
                {
                    TempData["MensajeRespuesta"] = "Patente no registrada, favor tomar contacto con permisosdecirculacion@comunaalhue.cl|4";
                }
                else
                {
                    TempData["MensajeRespuesta"] = "Patente no registrada, favor tomar contacto con permisosdecirculacion@comunaalhue.cl|4";
                }
            }
            else
            {
                HttpContext.Session.SetString("rut", datosPatente.rut);
                HttpContext.Session.SetString("patente", patente);
                HttpContext.Session.SetString("correo", correo ?? "");
                HttpContext.Session.SetInt32("anio_pago", anio);

                return RedirectToAction("Index", "Validacion");
            }

            TempData["Inicio_RUT"] = vehiculo.RUT;
            TempData["Inicio_Patente"] = vehiculo.Patente;
            TempData["Inicio_Correo"] = vehiculo.Correo;

            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}