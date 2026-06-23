using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoInstitucionMedica
{
    [DisplayName("Tipos Instituciones Medicas")]
    public class ListarTipoInstitucionMedicaViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}