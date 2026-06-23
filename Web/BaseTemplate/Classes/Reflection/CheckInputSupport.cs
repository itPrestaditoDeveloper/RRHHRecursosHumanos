using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class CheckInputSupport
    {
        public decimal Valor { get; set; }
        public bool Checked { get; set; }
        public string Descripcion { get; set; }

        public CheckInputSupport() { }

        public CheckInputSupport(bool check, decimal valor)
        {
            Valor = valor;
            Checked = check;
        }

        public CheckInputSupport(decimal valor)
        {
            Valor = valor;
            Checked = true;
        }

    }
}