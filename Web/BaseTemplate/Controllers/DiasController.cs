using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Dias;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class DiasController : BaseController
    {

        public DropdownListSupport GetIndexDias()
        {
            return new DropdownListSupport(GetConfiguracion("KeyIndices").Split(',').ToList().Select(x => Convert.ToInt32(x)).ToList().Where(x => x <= 6).Select(x => new { Id = x, Value = x }).ToList(), "Id", "Value");
        }
        // GET: Dias

        public ActionResult Index()
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.Dia.Select(AutoMapper.Mapper.Map<ListarDiasViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearDiasViewModel { Indice = GetIndexDias() });
        }
        [HttpPost]
        public ActionResult Create(CrearDiasViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var indiceSeleccionado = model.Indice.IdDropdown;
                    if (contexto.Dia.Any(i => i.Estado && i.Descripcion == model.Descripcion) || contexto.Dia.Any(i => i.Estado && i.Indice == indiceSeleccionado))
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = $"Crear Dia",
                            Message = $"Dia ya existente",
                            Success = false
                        };
                        var indices = GetIndexDias();
                        indices.IdDropdown = model.Indice.IdDropdown;
                        model.Indice = indices;
                        return View("../Generic/_ViewGenCreate", model);
                    }
                    else
                    {
                        contexto.Dia.Add(AutoMapper.Mapper.Map<Dia>(model));
                        if (contexto.SaveChanges() > 0)
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = $"Crear Dia",
                                Message = $"Dia {model.Descripcion} Creado",
                                Success = true
                            };
                            return RedirectToAction("Index");
                            
                        }
                        else
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = $"Crear Dia",
                                Message = $"Error al crear indice",
                                Success = false
                            };
                            var indices = GetIndexDias();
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
                    var indices = GetIndexDias();
                    indices.IdDropdown = model.Indice.IdDropdown;
                    return View("../Generic/_ViewGenCreate", new CrearDiasViewModel { Descripcion = model.Descripcion, Indice = indices });
                }
            }
        }

        [HttpGet]
        public ActionResult Edit(int Id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Dia.FirstOrDefault(i => i.Pk_IdDia == Id);
                var model = AutoMapper.Mapper.Map<EditarDiasViewModel>(modelDb);
                model.Indice = GetIndexDias();
                model.Indice.IdDropdown = modelDb.Indice;
                return View("../Generic/_ViewGenEdit", model);
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarDiasViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var modelDb = contexto.Dia.FirstOrDefault(x => x.Pk_IdDia == model.Id);
                    if (contexto.Dia.Where(x => x.Pk_IdDia != model.Id).Any(x => x.Estado && x.Descripcion == model.Descripcion) || contexto.Dia.Where(x => x.Pk_IdDia != model.Id).Any(i => i.Indice == model.Indice.IdDropdown && i.Estado))
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = $"Crear Dia",
                            Message = $"Dia ya existente",
                            Success = false
                        };
                        var indices = GetIndexDias();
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
                                Title = "Dia",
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
                                Message = $"Error al modificador el Dia",
                                Success = false
                            };
                            var indices = GetIndexDias();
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
                    var indices = GetIndexDias();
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
                    var modelDb = contexto.Dia.FirstOrDefault(x => x.Pk_IdDia == id);
                    if (modelDb.DetalleTurnoPorDia.Any(i => i.Estado)){
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    if (modelDb.Estado == false)
                    {
                        if (contexto.Dia.Where(x => x.Pk_IdDia != id).Any(i => i.Estado && i.Indice == modelDb.Indice) || contexto.Dia.Where(x => x.Pk_IdDia != id).Any(i => i.Estado && i.Descripcion == modelDb.Descripcion))
                        {
                            return Json(false, JsonRequestBehavior.AllowGet);
                        }
                    }

                    modelDb.Estado = !modelDb.Estado;
                    contexto.SaveChanges();
                    return Json(true, JsonRequestBehavior.AllowGet);
                    
                }
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
    }
}