using BaseTemplate.Classes;
using BaseTemplate.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoDiasTrabajados
    {
        public static decimal CalcularDiasTrabajadosEnPlanilla(decimal sueldoBase, int idEmpleado)
        {
            var idPlanillaQuincenal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var idPlanillaSemanal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal");

            var idTipoRegistro_Ausencia = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdAusencia");
            using (var context = new DB.CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(idEmpleado);
                var EsPlanillaQuincenal = empleado.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla == idPlanillaQuincenal;

                var sueldoDiario = sueldoBase / 30m;
                var ListaResumenDiasTrabajados = empleado.ResumenHorasTrabajadas.Where(x => x.Estado && !x.ConsideradoEnPlanilla__ && !x.FuePagado && x.FechaRegistro >= DateTime.Now.AddDays(-15) && x.Fk_IdTipoRegistroDiario != idTipoRegistro_Ausencia).ToList();

                return ListaResumenDiasTrabajados.Count() * sueldoDiario;

            }
        }

        public static int ObtenerAniosLaboradosParaPrestacion(DateTime FechaContratacion, DateTime FechaFinal)
        {
            return (int)Math.Floor(ObtenerFechasLaborables.GetAniosLaborablesRangoDeFechas(FechaContratacion, FechaFinal));

        }

        public static int ObtenerMesesLaboradosParaPrestacion(DateTime FechaContratacion, DateTime FechaFinal)
        {
            var TotalDiasLaborados = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(FechaContratacion, FechaFinal);
            var DiasDeAnioLaborado = ObtenerAniosLaboradosParaPrestacion(FechaContratacion, FechaFinal) * 360;
            return (int)Math.Floor((TotalDiasLaborados - DiasDeAnioLaborado) / 30m);
        }

        public static int ObtenerDiasLaboradosParaPrestacion(DateTime FechaContratacion, DateTime FechaFinal)
        {
            var TotalDiasLaborados = ObtenerFechasLaborables.GetDiasLaborablesRangoDeFechas(FechaContratacion, FechaFinal);
            var DiasDeAnioLaborado = ObtenerAniosLaboradosParaPrestacion(FechaContratacion, FechaFinal) * 360;
            var DiasDeMesesLaborado = ObtenerMesesLaboradosParaPrestacion(FechaContratacion, FechaFinal) * 30;
            return TotalDiasLaborados - DiasDeAnioLaborado - DiasDeMesesLaborado;
        }









    }
}