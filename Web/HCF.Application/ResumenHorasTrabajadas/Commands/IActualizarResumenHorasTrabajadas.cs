using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HCF.Application.DB;

namespace HCF.Application.ResumenHorasTrabajadas.Commands
{
   public interface IActualizarResumenHorasTrabajadas
    {
        bool Ejecutar(string username);

        DB.ResumenHorasTrabajadas ObtenerRegistroDiario(int idEmpleado, DateTime fechaRegistro, int IdTipoRegistroGeneral);

        int ObtenerTipoRegistroDiario(int IdEmpleado, DateTime FechaHoraIngreso, int IdTipoRegistroGeneral);

       

    }
}
