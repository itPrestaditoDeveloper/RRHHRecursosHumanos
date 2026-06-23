using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Helpers.Fechas
{
    public class ConfiguracionFecha : IConfiguracionFecha
    {
       

        public int GetDiasLaborablesHastaHoy(DateTime FechaInicio)
        {
            var listaFechas = Enumerable.Range(0, (DateTime.Now.Date - FechaInicio.Date).Days).Select(x => FechaInicio.AddDays(x)).ToList();
            var AgrupadoDeMeses = listaFechas.GroupBy(x => new { x.Year, x.Month }).ToList();
            var DiasLaboralesHastaHoy = AgrupadoDeMeses.Sum(x => DateTime.DaysInMonth(x.Key.Year, x.Key.Month) == x.Count() ? 30 : x.Count());
            return DiasLaboralesHastaHoy;
        }

        public int GetDiasLaborablesRangoDeFechas(DateTime FechaInicio, DateTime FechaFinal)
        {
            var listaFechas = Enumerable.Range(0, (FechaFinal.Date - FechaInicio.Date).Days).Select(x => FechaInicio.AddDays(x)).ToList();
            var AgrupadoDeMeses = listaFechas.GroupBy(x => new { x.Year, x.Month }).ToList();
            var DiasLaboralesHastaHoy = AgrupadoDeMeses.Sum(x => DateTime.DaysInMonth(x.Key.Year, x.Key.Month) == x.Count() ? 30 : x.Count());
            return DiasLaboralesHastaHoy;
        }

        public decimal GetAniosLaborablesHastaHoy(DateTime FechaInicio)
        {
            return Convert.ToDecimal(GetDiasLaborablesHastaHoy(FechaInicio)) / 360;
        }

        public decimal GetAniosLaborablesRangoDeFechas(DateTime FechaInicio, DateTime FechaFinal)
        {
            return Convert.ToDecimal(GetDiasLaborablesRangoDeFechas(FechaInicio, FechaFinal)) / 360;
        }

        public DateTime GetCurrentCulture(DateTime dateTime)
        {
            var localDate = dateTime.ToLocalTime();
            return Convert.ToDateTime(localDate);
        }

        public DateTime SetCurrentCulture(DateTime dateTime)
        {
            var utcDate = dateTime.ToUniversalTime();
            return Convert.ToDateTime(utcDate);
        }

        public DateTime GetCurrentDate()
        {
            return DateTime.Now.Date;
        }

        public DateTime GetCurrentDateAddDays(int days)
        {
            return DateTime.UtcNow.AddDays(days);
        }

        public int GetDayIdByDayOfWeek(DayOfWeek dayOfWeek)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<DateTime> GetListDatetime(DateTime init, DateTime end)
        {
            var diasDiferencia = end - init;
            for (var i = 0; i <= diasDiferencia.Days; i++)
            {
                yield return init.AddDays(i);
            }
        }


    }
}
