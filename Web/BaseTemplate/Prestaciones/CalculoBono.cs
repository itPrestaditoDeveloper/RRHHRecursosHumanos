using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Planilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public static class CalculoBono
    {
        public static ListaIngresoDeduccionesPorPersonaViewModel CalcularBonosParaPrestaciones(Personas persona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {

                var listaIngresos = persona.IngresosPorPersona.Where(z => z.EstadoIngresosPorPersona && z.Ingresos.AfectaPrestacion ).Select(z => z.Ingresos).ToList();
                var listaIngresosCalculados = new List<ListaIngresoDeduccionesPorPersonaViewModel>();
                foreach(var item in listaIngresos)
                {
                    if (!item.AfectaPrestacion) return new ListaIngresoDeduccionesPorPersonaViewModel();

                    var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(item);
                    ModelIngresoDeduccion.IdTipoPlanilla = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                    ModelIngresoDeduccion.ValorDivision = (item.IngresosPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == ModelIngresoDeduccion.IdTipoPlanilla && x.Estado)?.TotalPlanillasAlMes ?? 1);
                    ModelIngresoDeduccion.Salario = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0;
                    ModelIngresoDeduccion.IdPersona = persona.Pk_IdPersonas;
                    ModelIngresoDeduccion.EsIngreso = true;

                    listaIngresosCalculados.Add(new CalculosParaPlanilla().Calcular(ModelIngresoDeduccion));
                }

                return new ListaIngresoDeduccionesPorPersonaViewModel {
                    Monto = listaIngresosCalculados.Sum(z=>z.Monto),
                    Descripcion = "Ingresos que afectan prestaciones"
                };
            }
        }
    }
}