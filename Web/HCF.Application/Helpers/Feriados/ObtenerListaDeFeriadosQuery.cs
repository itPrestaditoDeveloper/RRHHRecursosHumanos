using HCF.Application.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Helpers.Feriados
{
   public class ObtenerListaDeFeriadosQuery : IObtenerListaDeFeriadosQuery
    {
        public List<ListarFeriadosViewModel> Ejecutar()
        {
            using (var contexto = new HCFEntitiesApplication())
            {
                var listaferiados = contexto.Feriado.Where(x => x.Estado).Select(x => new ListarFeriadosViewModel
                {
                    Fecha = x.Fecha,
                    EsRecurrente = x.EsRecurrente,
                    Id = x.Pk_IdFeriado,
                    Descripcion = x.Descripcion,
                    EsTodoElDia = x.EsTodoElDia,
                    HoraFinal = x.HoraFinal,
                    HoraInicio = x.HoraInicio,
                }).ToList();
                var hoy = DateTime.Now.Date;
                var feriadosSiguientes = listaferiados.Where(x => x.Fecha.Date <= hoy && x.EsRecurrente).Select(x => new ListarFeriadosViewModel { Id = x.Id, Descripcion = x.Descripcion + " " + (x.Fecha.Year + ((hoy.Year - x.Fecha.Year) == 0 ? 1 : hoy.Year - x.Fecha.Year)), EsRecurrente = x.EsRecurrente, Estado = x.Estado, EsTodoElDia = x.EsTodoElDia, Fecha = x.Fecha.AddYears(((hoy.Year - x.Fecha.Year) == 0 ? 1 : hoy.Year - x.Fecha.Year)), HoraFinal = x.HoraFinal, HoraInicio = x.HoraInicio }).ToList();
                listaferiados.AddRange(feriadosSiguientes);
                return listaferiados;
            }
        }
    }
}
