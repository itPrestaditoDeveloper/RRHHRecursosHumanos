using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Helpers.Feriados
{
    public class ListarFeriadosViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public bool EsRecurrente { get; set; }
        public DateTime Fecha { get; set; }
        public bool EsTodoElDia { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFinal { get; set; }
        public bool Estado { get; set; }
    }
}
