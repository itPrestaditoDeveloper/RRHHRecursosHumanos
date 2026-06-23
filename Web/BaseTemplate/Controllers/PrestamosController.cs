 using BaseTemplate.Classes;
using BaseTemplate.DB;
using BaseTemplate.Models.Prestamo;
using BaseTemplate.Prestaciones;
using BaseTemplate.Reportes.Prestamo.Reports;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Humanizer;
using System.Threading;
using BaseTemplate.Common;
using BaseTemplate.Reportes.Prestamo;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoPrestamos")]
    public class PrestamosController : BaseController
    {
       
        // GET: Prestamos
        public ActionResult Index()
        {
            ViewBag.IdEstadoPendiente = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralPendiente");
            ViewBag.IdEstadoAprobado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
            ViewBag.IdEstadoCancelado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCancelado");
            ViewBag.IdEstadoCompletado = GetConfiguracion("EstadoGeneral_IdEstadoGeneralCompletado");
            return View();
        }
        public ActionResult CargarListaPrestamos()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.Prestamo.Where(x=>x.Personas.ContratoEspecial==UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListarPrestamoViewModel>).ToList();

                return Json(lista, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult VerDetallePrestamo(int idPrestamo)
        {
            ViewBag.Id = idPrestamo;
            return PartialView();
        }
        public ActionResult CargarListaDetallePrestamos(int Id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.DetallePrestamo.Where(x => x.Estado && x.Fk_IdPrestamo == Id).Select(AutoMapper.Mapper.Map<ListarDetallePrestamoViewModel>).ToList();
                return Json(lista, JsonRequestBehavior.AllowGet);
            }

        }

        public JsonResult VerificarTipoPrestamoAdelantoSalarial(int idTipoPrestamo)
        {
           return Json(ConfiguracionesManager.GetConfiguracionId("TipoPrestamo_IdAdelantoSalarial")==idTipoPrestamo, JsonRequestBehavior.AllowGet);    
        }

        public ActionResult CrearPrestamo()
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.ListaTipoPrestamo = GetListTipoPrestamoParaSelect();
            return View(new CrearPrestamoViewModel {   FechaSolicitud = DateTime.Now });
            
        }

        public ActionResult VerInfoEmpleadoParaPrestamo(int id)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(id);

                return PartialView(new VerInfoEmpleadoParaPrestamoViewModel {
                    FechaContratacion = empleado.HistoricoContratoPorPersona.FirstOrDefault(x=>x.EstadoHistoricoContratoPorPersona).FechaInicio?? new DateTime(),
                    Puesto = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x=>x.EstadoHistorialPuestoPorPersona).CargoLaboral.DescripcionCargoLaboral,
                    SueldoBase = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x=>x.EstadoHistoricoSueldoPorPesona).Monto,
                    TipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x=>x.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion,
                    TotalPrestaciones = CalculoPrestaciones.CalcularPrestacionesParaSolicitudPrestamo(id),
                    TotalSaldosPendientesDeOtrosPrestamos = CalculoPrestamo.CalcularSaldoPendienteDePrestamo(id)
            });
            }
        }



        [HttpPost]
        public ActionResult CrearPrestamo(CrearPrestamoViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var IdTipoAdelantoSalarial = ConfiguracionesManager.GetConfiguracionId("TipoPrestamo_IdAdelantoSalarial");
                    context.Prestamo.Add(new Prestamo
                    {
                        Fk_IdPersona = model.Fk_IdPersona,
                        Fk_IdTipoPrestamo = model.Fk_IdTipoPrestamo,
                        Razon = model.Razon,
                        FechaSolicitud = DateTime.Now,
                        MontoSolicitado = model.MontoSolicitado,
                        Interes = IdTipoAdelantoSalarial == model.Fk_IdTipoPrestamo?0: model.Interes,
                        MontoTotalAPagar = model.MontoTotalAPagar,
                        NumeroDeCuotas = Convert.ToInt32(Math.Ceiling(model.NumeroDeCuotas)),
                        MontoDeCuota = model.MontoDeCuota,
                        Estado = true,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        Fk_IdEstadoGeneral = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralPendiente"),
                       
                    });
                    return MensajeCrear(context.SaveChanges() > 0);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        public ActionResult EditarPrestamo(int id)
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.ListaTipoPrestamo = GetListTipoPrestamoParaSelect();
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modelDb = context.Prestamo.Find(id);
                return View("CrearPrestamo", new CrearPrestamoViewModel {
                    Pk_IdPrestamo = id,
                    FechaSolicitud = modelDb.FechaSolicitud,
                    Razon = modelDb.Razon,
                    MontoSolicitado = modelDb.MontoSolicitado,
                    Interes = modelDb.Interes,
                    Fk_IdTipoPrestamo = modelDb.Fk_IdTipoPrestamo,
                    MontoTotalAPagar = modelDb.MontoTotalAPagar,
                    MontoDeCuota = modelDb.MontoDeCuota,
                    NumeroDeCuotas = modelDb.NumeroDeCuotas,
                    Fk_IdPersona = modelDb.Fk_IdPersona,
                    EsEditar = true,                
                });
            }
        }

        [HttpPost]
        public ActionResult EditarPrestamo(CrearPrestamoViewModel model)
        {
            try {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modelDb = context.Prestamo.Find(model.Pk_IdPrestamo);

                    if (modelDb.Fk_IdEstadoGeneral != GetConfiguracionId("EstadoGeneral_IdEstadoGeneralPendiente"))
                    {
                        return MensajeRespuesta(false, "Error al Editar", "Solo es posible Editar cuando el estado del prestamo esta pendiente");
                    }

                    context.LogPrestamo.Add(new LogPrestamo {
                        Fk_IdPrestamo = model.Pk_IdPrestamo,
                        MontoSolicitado = modelDb.MontoSolicitado,
                        Interes = modelDb.Interes,
                        MontoTotalAPagar = modelDb.MontoTotalAPagar,
                        NumeroDeCuotas = Convert.ToInt32(Math.Ceiling((decimal)modelDb.NumeroDeCuotas)),
                        MontoDeCuota = modelDb.MontoDeCuota,
                        Estado = true,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                    });

                    modelDb.Fk_IdTipoPrestamo = model.Fk_IdTipoPrestamo;
                    modelDb.Fk_IdPersona = model.Fk_IdPersona;
                    modelDb.Razon = model.Razon;
                    modelDb.MontoSolicitado = model.MontoSolicitado;
                    modelDb.Interes = model.Interes;
                    modelDb.MontoDeCuota = model.MontoDeCuota;
                    modelDb.NumeroDeCuotas = Convert.ToInt32(Math.Ceiling(model.NumeroDeCuotas));
                    modelDb.MontoTotalAPagar = model.MontoTotalAPagar;
                    modelDb.FechaModificacion = DateTime.Now;
                    modelDb.ModificadoPor = User.Identity.Name;
                    return MensajeEditar(context.SaveChanges() > 0);
                }
            }
            catch(Exception e)
            {
                return MensajeException(e);
            }

        }


        [HttpPost]
        public ActionResult DeshabilitarPrestamo(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Prestamo.Find(id);

                if(model.Fk_IdEstadoGeneral != GetConfiguracionId("EstadoGeneral_IdEstadoGeneralPendiente"))
                {
                    return MensajeRespuesta(false, "Error al Deshabilitar", "Solo es posible deshabilitar cuando el estado del prestamo esta pendiente");
                }
                model.Estado = false;          
                return MensajeDeshabilitado(context.SaveChanges() > 0);
            }
        }


        public ActionResult AprobarPrestamo(int id)
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            using (var context = new CoreRecursosHumanosEntities())
            {
                return PartialView(new CrearPrestamoViewModel {Pk_IdPrestamo = id, FechaSolicitud = DateTime.Now });
            }
        }

        [HttpPost]
        public ActionResult AprobarPrestamo(CrearPrestamoViewModel model)
        {
           
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.Prestamo.Find(model.Pk_IdPrestamo);
                if (modeldb.Fk_IdEstadoGeneral != GetConfiguracionId("EstadoGeneral_IdEstadoGeneralPendiente"))
                {
                    return MensajeRespuesta(false, "Error al Aprobar Prestamo", "Solo es posible aprobar cuando el estado del prestamo esta pendiente");
                }

                modeldb.Fk_IdEstadoGeneral = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
                modeldb.AprobadoPor = model.AprobadoPor;
                modeldb.FechaAprobacion = DateTime.Now;
                var resultado = context.SaveChanges() > 0;
                return MensajeRespuesta(resultado, resultado?"Prestamo Aprobado":"Error al Aprobar Prestamo", "");
            }
        }


        public ActionResult CancelarPrestamo(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return PartialView(new CrearPrestamoViewModel { Pk_IdPrestamo = id, FechaSolicitud = DateTime.Now });
            }
        }

        [HttpPost]
        public ActionResult CancelarPrestamo(CrearPrestamoViewModel model)
        {

            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.Prestamo.Find(model.Pk_IdPrestamo);

                if (modeldb.DetallePrestamo.Any(x => x.Estado))
                {
                    return MensajeRespuesta(false, "Error al Cancelar Prestamo", "Solo es posible cancelar el prestamo si no tiene ninguna cuota pagada");
                }
           
                modeldb.Fk_IdEstadoGeneral = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCancelado");
                modeldb.Observaciones = model.Observaciones;
                var resultado = context.SaveChanges() > 0;
                return MensajeRespuesta(resultado, resultado ? "Prestamo Cancelado" : "Error al Cancelar Prestamo", "");
            }
        }


        public ActionResult AbonarPrestamo(int id)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var prestamo = context.Prestamo.Find(id);
                return PartialView(new CrearAbonoPrestamoViewModel {
                    Pk_IdPrestamo = prestamo.Pk_IdPrestamo,
                    Empleado = prestamo.Personas.Nombre +" "+ prestamo.Personas.Apellido,
                    FechaSolicitud = DateTime.Now,
                    MontoSolicitado = prestamo.MontoTotalAPagar,
                    SaldoActual = prestamo.MontoTotalAPagar - prestamo.DetallePrestamo.Where(x=>x.Estado).ToList().Sum(x=>x.Monto??0),
                });

            }
        }

        [HttpPost]
        public ActionResult AbonarPrestamo(CrearAbonoPrestamoViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestamo = context.Prestamo.Find(model.Pk_IdPrestamo);

                 prestamo.DetallePrestamo.Add(new DetallePrestamo {
                    Fk_IdTipoCuota = GetConfiguracionId("TipoCuota_IdAbono"),
                    NumeroDeCuota = prestamo.DetallePrestamo.Where(x => x.Estado).Count() + 1,
                    Monto = model.MontoAbono,
                    Observaciones = model.Observacion,
                    Estado = true,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                   
                });
                var resultado = context.SaveChanges() > 0;
                ActualizarEstadoPrestamo(model.Pk_IdPrestamo);
                return MensajeRespuesta(resultado, resultado ? "Prestamo Abonado" : "Error al Abonar Prestamo", "");
            }
        }




        public ActionResult RecalcularCuotaPrestamo(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestamo = context.Prestamo.Find(id);

               
                return PartialView(new RecalcularPrestamoViewModel
                {
                    Pk_IdPrestamo = prestamo.Pk_IdPrestamo,
                    Empleado = prestamo.Personas.Nombre +" "+ prestamo.Personas.Apellido,
                    Cuota = prestamo.MontoDeCuota,
                    NumeroDeCuotas = prestamo.NumeroDeCuotas,
                    Observacion = prestamo.Observaciones,
                    MontoSolicitado = prestamo.MontoTotalAPagar,
                    SaldoActual = prestamo.MontoTotalAPagar - prestamo.DetallePrestamo.Where(x => x.Estado).ToList().Sum(x => x.Monto??0)
                });
            }
        }

        [HttpPost]
        public ActionResult RecalcularCuotaPrestamo(RecalcularPrestamoViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestamo = context.Prestamo.Find(model.Pk_IdPrestamo);

                context.LogPrestamo.Add(new LogPrestamo
                {
                    Fk_IdPrestamo = prestamo.Pk_IdPrestamo,
                    MontoSolicitado = prestamo.MontoSolicitado,
                    Interes = prestamo.Interes,
                    MontoTotalAPagar = prestamo.MontoTotalAPagar,
                    NumeroDeCuotas = Convert.ToInt32(Math.Ceiling((decimal)prestamo.NumeroDeCuotas)),
                    MontoDeCuota = prestamo.MontoDeCuota,
                    Estado = true,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                });


                prestamo.MontoDeCuota = model.Cuota;
                prestamo.NumeroDeCuotas = Convert.ToInt32(Math.Ceiling(model.NumeroDeCuotas));
                prestamo.Observaciones = model.Observacion;
                var resultado = context.SaveChanges() > 0;
                return MensajeRespuesta(resultado, resultado ? "Prestamo Recalculado" : "Error al Recalcular el Prestamo", "");
            }
        }

        [HttpPost]
        public ActionResult ImprimirSolicitudPrestamo(int id)
        {
            var reporte = new SolicitudPrestadoReport();
            reporte.ConfigureDatasource(id);

            TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult ImprimirSolicitudPrestamoFormaDos(int id)
        {
            var reporte = new SolicitudPrestamoFormaDosReport();
            reporte.ConfigureDatasource(id);

            TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
            return Json(true, JsonRequestBehavior.AllowGet);
        }




        public string Capitalize(string cadena)
        {
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            return textInfo.ToTitleCase(cadena);
        }

        public JsonResult ImprimirEstadoPrestamo(int id)
        {
            var reporte = new EstadoPrestamoReport();
            reporte.ConfigureDatasource(id);
            TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
    }
}