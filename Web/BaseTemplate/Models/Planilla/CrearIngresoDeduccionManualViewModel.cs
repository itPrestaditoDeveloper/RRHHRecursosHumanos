using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class CrearIngresoDeduccionManualViewModel
    {
      
        public int NumeroPlanillaAlMes { get; set; }

        public int Pk_IdPlanilla { get; set; }

        

        public string Descripcion { get; set; }
        public int Codigo { get; set; }

        public string CorrelativoPlanilla { get; set; }


        [Display(Name = "Fecha Inicial")]
        public System.DateTime FechaInicial { get; set; }

        [Display(Name = "Fecha Final")]
        public System.DateTime FechaFinal { get; set; }


        public int CantidadEmpleados { get; set; }

        //editar
        public bool EsIngreso { get; set; }
        public int IdIngresoDeduccion { get; set; }
        public string DescripcionIngresoDeduccion { get; set; }

        public bool PermitidoRecalcular { get; set; }
        public List<CrearDetalleIngresosDeduccionesViewModel> ListaDetalleIngresoDeduccionParaCrearPlanillaManual { get; set; }

    }
}