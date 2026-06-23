using BaseTemplate.Planilla.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class ListaIngresoDeduccionesPorPersonaViewModel
    {
        public int Pk_IdIngresosDeduccionPorDetallePlanilla { get; set; }
        public int IdIngresoDeduccion { get; set; }
        public int IdPersona { get; set; }
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }

        public string CuentaContable { get; set; }
        public string Observacion { get; set; }

        public List<DeduccionPrestamoModel> ListaDetallePrestamo { get; set; }
    }
}