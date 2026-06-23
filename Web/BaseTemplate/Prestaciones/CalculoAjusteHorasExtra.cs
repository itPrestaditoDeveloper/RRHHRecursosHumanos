using BaseTemplate.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoAjusteHorasExtra
    {
        public static decimal CalcularAjusteHoraExtra(int idEmpleado, decimal SalarioDiario)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var SalarioPorHora = SalarioDiario / 8m;
                var FechaLimite = DateTime.Now.Date.AddDays(-60);
                var ListaHorasExtra = context.ResumenPagoHorasExtra.Where(x => x.Estado && x.ResumenHorasTrabajadas.Fk_IdEmpleado == idEmpleado && x.ResumenHorasTrabajadas.FechaRegistro > FechaLimite).ToList();

                var TotalHorasExtra = 0m;
                foreach(var registroHora in ListaHorasExtra) TotalHorasExtra += registroHora.CantidadHoras * (SalarioPorHora * (1 + ((registroHora.Porcentaje ?? 0) / 100)));

                return TotalHorasExtra - ListaHorasExtra.Sum(x=>x.Total??0);
            }

        }
    }
}