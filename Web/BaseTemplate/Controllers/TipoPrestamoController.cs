using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.Models.TipoPrestamo;
using System.Data.Entity;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoPrestamoController : BaseController
    {
        // GET: TipoPrestamo
        public ActionResult Index()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.TipoPrestamo.Select(AutoMapper.Mapper.Map<ListarTipoPrestamoViewModel>).ToList());
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoDePrestamoViewModel());
        }

        [HttpPost]
        public ActionResult Create(CrearTipoDePrestamoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        return View("../Generic/_ViewGenCreate", model);
                    }
                    else
                    {
                        var modelDb = AutoMapper.Mapper.Map<TipoPrestamo>(model);
                        if (contexto.TipoPrestamo.Any(i => i.DescripcionTipoPrestamo == model.Descripcion && i.Estado))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de Prestamo {model.Descripcion} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }
                        else
                        {
                            contexto.TipoPrestamo.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Tipo de Prestamo",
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
                                    Message = $"Error al crear el Tipo de Prestamo",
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
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoDePrestamoViewModel>(contexto.TipoPrestamo.FirstOrDefault(x => x.Pk_TipoPrestamo == id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarTipoDePrestamoViewModel model)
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
                        var modelDb = contexto.TipoPrestamo.FirstOrDefault(x => x.Pk_TipoPrestamo == model.Id);
                        if (contexto.TipoPrestamo.Where(x => x.Pk_TipoPrestamo != model.Id).Any(x => x.Estado && x.DescripcionTipoPrestamo == model.Descripcion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de Prestamo  {model.Descripcion} ya existe",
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
                                    Title = "Tipo de Prestamo",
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
                                    Message = $"Error al modificador el Tipo de Prestamo",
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
                    var modelDb = contexto.TipoPrestamo.FirstOrDefault(x => x.Pk_TipoPrestamo == id);

                    if (contexto.TipoPrestamo.Where(x => x.Pk_TipoPrestamo != id).Any(i => i.Estado && i.DescripcionTipoPrestamo == modelDb.DescripcionTipoPrestamo) && modelDb.Estado == false)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    modelDb.Estado = !modelDb.Estado;
                    contexto.SaveChanges();
                    return Json(true, JsonRequestBehavior.AllowGet);

                    if (!modelDb.Prestamo.Any(i => i.Estado))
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