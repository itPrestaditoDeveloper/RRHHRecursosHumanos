using BaseTemplate.Models.Prestaciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Prestaciones
{
    public class RptCalculoPrestacionesModel
    {
        public int IdPrestaciones { get; set; }
        public int IdPersona { get; set; }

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
        public DateTime FechaContratacion { get; set; }

        [DisplayName("Fecha de Retiro")]
        public DateTime FechaRetiro { get; set; }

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
        public int PorcentajeAPagar { get; set; }

        [DisplayName("Cesantia")]
        public decimal Cesantia { get; set; }

        [DisplayName("Preaviso")]
        public decimal Preaviso { get; set; }



        [DisplayName("DecimoCuarto")]
        public decimal DecimoCuarto { get; set; }

        [DisplayName("DecimoTercero")]
        public decimal DecimoTercero { get; set; }

        [DisplayName("Vacaciones")]
        public decimal Vacaciones { get; set; }

        [DisplayName("Dias Trabajados")]
        public decimal DiasLaboradosPeriodo { get; set; }

        [DisplayName("Ajuste Horas Extra")]
        public decimal AjusteHorasExtras { get; set; }


        [DisplayName("Indemnizacion")]
        public decimal Indemnizacion { get; set; }

        [DisplayName("PreNatal")]
        public decimal PreNatal { get; set; }

        [DisplayName("PostNatal")]
        public decimal PostNatal { get; set; }

        [DisplayName("Lactancia")]
        public decimal Lactancia { get; set; }


        ////////////////////////////////////////////////////////////////////


        [DisplayName("IHSS")]
        public decimal IHSS { get; set; }

        [DisplayName("ISR")]
        public decimal ISR { get; set; }

        [DisplayName("Prestamo")]
        public decimal Prestamo { get; set; }

        [DisplayName("Adelanto")]
        public decimal Adelanto { get; set; }

        [DisplayName("Vacaciones Adelantadas")]
        public decimal VacacionesAdelanto { get; set; }


        [DisplayName("TOTAL A PAGAR")]
        public decimal TotalPagar { get; set; }

        public decimal TotalDerechos { get; set; }
        public decimal TotalDeducciones { get; set; }

        [DisplayName("Otros Ingresos")]
        public decimal MontroOtrosIngresos { get; set; }

        [DisplayName("Total Otros Ingresos")]
        public string DescripcionOtrosIngresos { get; set; }

        [DisplayName("Otras Deducciones")]
        public decimal MontoOtrasDeducciones { get; set; }

        [DisplayName("Total Otras Deducciones")]
        public string DescripcionOtrasDeducciones { get; set; }

        public decimal ReservaLaboral { get; set; }
    }
}