using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Notificacion.Command.CrearNotificacion
{
   public interface ICrearNotificacionCommand
    {
        bool Ejecutar(List<CrearNotificacionModel> lista);
    }
}
