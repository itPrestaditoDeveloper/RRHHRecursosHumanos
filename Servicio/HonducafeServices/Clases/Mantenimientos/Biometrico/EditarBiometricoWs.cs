using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Biometrico
{
    public class EditarBiometricoWs:CrearBiometricoWs
    {
       
        public int Pk_IdBiometrico { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoBiometrico { get; set; }
    }
}