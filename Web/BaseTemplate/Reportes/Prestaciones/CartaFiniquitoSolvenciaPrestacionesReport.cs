using BaseTemplate.DB;
using BaseTemplate.Models.Prestaciones;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Prestaciones.Reports;
using Humanizer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;

namespace BaseTemplate.Reportes.Prestaciones
{
    public class CartaFiniquitoSolvenciaPrestacionesReport : BaseReport
    {
        public override void ConfigureDatasource(object parameter)
        {
            var id = (int)parameter;
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestacion = context.Prestaciones.Find(id);
                var modelo = AutoMapper.Mapper.Map<RptCalculoPrestacionesModel>(prestacion);
                modelo.TotalDerechos = modelo.Cesantia + modelo.Preaviso + modelo.DecimoCuarto + modelo.DecimoTercero + modelo.Vacaciones +
                    modelo.DiasLaboradosPeriodo + modelo.AjusteHorasExtras + modelo.Indemnizacion + modelo.PreNatal + modelo.PostNatal + modelo.Lactancia + modelo.ReservaLaboral;
                modelo.TotalDeducciones = modelo.IHSS + modelo.ISR + modelo.Prestamo + modelo.Adelanto + modelo.VacacionesAdelanto;



                var culture = new CultureInfo("es-ES");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
                var list = new List<InformacionFiniquitoPrestacionesViewModel>();
                var fecha = DateTime.Now;
                var model = new InformacionFiniquitoPrestacionesViewModel
                {
                    Empleado = (prestacion.Personas.Nombre + " " + prestacion.Personas.Apellido).ToUpper(),
                    Cantidad = modelo.TotalDerechos,
                    CantidadCadena = Capitalize(Convert.ToInt32(Math.Truncate(modelo.TotalDerechos)).ToWords(culture)) + " " + ((modelo.TotalDerechos % 1) == 0 ? "" : "con " + (modelo.TotalDerechos % 1).ToString() + "/100 centavos"),
                    Concepto = modelo.MotivoRetiro,
                    Identidad = prestacion.Personas.NumeroIdentidad,
                    Fecha = fecha,
                    DetalleFecha = $"{fecha.Day} dias del mes de {fecha.ToString("MMMM")} del {fecha.Year}",
                    DetalleDerechos = "",
                    DetalleDeducciones = ""
                };
                list.Add(model);

                document = new RptCartaFiniquitoSolvenciaPrestaciones();
                document.SetDataSource(list);
                SetHeader();
                document.Refresh();
            }
        }
    }
}