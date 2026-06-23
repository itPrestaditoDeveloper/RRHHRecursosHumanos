using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Personas
{
    public class RptAntecedentesLaboralesModel
    {
        public string NombreEmpresa { get; set; }
        public string TipoEmpresa { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaEgreso { get; set; }
        public string Puesto { get; set; }
    }
}