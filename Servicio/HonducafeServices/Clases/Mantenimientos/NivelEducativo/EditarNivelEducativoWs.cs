using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.NivelEducativo
{
    public class EditarNivelEducativoWs:CrearNivelEducativoWs
    {
        public int Pk_IdNivelEducativo { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoNivelEducativo { get; set; }
    }
}