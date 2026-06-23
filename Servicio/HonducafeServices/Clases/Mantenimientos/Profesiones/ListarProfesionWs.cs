using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Profesion
{
    public class ListarProfesionWs
    {
        public int Pk_IdProfesiones { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoProfesiones { get; set; }
        public int IdNivelEducativo { get; set; }
        public string NivelEducativo { get; set; }
    }
}