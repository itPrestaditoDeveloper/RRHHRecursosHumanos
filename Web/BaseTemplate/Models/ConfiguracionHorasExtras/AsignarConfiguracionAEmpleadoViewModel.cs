using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.ConfiguracionHorasExtras
{
    public class AsignarConfiguracionAEmpleadoViewModel
    {
        public int IdUsuario { get; set; }

        [Display(Name ="Con Pago Hora Extra Normal")]
        public bool ConPagoHoraExtraNormal { get; set; }
    }
}