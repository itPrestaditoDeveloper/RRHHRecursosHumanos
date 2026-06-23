using BaseTemplate.Common;
using BaseTemplate.Planilla.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoPrestamo
    {
        public static decimal CalcularSaldoPendienteDePrestamo(int idEmpleado)
        {
            using(var context = new DB.CoreRecursosHumanosEntities())
            {
                var ListaCuotaPrestamos = new List<DeduccionPrestamoModel>();
                var Estado_IdAprobado = ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
                var TipoPrestamo_IdPrestamoPersonal = ConfiguracionesManager.GetConfiguracionId("TipoPrestamo_IdPrestamoPersonal");
                var ListaPrestamos = context.Prestamo.Where(x => x.Estado && x.Fk_IdTipoPrestamo== TipoPrestamo_IdPrestamoPersonal && x.Fk_IdPersona == idEmpleado && x.Fk_IdEstadoGeneral == Estado_IdAprobado).ToList();
                if (!ListaPrestamos.Any()) return 0m;

                foreach (var prestamo in ListaPrestamos)
                {
                    var SaldoPendiente = prestamo.MontoTotalAPagar - prestamo.DetallePrestamo.Where(x => x.Estado).ToList().Sum(x => x.Monto??0);
                    ListaCuotaPrestamos.Add(new DeduccionPrestamoModel
                    {
                        IdPrestamo = prestamo.Pk_IdPrestamo,
                        Monto = SaldoPendiente
                    });
                }

                return ListaCuotaPrestamos.Sum(x => x.Monto);
            }

        }
    }
}