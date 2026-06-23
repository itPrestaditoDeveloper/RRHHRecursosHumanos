using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class EstadoBoolean
    {
        public bool Estado { get; set; }

        public EstadoBoolean(bool estado)
        {
            Estado = estado;
        }

        public EstadoBoolean()
        {
            Estado = false;
        }
    }
}