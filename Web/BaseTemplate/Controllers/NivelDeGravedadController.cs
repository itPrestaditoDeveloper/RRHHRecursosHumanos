using BaseTemplate.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.Models.NivelDeGravedad;
using BaseTemplate.Models.Base;
using System.Data.Entity;

namespace BaseTemplate.Controllers
{
    [Authorize]
    public class NivelDeGravedadController : Controller
    {
        // GET: NivelDeGravedad
        public ActionResult Index()
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.NivelDeGravedad.Select(AutoMapper.Mapper.Map<ListarNivelDeGravedadViewModel>).ToList());
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearNivelDeGravedadViewModel());
        }

        [HttpPost]
        public ActionResult Create(CrearNivelDeGravedadViewModel model)
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        return View("../Generic/_ViewGenCreate", model);
                    }
                    else
                    {
                        var modelDb = AutoMapper.Mapper.Map<NivelDeGravedad>(model);
                        if (contexto.NivelDeGravedad.Any(i => i.Descripcion == model.Descripcion && i.EstadoNivelDeGravedad))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Nivel de falta {model.Descripcion} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }
                        else
                        {
                            contexto.NivelDeGravedad.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Nivel de Falta",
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
                                    Message = $"Error al crear el nivel de falta",
                                    Success = false
                                };
                                return View("../Generic/_ViewGenCreate", model);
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
                    return View("../Generic/_ViewGenCreate", model);
                }
            }
        }



        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarNivelDeGravedadViewModel>(contexto.NivelDeGravedad.FirstOrDefault(x => x.Pk_IdNivelDeGravedad == id)));
            }
        }


        [HttpPost]
        public ActionResult Edit(EditarNivelDeGravedadViewModel model)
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
                        var modelDb = contexto.NivelDeGravedad.FirstOrDefault(x => x.Pk_IdNivelDeGravedad == model.Id);
                        if (contexto.NivelDeGravedad.Where(x => x.Pk_IdNivelDeGravedad != model.Id).Any(x => x.EstadoNivelDeGravedad && x.Descripcion == model.Descripcion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Nivel de Falta  {model.Descripcion} ya existe",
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
                                    Title = "Nivel de Falta",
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
                                    Message = $"Error al modificador el Nivel de Falta",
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
                    var modelDb = contexto.NivelDeGravedad.FirstOrDefault(x => x.Pk_IdNivelDeGravedad == id);

                    if (contexto.NivelDeGravedad.Where(x => x.Pk_IdNivelDeGravedad != id).Any(i => i.EstadoNivelDeGravedad && i.Descripcion == modelDb.Descripcion) && modelDb.EstadoNivelDeGravedad == false)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    modelDb.EstadoNivelDeGravedad = !modelDb.EstadoNivelDeGravedad;
                    contexto.SaveChanges();
                    return Json(true, JsonRequestBehavior.AllowGet);

                    //if (!modelDb.Deducciones.Any(i => i.EstadoDeduccion) && !modelDb.Ingresos.Any(i => i.EstadoIngreso))
                    //{
                    //    modelDb.Estado = !modelDb.Estado;
                    //    contexto.SaveChanges();
                    //    return Json(true, JsonRequestBehavior.AllowGet);
                    //}
                    //else
                    //{
                    //    return Json(false, JsonRequestBehavior.AllowGet);
                    //}
                }
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
    }
}