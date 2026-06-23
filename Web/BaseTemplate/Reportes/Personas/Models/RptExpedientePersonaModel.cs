using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Personas
{
    public class RptExpedientePersonaModel
    {
        //Datos Generales
        public byte[] Foto { get; set; }
        public string NombreEmpleado { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Nacionalidad { get; set; }
        public string EstadoCivil { get; set; }
        public string NumeroIdentidad { get; set; }
        public string Genero { get; set; }
        public int Edad { get; set; }
        public bool PoseeVehiculo { get; set; }

        //Datos Laborales
        public bool Estado { get; set; }
        public bool EstadoContratado { get; set; }
        public int CodigoEmpleado { get; set; }
        public string Puesto { get; set; }
        public string Area { get; set; }
        public string Departamento { get; set; }
        public string Compania { get; set; }
        public string TipoPlanilla { get; set; }
        public string TipoContrato { get; set; }
        public DateTime FechaContratacionInicial { get; set; }
        public DateTime FechaContratacionFinal { get; set; }
        public decimal SueldoBase { get; set; }

        public bool EsEmpleadoContratado { get; set; }

        //Informacion Adicional
      

       

        public string ContactoEmergencia { get; set; }
        public string CEParentesco { get; set; }
        public string CETelefono { get; set; }





        //




    }
}