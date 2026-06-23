using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class DetallePersonaWs
    {
        public int IdPersona { get; set; }
        public string Identidad { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string UrlImagen { get; set; }
        public string Genero { get; set; }
        public string EstadoCivil { get; set; }
        public string TelefonoMovil { get; set; }
        public string Puesto { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string TelefonoFijo { get; set; }
        public string Nacionalidad { get; set; }
        public bool PoseeVehiculo { get; set; }  
        public int CodigoEmpleado { get; set; }

        public string CorreoElectronicoLaboral { get; set; }
        public string CorreoElectronicoPersonal { get; set; }


    }
}