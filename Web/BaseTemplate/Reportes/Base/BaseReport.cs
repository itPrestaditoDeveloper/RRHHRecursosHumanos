using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using BaseTemplate.Common;
using BaseTemplate.Helpers;
using BaseTemplate.Reportes.Common.Models;

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using iTextSharp.text.pdf;

namespace BaseTemplate.Reportes.Base
{
    public class BaseReport : IBaseReport
    {
        public ReportDocument document;

        public void Dispose()
        {
            //document?.Dispose();
        }

        public virtual Stream GetReportStream(ExportFormatType format)
        {
            if (document == null) return default(Stream);
            return document.ExportToStream(format);
        }

        public virtual void ConfigureDatasource(object parameter)
        {

        }

        public virtual void SetHeader(int index = 0, int idEmpresa = 1)
        {
            
            var bytes = File.ReadAllBytes(HttpContext.Current.Server.MapPath("~/img/LOGOREPORTE.png"));

            if (idEmpresa == 2)
            {
                bytes = File.ReadAllBytes(HttpContext.Current.Server.MapPath("~/img/NOVANETLOGO.png"));
            }

            var headerModel = new HeaderReportModel()
            {
                CompanyImg = bytes
            };

            document.Subreports[index].SetDataSource(new object[] { headerModel });
        }

        protected int GetConfiguracionId(string llave)
        {
           
            return ConfiguracionesManager.GetConfiguracionId(llave);
           
        }

        protected string Capitalize(string cadena)
        {
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            return textInfo.ToTitleCase(cadena);
        }

        protected MemoryStream UnirReportes(List<MemoryStream> ListaReporteStream)
        {

            byte[] bytes;
            using (MemoryStream finalStream = new MemoryStream())
            {
                var copy = new PdfCopyFields(finalStream);

                foreach (MemoryStream ms in ListaReporteStream)
                {
                    ms.Position = 0;
                    copy.AddDocument(new PdfReader(ms));
                    ms.Dispose();
                }
                copy.Close();

                bytes = finalStream.ToArray();
            }
            return new MemoryStream(bytes);
        }
    }
}