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
    public class PagoWebServicio
    {
        private readonly ProveedorConexion _proveedor;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<PagoWebServicio> _log;

        public PagoWebServicio(ProveedorConexion proveedor, ILogger<PagoWebServicio> log, IHttpContextAccessor httpContextAccessor)
        {
            _proveedor = proveedor;
            _httpContextAccessor = httpContextAccessor;
            _log = log;
        }

        public PagoWebModel SelPorTbToken(string tb_token)
        {
            string sp = "PA_Sel_Pago_Web_Por_TbToken";

            _log.LogInformation($"Ejecutando {sp} '{tb_token}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { tb_token };
                var respuesta = db.QueryFirst<PagoWebModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }

        }

        public RespuestaGenericaModel Ins(string patente, string rut, int anio_pago, int cuota, int valorPermiso, string mail, int valorMulta, int valorTotal, int interes, int ipc, int neto)
        {
            string sp = "PA_Ins_Pago_Web";

            _log.LogInformation($"Ejecutando {sp} '{patente}', '{rut}', {anio_pago}, {cuota}, {valorPermiso}, '{mail}',{valorMulta},{ valorTotal}, {interes}, {ipc}, {neto}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { patente, rut, anio_pago, cuota, valorPermiso, mail, valorMulta, valorTotal, interes, ipc, neto };
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

        public RespuestaGenericaModel UpdTbToken(long id_pago_web, string tb_token)
        {
            string sp = "PA_Upd_Pago_Web_TbToken";

            _log.LogInformation($"Ejecutando {sp} {id_pago_web}, '{tb_token}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { id_pago_web, tb_token };
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

        public RespuestaGenericaModel UpdIdPermisosCirculacion(long id_pago_web, int id_permisosCirculacion)
        {
            string sp = "PA_Upd_Pago_Web_id_permisosCirculacion";

            _log.LogInformation($"Ejecutando {sp} {id_pago_web}, '{id_permisosCirculacion}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { id_pago_web, id_permisosCirculacion };
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

        public RespuestaGenericaModel UpdArchivoPermisoCirculacion(long id_pago_web, string archivo_permiso_circulacion)
        {
            string sp = "PA_Upd_Pago_Web_archivo_permiso_circulacion";

            _log.LogInformation($"Ejecutando {sp} {id_pago_web}, '{archivo_permiso_circulacion}'");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { id_pago_web, archivo_permiso_circulacion };
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }

        public RespuestaGenericaModel UpdRespuestaPagoPorTbToken(
                string tb_token,
                int resultado_pago,
                string tb_Vci = null,
                decimal? tb_Amount = null,
                string tb_Status = null,
                string tb_BuyOrder = null,
                string tb_CardNumber = null,
                DateTime? tb_TransactionDate = null,
                string tb_AuthorizationCode = null,
                string tb_PaymentTypeCode = null,
                int? tb_ResponseCode = null,
                int? tb_InstallmentsAmount = null,
                int? tb_InstallmentsNumber = null,
                decimal? tb_Balance = null
            )
        {
            string sp = "PA_Upd_Pago_Web_Resultado_PorTbToken";

            _log.LogInformation(@$"Ejecutando {sp} '{tb_token}', {resultado_pago}, '{tb_Vci}', {tb_Amount}, '{tb_Status}', '{tb_BuyOrder}', '{tb_CardNumber}', '{tb_TransactionDate}', '{tb_AuthorizationCode}', '{tb_PaymentTypeCode}', '{tb_ResponseCode}', {tb_InstallmentsAmount}, {tb_InstallmentsNumber}, {tb_Balance}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();

                var values = new { tb_token
                                  ,resultado_pago
                                  ,tb_Vci
                                  ,tb_Amount
                                  ,tb_Status
                                  ,tb_BuyOrder
                                  ,tb_CardNumber
                                  ,tb_TransactionDate
                                  ,tb_AuthorizationCode
                                  ,tb_PaymentTypeCode
                                  ,tb_ResponseCode
                                  ,tb_InstallmentsAmount
                                  ,tb_InstallmentsNumber
                                  ,tb_Balance
                };
                
                var respuesta = db.QueryFirst<RespuestaGenericaModel>(sp, values, null, null, CommandType.StoredProcedure);

                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }
        }
        public RespuestaGenericaMultaModel InsMulta(string folio, string placa, string juzgado, DateTime fecha, string pagomulta)
        {
            string sp = "PA_Ins_Pago_Multa_Web";

            _log.LogInformation($"Ejecutando {sp} {folio}, {pagomulta}, {placa}, {juzgado} ");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var values = new { folio, pagomulta, placa, juzgado };
                var respuesta = db.QueryFirst<RespuestaGenericaMultaModel>(sp, values, null, null, CommandType.StoredProcedure);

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
