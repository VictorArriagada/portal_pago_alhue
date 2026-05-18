using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PagoPermiso.Datos;
using PagoPermiso.Models;
using Transbank.Webpay.WebpayPlus;

namespace PagoPermiso.Controllers
{
    public class PagoController : Controller
    {
        private readonly PermisosCirculacionServicios _permisosCirculacionServicios;
        private readonly PagoWebServicio _pagoWebServicio;
        private readonly PermisosCirculacionServicios _permisosCirculacionServicio;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PagoController> _log;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PagoController(IConfiguration configuration, PermisosCirculacionServicios permisosCirculacionServicios, PagoWebServicio pagoWebServicio, PermisosCirculacionServicios permisosCirculacionServicio, ILogger<PagoController> log, IHttpContextAccessor httpContextAccessor)
        {
            _pagoWebServicio = pagoWebServicio;
            _permisosCirculacionServicio = permisosCirculacionServicio;
            _configuration = configuration;
            _log = log;
            _httpContextAccessor = httpContextAccessor;
            _permisosCirculacionServicios = permisosCirculacionServicios;
        }

        public IActionResult Index()
        {
            /*
            Transaction.CommerceCode = "597055555532"; //"597043962430";
            Transaction.ApiKey = "579B532A7440BB0C9079DED94D31EA1615BACEB56610332264630D42D0A36B1C";//"fad710d06cfe06acb9f67b8e9f956493";
            Transaction.IntegrationType = Transbank.Webpay.Common.WebpayIntegrationType.Test;
            */
            
            Transaction.CommerceCode = "597037337722";
            Transaction.ApiKey = "c21861d5bed6bf6d45798bacbbbd48ea";
            Transaction.IntegrationType = Transbank.Webpay.Common.WebpayIntegrationType.Live;
           

            string token = "";
            string archivoPdfMulta = "";

            try
            {
                token = Request.Form["token_ws"];
            }
            catch (Exception ex)
            {
                _log.LogError($"{ex}");
            }

            if (token == "" || token == null)
            {
                TempData["MensajeRespuesta"] = "No se recibió la confirmación del pago desde Webpay.<br><br>Cierre esta ventana, vuelva a consultar su patente e intente el pago de nuevo. Si ya se descontó el monto en su cuenta, guarde el comprobante y comuníquese con la Municipalidad.|4";
                _log.LogError($"No se pudo recuperar el token desde Transbank");
                return RedirectToAction("Index", "Inicio");
            }

            Transbank.Webpay.WebpayPlus.Responses.CommitResponse response = null;

            try
            {
                response = Transaction.Commit(token);
            }
            catch (Exception ex)
            {
                _pagoWebServicio.UpdRespuestaPagoPorTbToken(token, 0);
                TempData["MensajeRespuesta"] = "No se pudo confirmar el pago con el banco en este momento.<br><br>Intente nuevamente en unos minutos. Si el cargo aparece en su cuenta y aún no obtiene el permiso, comuníquese con la Municipalidad con su comprobante.|4";
                _log.LogError($"Token: {token} error = " + ex);
                return RedirectToAction("Index", "Inicio");
            }

            int resultado_pago = 0;

            if (response.ResponseCode == 0 && response.Status.ToUpper() == "AUTHORIZED")
            {
                resultado_pago = 1;
            }
            else
            {
                _pagoWebServicio.UpdRespuestaPagoPorTbToken(token, 0);
                TempData["MensajeRespuesta"] = "Su banco no autorizó el pago o usted lo canceló en la página de Webpay.<br><br>Revise saldo, límites o datos de la tarjeta, o pruebe con otro medio de pago.|4";
                _log.LogError($"No se autorizó pago en Transbank. Token: {token}");
                return RedirectToAction("Index", "Inicio");
            }

            _pagoWebServicio.UpdRespuestaPagoPorTbToken(token,
                                            resultado_pago,
                                            response.Vci,
                                            response.Amount,
                                            response.Status,
                                            response.BuyOrder,
                                            response.CardDetail.CardNumber,
                                            response.TransactionDate,
                                            response.AuthorizationCode,
                                            response.PaymentTypeCode,
                                            response.ResponseCode,
                                            response.InstallmentsAmount,
                                            response.InstallmentsAmount,
                                            response.Balance
                                          );

            //ViewBag.Estado = response.Status;
            //ViewBag.Fecha = response.TransactionDate;

            //Leemos datos desde bd en vez de la sesión debido a que al volver de transbank a veces se pierde la sesión
            PagoWebModel datosPago = _pagoWebServicio.SelPorTbToken(token);

            int? valorx2 = 0;
            int? netox2 = 0;
            int valortotalPermiso = 0;

            string CUOTA1 = _configuration.GetSection("FechaPermisos").GetValue<string>("cuota1");
            string CUOTA2 = _configuration.GetSection("FechaPermisos").GetValue<string>("cuota2");
            string TOTAL = _configuration.GetSection("FechaPermisos").GetValue<string>("total");
            string CAMION = _configuration.GetSection("FechaPermisos").GetValue<string>("camion");
            string BUSES = _configuration.GetSection("FechaPermisos").GetValue<string>("buses");

            int interes = datosPago.interes;
            int ipc = datosPago.ipc;
            int neto = datosPago.neto;

            int cuota = datosPago.cuota;
            string resultaCuota = "";
            DateTime fechaUpdate = DateTime.Now;

            int pagopermiso = datosPago.valor - datosPago.valorMulta;
            int pagototal = datosPago.valorTotal;

            if (cuota == 1)
            {
                resultaCuota = "CUOTA 1";
                fechaUpdate = DateTime.Parse(CUOTA1);
                valortotalPermiso = pagototal;
            }
            if (cuota == 2)
            {
                resultaCuota = "CUOTA 2";
                fechaUpdate = DateTime.Parse(CUOTA2);
                valortotalPermiso = pagototal;
            }
            if (cuota == 3)
            {
                resultaCuota = "TOTAL";
                fechaUpdate = DateTime.Parse(CAMION);
                valortotalPermiso = pagototal;
            }
            if (cuota == 3)
            {
                resultaCuota = "TOTAL";
                fechaUpdate = DateTime.Parse(BUSES);
                valortotalPermiso = pagototal;
            }
            if (cuota == 0)
            {
                resultaCuota = "TOTAL";
                fechaUpdate = DateTime.Parse(TOTAL);
                valortotalPermiso = pagototal;
            }

            RespuestaGenericaModel UpdateIns = _permisosCirculacionServicio.UpdPermisoCUOTA(datosPago.patente, resultaCuota, fechaUpdate, pagopermiso.ToString(), valortotalPermiso, pagopermiso.ToString(), interes, ipc, neto);

            if (datosPago.id_permisosCirculacion != null)
            {
                TempData["MensajeRespuesta"] = "Ya existe un permiso asociado a esta operación de pago.<br><br>Comuníquese con la Municipalidad de Alhué para revisar su caso y evitar un cobro duplicado.|4";
                _log.LogError($"{datosPago.patente} Ya existía un Permiso asociado a este pago");
                return RedirectToAction("Index", "Inicio");
            }

            RespuestaGenericaModel resIns = _permisosCirculacionServicio.InsDesdeWebTMP(datosPago.patente);

            if (resIns.id == null || resIns.resultado == 3)
            {
                TempData["MensajeRespuesta"] = "El pago pudo completarse, pero no se pudo registrar el permiso en el sistema.<br><br>Comuníquese de inmediato con la Municipalidad de Alhué indicando su patente y, si lo tiene, el comprobante del cargo en su cuenta.|4";
                _log.LogError($"{datosPago.patente} Error SQL: " + resIns.codigo_error + ". Descripción = " + resIns.mensaje_error);
                return RedirectToAction("Index", "Inicio");
            }

            RespuestaGenericaModel resActId = _pagoWebServicio.UpdIdPermisosCirculacion(datosPago.id_pago_web, resIns.id ?? 0);

            PermisoCirculacionModel p = _permisosCirculacionServicio.SelPorId(resIns.id ?? 0);


            if (cuota == 1)
            {
                p.fecha_vencimiento = DateTime.Parse(CUOTA1);
                valorx2 = valortotalPermiso / 2;
                netox2 = valortotalPermiso / 2;
            }
            if (cuota == 2)
            {
                p.fecha_vencimiento = DateTime.Parse(CUOTA2);
            }
            if (cuota == 0)
            {
                p.fecha_vencimiento = DateTime.Parse(TOTAL);
            }

            string archivoPdf = Utiles.Funciones.GenerarPDF(p.rut,
                p.patente,
                pagopermiso.ToString(),
                p.fecha_vencimiento.ToString("dd/MM/yyyy"),
                p.id_permisosCirculacion.ToString(),
                p.digito_verificador,
                p.Marca,
                p.Modelo,
                p.ano,
                p.tipo_vehiculo,
                p.motor,
                p.color,
                p.chasis,
                p.n_puertas,
                p.n_asiento,
                p.tara,
                p.codigo_sii,
                p.tasacion,
                p.cilindrada,
                p.combustible,
                p.transmision,
                p.equipamiento,
                p.nombre_propietario,
                p.domicilio_propietario,
                p.comuna_propietario,
                p.telefono_propietario,
                p.pago_total,
                p.sello_verde,
                p.comuna_anterior,
                p.zona_franca,
                p.carga,
                p.multa,
                p.fecha.ToString("dd/MM/yyyy"),
                (p.ipc ?? 0).ToString(),
                p.total_neto.ToString(),
                pagopermiso.ToString(),
                (p.interes ?? 0).ToString(),
                cuota);

            //consulta si el directorio exite
            string rutaInternaMulta = Path.GetFullPath("wwwroot/tmp/Multa" + p.patente + "/");
            if (Directory.Exists(rutaInternaMulta))
            {
                Directory.Delete(rutaInternaMulta, true);
                Directory.CreateDirectory(rutaInternaMulta);
            }
            else
            {
                Directory.CreateDirectory(rutaInternaMulta);
            }

            int cantidad = 0;
            var datosMulta = _permisosCirculacionServicios.ValidarPatenteDatosPagoMultaTMP(p.patente);
            foreach (var item in datosMulta)
            {
                cantidad++;
                archivoPdfMulta = Utiles.Funciones.GenerarComprobanteMulta(item.fecha_info, item.idMulta, item.patente,
                item.tribunal, item.comuna, item.rol, item.fechaInfraccion, item.nombre, item.fechaSentencia, item.infraccion,
                item.valor, item.arancel, item.total, cantidad);

                _pagoWebServicio.InsMulta(item.idMulta, item.patente + "-" + item.dvPatente, item.tribunal, DateTime.Today, item.total);
            }

            _pagoWebServicio.UpdArchivoPermisoCirculacion(datosPago.id_pago_web, archivoPdf);


            var rutaRarMultas = Utiles.Funciones.ComprimirRAR(rutaInternaMulta, p.patente);

            string url = string.Concat(
                _httpContextAccessor.HttpContext.Request.Scheme,
                "://",
                _httpContextAccessor.HttpContext.Request.Host.Value,
                "/tmp/" + archivoPdf);

            ViewBag.RutaPdf = url;
            ViewBag.Archivo = p.patente + ".PDF";


            string url2 = "";
            string activarCorreo = _configuration.GetSection("HabilitarColaCorreo").GetValue<string>("Correo");
            if (cantidad != 0)
            {
                url2 = string.Concat(
                   _httpContextAccessor.HttpContext.Request.Scheme,
                   "://",
                   _httpContextAccessor.HttpContext.Request.Host.Value,
                   "/tmp/Multa" + p.patente + "/" + rutaRarMultas);

                ViewBag.RutaPdfMulta = url2;
                ViewBag.ArchivoMulta = rutaRarMultas;
            }

            string rutaInternaPdf = Path.GetFullPath("wwwroot/tmp/" + archivoPdf);
            string rutaInternaPdfMulta = Path.GetFullPath("wwwroot/tmp/Multa" + p.patente + "/" + rutaRarMultas);

            if (activarCorreo == "0")
            {
                if (datosPago.mail != null && datosPago.mail != "")
                    _permisosCirculacionServicios.InsColaCorreo(datosPago.mail, datosPago.patente, archivoPdf, cantidad.ToString());
            }
            else
            {
                if (datosPago.mail != null && datosPago.mail != "")
                    EnviarCorreo("Permiso de Circulación Alhue", datosPago.mail, datosPago.patente, rutaInternaPdf, rutaInternaPdfMulta);
            }

            return View();
        }

