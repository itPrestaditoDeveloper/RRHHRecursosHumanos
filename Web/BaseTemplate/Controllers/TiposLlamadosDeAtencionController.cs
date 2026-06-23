using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.Models.TiposDeLlamadosDeAtencion;
using System.Data.Entity;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TiposLlamadosDeAtencionController : BaseController
    {
        // GET: TiposLlamadosDeAtencion
        public ActionResult Index()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.TiposLlamadosDeAtencion.Select(AutoMapper.Mapper.Map<ListarTiposDeLlamadosDeAtencionViewModel>).ToList());
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTiposDeLlamadosDeAtencionViewModel());
        }

        [HttpPost]
        public ActionResult Create(CrearTiposDeLlamadosDeAtencionViewModel model)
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
                        var modelDb = AutoMapper.Mapper.Map<TiposLlamadosDeAtencion>(model);
                        if (contexto.TiposLlamadosDeAtencion.Any(i => i.Descripcion == model.Descripcion && i.EstadoTipoLlamadosDeAtencion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de Llamado de Atencion {model.Descripcion} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }
                        else
                        {
                            contexto.TiposLlamadosDeAtencion.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Tipo de llamados de atencion",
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
                                    Message = $"Error al crear el Tipo de llamado de atencion",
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
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTiposDeLlamadosDeAtencionViewModel>(contexto.TiposLlamadosDeAtencion.FirstOrDefault(x => x.Pk_IdTiposLlamadosDeAtencion == id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarTiposDeLlamadosDeAtencionViewModel model)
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
                        var modelDb = contexto.TiposLlamadosDeAtencion.FirstOrDefault(x => x.Pk_IdTiposLlamadosDeAtencion == model.Id);
                        if (contexto.TiposLlamadosDeAtencion.Where(x => x.Pk_IdTiposLlamadosDeAtencion != model.Id).Any(x => x.EstadoTipoLlamadosDeAtencion && x.Descripcion == model.Descripcion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de llamados de atencion  {model.Descripcion} ya existe",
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
                                    Title = "Tipo de llamados de atencion",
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
                                    Message = $"Error al modificador el Tipo de llamados de atencion",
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
                    var modelDb = contexto.TiposLlamadosDeAtencion.FirstOrDefault(x => x.Pk_IdTiposLlamadosDeAtencion == id);

                    if (contexto.TiposLlamadosDeAtencion.Where(x => x.Pk_IdTiposLlamadosDeAtencion != id).Any(i => i.EstadoTipoLlamadosDeAtencion && i.Descripcion == modelDb.Descripcion) && modelDb.EstadoTipoLlamadosDeAtencion == false)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    modelDb.EstadoTipoLlamadosDeAtencion = !modelDb.EstadoTipoLlamadosDeAtencion;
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