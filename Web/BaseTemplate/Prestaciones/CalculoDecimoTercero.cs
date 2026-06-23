using BaseTemplate.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoDecimoTercero
    {
        public static decimal CalcularDecimoTercero(decimal SalarioBase, DateTime FechaContratacion, DateTime FechaFinal)
        {
            SalarioBase = decimal.Round(SalarioBase / 360m, 4);
            var FechaInicial = new DateTime(FechaFinal.Year, 1, 1);
            if (FechaInicial > FechaFinal) FechaInicial = FechaInicial.AddYears(-1);
            if (FechaInicial < FechaContratacion) FechaInicial = FechaContratacion;

            var DiasLaborado = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(FechaInicial, FechaFinal);
            return decimal.Round(DiasLaborado * SalarioBase, 2);
        }
    }
}