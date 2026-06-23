using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.DB;
using BaseTemplate.Models.LlamadosDeAtencion;
using BaseTemplate.Reportes.LlamadosDeAtencion;
using BaseTemplate.Reportes.LlamadosDeAtencion.Reports;
using CrystalDecisions.Shared;

namespace BaseTemplate.Controllers
{
    [Authorize]
    public class LlamadosDeAtencionController : BaseController
    {
        // GET: LlamadosDeAtencion
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetListLlamadosAtencion()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var llamadosAtencion = contexto.LlamadosDeAtencion.Select(x => new CrearLlamadosDeAtencionViewModel
                    {
                        IdLlamadoDeAtencion = x.IdLlamadoAtencion,
                        IdEmpleado = x.Fk_IdPersona,
                        IdTipoLlamadoAtencion = (int)x.IdTiposLlamadoAtencion,
                        IdNivelFalta = (int)x.Fk_IdNivelDeFalta,
                        DiasSuspension = x.DiasDeSuspension == null ? 0 : (int)x.DiasDeSuspension,
                        Motivo = x.Motivo,
                        Observacion = x.Observaciones,
                        FechaIncidente = (DateTime)x.FechaIncidente,
                        FechaLlamadoAtencion = (DateTime)x.FechaLlamado,
                        GoceSalario = (bool)x.GoceSalario,
                        FechaInicialSuspension = x.FechaInicioSuspencion,
                        FechaRetorno = x.FechaFinalSuspencion,
                        Empleado = x.Personas.Nombre + " " + x.Personas.Apellido,
                        TipoLlamadaAtencion = x.TiposLlamadosDeAtencion.Descripcion,
                        FechaInicial = x.FechaInicioSuspencion == null ? DateTime.Now : (DateTime)x.FechaInicioSuspencion,
                        FechaFinal = x.FechaFinalSuspencion == null ? DateTime.Now : (DateTime)x.FechaFinalSuspencion,
                        Estado = x.EstadoLlamadosDeAtencion,
                        CodEmpleado = x.Personas.CodigoEmpleado == null ? 0 : (int)x.Personas.CodigoEmpleado,
                        NivelDeFalta = x.NivelDeGravedad.Descripcion,
                        DocumentosRpt = x.DocumentosPorLlamadosAtencion.Select(i => new RptDocumentosViewModel { Descripcion = i.Descripcion, IdDocumento = i.Pk_IdDocumentosPorLlamadosAtencion }).ToList()
                    }).ToList();

