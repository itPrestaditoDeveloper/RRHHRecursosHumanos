using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historicos
{
    public class HistoricoEmpleoPorPersonaViewModel
    {
        public int Fk_IdPersonas { get; set; }
        public string Cargo { get; set; }
        public string TipoEmpresa { get; set; }
        public string MotivoRetiro { get; set; }
        public string NombreEmpresa { get; set; }
        public string DireccionEmpresa { get; set; }
        public string NombreJefe { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaEgreso { get; set; }
        public string DescripcionActividades { get; set; }
        public string Telefono { get; set; }
        public bool Estado { get; set; }
    }
}