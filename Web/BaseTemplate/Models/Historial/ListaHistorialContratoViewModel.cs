using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historial
{
    public class ListaHistorialContratoViewModel
    {
        public System.DateTime FechaInicio { get; set; }
        public string Descripcion { get; set; }
        public int Fk_IdTipoContrato { get; set; }
    }
}