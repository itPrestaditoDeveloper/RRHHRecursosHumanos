using BaseTemplate.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoSueldo
    {
        public static decimal CalcularSueldoPromedio(decimal SalarioBase)
        {
            return (SalarioBase * 14m) / 12m;
        }

        public static decimal CalcularSueldoPromedioDiario(decimal SalarioBase)
        {
            return (CalcularSueldoPromedio(SalarioBase)) /30m;
        }

        public static decimal CalcularSueldoPromedioExtra(decimal sueldoPromedio, int idEmpleado)
        {
            var idPlanillaQuincenal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var idPlanillaSemanal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal");
            var idConfiguracionHorasExtra = ConfiguracionesManager.GetConfiguracionId("ConfiguracionHE_IdConPagoHorasExtra");
            using (var context = new DB.CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(idEmpleado);              
                if(!empleado.ConfiguracionHorasExtrasPorPersona.Any(x => x.EstadoConfiguracionHorasExtrasPorPersona && x.Fk_IdConfiguracionHorasExtras == idConfiguracionHorasExtra)) return sueldoPromedio;

                var EsPlanillaQuincenal = empleado.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla == idPlanillaQuincenal;
               // var CantidadPlanillasAPromediar = empleado.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla == idPlanillaQuincenal ? 12 : 24;
                var ListaPlanilla = empleado.DetallePlanilla.Where(x => x.EstadoDetallePlanilla && x.Planilla.EstadoPlanilla && x.Planilla.FueAutorizado==true).Take(EsPlanillaQuincenal?12:24).ToList();

                return ListaPlanilla.Count()<=0?sueldoPromedio: (ListaPlanilla.Sum(x => x.Sueldo + (x.TotalHorasExtra??0) + (x.TotalAjusteHorasExtra??0))) / (EsPlanillaQuincenal?ListaPlanilla.Count()/2m: ListaPlanilla.Count()/4m) ;
            }          
        }

        //public static decimal CalcularSueldoBaseMenosDeduccionesDePlanilla(int idEmpleado)
        //{
        //   // CalcularDeduccionParaPrestaciones(GetConfiguracionId("Deduccion_IdIHSS"), empleado).Monto

        //    return 0m;
        //}





    }
}