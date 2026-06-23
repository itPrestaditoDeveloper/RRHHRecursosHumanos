using BaseTemplate.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.Models.TipoInstitucionMedica;
using BaseTemplate.Models.Base;
using System.Data.Entity;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoInstitucionMedicaController : Controller
    {
        // GET: TipoInstitucionMedica
        public ActionResult Index()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.TipoInstitucionMedica.Select(AutoMapper.Mapper.Map<ListarTipoInstitucionMedicaViewModel>).ToList());
            }
        }


        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoInstitucionMedicaViewModel());
        }


        [HttpPost]
        public ActionResult Create(CrearTipoInstitucionMedicaViewModel model)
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
                        var modelDb = AutoMapper.Mapper.Map<TipoInstitucionMedica>(model);
                        if (contexto.TipoInstitucionMedica.Any(i => i.Descripcion == model.Descripcion && i.Estado))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"Tipo de Institucion Medica {model.Descripcion} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }
                        else
                        {
                            contexto.TipoInstitucionMedica.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Tipo de Institucion Medica",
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
                                    Message = $"Error al crear el Tipo de Institucion Medica",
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
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoInstitucionMedicaViewModel>(contexto.TipoInstitucionMedica.FirstOrDefault(x => x.Pk_IdTipoInstitucionMedica == id)));
            }
        }


        [HttpPost]
        public ActionResult Edit(EditarTipoInstitucionMedicaViewModel model)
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
                        var modelDb = contexto.TipoInstitucionMedica.FirstOrDefault(x => x.Pk_IdTipoInstitucionMedica == model.Id);
                        if (contexto.TipoInstitucionMedica.Where(x => x.Pk_IdTipoInstitucionMedica != model.Id).Any(x => x.Estado && x.Descripcion == model.Descripcion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"Tipo de Institucion Medica {model.Descripcion} ya existe",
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
                                    Title = "Tipo de Institucion Medica",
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
                                    Message = $"Error al modificador el Tipo de Institucion Medica",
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
                    var modelDb = contexto.TipoInstitucionMedica.FirstOrDefault(x => x.Pk_IdTipoInstitucionMedica == id);

                    if (contexto.TipoInstitucionMedica.Where(x => x.Pk_IdTipoInstitucionMedica != id).Any(i => i.Estado && i.Descripcion == modelDb.Descripcion) && modelDb.Estado == false)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    if (!modelDb.Incapacidades.Any(i => i.Estado))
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