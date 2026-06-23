using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.UsuarioBiometrico
{
    public class CrearRegistroPersonaBiometrico
    {
        public int IdPersona { get; set; }
        public int Indice { get; set; }
        public string HuellaDigital { get; set; }
        public int IdBiometrico { get; set; }
    }
}