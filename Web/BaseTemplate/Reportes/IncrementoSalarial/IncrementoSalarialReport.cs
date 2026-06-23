using BaseTemplate.DB;
using BaseTemplate.Models.IncrementoSalarial;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.IncrementoSalarial.Reports;
using CrystalDecisions.Shared;
using Humanizer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;

namespace BaseTemplate.Reportes.IncrementoSalarial
{
    public class IncrementoSalarialReport : BaseReport
    {
        public override void ConfigureDatasource(object parameters)
        {
            var id = (int)parameters;

            using (var context = new CoreRecursosHumanosEntities())
            {
                var aumento = context.AumentoSalarialPorPersona.Find(id);
                var list = new List<InformacionIncrementoSalarialViewModel>();
                var historicoSueldo = aumento.Personas.HistoricoSueldoPorPersona.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona);
                // var motivoGenerico = GetConfiguracion("Motivo_Incremento_Default");
                var model = new InformacionIncrementoSalarialViewModel
                {
                    Nombre = aumento.Personas.Nombre + " " + aumento.Personas.Apellido,
                    FechaIncremento = historicoSueldo.FechaCreacion,
                    Monto = aumento.MontoAumento + historicoSueldo.Monto,
                    MontoCadena = Capitalize(Convert.ToInt32(aumento.MontoAumento).ToWords(new CultureInfo("es-US"))) + $" Lempiras (Lps.{aumento.MontoAumento.ToString("n")})",
                    //Motivo = motivoGenerico + Persona.HistoricoPuestoPorPersona.FirstOrDefault(i => i.EstadoHistorialPuestoPorPersona).CargoLaboral1.DescripcionCargoLaboral,
                    // DetalleMotivo = motivoGenerico + Persona.HistoricoPuestoPorPersona.FirstOrDefault(i => i.EstadoHistorialPuestoPorPersona).CargoLaboral1.DescripcionCargoLaboral
                };

                list.Add(model);
                document = new RptIncrementoSalarial();
                document.ReportClientDocument.PreferredViewingLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
                document.ReportClientDocument.LocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
                document.ReportClientDocument.ProductLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;

                document.SetDataSource(list);
                SetHeader(0);
                document.Refresh();
            }
        }
    }
}