using BaseTemplate.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoMotivoEmbarazo
    {
        public static decimal CalcularIndemnizacion(decimal SalarioPromedioDiario)
        {

            return ConfiguracionesManager.GetConfiguracionDecimal("Prestacion_Indemnizacion_TotalDiasPorLey") * SalarioPromedioDiario;
        }

        public static decimal CalcularPreNatal(decimal SalarioPromedioDiario)
        {

            return ConfiguracionesManager.GetConfiguracionDecimal("Prestacion_PreNatal_TotalDiasPorLey") * SalarioPromedioDiario;
        }

        public static decimal CalcularPostNatal(decimal SalarioPromedioDiario)
        {

            return ConfiguracionesManager.GetConfiguracionDecimal("Prestacion_PostNatal_TotalDiasPorLey") * SalarioPromedioDiario;
        }

        public static decimal CalcularLactancia(decimal SalarioPromedioDiario)
        {

            return ConfiguracionesManager.GetConfiguracionDecimal("Prestacion_Lactancia_TotalDiasPorLey") * SalarioPromedioDiario;
        }


    }
}