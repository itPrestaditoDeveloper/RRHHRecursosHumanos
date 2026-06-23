using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class InfoEmpleadoPrestacionesViewModel : CalculosPrestacionesViewModel
    {

        /////////////////////EMPLEADO

        public int IdEmpleado { get; set; }
        public int IdContrato { get; set; }
        [DisplayName("Nombre Empleado")]
        public string NombreEmpleado { get; set; }

        [DisplayName("Codigo Empleado")]
        public int CodigoEmpleado { get; set; }

        [DisplayName("No. Identidad")]
        public string NumIdentidad { get; set; }

        [DisplayName("Genero")]
        public string Genero { get; set; }

        [DisplayName("Es Genero Femenino")]
        public bool EsGeneroFemenino { get; set; }

        [DisplayName("Puesto")]
        public string Puesto { get; set; }

        [DisplayName("Area")]
        public string Area { get; set; }

        [DisplayName("Tipo de Planilla")]
        public string TipoPlanilla { get; set; }

        [DisplayName("Tipo de Contrato")]
        public string TipoContrato { get; set; }

        [DisplayName("Tipo de Retiro")]
        public int IdTipoRenuncia { get; set; }

        [DisplayName("Tipo de Retiro")]
        public string TipoRenuncia { get; set; }

        [DisplayName("Fecha Contratacion")]
        public DateTime FechaIngreso { get; set; }

        [DisplayName("Fecha de Retiro")]
        public DateTime FechaSalida { get; set; }

        [DisplayName("Fecha de Anuncio Retiro")]
        public DateTime FechaAnuncio { get; set; }

        [DisplayName("Años Laborados")]
        public int AniosLaborados { get; set; }

        [DisplayName("Meses Laborados")]
        public int MesesLaborados { get; set; }

        [DisplayName("Dias Laborados")]
        public int DiasLaborados { get; set; }

        [DisplayName("Sueldo Base")]
        public decimal SueldoBase { get; set; }

        [DisplayName("Sueldo Base Diario")]
        public decimal SueldoDiario { get; set; }

        [DisplayName("Sueldo Promedio")]
        public decimal SueldoPromedio { get; set; }

        [DisplayName("Sueldo Promedio Diario")]
        public decimal SueldoPromedioDiario { get; set; }

        [DisplayName("Sueldo Prom. Extra")]
        public decimal SueldoPromedioExtra { get; set; }

        [DisplayName("Sueldo Prom. Extra Diario")]
        public decimal SueldoPromedioExtraDiario { get; set; }

        [DisplayName("Sueldo Prom. Ministerio")]
        public decimal SueldoPromedioMinisterio { get; set; }

        [DisplayName("Sueldo Prom Min. Diario   ")]
        public decimal SueldoPromedioMinisterioDiario { get; set; }



    }
}