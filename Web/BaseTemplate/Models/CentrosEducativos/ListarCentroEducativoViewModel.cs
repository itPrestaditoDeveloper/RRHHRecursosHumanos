using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.CentrosEducativos
{
    [DisplayName("Lista Centro Educativo")]
    public class ListarCentroEducativoViewModel
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string NivelEducativo { get; set; }

        public string Telefono { get; set; }

        public string Direccion { get; set; }

        public StatusSupport Estado { get; set; }

    }
}