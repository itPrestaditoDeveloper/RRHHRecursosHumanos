using BaseTemplate.DB;
using BaseTemplate.Models.AumentoSalarial;

using BaseTemplate.Models.IncrementoSalarial;
using BaseTemplate.Reportes.IncrementoSalarial;
using BaseTemplate.Reportes.IncrementoSalarial.Reports;
using CrystalDecisions.Shared;
using Humanizer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoAumentoSalarial")]
    public class AumentoSalarialController : BaseController
    {
        // GET: AumentoSalarial
        public ActionResult Index()
        {
            ViewBag.IdEstadoPendiente = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralPendiente");
            ViewBag.IdEstadoAprobado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
            ViewBag.IdEstadoCancelado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCancelado");
            return View();
        }
        public JsonResult CargarListaAumentoSalarial()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var list = context.AumentoSalarialPorPersona.Where(x => x.Personas.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListaAumentoSalarialViewModel>).ToList();
                return Json(list, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult CrearAumentoSalarial()
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
         
            return View(new CrearAumentoSalarialViewModel { FechaSolicitud = DateTime.Now, FechaAplicable = DateTime.Now });
        }

        [HttpPost]
        public ActionResult CrearAumentoSalarial(CrearAumentoSalarialViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new AumentoSalarialPorPersona
                    {
                        Fk_IdEstado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralPendiente"),
                        Fk_IdEmpleado = model.Fk_IdEmpleado,
                        FechaSolicitud = model.FechaSolicitud,
                        FechaAplicable = model.FechaAplicable,
                        Observacion = model.Observacion,
                        MontoAumento = model.MontoAumento,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        Estado = true,
                    };

                    if (model.DocumentoAumento != null)
                    {
                        var streamFile = model.DocumentoAumento.InputStream;
                        var memoryStream = new MemoryStream();
                        streamFile.CopyTo(memoryStream);
                        modeldb.DocumentoAumento = memoryStream.ToArray();
                        modeldb.NombreDocumento = model.DocumentoAumento.FileName;
                    }

                    context.AumentoSalarialPorPersona.Add(modeldb);
                    return MensajeCrear(context.SaveChanges() > 0);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }

        }


        [HttpGet]
        public ActionResult EditarAumentoSalarial(int id)
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
          
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.AumentoSalarialPorPersona.Find(id);
                var editModel = new CrearAumentoSalarialViewModel
                {
                    Pk_IdAumentoSalarial = model.Pk_IdAumentoSalarial,
                    Fk_IdEmpleado = model.Fk_IdEmpleado,
                    FechaSolicitud = model.FechaSolicitud,
                    FechaAplicable = model.FechaAplicable,
                    Observacion = model.Observacion,
                    MontoAumento = model.MontoAumento,
                    NombreDocumento = model.NombreDocumento,
                    EsEditar = true
                };
                return View("CrearAumentoSalarial", editModel);
            }
        }

        [HttpPost]
        public ActionResult EditarAumentoSalarial(CrearAumentoSalarialViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = context.AumentoSalarialPorPersona.Find(model.Pk_IdAumentoSalarial);
                    
                    modeldb.Fk_IdEmpleado = model.Fk_IdEmpleado;
                    modeldb.FechaSolicitud = model.FechaSolicitud;
                    modeldb.FechaAplicable = model.FechaAplicable;
                    modeldb.Observacion = model.Observacion;
                    modeldb.MontoAumento = model.MontoAumento;
                    modeldb.ModificadoPor = User.Identity.Name;
                    modeldb.FechaModificacion = DateTime.Now;

                    if (model.DocumentoAumento != null)
                    {
                        var streamFile = model.DocumentoAumento.InputStream;
                        var memoryStream = new MemoryStream();
                        streamFile.CopyTo(memoryStream);
                        modeldb.DocumentoAumento = memoryStream.ToArray();
                        modeldb.NombreDocumento = model.DocumentoAumento.FileName;
                    }
                    return MensajeEditar(context.SaveChanges() > 0);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        public ActionResult DeshabilitarAumento(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.AumentoSalarialPorPersona.Find(id);
                model.Estado = false;
                return MensajeDeshabilitado(context.SaveChanges() > 0);
            }
        }

        public ActionResult VerInfoEmpleadoParaAumento(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(id);

                return PartialView(new VerInfoEmpleadoParaAumentoViewModel
                {
                    FechaContratacion = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).FechaInicio ?? new DateTime(),
                    Puesto = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral.DescripcionCargoLaboral,
                    SueldoBase = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Monto,
                    TipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion,
                    TipoPlanilla = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion,
                });
            }
        }

        public ActionResult AprobarAumento(int id)
        {
           
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.AumentoSalarialPorPersona.Find(id);
                model.Fk_IdEstado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");


                var resultado = context.SaveChanges() > 0;
                return MensajeRespuesta(resultado, resultado ? "Aumento Aprobado" : "Error al Aprobar Aumento", "");
            }
        }

        public ActionResult CancelarAumento(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.AumentoSalarialPorPersona.Find(id);
                model.Fk_IdEstado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCancelado");
                var resultado = context.SaveChanges() > 0;
                return MensajeRespuesta(resultado, resultado ? "Aumento Cancelado" : "Error al Cancelar Aumento", "");
            }
        }


        [HttpGet]
        public JsonResult DownloadAttachment(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var doc = context.AumentoSalarialPorPersona.Find(id);
                TempData["ArchivoSource"] = doc.DocumentoAumento;
                TempData["FileName"] = doc.NombreDocumento;
                return Json(true, JsonRequestBehavior.AllowGet);
            }

        }


        [HttpPost]
        public ActionResult GetRptIncrementoSalarial(int Id)
        {
            Stream reportStream = null;

            var report = new IncrementoSalarialReport();
            report.ConfigureDatasource(Id);
            reportStream = report.GetReportStream(ExportFormatType.PortableDocFormat);

            TempData["CrystalReportSource"] = reportStream;
            return Json(true, JsonRequestBehavior.AllowGet);
        }





    }
}