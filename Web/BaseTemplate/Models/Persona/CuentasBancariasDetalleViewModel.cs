using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class CuentasBancariasDetalleViewModel
    {
        public int IdCuentaBancaria { get; set; }
        public int IdBanco { get; set; }
        public string NumeroCuenta { get; set; }
        public string Observacion { get; set; }
        public bool EstadoCuentaBancaria { get; set; }
        public bool? EstadoCuentaBancariaDb { get; set; }
    }
}