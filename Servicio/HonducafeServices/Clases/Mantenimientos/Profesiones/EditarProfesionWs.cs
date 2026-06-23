using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Profesion
{
    public class EditarProfesionWs:CrearProfesionWs
    {
        public int Pk_IdProfesiones { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoProfesiones { get; set; }
    }
}