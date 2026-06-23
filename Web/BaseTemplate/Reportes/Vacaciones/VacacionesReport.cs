using BaseTemplate.Models.Vacaciones;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Vacaciones.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Vacaciones
{
    public class VacacionesReport : BaseReport
    {
        public override void ConfigureDatasource(object parameter)
        {
            var model = parameter as ListarVacacionesPorPersonaViewModel;

            var modelDetalleVacaciones = model.DetalleVacaciones.FirstOrDefault();
            var listMemoramdun = new List<InformacionMemorandumViewModel>
                {
                        new InformacionMemorandumViewModel
                        {
                            NombreEmpleado = model.NombreEmpleado.ToUpper(),
                            Fecha = modelDetalleVacaciones.FechaCreacion,
                            FechaInicio = modelDetalleVacaciones.FechaInicio,
                            Dias = modelDetalleVacaciones.DiasATomar,
                            AniosLaborables = modelDetalleVacaciones.AnioLaboral,
                            FechaRegreso = modelDetalleVacaciones.FechaRegreso
                        }
                };

            document = new RptMemorandumVacaciones();
            document.ReportClientDocument.PreferredViewingLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
            document.ReportClientDocument.LocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;
            document.ReportClientDocument.ProductLocaleID = CrystalDecisions.ReportAppServer.DataDefModel.CeLocale.ceLocaleSpanishHonduras;

            document.SetDataSource(listMemoramdun);
            SetHeader();
            document.Refresh();

        }
    }
}