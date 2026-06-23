using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Basculas.Vehiculos
{
    public class CreateVehiculosWs
    {
        public int IdVehiculo { get; set; }
        public string TipoVehiculo { get; set; }
        public int IdTransportista { get; set; }
        public string PlacaVehiculo { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoVehiculo { get; set; }
    }
}