using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla.ImprimirPlanilla
{
    public class ImprimirPlanillaViewModel
    {
        public bool EsPlanillaQuincenal { get; set; }

        public int Pk_IdPlanilla { get; set; }
        public int Fk_IdTipoPlanilla { get; set; }
        public string NombreTipoPlanilla { get; set; }

        public  string Encabezado { get; set; }
        public string Descripcion { get; set; }
        public string Observacion { get; set; }
        public string  DetalleInfoEncabezado{ get; set; }

        public string ClasePlanilla { get; set; }
        public int IdArea { get; set; }



        public string CorrelativoPlanilla { get; set; }
        public int Codigo { get; set; }

        public System.DateTime FechaInicial { get; set; }
        public System.DateTime FechaFinal { get; set; }

        public int CantidadEmpleados { get; set; }

        public decimal TotalAPagar { get; set; }

        public List<CrearDetallePlanillaViewModel> ListaDetallePlanilla { get; set; }



        //Para armar html
        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleIngresosEncabezado { get; set; }
        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleDeduccionesEncabezado { get; set; }

    }
}