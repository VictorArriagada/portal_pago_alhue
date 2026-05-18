using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PagoPermiso.Models
{
    public class ComunasModel
    {
        public int id_comuna { get; set; }

        public int codigo_i_car { get; set; }

        public string nombre { get; set; }

        public int activo { get; set; }
    }
}
