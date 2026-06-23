using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Personas
{
    public class RptPersonaModel
    {
        public string TituloReporte { get; set; }
        public string FiltrosAplicados { get; set; }


        public int CodigoEmpleado { get; set; }
        public string TipoPersona { get; set; }
        public string Nombre { get; set; }
        public string NroIdentidad { get; set; }
        public string Puesto { get; set; }
        public string Area { get; set; }
        public string Departamento { get; set; }

        public string Profesion { get; set; }
        public string Direccion { get; set; }

        public string Genero { get; set; }
        public string EstadoCivil { get; set; }
        public decimal SueldoBase { get; set; }
        public string Estado { get; set; }

        public bool ConHijos { get; set; }
        public DateTime FechaContratacionInicial { get; set; }
        public DateTime FechaContratacionFinal { get; set; }
        public bool ConContratoFinalizado { get; set; }
        public bool EsContratoPermanente { get; set; }

    }
}