using BaseTemplate.Models.RegistroEntradaSalidaEmpleado;
using BaseTemplate.Models.ResumenPagoHorasExtra;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class CrearDetallePlanillaViewModel
    {
        public int Pk_IdDetallePlanilla { get; set; }
        public int Fk_IdPlanilla { get; set; }

        public int Fk_IdPersonas { get; set; }
        public int CodEmpleado { get; set; }
        public string NombrePersona { get; set; }
        public string Identidad { get; set; }

        public string CentroCosto { get; set; }
        public DateTime FechaContratoInicial { get; set; }
        public DateTime FechaContratoFinal { get; set; }

        public int TotalHorasTrabajadas { get; set; }
        [Display(Name = "Total Días Trabajados")]
        public int TotalDiasTrabajados { get; set; }
        [Display(Name = "Sueldo")]
        public decimal Sueldo { get; set; }
        public decimal SueldoMensual { get; set; }
        public decimal SueldoAcumuladoAnual { get; set; }

        public Nullable<int> Horas25 { get; set; }
        public Nullable<decimal> MontoHoras25 { get; set; }
        public Nullable<int> Horas50 { get; set; }
        public Nullable<decimal> MontoHoras50 { get; set; }
        public Nullable<int> Horas75 { get; set; }
        public Nullable<decimal> MontoHoras75 { get; set; }
        public Nullable<int> Horas100 { get; set; }
        public Nullable<decimal> MontoHoras100 { get; set; }
        public Nullable<decimal> TotalHorasExtra { get; set; }
        public Nullable<decimal> TotalAjusteHorasExtra { get; set; }

        public decimal OtrosIngresos { get; set; }
        [Display(Name = "Total Devengado")]
        public decimal TotalDevengado { get; set; }
        public decimal TotalDeducciones { get; set; }

        [Display(Name = "Total A Pagar")]
        public decimal TotalAPagar { get; set; }

        public decimal TotalAPagarIHSSEmpresa { get; set; }

        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleIngresos { get; set; }
        public List<ListaIngresoDeduccionesPorPersonaViewModel> ListaDetalleDeducciones { get; set; }

        public List<ListarPagoHorasExtraViewModel> ListaHorasExtraGeneral { get; set; }
        public List<ListarPagoHorasExtraViewModel> ListaHorasExtraPlanillaActual { get; set; }
        public List<ListarPagoHorasExtraViewModel> ListaHorasExtraPlanillaAnterior { get; set; }
        public List<ListaResumenHorasTrabajadasViewModel> ListaResumenHorasTrabajadas { get; set; }

        //helpers
        public int IdTipoPlanilla { get; set; }
        public string  NombrePlanilla { get; set; }

        public int IdTipoContrato { get; set; }
        public string NombreTipoContrato { get; set; }

        public DateTime FechaFinal { get; set; }
        public DateTime FechaInicial { get; set; }

        public bool EsPlanillaQuincenal { get; set; }
        public int NumeroPlanillaAlMes { get; set; }

        public bool EsAreaAdministrativo { get; set; }
        public string NombreArea { get; set; }
        public string NombrePuesto{ get; set; }

        public DateTime FechaIngreso { get; set; }


        public string CuentaContableSueldoEmpleado { get; set; }
        public string CuentaContableHorasExtra { get; set; }


        public string CuentaContableComision { get; set; }
        
        public int IdIngresoDeduccion { get; set; }

        public decimal TotalMontoManual { get; set; }

        public string ClaseDetallePlanilla { get; set; }

        public string Observacion { get; set; }

        //Helper


    }
}