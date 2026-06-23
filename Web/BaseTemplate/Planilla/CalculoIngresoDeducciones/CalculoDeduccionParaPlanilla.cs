using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Planilla.VariablesPlanilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class CalculoDeduccionParaPlanilla
    {

        public ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoCode(IngresoDeduccionModel item)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var empleado = contexto.Personas.Find(item.IdPersona);
   
                //Deduccion por dia ausente fuera de planilla actual
                if (item.Id == ConfiguracionesManager.GetConfiguracionId("Deducciones_IdAusencia")) return CalcularAusencia(item, empleado);

                if (item.Id == ConfiguracionesManager.GetConfiguracionId("Deduccion_IdPrestamo")) return CalcularPrestamo(item);

                if (item.Id == ConfiguracionesManager.GetConfiguracionId("Deduccion_IdLlegadaTardia")) return CalcularLlegadaTardia(item);

                if (item.Id == ConfiguracionesManager.GetConfiguracionId("Deduccion_IdDemanda")) return CalcularDemanda(item);

                return RetornarCalculo(item, 0);
            }
        }

        public ListaIngresoDeduccionesPorPersonaViewModel RetornarCalculo(IngresoDeduccionModel item, decimal monto)
        {
            var model = new ListaIngresoDeduccionesPorPersonaViewModel
            {
                IdIngresoDeduccion = item.Id,
                IdPersona = item.IdPersona,
                Descripcion = item.Descripcion,
                Monto = monto <= 0 ? 0 : monto / item.ValorDivision
            };
            return model;

        }

        ListaIngresoDeduccionesPorPersonaViewModel CalcularPrestamo(IngresoDeduccionModel item)
        {
            var CalculoPrestamo = new CalculoPrestamoParaPlanilla();
            var ListaCuotaPrestammo = CalculoPrestamo.ObtenerListaCuotasPrestamo(item);
            if (ListaCuotaPrestammo.Sum(x => x.Monto) <= 0) RetornarCalculo(item, 0);

            var model = new ListaIngresoDeduccionesPorPersonaViewModel
            {
                IdIngresoDeduccion = item.Id,
                IdPersona = item.IdPersona,
                Descripcion = item.Descripcion,
                Monto = ListaCuotaPrestammo.Sum(x => x.Monto),
                ListaDetallePrestamo = ListaCuotaPrestammo
            };
            return model;
        }

        ListaIngresoDeduccionesPorPersonaViewModel CalcularAusencia(IngresoDeduccionModel item , Personas empleado)
        {
            var TipoRegistroDiario_IdAusencia = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdAusencia");
            var ListaDiasAusenciaSFueraDePlanillaActual = empleado.ResumenHorasTrabajadas.Where(x => x.Estado && x.FechaRegistro <= item.FechaInicialPlanilla && !x.FuePagado && !x.ConsideradoEnPlanilla__ && x.Fk_IdTipoRegistroDiario == TipoRegistroDiario_IdAusencia && !item.ListaResumenHorasTrabajadas.Any(z => z.Id == x.Pk_IdResumenHorasTrabajadas)).ToList();
            var MontoSueldoDiario = item.Salario / 30m;
            var model = new ListaIngresoDeduccionesPorPersonaViewModel
            {
                IdIngresoDeduccion = item.Id,
                IdPersona = item.IdPersona,
                Descripcion = item.Descripcion,
                Monto = ListaDiasAusenciaSFueraDePlanillaActual.Count() * MontoSueldoDiario,
            };
            return model;
        }

        ListaIngresoDeduccionesPorPersonaViewModel CalcularLlegadaTardia(IngresoDeduccionModel item)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
              
                var MinutosTolerables = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal") == item.IdTipoPlanilla ? ConfiguracionesManager.GetConfiguracionId("Deduccion_MinutosTolerablesLlegadaTardia_Quincenal") : ConfiguracionesManager.GetConfiguracionId("Deduccion_MinutosTolerablesLlegadaTardia_Semanal");
                int TotalTiempoTarde = 0;
                foreach (var diaTrabajado in item.ListaResumenHorasTrabajadas.Where(x=> x.Fk_IdTipoRegistroDiario== ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdAsistencia")).ToList())
                {
                    var turno = context.Turno.Find(diaTrabajado.IdTurno);
                    var EntradaTolerable = diaTrabajado.FechaHoraIngreso?.Date.Add(new TimeSpan(turno.HoraEntrada.Hours, MinutosTolerables, 0));

                    if (EntradaTolerable < diaTrabajado.FechaHoraIngreso)
                    {
                        var TiempoTardio = diaTrabajado.FechaHoraIngreso - EntradaTolerable;
                        TotalTiempoTarde += TiempoTardio?.Minutes??0;
                    }
                }

                var SalarioPorMinuto = item.Salario / (30 * 8 * 60);
                var TotalDeduccion = TotalTiempoTarde * SalarioPorMinuto;

                var model = new ListaIngresoDeduccionesPorPersonaViewModel
                {
                    IdIngresoDeduccion = item.Id,
                    IdPersona = item.IdPersona,
                    Descripcion = $"{item.Descripcion} ({TotalTiempoTarde} minutos)",
                    Monto = TotalDeduccion,

                };
                return model;

            }

           
        }

        ListaIngresoDeduccionesPorPersonaViewModel CalcularDemanda(IngresoDeduccionModel item)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var listaDemandas = context.Demanda.Where(x => x.EstadoDemanda && x.Fk_IdPersona == item.IdPersona && item.FechaInicialPlanilla.Date >= x.FechaInicioDemanda).ToList();
                return RetornarCalculo(item, listaDemandas.Sum(x=>x.Monto));
            }     
        }



    }
}