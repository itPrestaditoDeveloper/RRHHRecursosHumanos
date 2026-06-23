using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class VerInformacionPrestacionExistenteViewModel
    {
        public int IdPrestaciones { get; set; }
        public Nullable<int> IdPersona { get; set; }

        [DisplayName("Nombre Empleado")]
        public string NombreEmpleado { get; set; }

        [DisplayName("Codigo Empleado")]
        public int CodigoEmpleado { get; set; }

        [DisplayName("No. Identidad")]
        public string NumIdentidad { get; set; }

        [DisplayName("Genero")]
        public string Genero { get; set; }

        [DisplayName("Tipo de Retiro")]
        public string MotivoRetiro { get; set; }


        ////////////////////////////////////////////////////////////////////

        [DisplayName("Fecha de Retiro")]
        public Nullable<System.DateTime> FechaRetiro { get; set; }

        [DisplayName("Años Laborados")]
        public int AniosLaborados { get; set; }
        [DisplayName("Meses Laborados")]
        public int MesesLaborados { get; set; }
        [DisplayName("Dias Laborados")]
        public int DiasLaborados { get; set; }

     
        ////////////////////////////////////////////////////////////////////
      
        [DisplayName("Sueldo Base")]
        public decimal SueldoBase { get; set; }

        [DisplayName("Sueldo Base Diario")]
        public decimal SueldoDiario { get; set; }

        [DisplayName("Sueldo Promedio")]
        public decimal SueldoPromedio { get; set; }

        [DisplayName("Sueldo Promedio Diario")]
        public decimal SueldoPromedioDiario { get; set; }

        [DisplayName("Sueldo Prom. Extra")]
        public decimal SueldoPromedioExtra { get; set; }

        [DisplayName("Sueldo Prom. Extra Diario")]
        public decimal SueldoPromedioExtraDiario { get; set; }

        [DisplayName("Sueldo Prom. Ministerio")]
        public decimal SueldoPromedioMinisterio { get; set; }

        [DisplayName("Sueldo Prom Min. Diario   ")]
        public decimal SueldoPromedioMinisterioDiario { get; set; }


        ////////////////////////////////////////////////////////////////////


        [DisplayName("Porcentaje Pagado")]
        public Nullable<int> PorcentajeAPagar { get; set; }

        [DisplayName("Cesantia")]
        public Nullable<decimal> Cesantia { get; set; }

        [DisplayName("Preaviso")]
        public Nullable<decimal> Preaviso { get; set; }



        [DisplayName("DecimoCuarto")]
        public Nullable<decimal> DecimoCuarto { get; set; }

        [DisplayName("DecimoTercero")]
        public Nullable<decimal> DecimoTercero { get; set; }

        [DisplayName("Vacaciones")]
        public Nullable<decimal> Vacaciones { get; set; }

        [DisplayName("Dias Trabajados")]
        public Nullable<decimal> DiasLaboradosPeriodo { get; set; }

        [DisplayName("Ajuste Horas Extra")]
        public Nullable<decimal> AjusteHorasExtras { get; set; }

        [DisplayName("Reserva laboral")]
        public Nullable<decimal> ReservaLaboral { get; set; }

        [DisplayName("Bonos")]
        public Nullable<decimal> Bonos { get; set; }

        [DisplayName("Otros Ingresos")]
        public Nullable<decimal> MontroOtrosIngresos { get; set; }

        [DisplayName("Total Otros Ingresos")]
        public string DescripcionOtrosIngresos { get; set; }


        [DisplayName("Indemnizacion")]
        public Nullable<decimal> Indemnizacion { get; set; }

        [DisplayName("PreNatal")]
        public Nullable<decimal> PreNatal { get; set; }

        [DisplayName("PostNatal")]
        public Nullable<decimal> PostNatal { get; set; }

        [DisplayName("Lactancia")]
        public Nullable<decimal> Lactancia { get; set; }


        ////////////////////////////////////////////////////////////////////


        [DisplayName("IHSS")]
        public Nullable<decimal> IHSS { get; set; }

        [DisplayName("ISR")]
        public Nullable<decimal> ISR { get; set; }

        [DisplayName("Prestamo")]
        public Nullable<decimal> Prestamo { get; set; }

        [DisplayName("Adelanto")]
        public Nullable<decimal> Adelanto { get; set; }

        [DisplayName("Vacaciones Adelantadas")]
        public Nullable<decimal> VacacionesAdelanto { get; set; }

        [DisplayName("Otras Deducciones")]
        public Nullable<decimal> MontoOtrasDeducciones { get; set; }

        [DisplayName("Total Otras Deducciones")]
        public string DescripcionOtrasDeducciones { get; set; }

        [DisplayName("TOTAL A PAGAR")]
        public Nullable<decimal> TotalPagar { get; set; }


    }
}