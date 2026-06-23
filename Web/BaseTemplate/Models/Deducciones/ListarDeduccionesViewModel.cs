using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Deducciones
{
    [DisplayName("Deducciones")]
    public class ListarDeduccionesViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public bool EsAcumulativo { get; set; }
        public bool Estado { get; set; }
        public string TipoCalculo { get; set; }
        public bool AfectaPlanilla { get; set; }
        public bool AsignacionAutomatica { get; set; }
    }
}