        public void EnviarCorreo(string asunto, string destinatario, string patente, string archivoPdf, string multasPDF)
        {
            //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            string mailHost;
            int mailPuerto;
            bool mailHabilitarSSL;
            string mailUsuario;
            string mailPassword;
            var mailMessage = new MailMessage();

            try
            {
                mailHost = _configuration.GetSection("EnvioMail").GetValue<string>("Host");
                mailPuerto = _configuration.GetSection("EnvioMail").GetValue<int>("Puerto");
                mailHabilitarSSL = _configuration.GetSection("EnvioMail").GetValue<bool>("HabilitarSSL");
                mailUsuario = _configuration.GetSection("EnvioMail").GetValue<string>("Usuario");
                mailPassword = _configuration.GetSection("EnvioMail").GetValue<string>("Password");
            }
            catch (Exception ex)
            {
                _log.LogError($"EnviarCorreo (error al leer parámetros) asunto = {asunto}, destinatario = {destinatario}, patente = {patente}, archivoPdf = {archivoPdf}, error = " + ex);
                return;
            }

            SmtpClient mail;

            try
            {

                mailMessage.IsBodyHtml = true;
                mailMessage.From = new MailAddress("permisos@gosolutionschile.com");
                mailMessage.To.Add(new MailAddress(destinatario));
                mailMessage.Subject = asunto;

                mailMessage.AlternateViews.Add(generarBody(patente));

                mailMessage.Attachments.Add(new Attachment(archivoPdf));

                var credentials = new NetworkCredential(mailUsuario, mailPassword);
                mail = new SmtpClient(mailHost, mailPuerto)
                {
                    EnableSsl = mailHabilitarSSL,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = credentials
                };
            }
            catch (Exception ex)
            {
                _log.LogError($"EnviarCorreo (error al configurar mail) asunto = {asunto}, destinatario = {destinatario}, patente = {patente}, archivoPdf = {archivoPdf}, error = " + ex);
                return;
            }

            try
            {
                mail.Send(mailMessage);
            }
            catch (Exception ex)
            {
                _log.LogError($"EnviarCorreo (error al enviar mail) asunto = {asunto}, destinatario = {destinatario}, patente = {patente}, archivoPdf = {archivoPdf}, error = " + ex);
                return;
            }

        }
        private AlternateView generarBody(string patente)
        {
            string path = Path.GetFullPath("wwwroot/img/LogoEscudo.png");
            LinkedResource Img = new LinkedResource(path, MediaTypeNames.Image.Jpeg);
            Img.ContentId = "Logo";

            string str = @"Estimado contribuyente,<br><br>Se adjunta permiso de circulación de vehículo placa patente <b>" + patente +
                @"</b>.<br><br>Ante cualquier eventualidad o duda, favor tomar contacto al correo <b>permisosdecirculacion@comunaalhue.cl</b>, o al número <b>+56 977646538</b>" +
                @"<br><br><br><i>*favor no contestar a este correo</i><br><br><img src=cid:Logo id='img' alt='' width='450px' height='244px'/>";

            AlternateView AV = AlternateView.CreateAlternateViewFromString(str, null, MediaTypeNames.Text.Html);
            AV.LinkedResources.Add(Img);
            return AV;
        }

