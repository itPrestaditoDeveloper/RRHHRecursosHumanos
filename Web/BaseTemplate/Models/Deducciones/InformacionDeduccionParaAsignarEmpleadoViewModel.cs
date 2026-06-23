using BaseTemplate.Models.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Deducciones
{
    public class InformacionDeduccionParaAsignarEmpleadoViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public List<ListarPersonaViewModel> Personas { get; set; }
    }
}