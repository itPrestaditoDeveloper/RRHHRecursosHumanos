using BaseTemplate.Classes;
using BaseTemplate.DB;
using BaseTemplate.Models.LogEnvioArchivoPlanilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize]
    public class LogEnvioArchivoPlanillaController : Controller
    {
        // GET: LogEnvioArchivoPlanilla
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult ObtenerListaLog()
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var Lista = Json(context.LogEnvioArchivoPlanilla.Select(x=> new ListarLogEnvioArchivoPlanillaViewModel {
                    Pk_IdLogEnvioArchivo = x.Pk_IdLogEnvioArchivo,
                    NombreArchivoEnviado = x.NombreArchivoEnviado,
                    FechaEnvioArchivo = x.FechaEnvioArchivo,
                    EnviadoPor = x.EnviadoPor,
                    Fk_IdPlanilla = x.Fk_IdPlanilla,
                    DescripcionPlanilla = x.Planilla.Descripcion,
                    CorrelativoPlanilla = x.Planilla.CorrelativoPlanilla,
                    NumeroPlan = x.NumeroPlan,
                    NumeroEnvio = x.NumeroEnvio,
                    NombreArchivoRespuesta =string.IsNullOrEmpty( x.NombreArchivoRespuesta)?"Descargar Arhivo": x.NombreArchivoRespuesta,   
                }).ToList(), JsonRequestBehavior.AllowGet);
                Lista.MaxJsonLength = Int32.MaxValue;
                return Lista;
            }
        }

        [HttpGet]
        public JsonResult DescargarArchivoEnviadoBac(int IdLog)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var log = context.LogEnvioArchivoPlanilla.Find(IdLog);
                TempData["ArchivoSource"] = log.ArchivoEnviado;
                TempData["FileName"] = log.NombreArchivoEnviado;
                return Json(log.ArchivoEnviado!=null, JsonRequestBehavior.AllowGet);
            }

            
        }


        [HttpGet]
        public JsonResult DescargarArchivoRespuestaBac(int IdLog)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var log = context.LogEnvioArchivoPlanilla.Find(IdLog);
                if (log.ArchivoRespuesta == null || log.ArchivoRespuesta.Length<=0)
                {                 
                    var archivo = new ArchivoElectronicoBAC();
                    archivo.DescagarArchivoElectronicoRespuesta(log.NombreArchivoEnviado);
                    if (archivo.ArchivoCreado.Length > 0)
                    {
                        TempData["ArchivoSource"] = archivo.ArchivoCreado;
                        TempData["FileName"] = archivo.NombreArchivo;
                        log.ArchivoRespuesta = archivo.ArchivoCreado;
                        log.NombreArchivoRespuesta = archivo.NombreArchivo;
                        context.SaveChanges();

                    }
                    return Json(archivo.ArchivoCreado.Length > 0, JsonRequestBehavior.AllowGet);
                }
                TempData["ArchivoSource"] = log.ArchivoRespuesta;
                TempData["FileName"] = log.NombreArchivoRespuesta;
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            
        }




    }
}