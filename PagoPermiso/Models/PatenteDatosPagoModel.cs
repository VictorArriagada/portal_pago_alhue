using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PagoPermiso.Models
{
    public class PatenteDatosPagoModel
    {
        public int id { get; set; }
        public long tasacion { get; set; }
        public int ipc { get; set; }
        public int interes { get; set; }
        public int valor { get; set; }
        public int total_neto { get; set; }
        public string cuota { get; set; }
        public string rut { get; set; }
    }
}
