using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Configuracion.Queries
{
   public interface IServicioConfiguracion
    {
        T GetConfiguration<T>(string key);
    
    }
}
