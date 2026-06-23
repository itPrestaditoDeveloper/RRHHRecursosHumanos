using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoIndice;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoIndiceController : BaseController
    {
        public DropdownListSupport GetListIndex()
        {
            return new DropdownListSupport(GetConfiguracion("KeyIndices").Split(',').ToList().Select(x => new { Id = x, Value = x }), "Id", "Value");
        }

        // GET: TipoIndice
        public ActionResult Index()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.TipoIndice.Select(AutoMapper.Mapper.Map<ListarTipoIndiceViewModel>).ToList());
            }
        }


        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate",new CrearTipoIndiceViewModel { Indice = GetListIndex() });
        }


        [HttpPost]
        public ActionResult Create(CrearTipoIndiceViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var indiceSeleccionado = model.Indice.IdDropdown;
                    if(contexto.TipoIndice.Any(i=>i.Estado && i.Descripcion == model.Descripcion) || contexto.TipoIndice.Any(i=>i.Estado && i.Indice == indiceSeleccionado))
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = $"Crear Indice",
                            Message = $"Indice ya existente",
                            Success = false
                        };
                        var indices = GetListIndex();
                        indices.IdDropdown = model.Indice.IdDropdown;
                        model.Indice = indices;
                        return View("../Generic/_ViewGenCreate", model);
                    }
                    else
                    {
                        contexto.TipoIndice.Add(AutoMapper.Mapper.Map<TipoIndice>(model));
                        if(contexto.SaveChanges() > 0)
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = $"Crear Indice",
                                Message = $"Indice {model.Descripcion} Creado",
                                Success = true
                            };
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = $"Crear Indice",
                                Message = $"Error al crear indice",
                                Success = false
                            };
                            var indices = GetListIndex();
                            indices.IdDropdown = model.Indice.IdDropdown;
                            model.Indice = indices;
                            return View("../Generic/_ViewGenCreate", model);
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
                    var indices = GetListIndex();
                    indices.IdDropdown = model.Indice.IdDropdown;
                    return View("../Generic/_ViewGenCreate", new CrearTipoIndiceViewModel { Descripcion = model.Descripcion,  Indice = indices });
                }
            }
        }


        [HttpGet]
        public ActionResult Edit(int Id)
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.TipoIndice.FirstOrDefault(i => i.IdTipoIndice == Id);
                var model = AutoMapper.Mapper.Map<EditarTipoIndiceViewModel>(modelDb);
                model.Indice = GetListIndex();
                model.Indice.IdDropdown = modelDb.Indice;
                return View("../Generic/_ViewGenEdit", model);
            }
        }


        [HttpPost]
        public ActionResult Edit(EditarTipoIndiceViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try {
                    var modelDb = contexto.TipoIndice.FirstOrDefault(x => x.IdTipoIndice == model.Id);
                    if (contexto.TipoIndice.Where(x => x.IdTipoIndice != model.Id).Any(x => x.Estado && x.Descripcion == model.Descripcion) || contexto.TipoIndice.Where(x => x.IdTipoIndice != model.Id).Any(i => i.Indice == model.Indice.IdDropdown && i.Estado))
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = $"Crear Indice",
                            Message = $"Indice ya existente",
                            Success = false
                        };
                        var indices = GetListIndex();
                        indices.IdDropdown = model.Indice.IdDropdown;
                        model.Indice = indices;
                        return View("../Generic/_ViewGenEdit", model);
                    }
                    else
                    {
                        contexto.Entry(AutoMapper.Mapper.Map(model, modelDb)).State = EntityState.Modified;
                        if (contexto.SaveChanges() > 0)
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Tipo Indice",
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
                                Message = $"Error al modificador el Indice",
                                Success = false
                            };
                            var indices = GetListIndex();
                            indices.IdDropdown = model.Indice.IdDropdown;
                            model.Indice = indices;
                            return View("../Generic/_ViewGenEdit", model);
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
                    var indices = GetListIndex();
                    indices.IdDropdown = model.Indice.IdDropdown;
                    model.Indice = indices;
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
                    var modelDb = contexto.TipoIndice.FirstOrDefault(x => x.IdTipoIndice == id);
                    if (!modelDb.HuellaDigitalPorPersona.Any(i => i.Estado))
                    {
                        if(modelDb.Estado == false)
                        {
                            if (contexto.TipoIndice.Where(x => x.IdTipoIndice != id).Any(i => i.Estado && i.Indice == modelDb.Indice) || contexto.TipoIndice.Where(x => x.IdTipoIndice != id).Any(i => i.Estado && i.Descripcion == modelDb.Descripcion))
                            {
                                return Json(false, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                modelDb.Estado = !modelDb.Estado;
                                contexto.SaveChanges();
                                return Json(true, JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            modelDb.Estado = !modelDb.Estado;
                            contexto.SaveChanges();
                            return Json(true, JsonRequestBehavior.AllowGet);
                        }
                        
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