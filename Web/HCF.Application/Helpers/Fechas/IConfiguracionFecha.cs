using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Helpers.Fechas
{
   public interface IConfiguracionFecha
    {
        int GetDiasLaborablesHastaHoy(DateTime FechaInicio);
        int GetDiasLaborablesRangoDeFechas(DateTime FechaInicio, DateTime FechaFinal);
        decimal GetAniosLaborablesHastaHoy(DateTime FechaInicio);
        decimal GetAniosLaborablesRangoDeFechas(DateTime FechaInicio, DateTime FechaFinal);

        DateTime GetCurrentDate();

        DateTime GetCurrentDateAddDays(int days);

        DateTime SetCurrentCulture(DateTime dateTime);

        DateTime GetCurrentCulture(DateTime dateTime);

        IEnumerable<DateTime> GetListDatetime(DateTime init, DateTime end);

        int GetDayIdByDayOfWeek(DayOfWeek dayOfWeek);
    }
}
