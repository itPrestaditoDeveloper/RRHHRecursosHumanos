using BaseTemplate.DB;
using BaseTemplate.Models.Persona;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Personas.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Personas
{
    public class ConstanciaEmpleoReport : BaseReport
    {
        public override void ConfigureDatasource(object parameters)
        {
            var idPersona = (int)parameters;

            using (var context = new CoreRecursosHumanosEntities())
            {
                var Persona = context.Personas.Find(idPersona);
                var list = new List<ConstanciaDeEmpleoViewModel>();
                var cargoLaboral = Persona.HistoricoPuestoPorPersona.FirstOrDefault(z => z.EstadoHistorialPuestoPorPersona).CargoLaboral;// Persona.CargoLaboral;
                var sueldo = Persona.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona);
                var model = new ConstanciaDeEmpleoViewModel
                {
                    Nombre = Persona.Nombre + " " + Persona.Apellido,
                    Identidad = Persona.NumeroIdentidad,
                    FechaInicioContratacion = Convert.ToDateTime(Persona.FechaContratacion ?? Persona.HistoricoContratoPorPersona.FirstOrDefault(i => i.EstadoHistoricoContratoPorPersona)?.FechaInicio ?? new DateTime()),
                    FechaFinalizacionContrato = Persona.HistoricoContratoPorPersona.FirstOrDefault(i => i.EstadoHistoricoContratoPorPersona)?.FechaFinal ?? DateTime.Now,
                    Labora = (Persona.HistoricoContratoPorPersona.FirstOrDefault(i => i.EstadoHistoricoContratoPorPersona)?.FechaFinal == null ? "labora" : "laboró"),
                    Area = cargoLaboral.DescripcionCargoLaboral + ", en el area de " + cargoLaboral.Departament.name ?? "",
                    Sueldo = sueldo.Monto
                };
                model.DescripcionTiempoLaborado = $"el {model.FechaInicioContratacion.ToLongDateString()} " + (model.Labora == "labora" ? "hasta la actualidad" : $"al ${model.FechaFinalizacionContrato}");
                list.Add(model);

                document = new RptConstanciaDeEmpleo();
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