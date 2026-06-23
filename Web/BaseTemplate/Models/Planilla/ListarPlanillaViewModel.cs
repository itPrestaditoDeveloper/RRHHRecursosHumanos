using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class ListarPlanillaViewModel : CrearPlanillaViewModel
    {
        public bool EstadoPlanilla { get; set; }
        public bool FueAutorizado { get; set; }

        public string PartidaContable { get; set; }
        public DateTime? FechaCreacionPartida { get; set; }

    }
}