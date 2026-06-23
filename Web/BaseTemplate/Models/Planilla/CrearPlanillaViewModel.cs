using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class CrearPlanillaViewModel
    {
        public bool EsPlanillaQuincenal { get; set; }
        [Display(Name = "Numero de Planilla en el Mes")]
        public int NumeroPlanillaAlMes { get; set; }

        public int Pk_IdPlanilla { get; set; }
        public int Fk_IdTipoPlanilla { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public int Codigo { get; set; }

        public string CorrelativoPlanilla { get; set; }

        [Required]
        [Display(Name = "Fecha Inicial")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public System.DateTime FechaInicial { get; set; }

        [Required]
        [Display(Name = "Fecha Final")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public System.DateTime FechaFinal { get; set; }

        [Display(Name = "Ref Transaccion")]
        public string RefTransaccion { get; set; }


        public string AutorizadoPor { get; set; }

        public Nullable<System.DateTime> FechaAutorizacion { get; set; }

        public Nullable<bool> EstadoPagado { get; set; }

        public Nullable<System.DateTime> FechaPago { get; set; }

        public int CantidadEmpleados { get; set; }

        public decimal TotalAPagar { get; set; }

        public List<CrearDetallePlanillaViewModel> ListaDetallePlanilla { get; set; }


        //editar
        public bool EsEditar { get; set; }

        public int? IdArea { get; set; }
        public string DescripcionArea { get; set; }

        public string ClasePlanilla { get; set; }

        public bool EsIngreso { get; set; }

        //helper

        
       
    }
}