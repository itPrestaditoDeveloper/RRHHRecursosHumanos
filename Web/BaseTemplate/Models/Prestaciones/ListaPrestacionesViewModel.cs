using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class ListaPrestacionesViewModel
    {
        public int IdPrestaciones { get; set; }
        public Nullable<int> IdPersona { get; set; }
        public string NombreEmpleado { get; set; }
        public string CodigoEmpleado { get; set; }
        public Nullable<int> IdTipoMotivoRetiro { get; set; }
        public string MotivoRetiro { get; set; }
        public Nullable<int> PorcentajeAPagar { get; set; }
        public Nullable<System.DateTime> FechaRetiro { get; set; }
        public Nullable<System.DateTime> FechaAnuncio { get; set; }
        public Nullable<int> AniosLaborados { get; set; }
        public Nullable<int> MesesLaborados { get; set; }
        public Nullable<int> DiasLaborados { get; set; }
        public Nullable<decimal> SueldoBase { get; set; }
        public Nullable<decimal> SueldoDiario { get; set; }
        public Nullable<decimal> SueldoPromedio { get; set; }
        public Nullable<decimal> SueldoPromedioDiario { get; set; }
        public Nullable<decimal> SueldoPromedioExtra { get; set; }
        public Nullable<decimal> SueldoPromedioExtraDiario { get; set; }
        public Nullable<decimal> SueldoPromedioMinisterio { get; set; }
        public Nullable<decimal> SueldoPromedioMinisterioDiario { get; set; }
        public Nullable<decimal> Cesantia { get; set; }
        public Nullable<decimal> Preaviso { get; set; }
        public Nullable<decimal> DecimoCuarto { get; set; }
        public Nullable<decimal> DecimoTercero { get; set; }
        public Nullable<decimal> Vacaciones { get; set; }
        public Nullable<decimal> DiasLaboradosPeriodo { get; set; }
        public Nullable<decimal> AjusteHorasExtras { get; set; }
        public Nullable<decimal> IHSS { get; set; }
        public Nullable<decimal> ISR { get; set; }
        public Nullable<decimal> Lactancia { get; set; }
        public Nullable<decimal> Indemnizacion { get; set; }
        public Nullable<decimal> Prenatal { get; set; }
        public Nullable<decimal> Postnatal { get; set; }
        public Nullable<decimal> Prestamo { get; set; }
        public Nullable<decimal> Adelanto { get; set; }
        public Nullable<decimal> VacacionesAdelanto { get; set; }
        public Nullable<decimal> TotalPagar { get; set; }

        
        public Nullable<bool> EstadoPrestacion { get; set; }
        public Nullable<bool> PrestacionAprobada { get; set; }
        
    }
}