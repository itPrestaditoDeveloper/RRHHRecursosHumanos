using BaseTemplate.Models.RegistroEntradaSalidaEmpleado;
using BaseTemplate.Planilla.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class IngresoDeduccionModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public bool AfectaPlanilla { get; set; }
        public int Fk_IdTipoCalculo { get; set; }
        public Nullable<decimal> Monto { get; set; }
        public string FormulaResultado { get; set; }
        public string FormulaValorAComparar { get; set; }
       // public Nullable<bool> AplicaSoloUnaVez { get; set; }
        public List<DetalleIngresoDeduccionModel> ListaDetalle { get; set; }
        public List<ListaResumenHorasTrabajadasViewModel> ListaResumenHorasTrabajadas { get; set; }

        public int ValorDivision { get; set; }

        public decimal Salario { get; set; }
        public int IdTipoPlanilla { get; set; }
        public int IdPersona { get; set; }
        public bool EsIngreso { get; set; }

        public string CuentaContable { get; set; }

        public DateTime FechaInicialPlanilla { get; set; }
        public DateTime FechaFinalPlanilla { get; set; }
    }
}