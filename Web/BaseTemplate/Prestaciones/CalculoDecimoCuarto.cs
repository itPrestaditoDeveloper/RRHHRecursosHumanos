using BaseTemplate.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoDecimoCuarto
    {

        public static decimal CalcularDecimoCuarto(decimal SalarioBase, DateTime FechaContratacion, DateTime FechaFinal)
        {

            SalarioBase = decimal.Round(SalarioBase / 360m, 6);
            var FechaInicial = new DateTime(FechaFinal.Year, 7, 1);
            if (FechaInicial > FechaFinal) FechaInicial = FechaInicial.AddYears(-1);
            if (FechaInicial < FechaContratacion) FechaInicial = FechaContratacion;


            var DiasLaborado = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(FechaInicial, FechaFinal);
            return decimal.Round(DiasLaborado * SalarioBase, 2);
        }
    }
}