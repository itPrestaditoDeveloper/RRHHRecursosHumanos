using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Personas.Command.CrearPersona
{
    public interface ICrearPersonaCommand
    {
        void Ejecutar(CrearPersonaModel model);
    }
}
