using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Deducciones
{
    public class ListarDeduccionesWs
    {
        public string Pk_IdDeducciones { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public bool EstadoDeduccion { get; set; }
        public bool Acumulativo { get; set; }
    }
}