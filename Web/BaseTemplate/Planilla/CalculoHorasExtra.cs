using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BaseTemplate.Models.Planilla;
using BaseTemplate.DB;
using BaseTemplate.Models.ResumenPagoHorasExtra;

namespace BaseTemplate.Planilla
{
    public class CalculoHorasExtra
    {

       public static CrearDetallePlanillaViewModel CalculasHorasExtraEmpleadoPlanilla(CrearDetallePlanillaViewModel DetallePlanilla, CoreRecursosHumanosEntities context)
        {
            //calculo horas extra
        
            var ListaPagoHorasExtra = context.ResumenPagoHorasExtra.Where(x => x.Estado && !(x.FuePagado)
                 && x.ResumenHorasTrabajadas.Fk_IdEmpleado == DetallePlanilla.Fk_IdPersonas
                 && x.ResumenHorasTrabajadas.FechaRegistro < DetallePlanilla.FechaFinal
                 && x.ResumenHorasTrabajadas.JornadaConfirmada
                 && x.ResumenHorasTrabajadas.Estado
                ).ToList();

            DetallePlanilla.ListaHorasExtraGeneral = ListaPagoHorasExtra.Select(AutoMapper.Mapper.Map<ListarPagoHorasExtraViewModel>).ToList();
            DetallePlanilla.ListaHorasExtraPlanillaAnterior = ListaPagoHorasExtra.Where(x => !DetallePlanilla.ListaResumenHorasTrabajadas.Any(z => z.Id == x.Fk_IdResumenHorasTrabajadas)).Select(AutoMapper.Mapper.Map<ListarPagoHorasExtraViewModel>).ToList();
            DetallePlanilla.ListaHorasExtraPlanillaActual = ListaPagoHorasExtra.Where(x => DetallePlanilla.ListaResumenHorasTrabajadas.Any(z => z.Id == x.Fk_IdResumenHorasTrabajadas)).Select(AutoMapper.Mapper.Map<ListarPagoHorasExtraViewModel>).ToList();

            var ListaHora25 = DetallePlanilla.ListaHorasExtraPlanillaActual.Where(x => x.Porcentaje == 25).ToList();
            var ListaHora50 = DetallePlanilla.ListaHorasExtraPlanillaActual.Where(x => x.Porcentaje == 50).ToList();
            var ListaHora75 = DetallePlanilla.ListaHorasExtraPlanillaActual.Where(x => x.Porcentaje == 75).ToList();
            var ListaHora100 = DetallePlanilla.ListaHorasExtraPlanillaActual.Where(x => x.Porcentaje == 100).ToList();

            DetallePlanilla.Horas25 = ListaHora25.Sum(x => x.CantidadHoras);
            DetallePlanilla.Horas50 = ListaHora50.Sum(x => x.CantidadHoras);
            DetallePlanilla.Horas75 = ListaHora75.Sum(x => x.CantidadHoras);
            DetallePlanilla.Horas100 = ListaHora100.Sum(x => x.CantidadHoras);

            DetallePlanilla.MontoHoras25 = ListaHora25.Sum(x => x.Total);
            DetallePlanilla.MontoHoras50 = ListaHora50.Sum(x => x.Total);
            DetallePlanilla.MontoHoras75 = ListaHora75.Sum(x => x.Total);
            DetallePlanilla.MontoHoras100 = ListaHora100.Sum(x => x.Total);
            DetallePlanilla.TotalAjusteHorasExtra = DetallePlanilla.ListaHorasExtraPlanillaAnterior.Sum(x => x.Total);

            DetallePlanilla.TotalHorasExtra = DetallePlanilla.MontoHoras25 + DetallePlanilla.MontoHoras50 + DetallePlanilla.MontoHoras75 + DetallePlanilla.MontoHoras100;

            return DetallePlanilla;

        }

    }
}