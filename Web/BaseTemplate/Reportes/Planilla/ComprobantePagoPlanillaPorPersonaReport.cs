using BaseTemplate.Controllers;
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
    public class ComprobantePagoPlanillaPorPersonaReport : BaseReport
    {
        private List<ReportDocument> documents;

        public override void ConfigureDatasource(object parameter)
        {
            this.documents = new List<ReportDocument>();

            var idPlanilla = 0;
            var idDetallePlanilla = 0;
            var algo = parameter.GetType();
            if(parameter.GetType() == typeof(int))
            {
                idPlanilla = (int)parameter;
            }
            else
            {
                var parametros = parameter.GetType();
                idPlanilla = (int)parametros.GetProperty("IdPlanilla").GetValue(parameter, null);
                idDetallePlanilla = (int)parametros.GetProperty("IdDetallePlanilla").GetValue(parameter, null);
            }

            

            
            using (var context = new CoreRecursosHumanosEntities())
            {
                var baseController = new BaseController();
                var planilla = context.Planilla.Find(idPlanilla);
                var ListaReporteStream = new List<MemoryStream>();
                var novanet = baseController.GetConfiguracion("Area_IdAreaNovanet").Split(',').Select(x => Convert.ToInt32(x)).ToList();
                var planillaDetalle = idDetallePlanilla == 0 ? planilla.DetallePlanilla : planilla.DetallePlanilla.Where(x => x.Pk_IdDetallePlanilla == idDetallePlanilla);

                var numeracion = 1;
                var registrosTotales = 1;
                var list = new List<RptComprobantePagoPlanillaModel>();
                var ListaIngresos = new List<RptDetalleIngresoDeduccionModel>();
                var ListaDeducciones = new List<RptDetalleIngresoDeduccionModel>();

                var fbNovanet = novanet.Any(x => x == planilla.IdArea); 
                
                foreach (var detalle in planillaDetalle)
                {
                    
                    var empleado = detalle.Personas;
                    var puesto = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona)?.CargoLaboral;

                    var model = new RptComprobantePagoPlanillaModel
                    {
                        IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                        Encabezado = fbNovanet ? "NOVANET" : "PRESTADITO S.A. de C.V.",
                        Titulo = "COMPROBANTE DE PAGO DE PLANILLA " + planilla.ClasePlanilla.ToUpper() + " No." + planilla.Codigo,
                        Fecha = planilla.FechaInicial.ToString("dd/MM/yyyy") + " - " + planilla.FechaFinal.ToString("dd/MM/yyyy"),
                        CodEmpleado = empleado.CodigoEmpleado ?? 0,
                        NombreEmpleado = empleado.Nombre + " " + empleado.Apellido,
                        Identidad = empleado.NumeroIdentidad,
                        Puesto = puesto?.DescripcionCargoLaboral,
                        Area = puesto?.Departament.name,
                        RecibiConforme = detalle.TotalAPagar,
                    };
                    list.Add(model);
                    //list.Add(model);

                    
                    ListaIngresos.Add(new RptDetalleIngresoDeduccionModel
                    {
                        IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                        Descripcion = detalle.CuentaContableSueldoEmpleado == "2120-01-03" ? "Decimo Cuarto Mes" : detalle.CuentaContableSueldoEmpleado == "2120-01-02" ? "Dicimo Tercer Mes" : "Salario Ordinario",
                        Valor = detalle.Sueldo,
                        Total = detalle.TotalDevengado,
                        DescripcionTotal = "Total Devengado"
                    });
                    if (detalle.CuentaContableSueldoEmpleado == "5120-01-01" || detalle.CuentaContableSueldoEmpleado == "5130-01-01")
                    {
                        ListaIngresos.Add(new RptDetalleIngresoDeduccionModel
                        {
                            IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                            Descripcion = "Salario Extra Ordinario",
                            Valor = detalle.TotalHorasExtra + detalle.TotalAjusteHorasExtra ?? 0,
                            Total = detalle.TotalDevengado,
                            DescripcionTotal = "Total Devengado"
                        });


                        ListaIngresos.AddRange(detalle.IngresosPorDetallePlanilla.Where(x => x.Estado).Select(x => new RptDetalleIngresoDeduccionModel
                        {
                            IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                            Descripcion = x.Ingresos.Descripcion,
                            Valor = x.Monto,
                            Total = detalle.TotalDevengado,
                            DescripcionTotal = "Total Devengado"
                        }).ToList());
                    }
                    else
                    {
                        ListaIngresos.Add(new RptDetalleIngresoDeduccionModel());
                        ListaIngresos.AddRange(new List<RptDetalleIngresoDeduccionModel> { new RptDetalleIngresoDeduccionModel() });
                    }

                    var listaDeducciones = detalle.DeduccionesPorDetallePlanilla.Where(x => x.Estado).Select(x => new RptDetalleIngresoDeduccionModel
                    {
                        IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                        Descripcion = x.Deducciones.Descripcion,
                        Valor = x.Monto,
                        Total = detalle.TotalDeducciones,
                        DescripcionTotal = "Total Deducciones"
                    }).ToList();

                    if (ListaDeducciones == null || listaDeducciones.Any() == false)
                    {
                        ListaDeducciones = new List<RptDetalleIngresoDeduccionModel>();
                        listaDeducciones.Add(new RptDetalleIngresoDeduccionModel { IdDetallePlanilla = detalle.Pk_IdDetallePlanilla });
                    }
                        


                    ListaDeducciones.AddRange(listaDeducciones); 

                    if(numeracion == 2)
                    {
                        //using(var reporte = new RptComprobantePagoPlanillaPorPersona())
                        //{
                        var reporte = new RptComprobantePagoPlanillaPorPersona();
                        reporte.SetDataSource(list);
                        reporte.Subreports[0].SetDataSource(ListaIngresos);
                        reporte.Subreports[1].SetDataSource(ListaDeducciones);
                        document = reporte;
                        SetHeader(2, fbNovanet ? 2 : 1);
                        reporte.Refresh();

                        this.documents.Add(reporte);

                        
                        numeracion = 0;
                        list = new List<RptComprobantePagoPlanillaModel>();
                        ListaIngresos = new List<RptDetalleIngresoDeduccionModel>();
                        ListaDeducciones = new List<RptDetalleIngresoDeduccionModel>();
                        //}
                    }
                    numeracion++;
                    registrosTotales++;

                }

                if((planillaDetalle.Count() %2) != 0)
                {
                    var reporte = new RptComprobantePagoPlanillaPorPersona();
                    reporte.SetDataSource(list);
                    reporte.Subreports[0].SetDataSource(ListaIngresos);
                    reporte.Subreports[1].SetDataSource(ListaDeducciones);
                    document = reporte;
                    SetHeader(2, fbNovanet ? 2 : 1);
                    reporte.Refresh();

                    this.documents.Add(reporte);
                    
                }





            }
        }

        public override Stream GetReportStream(ExportFormatType exportFormat)
        {
            var memoryStreamList = new List<MemoryStream>();

            foreach (var reporte in documents)
            {
                var filetoCopy = new MemoryStream();
                var streamFile = reporte.ExportToStream(exportFormat);
                streamFile.CopyTo(filetoCopy);
                memoryStreamList.Add(filetoCopy);
                reporte.Close();
                reporte.Dispose();
            }

            return UnirReportes(memoryStreamList);
        }

        
        
    }
}