using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PagoPermiso.Models
{
    public class PagoWebModel
    {
        public int id_pago_web { get; set; }

        public string patente { get; set; }

        public int anio_pago { get; set; }

        public int cuota { get; set; }

        public DateTime fecha { get; set; }

        public int valor { get; set; }

        public int resultado_pago { get; set; }

        public string tb_token { get; set; }

        public string tb_Vci { get; set; }

        public decimal tb_Amount { get; set; }

        public string tb_Status { get; set; }

        public string tb_BuyOrder { get; set; }
        
        public string tb_CardNumber { get; set; }
        
        public DateTime tb_TransactionDate { get; set; }
        
        public string tb_AuthorizationCode { get; set; }
        
        public string tb_PaymentTypeCode { get; set; }
        
        public int tb_ResponseCode { get; set; }
        
        public int tb_InstallmentsAmount { get; set; }
        
        public int tb_InstallmentsNumber { get; set; }
        
        public decimal tb_Balance { get; set; }

        public string mail { get; set; }

        public int? id_permisosCirculacion { get; set; }

        public int valorMulta { get; set; }

        public int valorTotal { get; set; }

        public int interes { get; set; }

        public int ipc { get; set; }

        public int neto { get; set; }

    }
}
