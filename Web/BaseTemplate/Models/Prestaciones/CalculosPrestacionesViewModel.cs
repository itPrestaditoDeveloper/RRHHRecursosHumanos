using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class CalculosPrestacionesViewModel
    {
        ///////////////////////Prestaciones

        [DisplayName("Porcentaje a Pagar")]
        public int PorcentajeAPagar { get; set; }

        [DisplayName("Cesantia")]
        public CheckValueSupport Cesantia { get; set; }

        [DisplayName("Preaviso")]
        public CheckValueSupport Preaviso { get; set; }

        [DisplayName("Cantidad de Dias de Preaviso Cumplidos por Empleado")]
        public int CantDiasPreavisoCumplidosPorEmpleado { get; set; }

        [DisplayName("Cantidad de Dias de Preaviso por Ley")]
        public int CantDiasPreavisoPorLey { get; set; }

        [DisplayName("Total Prestaciones")]
        public decimal TotalPrestaciones { get; set; }


        ////////////////////////Derechos

        [DisplayName("DecimoCuarto")]
        public CheckValueSupport DecimoCuarto { get; set; }

        [DisplayName("DecimoTercero")]
        public CheckValueSupport DecimoTercero { get; set; }

        [DisplayName("Vacaciones")]
        public CheckValueSupport Vacaciones { get; set; }
      
        [DisplayName("Dias Trabajados")]
        public CheckValueSupport DiasTrabajadosPlanilla { get; set; }

        [DisplayName("Ajuste Horas Extra")]
        public CheckValueSupport AjusteHorasExtra { get; set; }

        [DisplayName("Reserva Laboral")]
        public CheckValueSupport ReservaLaboral { get; set; }

        [DisplayName("Indemnizacion")]
        public CheckValueSupport Indemnizacion { get; set; }

        [DisplayName("PreNatal")]
        public CheckValueSupport PreNatal { get; set; }

        [DisplayName("PostNatal")]
        public CheckValueSupport PostNatal { get; set; }

        [DisplayName("Lactancia")]
        public CheckValueSupport Lactancia { get; set; }

        [DisplayName("Otros Ingresos")]
        public CheckInputSupport OtrosIngresos { get; set; }

        [DisplayName("Total Derechos")]
        public decimal TotalDerechos { get; set; }

        [DisplayName("Bonos")]
        public CheckValueSupport Bonos { get; set; }

        /////////////////////////Deducciones

        [DisplayName("IHSS")]
        public CheckValueSupport IHSS { get; set; }

        [DisplayName("ISR")]
        public CheckValueSupport ISR { get; set; }

        [DisplayName("Prestamo")]
        public CheckValueSupport Prestamo { get; set; }

        [DisplayName("Salarios Adelantados")]
        public CheckValueSupport Adelantos { get; set; }

        [DisplayName("Vacaciones Adelantadas")]
        public CheckValueSupport VacacionesAdelantadas { get; set; }

        [DisplayName("Otras Deducciones")]
        public CheckInputSupport OtrasDeducciones { get; set; }

        [DisplayName("Total Deducciones")]
        public decimal TotalDeducciones { get; set; }

        /// TOTAL A A PAGAR
        [DisplayName("TOTAL A PAGAR")]
        public decimal TOTALAPAGAR { get; set; }

    }
}