using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace BaseTemplate.Models.Ingresos
{
    [DisplayName("Crear Ingresos")]
    public class CrearIngresosViewModel
    {

        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Leyenda")]
        public string Leyenda { get; set; }
        [Display(Name = "Tipo de Calculo")]
        public int IdTipoCalculo { get; set; }
        public decimal Monto { get; set; }
        public bool AfectaPlanilla { get; set; }
        [Display(Name = "Formula de Valor a Comparar")]
        public string FormulaValorComparar { get; set; }
        public string FormulaResultado { get; set; }
        public bool AplicaSoloUnaVez { get; set; }
        public List<CrearDetalleIngresosViewModel> DetalleIngresos { get; set; }
        public List<IngresoPorTipoPlanillaViewModel> IngresosPorTipoPlanilla { get; set; }
        public string TituloVentana { get; set; }
        public bool EsIngreso { get; set; }
        public bool EstadoIngreso { get; set; }
        public bool AsignacionAutomaticaAEmpleado { get; set; }
        public bool AfectaPrestacion { get; set; }

        [Required]
        [Display(Name = "Cuenta Contable")]
        public Nullable<int> Fk_IdCuentasContablePorPlanilla { get; set; }

    }
}