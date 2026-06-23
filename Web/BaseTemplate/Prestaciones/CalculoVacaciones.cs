using BaseTemplate.Classes;
using BaseTemplate.Common;
using BaseTemplate.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoVacaciones
    {
        static int PrimerAnio;
        static int SegundoAnio;
        static int TercerAnio;
        static int CuartoAnioMas;

        static CalculoVacaciones()
        {
            PrimerAnio = ConfiguracionesManager.GetConfiguracionId("Vacaciones_PrimerAnio");
            SegundoAnio = ConfiguracionesManager.GetConfiguracionId("Vacaciones_SegundoAnio");
            TercerAnio = ConfiguracionesManager.GetConfiguracionId("Vacaciones_TercerAnio");
            CuartoAnioMas = ConfiguracionesManager.GetConfiguracionId("Vacaciones_CuartoAnioMas");
        }


        public static decimal CalcularVacacionesEmpleadoPorAniosTrabajados(decimal SalarioPromedioDiario, DateTime FechaContratacion, DateTime FechaSalida, int idEmpleado)
        {
            
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(idEmpleado);

                var listIdEstadosGenerales = new List<int> { ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCompletado"), ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado") };
                
                var totalDiasVacacionesPorAnioTrabajado = ObtenerCantidadDiasVacacionesPorAnioLaborado(FechaContratacion, FechaSalida);
                var DiasVacacionesTomados = empleado.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0;

                var TotalDiasVacacionesSinPagar = totalDiasVacacionesPorAnioTrabajado - DiasVacacionesTomados;
                if (TotalDiasVacacionesSinPagar > 0) return decimal.Round(TotalDiasVacacionesSinPagar * SalarioPromedioDiario, 2);

                return 0m;
            }
            
        }

        public static decimal CalcularVacacionesEmpleadoProporcional(decimal SalarioPromedioDiario, DateTime FechaContratacion, DateTime FechaSalida, int idEmpleado)
        {
           
            var totalDiasVacacionesProporcional = ObtenerCantidadDiasVacacionesProporcional(FechaContratacion, FechaSalida);
            return decimal.Round(totalDiasVacacionesProporcional * SalarioPromedioDiario, 2);
        }

        public static decimal CalcularVacacionesEmpleadoAdelantadas(decimal SalarioPromedioDiario, DateTime FechaContratacion, DateTime FechaSalida, int idEmpleado)
        {

            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(idEmpleado);

                var listIdEstadosGenerales = new List<int> { ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCompletado"), ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado") };
              
                var totalDiasVacacionesPorAnioTrabajado = ObtenerCantidadDiasVacacionesPorAnioLaborado(FechaContratacion, FechaSalida);
                var DiasVacacionesTomados = empleado.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0;

                if (totalDiasVacacionesPorAnioTrabajado < DiasVacacionesTomados) return decimal.Round( (DiasVacacionesTomados - totalDiasVacacionesPorAnioTrabajado) * SalarioPromedioDiario, 2);

                return 0m;
            }

        }


        public static int ObtenerCantidadDiasVacacionesPorRANGODEFECHAS(DateTime FechaContratacion, DateTime FechaSalida)
        {
            var anios = (int)Math.Floor(ObtenerFechasLaborables.GetAniosLaborablesRangoDeFechas(FechaContratacion, FechaSalida));
            if (anios == 1) return PrimerAnio;
            if (anios == 2) return PrimerAnio + SegundoAnio;
            if (anios == 3) return PrimerAnio + SegundoAnio + TercerAnio;
            if (anios >= 4) return PrimerAnio + SegundoAnio + TercerAnio + (CuartoAnioMas * (anios - 3));
            return 0;
        }

        public static int ObtenerCantidadDiasVacacionesPorAnioLaborado(DateTime FechaContratacion, DateTime FechaSalida)
        {
            var TotalDiasVacacionesPorLey = ObtenerCantidadDiasVacacionesPorRANGODEFECHAS(FechaContratacion, FechaSalida);
            var TotalDiasYaTomadosDeAniosAnteriores = ObtenerCantidadDiasVacacionesPorRANGODEFECHAS(FechaContratacion, ObtenerFechaMinimaParaCalculoDeVacaciones(FechaContratacion));
            return TotalDiasVacacionesPorLey - TotalDiasYaTomadosDeAniosAnteriores;
           
        }

        public static decimal ObtenerCantidadDiasVacacionesProporcional(DateTime FechaContratacion, DateTime FechaSalida)
        {
            var anios = (int)Math.Floor(ObtenerFechasLaborables.GetAniosLaborablesRangoDeFechas(FechaContratacion, FechaSalida));
            var diasTrabajados = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(UltimoAniversario(FechaContratacion), FechaSalida);
            if (anios == 1) return (SegundoAnio / 360m) * diasTrabajados;
            if (anios == 2) return (TercerAnio / 360m) * diasTrabajados;
            if (anios >= 3) return (CuartoAnioMas / 360m) * diasTrabajados;
            return (PrimerAnio / 360m) * diasTrabajados;
        }


        public static DateTime UltimoAniversario(DateTime FechaContratacion)
        {
            while (FechaContratacion.AddYears(1) <= DateTime.Now)
            {
                FechaContratacion = FechaContratacion.AddYears(1);
            }
            return FechaContratacion;
        }

        public static DateTime ObtenerFechaMinimaParaCalculoDeVacaciones(DateTime FechaContratacion)
        {
            var AnioMinimo = ConfiguracionesManager.GetConfiguracionId("Vacaciones_AñoMinimoParaCalculoDeVacacionesPendien");
            var fechaEstipulada = new DateTime(AnioMinimo, FechaContratacion.Month, FechaContratacion.Day);
            return fechaEstipulada < FechaContratacion ? FechaContratacion : fechaEstipulada;
        }


        public static int CalcularDiasVacacionesDisponibles(int idEmpleado)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(idEmpleado);

                var listIdEstadosGenerales = new List<int> { ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCompletado"), ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado") };
                var totalDiasVacacionesPorAnioTrabajado = ObtenerCantidadDiasVacacionesPorAnioLaborado(empleado.FechaContratacion?? empleado.HistoricoContratoPorPersona.FirstOrDefault(x=>x.EstadoHistoricoContratoPorPersona).FechaInicio??DateTime.Now, DateTime.Now);
                var DiasVacacionesTomados = empleado.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0;
                return totalDiasVacacionesPorAnioTrabajado - DiasVacacionesTomados;
            }
        }












    }
}