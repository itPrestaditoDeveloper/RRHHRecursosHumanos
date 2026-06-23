using BaseTemplate.DB;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Prestamo.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Prestamo
{
    public class SolicitudPrestamoFormaDosReport : BaseReport
    {
        public override void ConfigureDatasource(object parameter)
        {
            var id = (int)parameter;

            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestamo = context.Prestamo.Find(id);
                var list = new List<RptSolicitudPrestamoModel>();
                var model = new RptSolicitudPrestamoModel
                {
                    NombreEmpleado = prestamo.Personas.Nombre + " " + prestamo.Personas.Apellido,
                    CodEmpleado = prestamo.Personas.CodigoEmpleado ?? 0,
                    NumeroIdentidad = prestamo.Personas.NumeroIdentidad,
                    FechaSolicitud = DateTime.Now,
                    PuestoEmpleado = prestamo.Personas.CargoLaboral.DescripcionCargoLaboral,
                    MontoPrestamo = prestamo.MontoTotalAPagar,
                    SalarioDevengado = prestamo.Personas.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Monto,
                    MotivoPrestamo = prestamo.Razon
                };
                list.Add(model);

                document = new RptSolicitudPrestamoFormaDos();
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