using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Idiomas
{
    public class EditarIdiomaWs:CrearIdiomaWs
    {
        public int Pk_IdIdiomas { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoIdiomas { get; set; }
    }
}