                    var respuesta = Json(llamadosAtencion, JsonRequestBehavior.AllowGet);
                    respuesta.MaxJsonLength = Int32.MaxValue;
                    return respuesta;
                }
                catch (Exception ex)
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }

            }
        }

        /*
            CREATE TABLE [rrhh].[LlamadosDeAtencion](
	            [IdLlamadoAtencion] [int] NOT NULL IDENTITY (1,1),
	            [IdTiposLlamadoAtencion] [int] NULL,
	            [Fk_IdPersona] [int] NOT NULL,
	            [Motivo] [nvarchar](max) NULL,
	            [Observaciones][nvarchar](max) NULL,
	            [FechaIncidente] [datetime] NULL,
	            [FechaLlamado] [datetime] NULL,
	            [GoceSalario] [bit] NULL,
	            [FechaInicioSuspencion] [datetime] NULL,
	            [FechaFinalSuspencion] [datetime] NULL,
	            [Fk_IdNivelDeFalta][int] NULL,
	            [DiasDeSuspension][int] NULL,
	            [Documento][varbinary](max) NULL,
	            [CreadoPor][nvarchar](255) NOT NULL,
	            [FechaCreacion][datetime] NOT NULL,
	            [ModificadoPor][nvarchar](255) NOT NULL,
	            [FechaModificacion][datetime] NOT NULL,
	            [EstadoLlamadosDeAtencion][bit] NOT NULL,
             CONSTRAINT [PK_LlamadosDeAtencion] PRIMARY KEY CLUSTERED 
            (
	            [IdLlamadoAtencion] ASC
            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
            GO

            ALTER TABLE [rrhh].[LlamadosDeAtencion]  WITH CHECK ADD  CONSTRAINT [FK_LlamadosDeAtencion_Personas] FOREIGN KEY([Fk_IdPersona])
            REFERENCES [rrhh].[Personas] ([Pk_IdPersonas])
            GO

            ALTER TABLE [rrhh].[LlamadosDeAtencion] CHECK CONSTRAINT [FK_LlamadosDeAtencion_Personas]
            GO

            ALTER TABLE [rrhh].[LlamadosDeAtencion]  WITH CHECK ADD  CONSTRAINT [FK_LlamadosDeAtencion_TiposLlamadosDeAtencion] FOREIGN KEY([IdTiposLlamadoAtencion])
            REFERENCES [rrhh].[TiposLlamadosDeAtencion] ([Pk_IdTiposLlamadosDeAtencion])
            GO

            ALTER TABLE [rrhh].[LlamadosDeAtencion] CHECK CONSTRAINT [FK_LlamadosDeAtencion_TiposLlamadosDeAtencion]
            GO

            ALTER TABLE [rrhh].[LlamadosDeAtencion] ADD CONSTRAINT [FK_LlamadosDeAtencion_NivelDeFalta] FOREIGN KEY ([Fk_IdNivelDeFalta]) 
            REFERENCES [rrhh].[NivelDeGravedad] ([Pk_IdNivelDeGravedad])
            GO

         */

        public ActionResult Crear()
        {
            ViewBag.Personas = GetListEmpleadoParaSelect();
            ViewBag.NivelFaltas = GetListNivelesDeFaltaParaSelect();
            ViewBag.TipoDeLlamadoAtencion = GetListTipoDeLlamadaDeAtencionParaSelect();
            ViewBag.DiasDeSuspension = GetConfiguracion("DIAS_DE_SUSPENCION").Split(',').Select(x => new SelectListItem { Value = x, Text = x }).ToList();
            return View(new CrearLlamadosDeAtencionViewModel { GoceSalario = true });
        }

        [HttpPost]
        public JsonResult CrearLlamadoDeAtencion(CrearLlamadosDeAtencionViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var modelDb = new LlamadosDeAtencion();

                    modelDb.IdTiposLlamadoAtencion = model.IdTipoLlamadoAtencion;
                    modelDb.Motivo = model.Motivo;
                    modelDb.FechaIncidente = model.FechaIncidente;
                    modelDb.FechaLlamado = model.FechaLlamadoAtencion;
                    modelDb.GoceSalario = model.GoceSalario;
                    modelDb.FechaInicioSuspencion = model.FechaInicialSuspension;
                    modelDb.FechaFinalSuspencion = model.FechaRetorno != null ? Convert.ToDateTime(model.FechaRetorno).AddDays(-1) : (DateTime?)null;
                    modelDb.CreadoPor = User.Identity.Name;
                    modelDb.FechaCreacion = DateTime.Now;
                    modelDb.ModificadoPor = User.Identity.Name;
                    modelDb.FechaModificacion = DateTime.Now;
                    modelDb.EstadoLlamadosDeAtencion = true;
                    modelDb.Fk_IdNivelDeFalta = model.IdNivelFalta;
                    modelDb.DiasDeSuspension = model.DiasSuspension;
                    modelDb.Fk_IdPersona = model.IdEmpleado;
                    modelDb.Observaciones = model.Observacion;
                    model.DocumentosRpt = new List<RptDocumentosViewModel>();
                    if (model.Documentos != null)
                    {
                        if (model.Documentos.Any())
                        {
                            foreach (var documento in model.Documentos)
                            {
                                var streamFile = documento.InputStream;
                                var memoryStream = new MemoryStream();
                                streamFile.CopyTo(memoryStream);
                                modelDb.DocumentosPorLlamadosAtencion.Add(new DocumentosPorLlamadosAtencion
                                {
                                    Documento = memoryStream.ToArray(),
                                    Estado = true,
                                    CreadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    ModificadoPor = User.Identity.Name,
                                    FechaModificacion = DateTime.Now,
                                    Descripcion = documento.FileName
                                });

                                model.DocumentosRpt.Add(new RptDocumentosViewModel { Documento = memoryStream.ToArray() });
                            }

                        }

                    }

                    contexto.LlamadosDeAtencion.Add(modelDb);
                    if (contexto.SaveChanges() > 0)
                    {
                        var Empleado = contexto.Personas.FirstOrDefault(i => i.Pk_IdPersonas == modelDb.Fk_IdPersona);
                        var TipoLlamadaAtencion = contexto.TiposLlamadosDeAtencion.FirstOrDefault(i => i.Pk_IdTiposLlamadosDeAtencion == model.IdTipoLlamadoAtencion);
                        var NivelDeGravedad = contexto.NivelDeGravedad.FirstOrDefault(x => x.Pk_IdNivelDeGravedad == model.IdNivelFalta);

                        model.Empleado = Empleado.Nombre + " " + Empleado.Apellido;
                        model.TipoLlamadaAtencion = modelDb.TiposLlamadosDeAtencion.Descripcion;

                        if (NivelDeGravedad.ConSuspension)
                        {
                            model.FechaInicial = Convert.ToDateTime(model.FechaInicialSuspension);
                            model.FechaFinal = Convert.ToDateTime(model.FechaRetorno);
                            GetReporteConSuspension(model);
                        }
                        else
                        {
                            GetReporteSinSuspension(model);
                        }
                        return Json(new { Estado = true, Message = "Creado Exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Message = "Error al crear el llamado de atencion" }, JsonRequestBehavior.AllowGet);
                    }

                    //return Json(new { Estado = true, Message = "" }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpPost]
        public JsonResult GetReporteConSuspension(CrearLlamadosDeAtencionViewModel model)
        {
            try
            {
                var reporte = new LlamadosDeAtencionConSuspensionReport();
                reporte.ConfigureDatasource(model);

                TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
                return Json(new { Estado = true, Message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetReporteSinSuspension(CrearLlamadosDeAtencionViewModel model)
        {
            try
            {
                var reporte = new LlamadosDeAtencionSinSuspensionReport();
                reporte.ConfigureDatasource(model);

                TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
                return Json(new { Estado = true, Message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult ConSuspension(int idNivelDeFalta)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return Json(contexto.NivelDeGravedad.FirstOrDefault(i => i.Pk_IdNivelDeGravedad == idNivelDeFalta).ConSuspension, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Deshabilitar(CrearLlamadosDeAtencionViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var llamadoAtencion = contexto.LlamadosDeAtencion.FirstOrDefault(i => i.IdLlamadoAtencion == model.IdLlamadoDeAtencion);
                    llamadoAtencion.EstadoLlamadosDeAtencion = false;
                    llamadoAtencion.ModificadoPor = User.Identity.Name;
                    llamadoAtencion.FechaModificacion = DateTime.Now;
                    if (contexto.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Message = "Llamado de atencion deshabilitado" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Message = "Error al deshabilitar" }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.InnerException?.Message ?? ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpPost]
        public JsonResult Imprimir(CrearLlamadosDeAtencionViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var modelDb = contexto.LlamadosDeAtencion.FirstOrDefault(i => i.IdLlamadoAtencion == model.IdLlamadoDeAtencion);
                    model.DocumentosRpt = modelDb.DocumentosPorLlamadosAtencion.Select(x => new RptDocumentosViewModel { Documento = x.Documento }).ToList();
                    if (modelDb.NivelDeGravedad.ConSuspension)
                    {
                        return GetReporteConSuspension(model);
                    }
                    else
                    {
                        return GetReporteSinSuspension(model);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.InnerException?.Message ?? ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }


        [HttpGet]
        public JsonResult DownloadAttachment(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var doc = context.DocumentosPorLlamadosAtencion.Find(id);
                TempData["ArchivoSource"] = doc.Documento;
                TempData["FileName"] = doc.Descripcion;
                return Json(true, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult DetalleDocumentos(CrearLlamadosDeAtencionViewModel model)
        {
            return PartialView(model);
        }
    }
}