using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class MaskedImputSupport
    {
        public string Mascara { get; set; }
        public string  Valor { get; set; }
        
        public MaskedImputSupport(string valor,string mascara)
        {
            Mascara = mascara;
            Valor = valor;
        }

        public MaskedImputSupport()
        {

        }
    }
}