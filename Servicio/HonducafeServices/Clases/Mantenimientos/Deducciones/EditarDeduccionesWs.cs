using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Deducciones
{
    public class EditarDeduccionesWs
    {
        public int IdDeduccion { get; set; }
        public string Descripcion { get; set; }
        public string CreadoPor { get; set; }
        public string Leyenda { get; set; }
        public bool EsAcumulativo { get; set; }
        public List<EditarDetalleDeduccionWs> DetalleDeduccion { get; set; }
    }
}