using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.ResumenHorasTrabajadas.Models
{
   public class ListaRegistroDBPorUsuarioModel
    {
        public int IdEmpleado { get; set; }
        public int CodigoEmpleado { get; set; }
        public int TipoRegistro { get; set; }
        public DateTime FechaHoraRegistro { get; set; }
    }
}
