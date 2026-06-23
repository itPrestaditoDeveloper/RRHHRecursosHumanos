using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoPrestamo
{
    [DisplayName("Tipos de Prestamos")]
    public class ListarTipoPrestamoViewModel
    {
        public int Id { get; set; }
        [DisplayName("Descripcion")]
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}