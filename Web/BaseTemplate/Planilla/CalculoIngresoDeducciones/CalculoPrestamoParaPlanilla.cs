using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Planilla.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class CalculoPrestamoParaPlanilla
    {

        public List<DeduccionPrestamoModel> ObtenerListaCuotasPrestamo(IngresoDeduccionModel model)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var ListaCuotaPrestamos = new List<DeduccionPrestamoModel>();
                var Estado_IdAprobado = ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
                var ListaPrestamos = context.Prestamo.Where(x => x.Estado && x.Fk_IdPersona==model.IdPersona && x.Fk_IdEstadoGeneral == Estado_IdAprobado ).ToList();
                if (!ListaPrestamos.Any()) return ListaCuotaPrestamos;

                foreach(var prestamo in ListaPrestamos)
                {
                    var SaldoPendiente = prestamo.MontoTotalAPagar - prestamo.DetallePrestamo.Where(x => x.Estado).ToList().Sum(x => x.Monto??0);
                    var Monto = (prestamo.MontoDeCuota <= SaldoPendiente ? prestamo.MontoDeCuota : SaldoPendiente);// / model.ValorRecurrencia;
                    ListaCuotaPrestamos.Add(new DeduccionPrestamoModel {
                        IdPrestamo = prestamo.Pk_IdPrestamo,
                        Monto = Monto
                    });
                }
                return ListaCuotaPrestamos;
            }
        }

        public decimal CalcularCuotaTotalPrestamo(IngresoDeduccionModel model)
        {
            var ListaCuotaPrestammo = ObtenerListaCuotasPrestamo(model);
            return ListaCuotaPrestammo.Sum(x => x.Monto);
        }




    }
}