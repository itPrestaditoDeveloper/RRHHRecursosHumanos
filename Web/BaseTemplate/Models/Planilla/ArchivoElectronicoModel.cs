using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class ArchivoElectronicoModel
    {
        public string TipoRegistro { get; set; }//1
        public string NumeroPlan { get; set; }//4
        public string NumeroEnvio { get; set; }//5
        public string NumeroReferencia { get; set; }//20
        public string NumeroRegistro { get; set; }//5
        public string Anio { get; set; }//4
        public string Mes { get; set; }//2
        public string Dia { get; set; }//2

        public string Monto { get; set; }//13
        public string TotalRegistro { get; set; }//5
        public string Concepto { get; set; }//30
        public string CodigoError { get; set; }//1

        public string NombreBeneficiario { get; set; }//30
        public string NumeroCuenta { get; set; }//9


    }
}