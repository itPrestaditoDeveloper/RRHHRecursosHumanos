using BaseTemplate.DB;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Planilla.Reports;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Planilla
{
    public class ComprobantePagoPlanillaSemanalReport : BaseReport
    {
        private List<ReportDocument> documents;

        public override void ConfigureDatasource(object parameter)
        {
            this.documents = new List<ReportDocument>();

            var idPlanilla = (int)parameter;
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(idPlanilla);
                var ListaReporteStream = new List<MemoryStream>();


                foreach (var detalle in planilla.DetallePlanilla)
                {
                    var list = new List<RptComprobantePagoPlanillaModel>();
                    var empleado = detalle.Personas;
                    var puesto = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona)?.CargoLaboral;

                    var model = new RptComprobantePagoPlanillaModel
                    {
                        Encabezado = "PRESTADITO S.A. de C.V.",
                        Titulo = "COMPROBANTE DE PAGO DE PLANILLA " + planilla.TipoPlanilla.Descripcion.ToUpper() + " No." + planilla.Codigo,
                        Fecha = planilla.FechaInicial.ToString("dd/MM/yyyy") + " - " + planilla.FechaFinal.ToString("dd/MM/yyyy"),
                        CodEmpleado = empleado.CodigoEmpleado ?? 0,
                        NombreEmpleado = empleado.Nombre + " " + empleado.Apellido,
                        Identidad = empleado.NumeroIdentidad,
                        Puesto = puesto?.DescripcionCargoLaboral,
                        Area = puesto?.Departament.Area.name,
                        RecibiConforme = detalle.TotalAPagar,
                    };
                    list.Add(model);
                    list.Add(model);

                    var ListaIngresos = new List<RptDetalleIngresoDeduccionModel>();
                    ListaIngresos.Add(new RptDetalleIngresoDeduccionModel
                    {
                        Descripcion = "Salario Ordinario",
                        Valor = detalle.Sueldo,
                        Total = detalle.TotalDevengado,
                        DescripcionTotal = "Total Devengado"
                    });
                    ListaIngresos.Add(new RptDetalleIngresoDeduccionModel
                    {
                        Descripcion = "Salario Extra Ordinario",
                        Valor = detalle.TotalHorasExtra + detalle.TotalAjusteHorasExtra ?? 0,
                        Total = detalle.TotalDevengado,
                        DescripcionTotal = "Total Devengado"
                    });
                    ListaIngresos.AddRange(detalle.IngresosPorDetallePlanilla.Where(x => x.Estado).Select(x => new RptDetalleIngresoDeduccionModel
                    {
                        Descripcion = x.Ingresos.Descripcion,
                        Valor = x.Monto,
                        Total = detalle.TotalDevengado,
                        DescripcionTotal = "Total Devengado"
                    }).ToList());

                    var ListaDeducciones = new List<RptDetalleIngresoDeduccionModel>();
                    ListaDeducciones.AddRange(detalle.DeduccionesPorDetallePlanilla.Where(x => x.Estado).Select(x => new RptDetalleIngresoDeduccionModel
                    {
                        Descripcion = x.Deducciones.Descripcion,
                        Valor = x.Monto,
                        Total = detalle.TotalDeducciones,
                        DescripcionTotal = "Total Deducciones"
                    }).ToList());


                    var reporte = new RptComprobantePagoPlanillaSemanal();
                        reporte.SetDataSource(list);
                        reporte.Subreports[0].SetDataSource(ListaIngresos);
                        reporte.Subreports[1].SetDataSource(ListaDeducciones);
                    document = reporte;
                    SetHeader(2);
                        reporte.Refresh();

                    this.documents.Add(reporte);


                }



            }
        }

        public override Stream GetReportStream(ExportFormatType exportFormat)
        {
            var memoryStreamList = new List<MemoryStream>();

            foreach(var reporte in documents)
            {
                var filetoCopy = new MemoryStream();
                var streamFile = reporte.ExportToStream(exportFormat);
                streamFile.CopyTo(filetoCopy);
                memoryStreamList.Add(filetoCopy);
            }

            return UnirReportes(memoryStreamList);
        }
    }
}