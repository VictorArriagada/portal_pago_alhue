using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PagoPermiso.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace PagoPermiso.Datos
{
    public class PermisosCirculacionServicios
    {
        private readonly ProveedorConexion _proveedor;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<PermisosCirculacionServicios> _log;

        public PermisosCirculacionServicios(ProveedorConexion proveedor, ILogger<PermisosCirculacionServicios> log, IHttpContextAccessor httpContextAccessor)
        {
            _proveedor = proveedor;
            _httpContextAccessor = httpContextAccessor;
            _log = log;
        }

        public IEnumerable<RespuestaIdModel> ValidarPatenteVigente(string patente, string rut, int anio)
        {
            string sp = "PA_Validar_Patente_Vigente";

            _log.LogInformation($"Ejecutando {sp} '{patente}', '{rut}', {anio}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();

                var values = new { patente, rut, anio };
                var respuesta = db.Query<RespuestaIdModel>(sp, values, null, true, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

        public PatenteDatosPagoModel ValidarPatenteDatosPago(string patente, int anio)
        {
            string sp = "PA_Validar_Patente_Datos_Pago";

            _log.LogInformation($"Ejecutando {sp} '{patente}', {anio}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { patente, anio };
                var respuesta = db.QueryFirst<PatenteDatosPagoModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }

        }

        public PatenteDatosPagoModel ValidarPatenteDatosPago_TMP(string patente)
        {
            string sp = "PA_Validar_Patente_Datos_Pago_WebTmp";

            _log.LogInformation($"Ejecutando {sp} '{patente}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { patente };
                var respuesta = db.QueryFirst<PatenteDatosPagoModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                return null;
            }

        }

        public PatenteDatosVistaModel ValidarPatenteDatosPago_TMP_Vista(string patente)
        {
            string sp = "PA_Validar_Patente_Datos_Pago_WebTmp_vista";

            _log.LogInformation($"Ejecutando {sp} '{patente}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { patente };
                var respuesta = db.QueryFirst<PatenteDatosVistaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                return null;
            }

        }

        public int ValidarPatentePagadaAnio(string patente, string anio)
        {
            string sp = "PA_Sel_Permisos_Circulacion_DesdePortalPagoWeb";

            _log.LogInformation($"Ejecutando {sp} '{patente}' '{anio}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { patente, anio };
                var respuesta = db.QueryFirst<int>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                return 0;
            }

        }

        public RespuestaGenericaModel InsDesdeWebTMP(string patente)
        {
            string sp = "PA_Ins_Permiso_Circulacion_Desde_permisos_circulacion_WebTMP";

            _log.LogInformation($"Ejecutando {sp} '{patente}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { patente };
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

        public RespuestaGenericaModel UpdPermisoCUOTA(string patente, string cuota, DateTime fecha, string pago, int? valortotalPermiso, string pagoNeto, int interes, int ipc, int neto)
        {
            string sp = "PA_Upd_Permiso_Circulacion_Cuota";

            _log.LogInformation($"Ejecutando {sp} '{patente}' '{cuota}' {pago} {valortotalPermiso} {pagoNeto} {interes} {ipc} {neto}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new {cuota, patente, fecha, pago, valortotalPermiso, pagoNeto, interes , ipc , neto };
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

        public PermisoCirculacionModel SelPorId(int id_permisosCirculacion)
        {
            string sp = "PA_Sel_Permisos_Circulacion_Por_Id";

            _log.LogInformation($"Ejecutando {sp} {id_permisosCirculacion}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { id_permisosCirculacion };
                var respuesta = db.QueryFirst<PermisoCirculacionModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                return null;
            }

        }

        public IEnumerable<RespuestaGenericaMultaModel> ValidarPatenteDatosPagoMultaTMP(string patente)
        {
            string sp = "PA_Validar_Patente_Datos_Pago_Multa_WebTmp";

            _log.LogInformation($"Ejecutando {sp} '{patente}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { patente };
                var respuesta = db.Query<RespuestaGenericaMultaModel>(sp, values, null, true, null, CommandType.StoredProcedure);


                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                return null;
            }

        }

        public RespuestaGenericaModel InsColaCorreo(string mail, string patente, string nombrePdf, string cantidadMulta)
        {
            string sp = "PA_Ins_Cola_Correo";

            _log.LogInformation($"Ejecutando {sp} '{mail}' '{patente}' '{nombrePdf}' '{cantidadMulta}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { mail, patente, nombrePdf, cantidadMulta };
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

    }
}
