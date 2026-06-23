using BaseTemplate.Reportes.Personas.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Personas
{
    public class PersonasReport : BasePersonasReport
    {
        public override void ConfigureDatasource(object parameters)
        {
            this.document = new RptPersonas();
            base.ConfigureDatasource(parameters);
        }
    }
}