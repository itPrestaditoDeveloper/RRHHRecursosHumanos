using BaseTemplate.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class FuncionesDeVariables
    {
       
        public decimal ObtenerSalario(IngresoDeduccionModel item)
        {
            return item.Salario;
        }

        public decimal ObtenerMontoGastosMedicos(string nombreVariable)
        {
            return ObtenerMontoDeVariable(nombreVariable);
        }

        public decimal ObtenerMontoEnfermedad_Maternidad(IngresoDeduccionModel item, decimal ValorDevuelto)
        {
            return RecalcularDeduccionComoVariableTipoEscalonado(ConfiguracionesManager.GetConfiguracionId("Deduccion_IdENF-MAT"), item.IdPersona);  
        }

        public decimal ObtenerMontoVariableInvalidez(IngresoDeduccionModel item, decimal ValorDevuelto)
        {
            return RecalcularDeduccionComoVariableTipoCustom(ConfiguracionesManager.GetConfiguracionId("Deduccion_IdIVM"), item.IdPersona);         
        }

        public decimal RecalcularDeduccionComoVariableTipoEscalonado(int idDeduccion, int idPersona)
        {
            using (var context = new BaseTemplate.DB.CoreRecursosHumanosEntities())
            {
                var persona = context.Personas.Find(idPersona);
                var IdTipoPlanilla = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                var deduccion = context.Deducciones.Find(idDeduccion);
                var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(deduccion);
                ModelIngresoDeduccion.ValorDivision = (deduccion.DeduccionesPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == IdTipoPlanilla && x.Estado)?.TotalPlanillasAlMes??1);
                ModelIngresoDeduccion.Salario = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0;
                ModelIngresoDeduccion.IdTipoPlanilla = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                ModelIngresoDeduccion.IdPersona = persona.Pk_IdPersonas;
                var CalculoPlanilla = new CalculosParaPlanilla();
                return CalculoPlanilla.Evaluacion_CalculoEscalonado(ModelIngresoDeduccion).Monto;
            }
        }

        public decimal RecalcularDeduccionComoVariableTipoCustom(int idDeduccion, int idPersona)
        {
            using (var context = new BaseTemplate.DB.CoreRecursosHumanosEntities())
            {
                var persona = context.Personas.Find(idPersona);
                var IdTipoPlanilla = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                var deduccion = context.Deducciones.Find(idDeduccion);
                var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(deduccion);
                ModelIngresoDeduccion.ValorDivision = (deduccion.DeduccionesPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == IdTipoPlanilla && x.Estado)?.TotalPlanillasAlMes ?? 1);
                ModelIngresoDeduccion.Salario = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0;
                ModelIngresoDeduccion.IdTipoPlanilla = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                ModelIngresoDeduccion.IdPersona = persona.Pk_IdPersonas;
                var CalculoPlanilla = new CalculosParaPlanilla();
                return CalculoPlanilla.Evaluacion_CalculoCustom(ModelIngresoDeduccion).Monto;
            }
        }

        public decimal ObtenerMontoVariable_DeduccionPorPersona(string nombreVariable, int idDeduccion, int idPersona)
        {
            using (var context = new BaseTemplate.DB.CoreRecursosHumanosEntities())
            {
                var personaTieneDeduccionAsignada = context.DeduccionesPorPersona.Any(z => z.Fk_IdDeduccion == idDeduccion && z.Fk_IdPersonas == idPersona);

                if (personaTieneDeduccionAsignada) return ObtenerMontoDeVariable(nombreVariable);

                return 0m;
                
            }
        }




        public decimal ObtenerSalarioMinimo()
        {
            return ConfiguracionesManager.GetConfiguracionDecimal("SALARIO_MINIMO");
        }

        decimal ObtenerMontoDeVariable(string nombre)
        {
            using (var context = new BaseTemplate.DB.CoreRecursosHumanosEntities())
            {
                var variable = context.Variable.FirstOrDefault(x=>x.Descripcion == nombre);
                return variable?.Monto ?? 0;
            }
        }
    }
}