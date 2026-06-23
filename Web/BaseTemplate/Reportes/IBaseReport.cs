using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseTemplate.Reportes
{
    public interface IBaseReport : IDisposable
    {
        Stream GetReportStream(ExportFormatType format);
        void ConfigureDatasource(object parameters);
        void SetHeader(int index = 0, int idEmpresa = 1);
    }
}
