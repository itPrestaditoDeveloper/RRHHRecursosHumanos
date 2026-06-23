using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BaseTemplate.Classes;
using BaseTemplate.Common;

namespace BaseTemplate.Prestaciones
{
    public class CalculoReservaLaboral
    {
        public static decimal CalcularReservaLaboral(decimal SalarioBaseDiario , DateTime FechaContratacion, DateTime FechaFinal)
        {
            var TotalDiasLaborados = ObtenerFechasLaborables.GetDiasLaboradosEnTotalEntreRangoDeFechas(FechaContratacion, FechaFinal);
            return decimal.Round((TotalDiasLaborados * SalarioBaseDiario) * (ConfiguracionesManager.GetConfiguracionDecimal("Prestaciones_PorcentajeReservaLaboral")/100m),2); 

        }

    }
}