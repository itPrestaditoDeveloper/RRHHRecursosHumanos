using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.AumentoSalarial
{
    public class ListaAumentoSalarialViewModel : CrearAumentoSalarialViewModel
    {
        public int CodEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public bool Estado { get; set; }
        public string EstadoSolicitud { get; set; }

    }
}