using BaseTemplate.Models.LlamadosDeAtencion;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.LlamadosDeAtencion.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.LlamadosDeAtencion
{
    public class LlamadosDeAtencionConSuspensionReport : BaseReport
    {
        public override void ConfigureDatasource(object parameters)
        {
            var model = parameters as CrearLlamadosDeAtencionViewModel;

            document = new RptLlamadoDeAtencionConSuspension();
                var list = new List<object>
                    {
                        new
                        {
                            model.IdLlamadoDeAtencion,
                            model.IdEmpleado,
                            model.IdTipoLlamadoAtencion,
                            model.IdNivelFalta,
                            model.DiasSuspension,
                            model.Motivo,
                            model.Observacion,
                            model.FechaIncidente,
                            model.FechaLlamadoAtencion,
                            model.GoceSalario,
                            model.Empleado,
                            model.TipoLlamadaAtencion,
                            model.FechaInicial,
                            model.FechaFinal
                        }
                    };

            model.DocumentosRpt = model.DocumentosRpt ?? new List<RptDocumentosViewModel>();



            document.ReportClientDocument.PreferredViewingLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
            document.ReportClientDocument.LocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
            document.ReportClientDocument.ProductLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
            document.SetDataSource(list);

            SetHeader(0);
            document.Refresh();

        }
    }
}