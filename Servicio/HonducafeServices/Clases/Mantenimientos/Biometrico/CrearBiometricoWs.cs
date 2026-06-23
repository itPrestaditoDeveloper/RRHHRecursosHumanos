using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Biometrico
{
    public class CrearBiometricoWs
    {
        public string CodigoBiometrico { get; set; }
        public string Descripcion { get; set; }
        public string Usuario { get; set; }
        public string Ip { get; set; }
        public string MacAddres { get; set; }
        public int NumeroPuerto { get; set; }
    }
}