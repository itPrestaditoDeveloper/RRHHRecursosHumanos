using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoCalculo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoCalculoController : Controller
    {
        // GET: TipoCalculo
        public ActionResult Index()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.TipoCalculo.Select(AutoMapper.Mapper.Map<ListarTipoCalculoViewModel>).ToList());
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoCalculoViewModel());
        }

        [HttpPost]
        public ActionResult Create(CrearTipoCalculoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try {
                    if (!ModelState.IsValid)
                    {
                        return View("../Generic/_ViewGenCreate", model);
                    }
                    else
                    {
                        var modelDb = AutoMapper.Mapper.Map<TipoCalculo>(model);
                        if (contexto.TipoCalculo.Any(i => i.Descripcion == model.Descripcion && i.Estado))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de Calculo {model.Descripcion} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }
                        else
                        {
                            contexto.TipoCalculo.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Tipo de Calculo",
                                    Message = $"Creado satisfactoriamente",
                                    Success = true
                                };
                                return Index();
                            }
                            else
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Error",
                                    Message = $"Error al crear el Tipo de Calculo",
                                    Success = false
                                };
                                return View("../Generic/_ViewGenCreate", model);
                            }
                        }
                    }
                }
                catch (Exception ex) {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Error",
                        Message = $"{ ex.InnerException?.Message ?? ex.Message }",
                        Success = false
                    };
                    return View("../Generic/_ViewGenCreate", model);
                }
            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoCalculoViewModel>(contexto.TipoCalculo.FirstOrDefault(x => x.Pk_IdTipoCalculo == id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarTipoCalculoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        return View("../Generic/_ViewGenEdit", model);
                    }
                    else
                    {
                        var modelDb = contexto.TipoCalculo.FirstOrDefault(x => x.Pk_IdTipoCalculo == model.Id);
                        if (contexto.TipoCalculo.Where(x => x.Pk_IdTipoCalculo != model.Id).Any(x => x.Estado && x.Descripcion == model.Descripcion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de Calculo  {model.Descripcion} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenEdit", model);
                        }
                        else
                        {
                            contexto.Entry(AutoMapper.Mapper.Map(model, modelDb)).State = EntityState.Modified;
                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Tipo de Calculo",
                                    Message = $"Modificado satisfactoriamente",
                                    Success = true
                                };
                                return Index();
                            }
                            else
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Error",
                                    Message = $"Error al modificador el Tipo de Calculo",
                                    Success = false
                                };
                                return View("../Generic/_ViewGenEdit", model);
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Error",
                        Message = $"{ ex.InnerException?.Message ?? ex.Message }",
                        Success = false
                    };
                    return View("../Generic/_ViewGenEdit", model);
                }
            }
        }


        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                using (var contexto = new CoreRecursosHumanosEntities())
                {
                    var modelDb = contexto.TipoCalculo.FirstOrDefault(x => x.Pk_IdTipoCalculo == id);
                    
                    if (contexto.TipoCalculo.Where(x => x.Pk_IdTipoCalculo != id).Any(i => i.Estado && i.Descripcion == modelDb.Descripcion) && modelDb.Estado == false)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    if (!modelDb.Deducciones.Any(i => i.EstadoDeduccion) && !modelDb.Ingresos.Any(i=>i.EstadoIngreso))
                    {
                        modelDb.Estado = !modelDb.Estado;
                        contexto.SaveChanges();
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
    }
}