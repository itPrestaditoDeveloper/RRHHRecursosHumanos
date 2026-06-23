using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.NivelDeGravedad
{
    [DisplayName("Niveles de Falta")]
    public class ListarNivelDeGravedadViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public bool Suspencion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}