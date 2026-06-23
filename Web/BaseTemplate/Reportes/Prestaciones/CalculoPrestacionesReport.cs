using BaseTemplate.DB;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Prestaciones.Reports;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Prestaciones
{
    public class CalculoPrestacionesReport : BaseReport
    {
        public override void ConfigureDatasource(object parameter)
        {
            var id = (int)parameter;

            using (var context = new CoreRecursosHumanosEntities())
            {
                var culture = new CultureInfo("es-ES");

                var prestacion = context.Prestaciones.Find(id);
                var modelo = AutoMapper.Mapper.Map<RptCalculoPrestacionesModel>(prestacion);
                modelo.TotalDerechos = modelo.Cesantia + modelo.Preaviso + modelo.DecimoCuarto + modelo.DecimoTercero + modelo.Vacaciones +
                    modelo.DiasLaboradosPeriodo + modelo.AjusteHorasExtras + modelo.Indemnizacion + modelo.PreNatal + modelo.PostNatal + modelo.Lactancia + modelo.ReservaLaboral + modelo.MontroOtrosIngresos;

                modelo.TotalDeducciones = modelo.IHSS + modelo.ISR + modelo.Prestamo + modelo.Adelanto + modelo.VacacionesAdelanto + modelo.MontoOtrasDeducciones;

                var list = new List<RptCalculoPrestacionesModel>();
                list.Add(modelo);
                document = new RptCalculoPrestaciones();
                document.ReportClientDocument.PreferredViewingLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
                document.ReportClientDocument.LocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
                document.ReportClientDocument.ProductLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;

                document.SetDataSource(list);
                SetHeader();
                document.Refresh();
            }
        }
    }
}