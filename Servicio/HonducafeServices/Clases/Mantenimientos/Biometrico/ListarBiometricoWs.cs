using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Biometrico
{
    public class ListarBiometricoWs
    {
        public string CodigoBiometrico { get; set; }
        public int Pk_IdBiometrico { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoBiometrico { get; set; }
        public string Ip { get; set; }
        public string MacAddres { get; set; }
        public int NumeroPuerto { get; set; }
    }
}