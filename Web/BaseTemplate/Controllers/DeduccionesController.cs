using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Deducciones;
using BaseTemplate.Models.Ingresos;
using BaseTemplate.Models.Persona;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class DeduccionesController : BaseController
    {
        // GET: Deducciones
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetListaDeducciones()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var jsonResult = Json(contexto.Deducciones.Where(x=>x.EstadoDeduccion).Select(AutoMapper.Mapper.Map<ListarDeduccionesViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }

        [HttpGet]
        public JsonResult GetListaDetalleDeducciones(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var jsonResult = Json(servicematenimientos.GetListDetalleDeduccionesByIdDeduccion(id).Select(AutoMapper.Mapper.Map<ListarDetalleDeduccionesViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                ViewBag.SelectTipoCalculo = contexto.TipoCalculo.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoCalculo.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.SelectVariables = contexto.Variable.Where(x => x.Estado).Select(x => new { Variable = x.Descripcion, Tipo = 1, Monto = x.Monto }).ToList();
                var confIdPlanillaQuincenal = Convert.ToInt32(GetConfiguracion("TipoPlanilla_IdPlanillaQuincenal"));
                ViewBag.SelectTipoPlanilla = contexto.TipoPlanilla.Where(x => x.EstadoTipoPlanilla).ToList().Select(x => new
                {
                    IdTipoPlanilla = x.Pk_IdTipoPlanilla,
                    Planilla = x.Descripcion,
                    RecurrenciaMaxima = (confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ? 2 : 4),
                    Recurrencia = 0,
                    NumeroPlanilla = (confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ? Enumerable.Range(1, 2).Select(y => new { Estado = false, Posicion = y }).ToList() : Enumerable.Range(1, 5).Select(y => new { Estado = false, Posicion = y }).ToList()),
                    FechaFinal = DateTime.Now.AddDays(-DateTime.Now.Day + 1),
                    P1 = true,
                    P2 = true,
                    P3 = confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ?false: true,
                    P4 = confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ? false : true,
                    P5 = confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ? false : true,
                }).ToList();//(confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ? [1,2] : [1,2,3,4])


                ViewBag.SelectCuentaContable = contexto.CuentaContablePorPlanilla.Where(z => z.Estado && z.EsDeduccion).Select(z => new SelectListItem { Value = z.IdCuentasContablePorPlanilla.ToString(), Text = z.DescripcionCuentaContable + " (Admin: "+z.CuentaContableAdmin+" , Venta: "+z.CuentaContableVenta+")" }).ToList();

                ViewBag.ValorDevuelto = GetConfiguracion("LabelValorDevuelto");

                return View("../Ingresos/Create", new CrearIngresosViewModel { EsIngreso = false, TituloVentana = "Deducciones" });
            }
        }
        [HttpPost]
        public ActionResult Create(CrearIngresosViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (model.Id == 0) //crear
                    {
                        var modelDb = AutoMapper.Mapper.Map<Deducciones>(model);

                        model.IngresosPorTipoPlanilla.ForEach(i =>
                        {
                            modelDb.DeduccionesPorRecurrenciaTipoPlanilla.Add(new DeduccionesPorRecurrenciaTipoPlanilla
                            {
                                Fk_IdTipoPlanilla = i.IdTipoPlanilla,
                                FechaFinal = i.FechaFinal,
                                Estado = true,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                P1 = i.P1,
                                P2 = i.P2,
                                P3 = i.P3,
                                P4 = i.P4,
                                P5 = i.P5,
                                TotalPlanillasAlMes = Convert.ToInt32(i.P1) + Convert.ToInt32(i.P2) + Convert.ToInt32(i.P3) + Convert.ToInt32(i.P4) + Convert.ToInt32(i.P5),
                            });
                        });

                        contexto.Deducciones.Add(modelDb);
                        if (contexto.SaveChanges() > 0)
                        {
                            return Json(new { Estado = true, Message = "Ingresado Satisfactoriamente" }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { Estado = false, Message = "Error al realizar la Deduccion" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else //editar
                    {
                        if (model.DetalleIngresos == null)
                        {
                            model.DetalleIngresos = new List<CrearDetalleIngresosViewModel>();
                        }
                        var modelDb = contexto.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == model.Id);
                        modelDb.Descripcion = model.Descripcion;
                        modelDb.Leyenda = model.Leyenda;
                        modelDb.ModificadoPor = User.Identity.Name;
                        modelDb.FechaModificacion = DateTime.Now;
                        modelDb.AfectaPlanilla = model.AfectaPlanilla;
                        modelDb.Fk_IdTipoCalculo = model.IdTipoCalculo;
                        modelDb.Monto = model.Monto;
                        modelDb.FormulaResultado = model.FormulaResultado;
                        modelDb.FormulaValorAComparar = model.FormulaValorComparar;
                        modelDb.AplicaSoloUnaVez = model.AplicaSoloUnaVez;
                        modelDb.AsignacionAutomaticaAEmpleado = model.AsignacionAutomaticaAEmpleado;
                        modelDb.Fk_IdCuentasContablePorPlanilla = model.Fk_IdCuentasContablePorPlanilla;

                        modelDb.DetalleDeducciones.Where(x => x.EstadoDetalleDeduccion).ToList().ForEach(d =>
                        {
                            if (model.DetalleIngresos.Any(i => i.IdDetalleIngreso == d.Pk_IdDetalleDeducciones))
                            {
                                var modelDetalleIngresos = model.DetalleIngresos.FirstOrDefault(i => i.IdDetalleIngreso == d.Pk_IdDetalleDeducciones);
                                d.Porcentaje = (modelDetalleIngresos.EsPorcentaje ? modelDetalleIngresos.Porcentaje : 0);
                                d.Monto = (modelDetalleIngresos.EsPorcentaje ? 0 : modelDetalleIngresos.Monto);
                                d.MontoInicial = modelDetalleIngresos.MontoInicial;
                                d.MontoFinal = modelDetalleIngresos.MontoFinal;
                                d.ModificadoPor = User.Identity.Name;
                                d.FechaModificacion = DateTime.Now;
                                modelDetalleIngresos.EstadoDetalleIngreso = true;
                            }
                            else
                            {
                                d.EstadoDetalleDeduccion = false;
                                d.ModificadoPor = User.Identity.Name;
                                d.FechaModificacion = DateTime.Now;
                            }
                        });

                        if (model.DetalleIngresos.Any())
                        {
                            model.DetalleIngresos.Where(x => !x.EstadoDetalleIngreso).ToList().ForEach(x =>
                            {
                                modelDb.DetalleDeducciones.Add(AutoMapper.Mapper.Map<DetalleDeducciones>(x));
                            });
                        }

                        modelDb.DeduccionesPorRecurrenciaTipoPlanilla.Where(x => x.Estado).ToList().ForEach(i =>
                        {
                            if (model.IngresosPorTipoPlanilla.Any(x => x.IdIngresoPorTipoPlanilla == i.Pk_IdDeduccionesPorRecurrenciaTipoPlanilla))
                            {
                                var modelIngresosPorRecurrenciaTipoPlanilla = model.IngresosPorTipoPlanilla.FirstOrDefault(o => o.IdIngresoPorTipoPlanilla == i.Pk_IdDeduccionesPorRecurrenciaTipoPlanilla);
                                i.FechaFinal = modelIngresosPorRecurrenciaTipoPlanilla.FechaFinal;
                                i.ModificadoPor = User.Identity.Name;
                                i.FechaModificacion = DateTime.Now;
                                i.P1 = modelIngresosPorRecurrenciaTipoPlanilla.P1;
                                i.P2 = modelIngresosPorRecurrenciaTipoPlanilla.P2;
                                i.P3 = modelIngresosPorRecurrenciaTipoPlanilla.P3;
                                i.P4 = modelIngresosPorRecurrenciaTipoPlanilla.P4;
                                i.P5 = modelIngresosPorRecurrenciaTipoPlanilla.P5;
                                i.TotalPlanillasAlMes = Convert.ToInt32(i.P1) + Convert.ToInt32(i.P2) + Convert.ToInt32(i.P3) + Convert.ToInt32(i.P4) + Convert.ToInt32(i.P5);
                                modelIngresosPorRecurrenciaTipoPlanilla.EstadoIngresoPorTipoPlanilla = true;
                            }
                            else
                            {
                                i.ModificadoPor = User.Identity.Name;
                                i.FechaModificacion = DateTime.Now;
                                i.Estado = false;
                            }
                        });

                        model.IngresosPorTipoPlanilla.Where(x => !x.EstadoIngresoPorTipoPlanilla).ToList().ForEach(i =>
                        {
                            modelDb.DeduccionesPorRecurrenciaTipoPlanilla.Add(new DeduccionesPorRecurrenciaTipoPlanilla
                            {
                                Fk_IdTipoPlanilla = i.IdTipoPlanilla,
                                FechaFinal = i.FechaFinal,
                                Estado = true,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                P1 = i.P1,
                                P2 = i.P2,
                                P3 = i.P3,
                                P4 = i.P4,
                                P5 = i.P5,
                                TotalPlanillasAlMes = Convert.ToInt32(i.P1) + Convert.ToInt32(i.P2) + Convert.ToInt32(i.P3) + Convert.ToInt32(i.P4) + Convert.ToInt32(i.P5),
                            });
                        });


                        //modelDb.DeduccionesPorTipoPlanilla.Where(x => x.Estado).ToList().ForEach(i =>
                        //{
                        //    if (model.IngresosPorTipoPlanilla.Any(x => x.IdIngresoPorTipoPlanilla == i.Pk_IdDeduccionesPorTipoPlanilla))
                        //    {
                        //        var modelIngresosPorTipoPlanilla = model.IngresosPorTipoPlanilla.FirstOrDefault(o => o.IdIngresoPorTipoPlanilla == i.Pk_IdDeduccionesPorTipoPlanilla);
                        //        i.Recurrencia = modelIngresosPorTipoPlanilla.Recurrencia;
                        //        i.ModificadoPor = User.Identity.Name;
                        //        i.FechaModificacion = DateTime.Now;
                        //        modelIngresosPorTipoPlanilla.EstadoIngresoPorTipoPlanilla = true;
                        //    }
                        //    else
                        //    {
                        //        i.ModificadoPor = User.Identity.Name;
                        //        i.FechaModificacion = DateTime.Now;
                        //        i.Estado = false;
                        //    }
                        //});


                        //model.IngresosPorTipoPlanilla.Where(x => !x.EstadoIngresoPorTipoPlanilla).ToList().ForEach(x =>
                        //{
                        //    modelDb.DeduccionesPorTipoPlanilla.Add(AutoMapper.Mapper.Map<DeduccionesPorTipoPlanilla>(x));
                        //});



                        if (contexto.SaveChanges() > 0)
                        {
                            return Json(new { Estado = true, Message = "Editado Satisfactoriamente" }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { Estado = false, Message = "Error al editar la deduccion" }, JsonRequestBehavior.AllowGet);
                        }
                    }


                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.InnerException?.Message ?? ex.Message });
                }
            }
        }

        [HttpPost]
        public JsonResult Deshabilitar(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == id);
                //if (modelDb.DeduccionesPorPersona.Any(i => i.EstadoDeduccionesPorPersona) || modelDb.DeduccionesAplicaSoloUnaVezPorPersona.Any(i => i.Estado) || modelDb.DeduccionesPorDetallePlanilla.Any(i => i.Estado))
                //{
                //    return MensajeRespuesta(false, "Deshabilitar Deduccion", "No es permitido deshabilitar la deduccion porque tiene relacion con otros registros");
                //}

                modelDb.EstadoDeduccion = false;
                modelDb.FechaModificacion = DateTime.Now;
                modelDb.ModificadoPor = User.Identity.Name;
                //modelDb.DetalleDeducciones.Where(x => x.EstadoDetalleDeduccion).ToList().ForEach(x => { x.EstadoDetalleDeduccion = false; x.ModificadoPor = User.Identity.Name; x.FechaModificacion = DateTime.Now; });
                // modelDb.DeduccionesPorTipoPlanilla.Where(x => x.Estado).ToList().ForEach(x => { x.Estado = false; x.ModificadoPor = User.Identity.Name; x.FechaModificacion = DateTime.Now; });
                var result = contexto.SaveChanges() > 0;
                return MensajeRespuesta(result, "Deshabilitar Deduccion", result ? "Deshabilitado exitosamente" : "Error al Deshabilitar");

            }
        }

        [HttpPost]
        public JsonResult Habilitar(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == id);

                modelDb.EstadoDeduccion = true;
                modelDb.FechaModificacion = DateTime.Now;
                modelDb.ModificadoPor = User.Identity.Name;
                var result = contexto.SaveChanges() > 0;
                return MensajeRespuesta(result, "Habilitar Deduccion", result ? "Habilitado exitosamente" : "Error al Habilitar");

            }
        }

        [HttpPost]
        public JsonResult DeleteDetalle(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.CambiarEstadoDetalleDeducciones(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var deduccion = contexto.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == id);
                var model = AutoMapper.Mapper.Map<CrearIngresosViewModel>(deduccion);

                model.IngresosPorTipoPlanilla = new List<IngresoPorTipoPlanillaViewModel>();
                deduccion.DeduccionesPorRecurrenciaTipoPlanilla.Where(i => i.Estado).ToList().ForEach(i =>
                {
                    model.IngresosPorTipoPlanilla.Add(new IngresoPorTipoPlanillaViewModel
                    {
                        IdIngresoPorTipoPlanilla = i.Pk_IdDeduccionesPorRecurrenciaTipoPlanilla,
                        IdTipoPlanilla = i.Fk_IdTipoPlanilla,
                        FechaFinal = i.FechaFinal,
                        P1 = i.P1,
                        P2 = i.P2,
                        P3 = i.P3,
                        P4 = i.P4,
                        P5 = i.P5,
                        TotalPlanillasAlMes = 0,
                        Recurrencia = 0,

                    });
                });

                model.TituloVentana = "Editar Deducciones";
                model.EsIngreso = false;

                ViewBag.SelectTipoCalculo = contexto.TipoCalculo.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoCalculo.ToString(), Text = x.Descripcion }).ToList();
                ViewBag.SelectVariables = contexto.Variable.Where(x => x.Estado).Select(x => new { Variable = x.Descripcion, Tipo = 1, Monto = x.Monto }).ToList();
                var confIdPlanillaQuincenal = Convert.ToInt32(GetConfiguracion("TipoPlanilla_IdPlanillaQuincenal"));
                ViewBag.SelectTipoPlanilla = contexto.TipoPlanilla.Where(x => x.EstadoTipoPlanilla).ToList().Select(x => new
                {
                    IdIngresoPorTipoPlanilla = (model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.IdIngresoPorTipoPlanilla ?? 0),
                    IdTipoPlanilla = x.Pk_IdTipoPlanilla,
                    Planilla = x.Descripcion,
                    RecurrenciaMaxima = (confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ? 2 : 4),
                    Recurrencia = model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.Recurrencia ?? 0,
                    NumeroPlanilla = (confIdPlanillaQuincenal == x.Pk_IdTipoPlanilla ? Enumerable.Range(1, 2).Select(y => new { Estado = false, Posicion = y }).ToList() : Enumerable.Range(1, 5).Select(y => new { Estado = false, Posicion = y }).ToList()),
                    FechaFinal = model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.FechaFinal ?? DateTime.Now,
                    P1 = model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.P1 ?? false,
                    P2 = model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.P2 ?? false,
                    P3 = model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.P3 ?? false,
                    P4 = model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.P4 ?? false,
                    P5 = model.IngresosPorTipoPlanilla?.FirstOrDefault(a => a.IdTipoPlanilla == x.Pk_IdTipoPlanilla)?.P5 ?? false
                }).ToList();
                ViewBag.ValorDevuelto = GetConfiguracion("LabelValorDevuelto");
                ViewBag.SelectCuentaContable = contexto.CuentaContablePorPlanilla.Where(z => z.Estado && z.EsDeduccion).Select(z => new SelectListItem { Value = z.IdCuentasContablePorPlanilla.ToString(), Text = z.DescripcionCuentaContable + " (Admin: " + z.CuentaContableAdmin + " , Venta: " + z.CuentaContableVenta + ")" }).ToList();


                return View("../Ingresos/Create", model);
            }
        }

        public JsonResult GetEditDetalleDeduccion(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return Json(servicematenimientos.GetDetalleDeduccionById(id).Select(AutoMapper.Mapper.Map<EditarDetalleDeduccionViewModel>).ToList(), JsonRequestBehavior.AllowGet);
            }
        }
      
        //[HttpPost]
        //public ActionResult Edit(EditarDeduccionViewModel model)
        //{
        //    using (var servicematenimientos = new SrvMantenimientosClient())
        //    {
        //        var modeleEdit = AutoMapper.Mapper.Map<EditarDeduccionesWs>(model);
        //        modeleEdit.DetalleDeduccion = model.DetalleDeduccion.Select(AutoMapper.Mapper.Map<EditarDetalleDeduccionWs>).ToList();
        //        var response = servicematenimientos.EditarDeducciones(modeleEdit);
        //        if (response.Editado)
        //        {
        //            return Json(new ResponseMessageViewModel { Message = response.Mensaje, Success = response.Editado, Title = response.Titulo }, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            return Json(new ResponseMessageViewModel { Message = response.Mensaje, Success = response.Editado, Title = response.Titulo }, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //}

        [HttpGet]
        public ActionResult Details(int id)
        {
            ViewBag.Id = id;
            return PartialView();
        }


        [HttpGet]
        public ActionResult MostrarDeduccionesEnCrearPersona()
        {
            return PartialView();
        }

        [HttpGet]
        public JsonResult GetDeducciones()
        {
            using (var servicematenimientos = new SrvRRHH.SrvRecursosHumanosClient())
            {
                var jsonResult = Json(servicematenimientos.GetDeducciones().Select(AutoMapper.Mapper.Map<DeduccionesPorPersonaViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }

        [HttpGet]
        public ActionResult AsignarDeducciones(int idEmpleado)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var persona = contexto.Personas.FirstOrDefault(x => x.Pk_IdPersonas == idEmpleado);
                var model = new InformacionEmpleadoViewModel
                {
                    IdEmpleado = idEmpleado,
                    Empleado = persona.Nombre + " " + persona.Apellido,
                    Ingresos = persona.DeduccionesPorPersona.Where(x => x.EstadoDeduccionesPorPersona).Select(y => AutoMapper.Mapper.Map<ListarIngresosViewModel>(y.Deducciones)).ToList()
                };

                return PartialView(model);
            }
        }


        [HttpPost]
        public JsonResult GuardarSeleccionDeduccionesPorEmpleado(InformacionEmpleadoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (model.Ingresos == null) model.Ingresos = new List<ListarIngresosViewModel>();

                    var persona = contexto.Personas.FirstOrDefault(x => x.Pk_IdPersonas == model.IdEmpleado);

                    persona.DeduccionesPorPersona.ToList().ForEach(x =>
                    {
                        x.EstadoDeduccionesPorPersona = false;
                        x.ModificadoPor = User.Identity.Name;
                        x.FechaModificacion = DateTime.Now;
                    });


                    model.Ingresos.ToList().ForEach(x =>
                    {
                        persona.DeduccionesPorPersona.Add(new DeduccionesPorPersona
                        {
                            Fk_IdDeduccion = x.Id,
                            Fk_IdPersonas = model.IdEmpleado,
                            CreadoPor = User.Identity.Name,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = User.Identity.Name,
                            FechaModificacion = DateTime.Now,
                            EstadoDeduccionesPorPersona = true
                        });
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


        [HttpGet]
        public ActionResult AsignarEmpleadosADeduccion(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var deduccion = contexto.Deducciones.Find(id);
                var model = new InformacionDeduccionParaAsignarEmpleadoViewModel
                {
                    Id = id,
                    Descripcion = deduccion.Descripcion,
                    Personas = deduccion.DeduccionesPorPersona.Where(x => x.EstadoDeduccionesPorPersona).Select(z => new ListarPersonaViewModel {IdPersona =z.Fk_IdPersonas  }).ToList()
                };

                return PartialView(model);
            }
        }

        [HttpPost]
        public JsonResult GuardarSeleccionEmpleadoPorDeducciones(InformacionDeduccionParaAsignarEmpleadoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (model.Personas == null) model.Personas = new List<ListarPersonaViewModel>();

                    var deduccion = contexto.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == model.Id);

                    deduccion.DeduccionesPorPersona.ToList().ForEach(x =>
                    {
                        x.EstadoDeduccionesPorPersona = false;
                        x.ModificadoPor = User.Identity.Name;
                        x.FechaModificacion = DateTime.Now;
                    });


                    model.Personas.ToList().ForEach(x =>
                    {
                        deduccion.DeduccionesPorPersona.Add(new DeduccionesPorPersona
                        {
                            Fk_IdDeduccion = model.Id,
                            Fk_IdPersonas = x.IdPersona,
                            CreadoPor = User.Identity.Name,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = User.Identity.Name,
                            FechaModificacion = DateTime.Now,
                            EstadoDeduccionesPorPersona = true
                        });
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

        [HttpGet]
        public JsonResult GetPersonasParaSeleccion()
        {
 
                var jsonResult = Json(GetListEmpleadoParaSelect().Select(z=> new ListarPersonaViewModel { IdPersona=Convert.ToInt32(z.Value), Nombre = z.Text}), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            
        }


        //[HttpGet]
        //public ActionResult AsignarCuentaContableDeduccion(int idDeduccion)
        //{
        //    using (var contexto = new CoreRecursosHumanosEntities())
        //    {
        //        var deduccion = contexto.Deducciones.FirstOrDefault(x => x.Pk_IdDeducciones == idDeduccion);
              

        //        return PartialView(model);
        //    }
        //}

    }
}