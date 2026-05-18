using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PagoPermiso.Models.ModelViews
{
    public class ConsultaRutPatenteModelView
    {
        [Required(ErrorMessage = "Debe ingresar RUT válido")]
        public string RUT { get; set; }

        [Required(ErrorMessage = "Debe ingresar Patente")]
        public string Patente { get; set; }

        public string Correo { get; set; }

    }
}
