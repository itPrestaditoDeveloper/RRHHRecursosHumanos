using BaseTemplate.Models.Incapacidad;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Incapacidades.Reports;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Incapacidades
{
    public class IncapacidadesReport : BaseReport
    {
        public override void ConfigureDatasource(object parameters) {
            var list = parameters as List<ListarIncapacidadesViewModel>;
            var listaResumen = new List<ResumenDeIncapacidadesViewModel>();

            foreach (var item in list)
            {
                listaResumen.AddRange(GetResumenDias(item));
            }

            listaResumen = listaResumen.GroupBy(x => new { x.Anio, x.IdMes, x.Empleado }).Select(i => new ResumenDeIncapacidadesViewModel { Anio = i.Key.Anio, IdMes = i.Key.IdMes, Mes = i.FirstOrDefault().Mes, Empleado = i.Key.Empleado, Dias = i.Sum(o => o.Dias) }).ToList();
            Stream report = null;

            document = new RptReporteGeneralIncapacidades();
            document.SetDataSource(list);
            document.Subreports[1].SetDataSource(listaResumen);
            var test = document.Subreports[0];
         
            this.SetHeader(0);
            document.Refresh();
        }

        private IEnumerable<ResumenDeIncapacidadesViewModel> GetResumenDias(ListarIncapacidadesViewModel model)
        {
            DateTimeFormatInfo dtinfo = new CultureInfo("es-ES", false).DateTimeFormat;
            if (model.FechaInicio.Month == model.FechaFinal.Month)
            {
                yield return new ResumenDeIncapacidadesViewModel { Empleado = model.NombreEmpleado, Anio = model.FechaInicio.Year, Dias = (model.FechaFinal - model.FechaInicio).Days + 1, Mes = dtinfo.GetMonthName(model.FechaInicio.Month).ToUpper(), IdMes = model.FechaInicio.Month };
            }
            else
            {
                while (model.FechaInicio <= model.FechaFinal)
                {
                    if (model.FechaInicio.Month == model.FechaFinal.Month)
                    {
                        yield return new ResumenDeIncapacidadesViewModel { Empleado = model.NombreEmpleado, Anio = model.FechaInicio.Year, Dias = (model.FechaFinal - model.FechaInicio).Days + 1, Mes = dtinfo.GetMonthName(model.FechaInicio.Month).ToUpper(), IdMes = model.FechaInicio.Month };
                    }
                    else
                    {
                        yield return new ResumenDeIncapacidadesViewModel { Empleado = model.NombreEmpleado, Anio = model.FechaInicio.Year, Mes = dtinfo.GetMonthName(model.FechaInicio.Month).ToUpper(), Dias = (new DateTime(((model.FechaInicio.Month + 1) == 13 ? model.FechaInicio.Year + 1 : model.FechaInicio.Year), ((model.FechaInicio.Month + 1) == 13 ? 1 : model.FechaInicio.Month + 1), 1).AddDays(-1) - model.FechaInicio).Days + 1, IdMes = model.FechaInicio.Month };
                    }

                    model.FechaInicio = new DateTime(((model.FechaInicio.Month + 1) == 13 ? model.FechaInicio.Year + 1 : model.FechaInicio.Year), ((model.FechaInicio.Month + 1) == 13 ? 1 : model.FechaInicio.Month + 1), 1);
                }


            }
        }
    }
}