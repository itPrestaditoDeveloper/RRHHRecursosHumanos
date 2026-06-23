using BaseTemplate.Classes;
using BaseTemplate.Classes.Definitions;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Incapacidad;
using BaseTemplate.Reportes.Incapacidades;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoIncapacidades")]
    public class IncapacidadesController : BaseController
    {
        // GET: Incapacidades
        public ActionResult Index()
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                ViewBag.Empleados = GetListEmpleadoParaSelect();
                ViewBag.TiposInstitucionesMedicas = GetListTipoInstitucionesMedicas();
                ViewBag.TipoPresuncionDeRiesgos = GetListTipoPresuncionDeRiesgos(); 
                return View();
            }
        }

        public ActionResult Crear()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var ListaEmpleadosSelect = GetListEmpleadoParaSelect();
                ViewBag.ListarPersonas = contexto.Personas.Where(x =>x.ContratoEspecial==UserConfigurationManager.ConAccesoContratoEspecial && x.EstadoPersona && x.EstadoContrato && x.FechaContratacion != null).ToList().Select(x => new InfoPersonasIncapacidadViewModel
                {
                    IdPersona = x.Pk_IdPersonas,
                    NombrePersona = x.Nombre + " " + x.Apellido,
                    ValueSelect = ListaEmpleadosSelect.FirstOrDefault(i => i.Value == x.Pk_IdPersonas.ToString()).Text,
                    FechaIngreso = (DateTime)x.FechaContratacion,
                    SalarioBase = x.HistoricoSueldoPorPersona?.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0,
                    Puesto = x.HistoricoPuestoPorPersona?.FirstOrDefault(i => i.EstadoHistorialPuestoPorPersona)?.CargoLaboral.DescripcionCargoLaboral ?? ""
                }).ToList();
                ViewBag.ListarTipoInstitucionMedica = contexto.TipoInstitucionMedica.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoInstitucionMedica.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.ListarTipoPresucionDeRiesgos = contexto.TipoPresuncionDeRiesgo.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoPresuncionDeRiesgo.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.IdInstitucionPrivada = Convert.ToInt32(GetConfiguracion("TipoInstitucionMedica_IdMedicoPrivado"));
                ViewBag.SalarioMinimo = GetConfiguracion("SALARIO_MINIMO");
                ViewBag.DiasDeIncapacidadAlCienPorciento = GetConfiguracion("DIASDEINCAPACIDAD_CIENPORCIENTO");
                ViewBag.PorcentajePagoEmpresa = Convert.ToDecimal(GetConfiguracion("PORCENTAJE_PAGOINCAPACIDAD_EMPRESA")) / 100m;
                return View(new ListarIncapacidadesViewModel { FechaInicioPorCheque = DateTime.Now, FechaInicio = DateTime.Now, FechaFinal = DateTime.Now });
            }
        }


        [HttpGet]
        public JsonResult GetFechaFinalIncapacidades(DateTime FechaInicial, int DiasATomar)
        {
            return Json(new { FechaFinal = FechaInicial.AddDays(DiasATomar - 1), FechaRegreso = FechaInicial.AddDays(DiasATomar) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Crear(ListarIncapacidadesViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {

                try
                {
                  
                    if (model.IdIncapacidades == 0)
                    {
                        var ResultadoFechaDisponible = ObtenerFechasLaborables.ValidarRangoDeFechasDisponiblesParaSolicitud(model.IdPersona, TipoRegistroDiarioDefinition.Incapacidad, model.FechaInicio, model.FechaRegreso);
                        if (!ResultadoFechaDisponible.Resultado) return Json(new { Estado = false, Message = ResultadoFechaDisponible.Mensaje }, JsonRequestBehavior.AllowGet);

                        var estadoGeneral = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralPendiente"));
                        var modelDb = new Incapacidades
                        {
                            Fk_IdPersonas = model.IdPersona,
                            Fk_IdTipoPresuncionDeRiesgo = model.IdTipoPresuncionDeRiesgos,
                            Fk_IdTipoInstitucionMedica = model.IdTipoInstitucionMedica,
                            CantidadDias = model.CantidadDias,
                            FechaInicio = model.FechaInicio,
                            FechaFinal = model.FechaFinal,
                            FechaRegreso = model.FechaRegreso,
                            Motivo = model.Motivo,
                            EsDictamen = model.EsDictamen,
                            RefrendadaPorIHSS = model.RefrendadaPorIHSS,
                            EmpresaPaga__Porcentaje100 = model.EmpresaPaga_Porcentaje100,
                            MontoDias_Porcentaje100 = model.MontoDias_Porcentaje100,
                            MontoSueldoSegunLey_Porcentaje34 = model.MontoSueldoSegunLey_Porcentaje34,
                            MontoExcedenteDeSalario = model.MontoExcedenteDeSalario,
                            TotalAPagarEmpresa = model.TotalAPagarEmpresa,
                            MontoSueldoSegunLey_Porcentaje66 = model.MontoSueldoSegunLey_Porcentaje66,
                            TotalAPagar_Porcentaje100 = model.TotalAPagar_Porcentaje100,
                            MontoPagoDiario = model.MontoPagoDiario,
                            PagoPorCheque = model.PagoPorCheque,
                            CantidadDeCuotasPorCheque = model.CantidadDeCuotas,
                            TotalAPagarPorCheque = model.TotalAPagarPorCheque,
                            FechaInicioPorCheque = model.FechaInicioPorCheque,
                            Fk_IdEstadoGeneral = estadoGeneral,
                            Estado = true,
                            CreadoPor = User.Identity.Name,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = User.Identity.Name,
                            FechaModificacion = DateTime.Now
                        };

                        if(model.DocumentosPorIncapacidad != null)
                        {
                            model.DocumentosPorIncapacidad.ForEach(x =>
                            {
                                modelDb.DocumentosPorIncapacidad.Add(new DocumentosPorIncapacidad
                                {
                                    Documento = Convert.FromBase64String(x.SerieDocumento),
                                    Descripcion = x.Descripcion,
                                    CreadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    ModificadoPor = User.Identity.Name,
                                    FechaModificacion = DateTime.Now,
                                    Estado = true
                                });
                            });
                        }

                        CrearDiasDeIncapacidad(model, modelDb, contexto);

                        contexto.Incapacidades.Add(modelDb);

                    }
                    ////////Editar Incapacidad
                    else
                    {
                        var modelDb = contexto.Incapacidades.FirstOrDefault(i => i.Pk_IdIncapacidades == model.IdIncapacidades);

                        if (modelDb.FechaInicio.Date != model.FechaInicio.Date || modelDb.FechaRegreso.Date != model.FechaRegreso.Date)
                        {
                            var ResultadoFechaDisponible2 = ObtenerFechasLaborables.ValidarRangoDeFechasDisponiblesParaSolicitud(model.IdPersona, TipoRegistroDiarioDefinition.Incapacidad, model.FechaInicio, model.FechaRegreso, modelDb?.Pk_IdIncapacidades);
                            if (!ResultadoFechaDisponible2.Resultado)
                                return Json(new { Estado = false, Message = ResultadoFechaDisponible2.Mensaje }, JsonRequestBehavior.AllowGet);
                           
                        }


                        modelDb.Fk_IdTipoPresuncionDeRiesgo = model.IdTipoPresuncionDeRiesgos;
                        modelDb.Fk_IdTipoInstitucionMedica = model.IdTipoInstitucionMedica;
                        modelDb.CantidadDias = model.CantidadDias;
                        modelDb.FechaInicio = model.FechaInicio;
                        modelDb.FechaFinal = model.FechaFinal;
                        modelDb.FechaRegreso = model.FechaRegreso;
                        modelDb.Motivo = model.Motivo;
                        modelDb.EsDictamen = model.EsDictamen;
                        modelDb.RefrendadaPorIHSS = model.RefrendadaPorIHSS;
                        modelDb.EmpresaPaga__Porcentaje100 = model.EmpresaPaga_Porcentaje100;
                        modelDb.MontoDias_Porcentaje100 = model.MontoDias_Porcentaje100;
                        modelDb.MontoSueldoSegunLey_Porcentaje34 = model.MontoSueldoSegunLey_Porcentaje34;
                        modelDb.MontoExcedenteDeSalario = model.MontoExcedenteDeSalario;
                        modelDb.TotalAPagarEmpresa = model.TotalAPagarEmpresa;
                        modelDb.MontoSueldoSegunLey_Porcentaje66 = model.MontoSueldoSegunLey_Porcentaje66;
                        modelDb.TotalAPagar_Porcentaje100 = model.TotalAPagar_Porcentaje100;
                        modelDb.MontoPagoDiario = model.MontoPagoDiario;
                        modelDb.PagoPorCheque = model.PagoPorCheque;
                        modelDb.CantidadDeCuotasPorCheque = model.CantidadDeCuotas;
                        modelDb.TotalAPagarPorCheque = model.TotalAPagarPorCheque;
                        modelDb.FechaInicioPorCheque = model.FechaInicioPorCheque;
                        modelDb.ModificadoPor = User.Identity.Name;
                        modelDb.FechaModificacion = DateTime.Now;

                      
                        modelDb.DocumentosPorIncapacidad.Where(i=>i.Estado).ToList().ForEach(x =>
                        {
                            if(!model.DocumentosPorIncapacidad.Any(i=>i.IdDocumentosPorIncapacidad == x.Pk_IdDocumentosPorIncapacidad))
                            {
                                x.Estado = false;
                                x.ModificadoPor = User.Identity.Name;
                                x.FechaModificacion = DateTime.Now;
                            }
                        });

                        if (model.DocumentosPorIncapacidad != null)
                        {
                            model.DocumentosPorIncapacidad.Where(i => i.IdDocumentosPorIncapacidad == 0).ToList().ForEach(i =>
                            {
                                modelDb.DocumentosPorIncapacidad.Add(new DocumentosPorIncapacidad
                                {
                                    Documento = Convert.FromBase64String(i.SerieDocumento),
                                    Descripcion = i.Descripcion,
                                    CreadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    ModificadoPor = User.Identity.Name,
                                    FechaModificacion = DateTime.Now,
                                    Estado = true
                                });
                            });

                        }


                        modelDb.DiasPorIncapacidad.Where(x => x.Estado).ToList().ForEach(x => {
                            x.Estado = false;
                            x.ModificadoPor = User.Identity.Name;
                            x.FechaModificacion = DateTime.Now;
                        });

                        CrearDiasDeIncapacidad(model, modelDb, contexto);
                    }

                    if (contexto.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Message = "Incapacidad Editada Exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = true, Message = "Error al Editar la Incapacidad" }, JsonRequestBehavior.AllowGet);
                    }

                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }


        public void CrearDiasDeIncapacidad(ListarIncapacidadesViewModel model, Incapacidades modelDb, CoreRecursosHumanosEntities contexto)
        {
            var persona = contexto.Personas.Find(model.IdPersona);
            var sueldoBase = persona.HistoricoSueldoPorPersona?.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0;
            var sueldoMinimo = ConfiguracionesManager.GetConfiguracionDecimal("SALARIO_MINIMO");
            var DiasDeIncapacidadAlCienPorciento = ConfiguracionesManager.GetConfiguracionId("DIASDEINCAPACIDAD_CIENPORCIENTO");
            var PorcentajePagoEmpresa = ConfiguracionesManager.GetConfiguracionDecimal("PORCENTAJE_PAGOINCAPACIDAD_EMPRESA");
            var PorcentajePagoIHSS = 100m - PorcentajePagoEmpresa;
            var fechaInicialDeCiclo = model.FechaInicio;
            for (var i = 1; i <= model.CantidadDias; i++)
            {
                var montoEmpresaDiario = i <= DiasDeIncapacidadAlCienPorciento ? sueldoBase / 30 : (sueldoMinimo / 30) * PorcentajePagoEmpresa / 100;
                var montoIHSSDiario = i <= DiasDeIncapacidadAlCienPorciento ? 0 : (sueldoMinimo / 30) * PorcentajePagoIHSS / 100;
                var montoExcedenteDiario = i <= DiasDeIncapacidadAlCienPorciento ? 0 : (sueldoBase / 30) - (sueldoMinimo / 30);


                modelDb.DiasPorIncapacidad.Add(new DiasPorIncapacidad
                {
                    FechaIncapacidad = fechaInicialDeCiclo,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                    Estado = true,
                    Confirmado = false,
                    FuePagado = false,
                    Fk_IdIncapacidad = modelDb.Pk_IdIncapacidades,
                    MontoAPagarEmpresa =decimal.Round(montoEmpresaDiario + (montoExcedenteDiario < 0 ? 0m : montoExcedenteDiario),2),
                    MontoAPagarSeguro = decimal.Round(montoIHSSDiario,2)
                });

                fechaInicialDeCiclo = fechaInicialDeCiclo.AddDays(1);

            }
        }

        [HttpGet]
        public JsonResult GetListIncapacidades()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var IdEstadoAprobado = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralAprobado"));
                var IdEstadoCancelado = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralCancelado"));
                var listModel = contexto.Incapacidades.Where(x=> x.Personas.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial).Select(x => new ListarIncapacidadesViewModel
                {
                    IdIncapacidades = x.Pk_IdIncapacidades,
                    CodigoEmpleado = x.Personas.CodigoEmpleado ?? 0,
                    NombreEmpleado = x.Personas.Nombre + " " + x.Personas.Apellido,
                    InstitucionMedica = x.TipoInstitucionMedica.Descripcion,
                    PresuncionDeRiesgos = x.TipoPresuncionDeRiesgo.Descripcion,
                    CantidadDias = x.CantidadDias,
                    FechaInicio = x.FechaInicio,
                    FechaFinal = x.FechaFinal,
                    FechaRegreso = x.FechaRegreso,
                    EstadoGeneral = x.EstadoGeneral.Descripcion,
                    EstadoIncapacidad = x.Estado,
                    EsEstadoAprobado = x.Fk_IdEstadoGeneral == IdEstadoAprobado,
                    EsEstadoCancelado = x.Fk_IdEstadoGeneral == IdEstadoCancelado,
                    Motivo = x.Motivo,
                    AprobadoPor = x.AprobadoPor,
                    CantidadDeCuotas = x.CantidadDeCuotasPorCheque ?? 0,
                    
                }).ToList();
                var respuesta = Json(listModel, JsonRequestBehavior.AllowGet);
                respuesta.MaxJsonLength = Int32.MaxValue;
                return respuesta;
            }
        }

        [HttpGet]
        public ActionResult Editar(int idIncapacidades)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Incapacidades.FirstOrDefault(x => x.Pk_IdIncapacidades == idIncapacidades);
                var ListaEmpleadosSelect = GetListEmpleadoParaSelect();
                ViewBag.ListarPersonas = contexto.Personas.Where(x =>x.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial && x.EstadoPersona && x.EstadoContrato && x.FechaContratacion != null && x.Pk_IdPersonas == modelDb.Fk_IdPersonas).ToList().Select(x => new InfoPersonasIncapacidadViewModel
                {
                    IdPersona = x.Pk_IdPersonas,
                    NombrePersona = x.Nombre + " " + x.Apellido,
                    ValueSelect = ListaEmpleadosSelect.FirstOrDefault(i => i.Value == x.Pk_IdPersonas.ToString()).Text,
                    FechaIngreso = (DateTime)x.FechaContratacion,
                    SalarioBase = x.HistoricoSueldoPorPersona?.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0,
                    Puesto = x.HistoricoPuestoPorPersona?.FirstOrDefault(i => i.EstadoHistorialPuestoPorPersona)?.CargoLaboral.DescripcionCargoLaboral ?? ""
                }).ToList();
                ViewBag.ListarTipoInstitucionMedica = contexto.TipoInstitucionMedica.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoInstitucionMedica.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.ListarTipoPresucionDeRiesgos = contexto.TipoPresuncionDeRiesgo.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoPresuncionDeRiesgo.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.IdInstitucionPrivada = Convert.ToInt32(GetConfiguracion("TipoInstitucionMedica_IdMedicoPrivado"));
                ViewBag.SalarioMinimo = GetConfiguracion("SALARIO_MINIMO");
                ViewBag.DiasDeIncapacidadAlCienPorciento = GetConfiguracion("DIASDEINCAPACIDAD_CIENPORCIENTO");
                ViewBag.PorcentajePagoEmpresa = Convert.ToDecimal(GetConfiguracion("PORCENTAJE_PAGOINCAPACIDAD_EMPRESA")) / 100m;

                var model = new ListarIncapacidadesViewModel
                {
                    IdIncapacidades = modelDb.Pk_IdIncapacidades,
                    IdPersona = modelDb.Fk_IdPersonas,
                    IdTipoPresuncionDeRiesgos = modelDb.Fk_IdTipoPresuncionDeRiesgo,
                    IdTipoInstitucionMedica = modelDb.Fk_IdTipoInstitucionMedica,
                    CantidadDias = modelDb.CantidadDias,
                    FechaInicio = modelDb.FechaInicio,
                    FechaFinal = modelDb.FechaFinal,
                    FechaRegreso = modelDb.FechaRegreso,
                    Motivo = modelDb.Motivo,
                    EsDictamen = modelDb.EsDictamen,
                    RefrendadaPorIHSS = modelDb.RefrendadaPorIHSS,
                    EmpresaPaga_Porcentaje100 = modelDb.EmpresaPaga__Porcentaje100,
                    MontoDias_Porcentaje100 = modelDb.MontoDias_Porcentaje100,
                    MontoSueldoSegunLey_Porcentaje34 = modelDb.MontoSueldoSegunLey_Porcentaje34,
                    MontoExcedenteDeSalario = modelDb.MontoExcedenteDeSalario,
                    TotalAPagarEmpresa = modelDb.TotalAPagarEmpresa,
                    MontoSueldoSegunLey_Porcentaje66 = modelDb.MontoSueldoSegunLey_Porcentaje66,
                    MontoPagoDiario = modelDb.MontoPagoDiario,
                    PagoPorCheque = modelDb.PagoPorCheque,
                    CantidadDiasPorCheque = 0,
                    TotalAPagarPorCheque = Convert.ToDecimal(modelDb.TotalAPagarPorCheque),
                    FechaInicioPorCheque = Convert.ToDateTime(modelDb.FechaInicioPorCheque),
                    IdEstadoGeneral = modelDb.Fk_IdEstadoGeneral,
                    EstadoIncapacidad = true,
                    CantidadDeCuotas = Convert.ToInt32(modelDb.CantidadDeCuotasPorCheque),
                    CuotaPorPlanilla = modelDb.CantidadDeCuotasPorCheque > 0 ? Convert.ToDecimal(modelDb.TotalAPagarPorCheque) / Convert.ToDecimal(modelDb.CantidadDeCuotasPorCheque) : 0m,
                    //DocumentosPorIncapacidad = modelDb.DocumentosPorIncapacidad.Where(i => i.Estado).Select(o => new ListDocumentosPorIncapacidadViewModel
                    //{
                    //    Download = "data:application/octet-stream;base64," + Convert.ToBase64String(o.Documento),
                    //    Base64 = Convert.ToBase64String(o.Documento),
                    //    SerieDocumento = "data:image/gif;base64," + Convert.ToBase64String(o.Documento),
                    //    Descripcion = o.Descripcion,
                    //    Estado = true,
                    //    IdDocumentosPorIncapacidad = o.Pk_IdDocumentosPorIncapacidad,
                    //}).ToList()
                };

                return View("Crear", model);
            }
        }


        public JsonResult ObtenerDocumentosPorIncapacidad(int idIncapacidad)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Incapacidades.FirstOrDefault(x => x.Pk_IdIncapacidades == idIncapacidad);

                var documentos = modelDb?.DocumentosPorIncapacidad?.ToList() ?? new List<DocumentosPorIncapacidad>();

                var lista = documentos.Where(i => i.Estado).Select(o => new ListDocumentosPorIncapacidadViewModel
                {
                    Download = "data:application/octet-stream;base64," + Convert.ToBase64String(o.Documento),
                    Base64 = Convert.ToBase64String(o.Documento),
                    SerieDocumento = "data:image/gif;base64," + Convert.ToBase64String(o.Documento),
                    Descripcion = o.Descripcion,
                    Estado = true,
                    IdDocumentosPorIncapacidad = o.Pk_IdDocumentosPorIncapacidad,
                }).ToList();

                var respuesta = Json(lista, JsonRequestBehavior.AllowGet);
                respuesta.MaxJsonLength = Int32.MaxValue;
                return respuesta;
            }
        }

        //[HttpGet]
        //public ActionResult Editar(int idIncapacidades)
        //{
        //    using (var contexto = new CoreRecursosHumanosEntities())
        //    {
        //        var modelDb = contexto.Incapacidades.FirstOrDefault(x => x.Pk_IdIncapacidades == idIncapacidades);
        //        var ListaEmpleadosSelect = GetListEmpleadoParaSelect();
        //        ViewBag.ListarPersonas = contexto.Personas.Where(x =>x.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial && x.EstadoPersona && x.EstadoContrato && x.FechaContratacion != null && x.Pk_IdPersonas == modelDb.Fk_IdPersonas).ToList().Select(x => new InfoPersonasIncapacidadViewModel
        //        {
        //            IdPersona = x.Pk_IdPersonas,
        //            NombrePersona = x.Nombre + " " + x.Apellido,
        //            ValueSelect = ListaEmpleadosSelect.FirstOrDefault(i => i.Value == x.Pk_IdPersonas.ToString()).Text,
        //            FechaIngreso = (DateTime)x.FechaContratacion,
        //            SalarioBase = x.HistoricoSueldoPorPersona?.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0,
        //            Puesto = x.HistoricoPuestoPorPersona?.FirstOrDefault(i => i.EstadoHistorialPuestoPorPersona)?.CargoLaboral1.DescripcionCargoLaboral ?? ""
        //        }).ToList();
        //        ViewBag.ListarTipoInstitucionMedica = contexto.TipoInstitucionMedica.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoInstitucionMedica.ToString(), Text = x.Descripcion }).ToList();
        //        ViewBag.ListarTipoPresucionDeRiesgos = contexto.TipoPresuncionDeRiesgo.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoPresuncionDeRiesgo.ToString(), Text = x.Descripcion }).ToList();
        //        ViewBag.IdInstitucionPrivada = Convert.ToInt32(GetConfiguracion("TipoInstitucionMedica_IdMedicoPrivado"));
        //        ViewBag.SalarioMinimo = GetConfiguracion("SALARIO_MINIMO");
        //        ViewBag.DiasDeIncapacidadAlCienPorciento = GetConfiguracion("DIASDEINCAPACIDAD_CIENPORCIENTO");
        //        ViewBag.PorcentajePagoEmpresa = Convert.ToDecimal(GetConfiguracion("PORCENTAJE_PAGOINCAPACIDAD_EMPRESA")) / 100m;

        //        var model = new ListarIncapacidadesViewModel
        //        {
        //            IdIncapacidades = modelDb.Pk_IdIncapacidades,
        //            IdPersona = modelDb.Fk_IdPersonas,
        //            IdTipoPresuncionDeRiesgos = modelDb.Fk_IdTipoPresuncionDeRiesgo,
        //            IdTipoInstitucionMedica = modelDb.Fk_IdTipoInstitucionMedica,
        //            CantidadDias = modelDb.CantidadDias,
        //            FechaInicio = modelDb.FechaInicio,
        //            FechaFinal = modelDb.FechaFinal,
        //            FechaRegreso = modelDb.FechaRegreso,
        //            Motivo = modelDb.Motivo,
        //            EsDictamen = modelDb.EsDictamen,
        //            RefrendadaPorIHSS = modelDb.RefrendadaPorIHSS,
        //            EmpresaPaga_Porcentaje100 = modelDb.EmpresaPaga__Porcentaje100,
        //            MontoDias_Porcentaje100 = modelDb.MontoDias_Porcentaje100,
        //            MontoSueldoSegunLey_Porcentaje34 = modelDb.MontoSueldoSegunLey_Porcentaje34,
        //            MontoExcedenteDeSalario = modelDb.MontoExcedenteDeSalario,
        //            TotalAPagarEmpresa = modelDb.TotalAPagarEmpresa,
        //            MontoSueldoSegunLey_Porcentaje66 = modelDb.MontoSueldoSegunLey_Porcentaje66,
        //            MontoPagoDiario = modelDb.MontoPagoDiario,
        //            PagoPorCheque = modelDb.PagoPorCheque,
        //            CantidadDiasPorCheque = 0,
        //            TotalAPagarPorCheque = Convert.ToDecimal(modelDb.TotalAPagarPorCheque),
        //            FechaInicioPorCheque = Convert.ToDateTime(modelDb.FechaInicioPorCheque),
        //            IdEstadoGeneral = modelDb.Fk_IdEstadoGeneral,
        //            EstadoIncapacidad = true,
        //            CantidadDeCuotas = Convert.ToInt32(modelDb.CantidadDeCuotasPorCheque),
        //            CuotaPorPlanilla = Convert.ToDecimal(modelDb.TotalAPagarPorCheque) / Convert.ToDecimal(modelDb.CantidadDeCuotasPorCheque),
        //            DocumentosPorIncapacidad = modelDb.DocumentosPorIncapacidad.Where(i => i.Estado).Select(o => new ListDocumentosPorIncapacidadViewModel
        //            {
        //                Download = "data:application/octet-stream;base64," + Convert.ToBase64String(o.Documento),
        //                Base64 = Convert.ToBase64String(o.Documento),
        //                SerieDocumento = "data:image/gif;base64," + Convert.ToBase64String(o.Documento),
        //                Descripcion = o.Descripcion,
        //                Estado = true,
        //                IdDocumentosPorIncapacidad = o.Pk_IdDocumentosPorIncapacidad,
        //            }).ToList()
        //        };

        //        return View("Crear", model);
        //    }
        //}

        [HttpPost]
        public JsonResult DeshabilitarIncapacidad(ListarIncapacidadesViewModel model)
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                try {
                    var modelDb = contexto.Incapacidades.FirstOrDefault(i => i.Pk_IdIncapacidades == model.IdIncapacidades);
                    modelDb.Estado = false;
                    modelDb.ModificadoPor = User.Identity.Name;
                    modelDb.FechaModificacion = DateTime.Now;
                    modelDb.DocumentosPorIncapacidad.Where(x => x.Estado).ToList().ForEach(x =>
                    {
                        x.Estado = false;
                        x.ModificadoPor = User.Identity.Name;
                        x.FechaModificacion = DateTime.Now;
                    });
                    if(contexto.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Message = "Incapacidad deshabilitada exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Message = "No se pudo deshabilitar la incapacidad" }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message });
                }
                
            }
        }

        [HttpPost]
        public ActionResult AutorizacionIncapacidad(ListarIncapacidadesViewModel model)
        {
            return PartialView(model);
        }

        [HttpPost]
        public JsonResult AprobarIncapacidad(ListarIncapacidadesViewModel model)
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                try {
                    var idIncapacidad = model.IdIncapacidades;
                    var modeldb = contexto.Incapacidades.FirstOrDefault(i => i.Pk_IdIncapacidades == idIncapacidad);
                    modeldb.FechaAprobacion = DateTime.Now;
                    modeldb.AprobadoPor = model.AprobadoPor;
                    modeldb.Fk_IdEstadoGeneral = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralAprobado"));
                    modeldb.ModificadoPor = User.Identity.Name;
                    modeldb.FechaModificacion = DateTime.Now;
                    var idTipoRegistroIncapacidad = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdIncapacidad");

                    modeldb.DiasPorIncapacidad.Where(x => x.Estado).ToList().ForEach(x => {

                        x.Confirmado=true;
                        var RegistroDiaTrabajado = x.Incapacidades.Personas.ResumenHorasTrabajadas.FirstOrDefault(z => z.Estado && !z.ConsideradoEnPlanilla__ && z.FechaRegistro.Date == x.FechaIncapacidad);
                        if (RegistroDiaTrabajado != null)
                        {
                            RegistroDiaTrabajado.JornadaConfirmada = true;
                            RegistroDiaTrabajado.Fk_IdTipoRegistroDiario = idTipoRegistroIncapacidad;
                        }
                        else
                        {
                            contexto.ResumenHorasTrabajadas.Add(new ResumenHorasTrabajadas
                            {
                                Fk_IdTurno = null,
                                Fk_IdEmpleado = modeldb.Fk_IdPersonas,
                                CreadoPor = User.Identity.Name,
                                ModificadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                FechaModificacion = DateTime.Now,
                                Observaciones = "Creado por Incapacidad",
                                Estado = true,
                                FechaRegistro = x.FechaIncapacidad,
                                FechaHoraEntrada = null,
                                FechaHoraSalida = null,
                                FechaHoraEntradaRedondeada = null,
                                FechaHoraSalidaRedondeada = null,
                                JornadaConfirmada = true,
                                Fk_IdTipoRegistroDiario = idTipoRegistroIncapacidad
                            });
                        }
                    });



                    if (contexto.SaveChanges() > 0)
                    {
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }
                   
                }
                catch (Exception ex)
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpPost]
        public JsonResult CancelarIncapacidad(ListarIncapacidadesViewModel model)
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                try {
                    var idIncapacidad = model.IdIncapacidades;
                    var modeldb = contexto.Incapacidades.FirstOrDefault(i => i.Pk_IdIncapacidades == idIncapacidad);
                    modeldb.Fk_IdEstadoGeneral = Convert.ToInt32(GetConfiguracion("EstadoGeneral_IdEstadoGeneralCancelado"));
                    modeldb.ModificadoPor = User.Identity.Name;
                    modeldb.FechaModificacion = DateTime.Now;

                    if (contexto.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Message = "Incapacidad Cancelada Exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Message = "Error al Cancelar la Incapacidad" }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpPost]
        public ActionResult InformacionDeIncapacidad(ListarIncapacidadesViewModel model)
        {
            return PartialView(model);
        }

        [HttpPost]
        public JsonResult GetReporteIncapacidades(List<ListarIncapacidadesViewModel> List)
        {
            try
            {
                Stream reportStream = null;

                using (var report = new IncapacidadesReport())
                {
                    report.ConfigureDatasource(List);
                    reportStream = report.GetReportStream(ExportFormatType.PortableDocFormat);
                }

                TempData["CrystalReportSource"] = reportStream;
                return Json(new { Estado = true, Message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message });
            }
        }


        [HttpPost]
        public JsonResult GetReporteIncapacidadesExcel(List<ListarIncapacidadesViewModel> List)
        {
            try
            {
                Stream reportStream = null;

                using (var report = new IncapacidadesReport())
                {
                    report.ConfigureDatasource(List);
                    reportStream = report.GetReportStream(ExportFormatType.Excel);
                }

                TempData["CrystalReportSource"] = reportStream;
                return Json(new { Estado = true, Message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Estado = false, Message = ex.Message ?? ex.InnerException.Message });
            }
        }

        public ActionResult VerInformacion(int idIncapacidades)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Incapacidades.FirstOrDefault(x => x.Pk_IdIncapacidades == idIncapacidades);
                var ListaEmpleadosSelect = GetListEmpleadoParaSelect();
                ViewBag.ListarPersonas = contexto.Personas.Where(x => x.EstadoPersona && x.EstadoContrato && x.FechaContratacion != null && x.Pk_IdPersonas == modelDb.Fk_IdPersonas).ToList().Select(x => new InfoPersonasIncapacidadViewModel
                {
                    IdPersona = x.Pk_IdPersonas,
                    NombrePersona = x.Nombre + " " + x.Apellido,
                    ValueSelect = ListaEmpleadosSelect.FirstOrDefault(i => i.Value == x.Pk_IdPersonas.ToString()).Text,
                    FechaIngreso = (DateTime)x.FechaContratacion,
                    SalarioBase = x.HistoricoSueldoPorPersona?.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona)?.Monto ?? 0,
                    Puesto = x.HistoricoPuestoPorPersona?.FirstOrDefault(i => i.EstadoHistorialPuestoPorPersona)?.CargoLaboral.DescripcionCargoLaboral ?? ""
                }).ToList();
                ViewBag.ListarTipoInstitucionMedica = contexto.TipoInstitucionMedica.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoInstitucionMedica.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.ListarTipoPresucionDeRiesgos = contexto.TipoPresuncionDeRiesgo.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoPresuncionDeRiesgo.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.IdInstitucionPrivada = Convert.ToInt32(GetConfiguracion("TipoInstitucionMedica_IdMedicoPrivado"));
                ViewBag.SalarioMinimo = GetConfiguracion("SALARIO_MINIMO");
                ViewBag.DiasDeIncapacidadAlCienPorciento = GetConfiguracion("DIASDEINCAPACIDAD_CIENPORCIENTO");
                ViewBag.PorcentajePagoEmpresa = Convert.ToDecimal(GetConfiguracion("PORCENTAJE_PAGOINCAPACIDAD_EMPRESA")) / 100m;

                var model = new ListarIncapacidadesViewModel
                {
                    IdIncapacidades = modelDb.Pk_IdIncapacidades,
                    IdPersona = modelDb.Fk_IdPersonas,
                    IdTipoPresuncionDeRiesgos = modelDb.Fk_IdTipoPresuncionDeRiesgo,
                    IdTipoInstitucionMedica = modelDb.Fk_IdTipoInstitucionMedica,
                    CantidadDias = modelDb.CantidadDias,
                    FechaInicio = modelDb.FechaInicio,
                    FechaFinal = modelDb.FechaFinal,
                    FechaRegreso = modelDb.FechaRegreso,
                    Motivo = modelDb.Motivo,
                    EsDictamen = modelDb.EsDictamen,
                    RefrendadaPorIHSS = modelDb.RefrendadaPorIHSS,
                    EmpresaPaga_Porcentaje100 = modelDb.EmpresaPaga__Porcentaje100,
                    MontoDias_Porcentaje100 = modelDb.MontoDias_Porcentaje100,
                    MontoSueldoSegunLey_Porcentaje34 = modelDb.MontoSueldoSegunLey_Porcentaje34,
                    MontoExcedenteDeSalario = modelDb.MontoExcedenteDeSalario,
                    TotalAPagarEmpresa = modelDb.TotalAPagarEmpresa,
                    MontoSueldoSegunLey_Porcentaje66 = modelDb.MontoSueldoSegunLey_Porcentaje66,
                    MontoPagoDiario = modelDb.MontoPagoDiario,
                    PagoPorCheque = modelDb.PagoPorCheque,
                    CantidadDiasPorCheque = 0,
                    TotalAPagarPorCheque = Convert.ToDecimal(modelDb.TotalAPagarPorCheque),
                    FechaInicioPorCheque = Convert.ToDateTime(modelDb.FechaInicioPorCheque),
                    IdEstadoGeneral = modelDb.Fk_IdEstadoGeneral,
                    EstadoIncapacidad = true,
                    CantidadDeCuotas = Convert.ToInt32(modelDb.CantidadDeCuotasPorCheque),
                    CuotaPorPlanilla = Convert.ToDecimal(modelDb.TotalAPagarPorCheque) / (Convert.ToDecimal(modelDb.CantidadDeCuotasPorCheque) == 0 ? 1 : Convert.ToDecimal(modelDb.CantidadDeCuotasPorCheque)),
                    DocumentosPorIncapacidad = modelDb.DocumentosPorIncapacidad.Where(i => i.Estado).Select(o => new ListDocumentosPorIncapacidadViewModel
                    {
                        Download = "data:application/octet-stream;base64," + Convert.ToBase64String(o.Documento),
                        Base64 = Convert.ToBase64String(o.Documento),
                        SerieDocumento = "data:image/gif;base64," + Convert.ToBase64String(o.Documento),
                        Descripcion = o.Descripcion,
                        Estado = true,
                        IdDocumentosPorIncapacidad = o.Pk_IdDocumentosPorIncapacidad,
                    }).ToList(),
                    Vista = true
                };

                return View("Crear", model);
            }
        }

    }
}