using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Common
{
    public class UserConfigurationManager
    {
        public bool ConAccesoContratoEspecial = HttpContext.Current.User.IsInRole("rrhh_AccesoEmpleadosContratoEspecial");
    }
}