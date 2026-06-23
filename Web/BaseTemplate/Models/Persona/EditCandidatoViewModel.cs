using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class EditCandidatoViewModel : CrearCandidatoViewModel
    {
        public int IdPersona { get; set; }
        public string UrlImagen { get; set; }

    }
}