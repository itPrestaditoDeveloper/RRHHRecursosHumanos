using BaseTemplate.Models.Planilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historial
{
    public class HistorialDeduccionesPorPersonaViewModel
    {
        public int IdPersona { get; set; }
        public string NombrePersona { get; set; }

        public string CodEmpleado { get; set; }

        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }


        public List<ListaPlanillaHistorialDeduccionPorPersona> ListaDetalleHistorico { get; set; }


        //Para armar html
        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleIngresosEncabezado { get; set; }
        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleDeduccionesEncabezado { get; set; }
    }


    public class ListaPlanillaHistorialDeduccionPorPersona
    {
        public int IdPlanilla { get; set; }
        public int IdDetallePlanilla { get; set; }
        public string DescripcionPlanilla { get; set; }

        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal{ get; set; }
        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleIngresos { get; set; }
        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleDeducciones { get; set; }

    }
}