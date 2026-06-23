using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class CheckValueSupport
    {
        public decimal Valor { get; set; }
        public bool Checked { get; set; }
        public string Observacion { get; set; }

        public CheckValueSupport(){}

        public CheckValueSupport(bool check, decimal valor )
        {
            Valor = valor;
            Checked = check;
        }

        public CheckValueSupport(decimal valor)
        {
            Valor = valor;
            Checked = true;
        }



    }
}