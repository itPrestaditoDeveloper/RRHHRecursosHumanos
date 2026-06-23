using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography.X509Certificates;
using BaseTemplate.Classes.Reflection;
using System.ComponentModel;

namespace BaseTemplate.Models.TipoGenero
{
    [DisplayName("Tipo de genero")]
    public class ListarTipoGeneroViewModel
    {
        public int Id { get; set; }
        [DisplayName("Descripcion")]
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}