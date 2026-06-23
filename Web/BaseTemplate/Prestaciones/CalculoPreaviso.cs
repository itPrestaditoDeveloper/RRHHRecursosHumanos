using BaseTemplate.Classes;
using BaseTemplate.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoPreaviso
    {
        public static decimal CalcularPreaviso(decimal SalarioPromedioDiario, DateTime FechaContratacion, DateTime FechaSalida)
        { 
           
            return decimal.Round(CalcularCantidadDiasPreaviso(FechaContratacion, FechaSalida) * SalarioPromedioDiario,2);
        }

        public static decimal CalcularCantidadDiasPreaviso(DateTime FechaContratacion, DateTime FechaSalida)
        {
            var CantidadDiasLaborados = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(FechaContratacion, FechaSalida);

            //0 - 89 dias 
            if (CantidadDiasLaborados < 90)
                return ConfiguracionesManager.GetConfiguracionDecimal("Preaviso_TotalDiasPorLey_0-89"); //1

            //90 - 179 dias
            if (CantidadDiasLaborados >= 90 && CantidadDiasLaborados < 180)
                return ConfiguracionesManager.GetConfiguracionDecimal("Preaviso_TotalDiasPorLey_90-179"); //7

            //180 - 359 dias
            if (CantidadDiasLaborados >= 180 && CantidadDiasLaborados < 360)
                return ConfiguracionesManager.GetConfiguracionDecimal("Preaviso_TotalDiasPorLey_180-359");//14

            //360 - 719
            if (CantidadDiasLaborados >= 360 && CantidadDiasLaborados < 720)
                return ConfiguracionesManager.GetConfiguracionDecimal("Preaviso_TotalDiasPorLey_360-719"); //30

            //700 en adelante
            return ConfiguracionesManager.GetConfiguracionDecimal("Preaviso_TotalDiasPorLey_720EnAdelante"); //60
        }


    }
}