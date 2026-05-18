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
    public class ComunasServicio
    {
        private readonly ProveedorConexion _proveedor;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ComunasServicio> _log;

        public ComunasServicio(ProveedorConexion proveedor, ILogger<ComunasServicio> log, IHttpContextAccessor httpContextAccessor)
        {
            _proveedor = proveedor;
            _httpContextAccessor = httpContextAccessor;
            _log = log;
        }

        public IEnumerable<ComunasModel> SelActivas()
        {
            string sp = "PA_Sel_Comunas_Activas";

            _log.LogInformation($"Ejecutando {sp}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var respuesta = db.Query<ComunasModel>(sp, null, null, true, null, CommandType.StoredProcedure);
                return respuesta;
            }
            catch (Exception e)
            {
                _log.LogError($"{e}");
                throw;
            }

        }


        public ComunasModel SelPorId(int id_comuna)
        {
            string sp = "PA_Sel_Comunas_Por_Id";

            _log.LogInformation($"Ejecutando {sp} {id_comuna}");

            try
            {
                using var db = _proveedor.GetDbConnection();
                db.Open();
                var sql = sp;
                var values = new { id = id_comuna };
                var respuesta = db.QueryFirst<ComunasModel>(sql, values, null, null, CommandType.StoredProcedure);

                if (respuesta.id_comuna == 0)
                    return null;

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
