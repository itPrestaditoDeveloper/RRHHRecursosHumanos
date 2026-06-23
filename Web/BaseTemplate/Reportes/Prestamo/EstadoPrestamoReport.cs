using BaseTemplate.DB;
using BaseTemplate.Models.Prestamo;
using BaseTemplate.Reportes.Base;
using BaseTemplate.Reportes.Prestamo.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Prestamo
{
    public class EstadoPrestamoReport : BaseReport
    {
        public override void ConfigureDatasource(object parameter)
        {
            var id = (int)parameter;

            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Prestamo.FirstOrDefault(i => i.Pk_IdPrestamo == id).DetallePrestamo.Where(i => i.Estado).ToList();

                var list = modelDb.Select(x => new RptEstadoPrestamoViewModel
                {
                    CodigoEmpleado = Convert.ToInt32(x.Prestamo.Personas.CodigoEmpleado),
                    Empleado = x.Prestamo.Personas.Nombre + " " + x.Prestamo.Personas.Apellido,
                    FechaPrestamo = Convert.ToDateTime(x.Prestamo.FechaAprobacion),
                    Interes = x.Prestamo.Interes,
                    TotalMonto = x.Prestamo.MontoSolicitado,
                    TotalPagar = x.Prestamo.MontoTotalAPagar,
                    NumeroCuota = Convert.ToInt32(x.NumeroDeCuota),
                    MontoCuota = x.Monto??0,
                    FechaPago = x.FechaCreacion.GetValueOrDefault(),
                    TipoCuota = x.TipoCuota.Descripcion,
                    Observaciones = x.Observaciones
                });

                document = new RptEstadoPrestamo();
                document.SetDataSource(list);
                SetHeader();
                document.Refresh();
            }
        }
    }
}