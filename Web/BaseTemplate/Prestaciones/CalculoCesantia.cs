using BaseTemplate.Classes;
using BaseTemplate.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoCesantia
    {
        public static decimal CalcularCesantiaParaSolicitarPrestamo(decimal SalarioBase, DateTime FechaContratacion, DateTime FechaFinal)
        {
            return CalcularCesantia( SalarioBase,  FechaContratacion, FechaFinal);
        }

        public static decimal CalcularCesantiaParaPrestaciones(decimal SalarioBase, DateTime FechaContratacion, DateTime FechaFinal)
        {
            return CalcularCesantia(SalarioBase, FechaContratacion, FechaFinal);
        }


        //public static decimal CalcularCesantiaPorAniosTrabajados(decimal SalarioPromedio, DateTime FechaContratacion, DateTime FechaFinal)
        //{     
        //    var SalarioPromedioDiario = SalarioPromedio / 30m;
        //    var CantidadDiasLaborados = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(FechaContratacion, FechaFinal);

        //    if (CantidadDiasLaborados >= 360)
        //    {
        //        var CantidadDiasPorAniosCompletos = (int)(Math.Floor(CantidadDiasLaborados / 360m)) * 360;
        //        return ((30m / 360m) * CantidadDiasPorAniosCompletos) * SalarioPromedioDiario;
        //    }

        //    return 0m;
        //}

        public static decimal CalcularCesantia(decimal SalarioPromedioDiario, DateTime FechaContratacion , DateTime FechaFinal)
        {
          
            var CantidadDiasLaborados = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(FechaContratacion, FechaFinal);

                //0 - 89 dias 
                if (CantidadDiasLaborados < 90)
                    return ConfiguracionesManager.GetConfiguracionDecimal("Cesantia_DiasPorLey_0-89");

                //90 - 179 dias
                if (CantidadDiasLaborados >= 90 && CantidadDiasLaborados < 180)
                    return decimal.Round(ConfiguracionesManager.GetConfiguracionDecimal("Cesantia_DiasPorLey_90-179") * SalarioPromedioDiario,2);

                //180 - 359 dias
                if (CantidadDiasLaborados >= 180 && CantidadDiasLaborados < 360)
                    return decimal.Round(ConfiguracionesManager.GetConfiguracionDecimal("Cesantia_DiasPorLey_180-359") * SalarioPromedioDiario,2);

                //360 o mas
                if(CantidadDiasLaborados >= 360)
                {
                    return decimal.Round( ((ConfiguracionesManager.GetConfiguracionDecimal("Cesantia_DiasPorLey_360EnAdelante") / 360m) * CantidadDiasLaborados) * SalarioPromedioDiario,2);
                }
            
            return 0m;
        }


    }
}