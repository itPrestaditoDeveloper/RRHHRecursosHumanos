using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Planilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoDeducciones
    {

        public static ListaIngresoDeduccionesPorPersonaViewModel CalcularDeduccionParaPrestaciones(int idDeduccion, Personas persona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var item = context.Deducciones.Find(idDeduccion);
                var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(item);
                ModelIngresoDeduccion.IdTipoPlanilla = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                ModelIngresoDeduccion.ValorDivision = (item.DeduccionesPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == ModelIngresoDeduccion.IdTipoPlanilla && x.Estado)?.TotalPlanillasAlMes ?? 1);
                ModelIngresoDeduccion.Salario = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0;
                ModelIngresoDeduccion.IdPersona = persona.Pk_IdPersonas;
                ModelIngresoDeduccion.EsIngreso = false;

                return new CalculosParaPlanilla().Calcular(ModelIngresoDeduccion);
            }
        }

    }
}