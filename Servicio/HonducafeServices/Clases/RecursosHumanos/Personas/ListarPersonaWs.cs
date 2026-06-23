using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class ListarPersonaWs
    {
        public int IdPersona { get; set; }
        public string Nombre { get; set; }
        public string NroIdentidad { get; set; }
        public string TelefonoMovil { get; set; }
        public string TelefonoFijo { get; set; }
        public string Genero { get; set; }
        public string EstadoCivil { get; set; }
        public string Puesto { get; set; }
        public string Direccion { get; set; }
        public decimal SueldoBase { get; set; }
        public string NroCuenta { get; set; }
        public bool Estado { get; set; }
        public bool EstadoContratado { get; set; }
        public string TipoPersona { get; set; }
        public string Profesiones { get; set; }
        public string HistorialEmpresas { get; set; }
        public int CodigoEmpleado { get; set; }

        public string UrlImagen { get; set; }
    }
}