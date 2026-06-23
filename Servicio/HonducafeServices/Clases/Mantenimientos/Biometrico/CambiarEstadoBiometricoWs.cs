using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Biometrico
{
    public class CambiarEstadoBiometricoWs
    {
        public string CodigoBiometrico { get; set; }
        public bool Cambiado { get; set; }
        public string Mensaje { get; set; }
        public string Titulo { get; set; }
    }
}