
using BaseTemplate.DB;
using BaseTemplate.Models.Demanda;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoDemandas")]
    public class DemandaController : BaseController
    {
        // GET: Demanda
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult CargarListaDemandas()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var list = context.Demanda.Where(x => x.Personas.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListaDemandaViewModel>).ToList();
                return Json(list, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult CrearDemanda()
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.ListaTipoDemanda = GetListTipoDemandaParaSelect();
            return View(new CrearDemandaViewModel { FechaReportada = DateTime.Now, FechaInicioDemanda = DateTime.Now });
        }


        [HttpPost]
        public ActionResult CrearDemanda(CrearDemandaViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new Demanda
                    {
                        Fk_IdTipoDemanda = model.Fk_IdTipoDemanda,
                        Fk_IdPersona = model.Fk_IdPersona,
                        FechaReportada = model.FechaReportada,
                        FechaInicioDemanda = model.FechaInicioDemanda,
                        Observacion = model.Observacion,
                        Monto = model.Monto,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoDemanda = true,
                    };

                    if (model.DocumentoAdjunto != null)
                    {
                        var streamFile = model.DocumentoAdjunto.InputStream;
                        var memoryStream = new MemoryStream();
                        streamFile.CopyTo(memoryStream);
                        modeldb.DocumentoDemanda = memoryStream.ToArray();
                        modeldb.NombreDocumento = model.DocumentoAdjunto.FileName;
                    }

                    context.Demanda.Add(modeldb);
                    return MensajeCrear(context.SaveChanges() > 0);
                }
            }
            catch(Exception e)
            {
                return MensajeException(e);
            }
    
        }

        [HttpGet]
        public ActionResult EditarDemanda(int id)
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.ListaTipoDemanda = GetListTipoDemandaParaSelect();

            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Demanda.Find(id);
                var editModel = new CrearDemandaViewModel {
                    Pk_IdDemanda = model.Pk_IdDemanda,
                    Fk_IdTipoDemanda = model.Fk_IdTipoDemanda,
                    Fk_IdPersona = model.Fk_IdPersona,
                    FechaReportada = model.FechaReportada,
                    FechaInicioDemanda = model.FechaInicioDemanda,
                    Observacion = model.Observacion,
                    Monto = model.Monto,
                    NombreDocumento = model.NombreDocumento,
                    EsEditar = true
                };
                return View("CrearDemanda",editModel);
            }
        }

        [HttpPost]
        public ActionResult EditarDemanda(CrearDemandaViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = context.Demanda.Find(model.Pk_IdDemanda);
                    modeldb.Fk_IdTipoDemanda = model.Fk_IdTipoDemanda;
                    modeldb.Fk_IdPersona = model.Fk_IdPersona;
                    modeldb.FechaReportada = model.FechaReportada;
                    modeldb.FechaInicioDemanda = model.FechaInicioDemanda;
                    modeldb.Observacion = model.Observacion;
                    modeldb.Monto = model.Monto;
                    modeldb.ModificadoPor = User.Identity.Name;
                    modeldb.FechaModificacion = DateTime.Now;

                    if (model.DocumentoAdjunto != null)
                    {
                        var streamFile = model.DocumentoAdjunto.InputStream;
                        var memoryStream = new MemoryStream();
                        streamFile.CopyTo(memoryStream);
                        modeldb.DocumentoDemanda = memoryStream.ToArray();
                        modeldb.NombreDocumento = model.DocumentoAdjunto.FileName;
                    }
                    return MensajeEditar(context.SaveChanges() > 0);
                }
            }          
             catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        public ActionResult DeshabilitarDemanda(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Demanda.Find(id);
                model.EstadoDemanda = false;
                return MensajeDeshabilitado(context.SaveChanges() > 0);
            }
        }

        public ActionResult VerInfoEmpleadoParaDemanda(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(id);

                return PartialView(new VerInfoEmpleadoViewModel
                {
                    FechaContratacion = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).FechaInicio ?? new DateTime(),
                    Puesto = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral.DescripcionCargoLaboral,
                    SueldoBase = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Monto,
                    TipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion,
                    TipoPlanilla = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion,
                });
            }
        }

        [HttpGet]
        public JsonResult DownloadAttachment(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var doc = context.Demanda.Find(id);
                TempData["ArchivoSource"] = doc.DocumentoDemanda;
                TempData["FileName"] = doc.NombreDocumento;
                return Json(true, JsonRequestBehavior.AllowGet);
            }

        }



    }
}