using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.EstadoGeneral;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class EstadoGeneralController : Controller
    {
        // GET: EstadoGeneral
        public ActionResult Index()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.EstadoGeneral.Select(AutoMapper.Mapper.Map<ListarEstadoGeneralViewModel>).ToList());
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearEstadoGeneralViewModel());
        }

        [HttpPost]
        public ActionResult Create(CrearEstadoGeneralViewModel model)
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
                        var modelDb = AutoMapper.Mapper.Map<EstadoGeneral>(model);
                        if (contexto.EstadoGeneral.Any(i => i.Descripcion == model.Descripcion && i.Estado))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"Estado General {model.Descripcion} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }
                        else
                        {
                            contexto.EstadoGeneral.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Estado General",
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
                                    Message = $"Error al crear el Estado General",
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
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarEstadoGeneralViewModel>(contexto.EstadoGeneral.FirstOrDefault(x => x.Pk_IdEstadoGeneral == id)));
            }
        }



        [HttpPost]
        public ActionResult Edit(EditarEstadoGeneralViewModel model)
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
                        var modelDb = contexto.EstadoGeneral.FirstOrDefault(x => x.Pk_IdEstadoGeneral == model.Id);
                        if (contexto.EstadoGeneral.Where(x => x.Pk_IdEstadoGeneral != model.Id).Any(x => x.Estado && x.Descripcion == model.Descripcion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"Estado General {model.Descripcion} ya existe",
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
                                    Title = "Estado General",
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
                                    Message = $"Error al modificador el Estado General",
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
                    var modelDb = contexto.EstadoGeneral.FirstOrDefault(x => x.Pk_IdEstadoGeneral == id);

                    if (contexto.EstadoGeneral.Where(x => x.Pk_IdEstadoGeneral != id).Any(i => i.Estado && i.Descripcion == modelDb.Descripcion) && modelDb.Estado == false)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    //if (!modelDb.va.Any(i => i.EstadoDeduccion) && !modelDb.Ingresos.Any(i => i.EstadoIngreso))
                    //{
                    modelDb.Estado = !modelDb.Estado;
                    contexto.SaveChanges();
                    return Json(true, JsonRequestBehavior.AllowGet);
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