        [HttpGet]
        public IActionResult PagarPermisoCirculacion()
        {
            /*
            Transaction.CommerceCode = "597055555532"; //"597043962430";
            Transaction.ApiKey = "579B532A7440BB0C9079DED94D31EA1615BACEB56610332264630D42D0A36B1C";//"fad710d06cfe06acb9f67b8e9f956493";
            Transaction.IntegrationType = Transbank.Webpay.Common.WebpayIntegrationType.Test;
            */

            Transaction.CommerceCode = "597037337722"; //soporte transbank.cl 33435541
            Transaction.ApiKey = "c21861d5bed6bf6d45798bacbbbd48ea";
            Transaction.IntegrationType = Transbank.Webpay.Common.WebpayIntegrationType.Live;
            

            string rut = HttpContext.Session.GetString("rut");
            string patente = HttpContext.Session.GetString("patente");
            string correo = HttpContext.Session.GetString("correo");
            int? anio_pago = HttpContext.Session.GetInt32("anio_pago");
            int? cuota = HttpContext.Session.GetInt32("cuota");
            int? valorPermiso = HttpContext.Session.GetInt32("valor");
            int? valorMulta = HttpContext.Session.GetInt32("multa");
            int? valorTotal = HttpContext.Session.GetInt32("total");

            int? interes = HttpContext.Session.GetInt32("interes");
            int? ipc = HttpContext.Session.GetInt32("ipc");
            int? neto = HttpContext.Session.GetInt32("neto");

            int? valorPermisomasmulta = valorPermiso + valorMulta;

            if (patente == null || rut == null || anio_pago == null || cuota == null || valorPermiso == null)
            {
                TempData["MensajeRespuesta"] = "Se perdió la información del trámite (la sesión expiró o el navegador cerró la página).<br><br>Vuelva a ingresar la patente y el correo, consulte de nuevo e inicie el pago.|4";
                _log.LogError($"patente = {patente} anio_pago = {anio_pago}, cuota = {cuota}, valor = {valorPermiso}, valorTotal = {valorTotal}, valorMulta = {valorMulta}");
                return RedirectToAction("Index", "Inicio");
            }

            RespuestaGenericaModel respuesta = _pagoWebServicio.Ins(patente, rut, anio_pago ?? 0, cuota ?? 0, valorPermisomasmulta ?? 0, correo, valorMulta ?? 0, valorTotal ?? 0, interes ?? 0, ipc ?? 0, neto ?? 0);

            if (respuesta.resultado != 1)
            {
                TempData["MensajeRespuesta"] = "No se pudo registrar el inicio del pago en el sistema municipal.<br><br>Intente nuevamente en unos minutos. Si el problema continúa, comuníquese con la Municipalidad.|4";
                _log.LogError($"{respuesta.mensaje_error}");
                return RedirectToAction("Index", "Inicio");
            }

            var absoluteUri = string.Concat(
                                    Request.Scheme,
                                    "://",
                                    Request.Host.ToUriComponent(),
                                    Request.PathBase.ToUriComponent(),
                                    Url.Action("Index", "Pago"));

            var response = Transaction.Create(respuesta.id.ToString(), Guid.NewGuid().ToString(), valorPermisomasmulta ?? 1, absoluteUri);

            RespuestaGenericaModel respuesta2 = _pagoWebServicio.UpdTbToken(respuesta.id ?? 0, response.Token);

            if (respuesta2.resultado != 1)
            {
                TempData["MensajeRespuesta"] = "No se pudo iniciar la conexión con Webpay para pagar.<br><br>Intente nuevamente en unos minutos. Si el error continúa, comuníquese con la Municipalidad.|4";
                _log.LogError($"{respuesta2.mensaje_error}");
                return RedirectToAction("Index", "Inicio");
            }

            ViewBag.Url = response.Url;
            ViewBag.Token = response.Token;

            return View();
        }

    }
}
