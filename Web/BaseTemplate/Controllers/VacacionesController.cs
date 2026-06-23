using BaseTemplate.Classes;
using BaseTemplate.Classes.Definitions;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Vacaciones;
using BaseTemplate.Prestaciones;
using BaseTemplate.Reportes.Vacaciones;
using BaseTemplate.Reportes.Vacaciones.Reports;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoVacaciones")]
    public class VacacionesController : BaseController
    {
        // GET: Vacaciones
        public ActionResult Index()
        {
            return View();
        }



        public ActionResult Crear()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var IdPersonaContratada = GetConfiguracionId("keyTipoPersonaContratada");
                var listIdEstadosGenerales = new List<int> { Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralCompletado")), Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralAprobado")) };



                ViewBag.ListarPersonas = contexto.Personas.Where(x => x.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial && x.EstadoContrato && x.EstadoPersona && x.Fk_IdTipoPersona == IdPersonaContratada && x.FechaContratacion != null).ToList().Select(x => new InfoVacacionesPorEmpleadoViewModel
                {
                    IdEmpleado = x.Pk_IdPersonas,
                    Nombre = x.Nombre + " " + x.Apellido,
                    ValueSelect = x.CodigoEmpleado + " | " + x.Nombre + " " + x.Apellido,
                    AniosLaborales = ObtenerFechasLaborables.GetAniosLaborablesHastaHoy((DateTime)x.FechaContratacion),
                    DiasLaborales = ObtenerFechasLaborables.GetDiasLaborablesHastaHoy((DateTime)x.FechaContratacion),
                    FechaIngreso = (DateTime)x.FechaContratacion,
                    DiasVacacionesTomados = x.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0,
                    DiasDeVacacionesDisponibles = CalculoVacaciones.ObtenerCantidadDiasVacacionesPorAnioLaborado((DateTime)x.FechaContratacion, DateTime.Now) - (x.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0) < 0 ? 0 : CalculoVacaciones.ObtenerCantidadDiasVacacionesPorAnioLaborado((DateTime)x.FechaContratacion, DateTime.Now) - (x.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0),
                    DiasDeVacacionesProporcionales =CalculoVacaciones.ObtenerCantidadDiasVacacionesProporcional((DateTime)x.FechaContratacion,DateTime.Now),//(ObtenerFechasLaborables.GetCantidadVacacionesProporcionales((DateTime)x.FechaContratacion) / 360m) * ObtenerFechasLaborables.GetDiasLaborablesHastaHoy(ObtenerFechasLaborables.UltimoAniversario((DateTime)x.FechaContratacion)),
                    SalarioBase = x.HistoricoSueldoPorPersona?.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0,
                    SalarioPromedio = ((x.HistoricoSueldoPorPersona?.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0) * 14m) / 12m,
                }).ToList();
                return View(new CrearVacacionesViewModel { DetalleVacaciones = new DetalleVacionesViewModel() });
            }

        }

        [HttpGet]
        public JsonResult GetFechaFinalVacaciones(DateTime FechaInicial, int DiasATomar)
        {
            var Fechas = ObtenerFechasLaborables.GetFechasDeVacaciones(FechaInicial, DiasATomar);
            var Domingos = Fechas.Count(i => i.DayOfWeek == DayOfWeek.Sunday);
            Fechas.AddRange(ObtenerFechasLaborables.GetFechasDeVacaciones(Fechas.LastOrDefault().AddDays(1), Domingos));
            if (Fechas.LastOrDefault().DayOfWeek == DayOfWeek.Sunday)
            {
                return Json(new { FechaFinal = Fechas.LastOrDefault().AddDays(1), Domingos = Domingos + 1, FechaRegreso = Fechas.LastOrDefault().AddDays(2) }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { FechaFinal = Fechas.LastOrDefault(), Domingos, FechaRegreso = (Fechas.LastOrDefault().AddDays(1).DayOfWeek == DayOfWeek.Sunday ? Fechas.LastOrDefault().AddDays(2) : Fechas.LastOrDefault().AddDays(1)) }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult CrearVacaciones(CrearVacacionesViewModel model)
        {
            try
            {
                using (var contexto = new CoreRecursosHumanosEntities())
                {   
                    var persona = contexto.Personas.FirstOrDefault(x => x.Pk_IdPersonas == model.IdPersona);

                    if (!model.EsEditar)
                    {
                        var ResultadoFechaDisponible = ObtenerFechasLaborables.ValidarRangoDeFechasDisponiblesParaSolicitud(model.IdPersona, TipoRegistroDiarioDefinition.Vacaciones, model.DetalleVacaciones.FechaInicio, model.DetalleVacaciones.FechaRegreso);
                        if (!ResultadoFechaDisponible.Resultado) return MensajeRespuesta(false, "Crear Vacacion", ResultadoFechaDisponible.Mensaje);

                        var newDetalleVacaciones = new DetalleVacaciones
                        {
                            DiasATomar = model.DetalleVacaciones.DiasATomar,
                            FechaInicio = model.DetalleVacaciones.FechaInicio,
                            FechaFinal = model.DetalleVacaciones.FechaFinal,
                            FechaRegreso = model.DetalleVacaciones.FechaRegreso,
                            Domingos = model.DetalleVacaciones.Domingos,
                            TotalAPagar = model.DetalleVacaciones.TotalAPagar,
                            Observaciones = model.DetalleVacaciones.Observaciones,
                            MontoDiasATomar = model.DetalleVacaciones.MontoDiasATomar,
                            MontoDomingos = model.DetalleVacaciones.MontoDomingos,
                            Estado = true,
                            CreadoPor = User.Identity.Name,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = User.Identity.Name,
                            FechaModificacion = DateTime.Now,
                            Fk_IdEstadoGeneral = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralPendiente")),
                            AnioLaboral = model.DetalleVacaciones.AnioLaboral,
                            VacacionesTrabajadas = model.DetalleVacaciones.VacacionesTrabajadas
                        };


                        if (!persona.Vacaciones.Any(i => i.Estado))
                        {
                            var Vacaciones = new Vacaciones
                            {
                                DiasTomados = model.DetalleVacaciones.DiasATomar,
                                Estado = true,
                                FechaCreacion = DateTime.Now,
                                CreadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name
                            };
                            Vacaciones.DetalleVacaciones.Add(newDetalleVacaciones);
                            persona.Vacaciones.Add(Vacaciones);
                        }
                        else
                        {
                            persona.Vacaciones.FirstOrDefault(i => i.Estado).DiasTomados += model.DetalleVacaciones.DiasATomar;
                            persona.Vacaciones.FirstOrDefault(i => i.Estado).DetalleVacaciones.Add(newDetalleVacaciones);
                        }
                            
                    }
                    else
                    {
                        var DetalleVacaciones = contexto.DetalleVacaciones.Find(model.DetalleVacaciones.IdDetalleVacaciones);

                        if (DetalleVacaciones.FechaInicio.Date != model.DetalleVacaciones.FechaInicio.Date || DetalleVacaciones.FechaRegreso.Date != model.DetalleVacaciones.FechaRegreso.Date)
                        {
                            var ResultadoFechaDisponible2 = ObtenerFechasLaborables.ValidarRangoDeFechasDisponiblesParaSolicitud(model.IdPersona, TipoRegistroDiarioDefinition.Vacaciones, model.DetalleVacaciones.FechaInicio, model.DetalleVacaciones.FechaRegreso, DetalleVacaciones?.Pk_IdDetalleVacaciones);
                           
                            if (!ResultadoFechaDisponible2.Resultado) return MensajeRespuesta(false, "Editar Vacaciones", ResultadoFechaDisponible2.Mensaje);
                        }
                       


                       
                        DetalleVacaciones.Vacaciones.DiasTomados -= DetalleVacaciones.DiasATomar;
                        DetalleVacaciones.Vacaciones.DiasTomados += model.DetalleVacaciones.DiasATomar;
                        DetalleVacaciones.DiasATomar = model.DetalleVacaciones.DiasATomar;
                        DetalleVacaciones.FechaInicio = model.DetalleVacaciones.FechaInicio;
                        DetalleVacaciones.FechaFinal = model.DetalleVacaciones.FechaFinal;
                        DetalleVacaciones.FechaRegreso = model.DetalleVacaciones.FechaRegreso;
                        DetalleVacaciones.Domingos = model.DetalleVacaciones.Domingos;
                        DetalleVacaciones.TotalAPagar = model.DetalleVacaciones.TotalAPagar;
                        DetalleVacaciones.Observaciones = model.DetalleVacaciones.Observaciones;
                        DetalleVacaciones.MontoDiasATomar = model.DetalleVacaciones.MontoDiasATomar;
                        DetalleVacaciones.MontoDomingos = model.DetalleVacaciones.MontoDomingos;
                        DetalleVacaciones.ModificadoPor = User.Identity.Name;
                        DetalleVacaciones.FechaModificacion = DateTime.Now;
                        DetalleVacaciones.AnioLaboral = model.DetalleVacaciones.AnioLaboral;
                        DetalleVacaciones.VacacionesTrabajadas = model.DetalleVacaciones.VacacionesTrabajadas;
                    }
                    
                    if (contexto.SaveChanges() > 0) return Json(new { Estado = true, Message = "Vacaciones Guardadas Exitosamente" }, JsonRequestBehavior.AllowGet);
                    return Json(new { Estado = false, Message = "No se ha podido crear las Vacaciones" }, JsonRequestBehavior.AllowGet);
                    

                }
            }
            catch (Exception ex)
            {
                return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetListVacaciones()
        {

            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var listIdEstadosGenerales = new List<int> { Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralCompletado")), Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralAprobado")) };
                var listaVacaciones = contexto.Vacaciones.Where(x => x.Estado && x.Personas.EstadoPersona && x.Personas.EstadoContrato && x.Personas.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial).ToList().Select(x => new ListarVacacionesPorPersonaViewModel
                {
                    IdVacaciones = x.Pk_IdVacaciones,
                    CodigoEmpleado = (int)x.Personas.CodigoEmpleado,
                    NombreEmpleado = x.Personas.Nombre + " " + x.Personas.Apellido,
                    FechaIngreso = (DateTime)x.Personas.FechaContratacion,
                    TotalDiasLaborables = ObtenerFechasLaborables.GetDiasLaborablesHastaHoy((DateTime)x.Personas.FechaContratacion),
                    TotalAniosLaborables = ObtenerFechasLaborables.GetAniosLaborablesHastaHoy((DateTime)x.Personas.FechaContratacion),
                    TotalDiasTomados = (int)x.DiasTomados,
                    TotalDiasVacacionesDisponibles = CalculoVacaciones.ObtenerCantidadDiasVacacionesPorAnioLaborado((DateTime)x.Personas.FechaContratacion, DateTime.Now) - (x.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0) < 0 ? 0 : CalculoVacaciones.ObtenerCantidadDiasVacacionesPorAnioLaborado((DateTime)x.Personas.FechaContratacion, DateTime.Now) - (x.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0),
                    TotalDiasVacacionesProporcionales = CalculoVacaciones.ObtenerCantidadDiasVacacionesProporcional((DateTime)x.Personas.FechaContratacion, DateTime.Now),//(CalculoVacaciones.ObtenerCantidadDiasVacacionesProporcional((DateTime)x.Personas.FechaContratacion) / 360m) * ObtenerFechasLaborables.GetDiasLaborablesHastaHoy(ObtenerFechasLaborables.UltimoAniversario((DateTime)x.Personas.FechaContratacion))
                }).ToList();
                var Respuesta = Json(listaVacaciones, JsonRequestBehavior.AllowGet);
                Respuesta.MaxJsonLength = Int32.MaxValue;
                return Respuesta;
            }
        }

        [HttpPost]
        public ActionResult DetalleVacacionesPorPersona(ListarVacacionesPorPersonaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var IdEstadoAprobado = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralAprobado"));
                var IdEstadoCancelado = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralCancelado"));
                model.DetalleVacaciones = contexto.Vacaciones.FirstOrDefault(x => x.Pk_IdVacaciones == model.IdVacaciones).DetalleVacaciones.Select(i => new DetalleVacionesViewModel
                {
                    AnioLaboral = i.AnioLaboral,
                    DiasATomar = i.DiasATomar,
                    FechaInicio = i.FechaInicio,
                    FechaFinal = i.FechaFinal,
                    FechaRegreso = i.FechaRegreso,
                    TotalAPagar = i.TotalAPagar,
                    Observaciones = i.Observaciones,
                    EstadoGeneral = i.EstadoGeneral.Descripcion,
                    IdDetalleVacaciones = i.Pk_IdDetalleVacaciones,
                    EsEstadoAprobado = i.Fk_IdEstadoGeneral == IdEstadoAprobado,
                    EstadoDetalleVacaciones = i.Estado,
                    EsEstadoCancelado = i.Fk_IdEstadoGeneral == IdEstadoCancelado,
                    AprobadoPor = i.AprobadoPor,
                    FechaAprobacion = i.FechaAprobacion,
                    VacacionesTrabajadas = i.VacacionesTrabajadas == null ? false : true,
                    FechaCreacion = i.FechaCreacion
                }).ToList();
                return PartialView(model);
            }
        }


        [HttpPost]
        public ActionResult AutorizacionVacaciones(ListarVacacionesPorPersonaViewModel model)
        {
            return PartialView(model);
        }

        [HttpPost]
        public JsonResult AprobarVacaciones(ListarVacacionesPorPersonaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                   

                    var idDetalleVacaciones = model.DetalleVacaciones.FirstOrDefault().IdDetalleVacaciones;
                    var modeldb = contexto.DetalleVacaciones.FirstOrDefault(i => i.Pk_IdDetalleVacaciones == idDetalleVacaciones);
                    modeldb.FechaAprobacion = DateTime.Now;
                    modeldb.AprobadoPor = model.DetalleVacaciones.FirstOrDefault().AprobadoPor;
                    modeldb.Fk_IdEstadoGeneral = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralAprobado"));
                    modeldb.ModificadoPor = User.Identity.Name;
                    modeldb.FechaModificacion = DateTime.Now;

                    var DiasDeVacacionesDisponibles = CalculoVacaciones.CalcularDiasVacacionesDisponibles(modeldb.Vacaciones.Fk_IdPersonas);
                    if(DiasDeVacacionesDisponibles<modeldb.DiasATomar) return MensajeRespuesta(false, "Autorizar Vacaciones", "No se pudo aprobar vacaciones, debido a que la cantidad de dias solicitados es mayor a la disponible");

                    var fechaInicialDeCiclo = modeldb.FechaInicio;
                    var listaRegistroDiasTrabajados = contexto.ResumenHorasTrabajadas.Where(z => z.Estado && !z.ConsideradoEnPlanilla__ && z.Fk_IdEmpleado==modeldb.Vacaciones.Fk_IdPersonas && z.FechaRegistro >=fechaInicialDeCiclo);
                    var idTipoRegistroVacacion = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdVacaciones");
                    for (var i = 1; i <= modeldb.DiasATomar; i++)
                    {
                        var registroDia = listaRegistroDiasTrabajados.FirstOrDefault(x => x.FechaRegistro == fechaInicialDeCiclo);
                        if (registroDia != null)
                        {
                            registroDia.JornadaConfirmada = true;
                            registroDia.Fk_IdTipoRegistroDiario = idTipoRegistroVacacion;
                        }
                        else
                        {
                            contexto.ResumenHorasTrabajadas.Add(new ResumenHorasTrabajadas
                            {
                                Fk_IdTurno = null,
                                Fk_IdEmpleado = modeldb.Vacaciones.Fk_IdPersonas,
                                CreadoPor = User.Identity.Name,
                                ModificadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                FechaModificacion = DateTime.Now,
                                Observaciones = "Creado por Vacaciones",
                                Estado = true,
                                FechaRegistro = fechaInicialDeCiclo,
                                FechaHoraEntrada = null,
                                FechaHoraSalida = null,
                                FechaHoraEntradaRedondeada = null,
                                FechaHoraSalidaRedondeada = null,
                                JornadaConfirmada = true,
                                Fk_IdTipoRegistroDiario = idTipoRegistroVacacion,

                            });
                        }


                        fechaInicialDeCiclo = fechaInicialDeCiclo.AddDays(1);

                    }

                    if (contexto.SaveChanges() > 0)
                    {
                        return MensajeRespuesta(true, "Autorizar Vacacion", "Vacaciones Aprobadas exitosamente");
                       
                    }
                    else
                    {
                        return MensajeRespuesta(false, "Autorizar Vacacion", "No se pudo aprobar vacaciones");
                    }
                }
                catch (Exception ex)
                {
                    return MensajeException(ex);
                }
            }
        }

        [HttpPost]
        public JsonResult CancelarVacaciones(ListarVacacionesPorPersonaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var idDetalleVacaciones = model.DetalleVacaciones.FirstOrDefault().IdDetalleVacaciones;
                    var modeldb = contexto.DetalleVacaciones.FirstOrDefault(x => x.Pk_IdDetalleVacaciones == idDetalleVacaciones);
                    modeldb.Fk_IdEstadoGeneral = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralCancelado"));
                    modeldb.ModificadoPor = User.Identity.Name;
                    modeldb.FechaModificacion = DateTime.Now;
                    modeldb.Vacaciones.DiasTomados -= model.DetalleVacaciones.FirstOrDefault().DiasATomar;
                    if (contexto.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Message = "Vacaciones Canceladas  Exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Message = "Error al Cancelar las Vacaciones" }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
                }

            }
        }

        [HttpPost]
        public JsonResult DeshabilitarVacaciones(ListarVacacionesPorPersonaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {

                    var idDetalleVacaciones = model.DetalleVacaciones.FirstOrDefault().IdDetalleVacaciones;
                    var modelDb = contexto.DetalleVacaciones.FirstOrDefault(x => x.Pk_IdDetalleVacaciones == idDetalleVacaciones);
                    modelDb.Estado = false;
                    modelDb.ModificadoPor = User.Identity.Name;
                    modelDb.FechaModificacion = DateTime.Now;
                    modelDb.Vacaciones.DiasTomados -= model.DetalleVacaciones.FirstOrDefault().DiasATomar;
                    if (contexto.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Message = "Vacaciones Deshabilitadas  Exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Message = "Error al Deshabilitar las Vacaciones" }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
                }
            }

        }

        [HttpGet]
        public ActionResult Editar(int idDetalleVacaciones)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modeldbDetalleVacaciones = contexto.DetalleVacaciones.FirstOrDefault(x => x.Pk_IdDetalleVacaciones == idDetalleVacaciones);
                var modelEditar = new CrearVacacionesViewModel();
                var idPersona = modeldbDetalleVacaciones.Vacaciones.Fk_IdPersonas;
                modelEditar.DetalleVacaciones = new DetalleVacionesViewModel
                {
                    IdDetalleVacaciones = idDetalleVacaciones,
                    AnioLaboral = modeldbDetalleVacaciones.AnioLaboral,
                    DiasATomar = modeldbDetalleVacaciones.DiasATomar,
                    FechaInicio = modeldbDetalleVacaciones.FechaInicio,
                    FechaFinal = modeldbDetalleVacaciones.FechaFinal,
                    FechaRegreso = modeldbDetalleVacaciones.FechaRegreso,
                    Domingos = modeldbDetalleVacaciones.Domingos,
                    TotalAPagar = modeldbDetalleVacaciones.TotalAPagar,
                    AprobadoPor = modeldbDetalleVacaciones.AprobadoPor,
                    FechaAprobacion = modeldbDetalleVacaciones.FechaAprobacion,
                    Observaciones = modeldbDetalleVacaciones.Observaciones,
                    MontoDiasATomar = modeldbDetalleVacaciones.MontoDiasATomar,
                    MontoDomingos = modeldbDetalleVacaciones.MontoDomingos,
                    VacacionesTrabajadas = (bool)modeldbDetalleVacaciones.VacacionesTrabajadas
                };
                modelEditar.IdVacaciones = modeldbDetalleVacaciones.Fk_IdVacaciones;
                modelEditar.IdPersona = idPersona;
                modelEditar.EsEditar = true;

                var listIdEstadosGenerales = new List<int> { Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralCompletado")), Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralAprobado")) };
                ViewBag.ListarPersonas = contexto.Personas.Where(x => x.Pk_IdPersonas == idPersona).ToList().Select(x => new InfoVacacionesPorEmpleadoViewModel
                {
                    IdEmpleado = x.Pk_IdPersonas,
                    ValueSelect = x.CodigoEmpleado + " | " + x.Nombre + " " + x.Apellido,
                    Nombre = x.Nombre + " " + x.Apellido,
                    AniosLaborales = ObtenerFechasLaborables.GetAniosLaborablesHastaHoy((DateTime)x.FechaContratacion),
                    DiasLaborales = ObtenerFechasLaborables.GetDiasLaborablesHastaHoy((DateTime)x.FechaContratacion),
                    FechaIngreso = (DateTime)x.FechaContratacion,
                    DiasVacacionesTomados = x.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0,
                    DiasDeVacacionesDisponibles = CalculoVacaciones.ObtenerCantidadDiasVacacionesPorAnioLaborado((DateTime)x.FechaContratacion, DateTime.Now) - (x.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0) < 0 ? 0 : CalculoVacaciones.ObtenerCantidadDiasVacacionesPorAnioLaborado((DateTime)x.FechaContratacion, DateTime.Now) - (x.Vacaciones.FirstOrDefault(y => y.Estado)?.DetalleVacaciones?.Where(y => y.Estado && listIdEstadosGenerales.Any(i => i == y.Fk_IdEstadoGeneral))?.Sum(y => y.DiasATomar) ?? 0),
                    DiasDeVacacionesProporcionales = CalculoVacaciones.ObtenerCantidadDiasVacacionesProporcional((DateTime)x.FechaContratacion, DateTime.Now),//(ObtenerFechasLaborables.GetCantidadVacacionesProporcionales((DateTime)x.FechaContratacion) / 360m) * ObtenerFechasLaborables.GetDiasLaborablesHastaHoy(ObtenerFechasLaborables.UltimoAniversario((DateTime)x.FechaContratacion)),
                    SalarioBase = x.HistoricoSueldoPorPersona.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona).Monto,
                    SalarioPromedio = (x.HistoricoSueldoPorPersona.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona).Monto * 14m) / 12m
                }).ToList();

                return View("Crear", modelEditar);
            }
        }

        [HttpPost]
        public JsonResult ImprimirMemoramdum(ListarVacacionesPorPersonaViewModel model)
        {

            try
            {
                var reporte = new VacacionesReport();
                reporte.ConfigureDatasource(model);

                TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
                return Json(new { Estado = true, Message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message });
            }
        }
    }
}