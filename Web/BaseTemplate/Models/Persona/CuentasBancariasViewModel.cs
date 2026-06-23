using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class CuentasBancariasViewModel
    {
        public int IdPersona { get; set; }
        public string Persona { get; set; }
        public int CodigoEmpleado { get; set; }
        public List<CuentasBancariasDetalleViewModel> CuentasBancarias { get; set; }
    }
}