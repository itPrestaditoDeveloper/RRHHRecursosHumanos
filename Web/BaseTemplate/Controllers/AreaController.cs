using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Area;
using BaseTemplate.Models.Base;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class AreaController : BaseController
    {
        // GET: Area
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                try {
                    return View("../Generic/_ViewGenList", servicematenimientos.Area.Select(AutoMapper.Mapper.Map<ListAreaViewModel>).ToList());
                }
                catch (Exception ex)
                {
                    return View();
                }

            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenCreate", new CreateAreaViewModel());
            }
        }
        [HttpPost]
        public ActionResult Create(CreateAreaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (!contexto.Area.Any(x => x.name == model.name))
                {
                    contexto.Area.Add(AutoMapper.Mapper.Map<Area>(model));
                    contexto.SaveChanges();
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} {model.name} creado",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.name}",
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
                var modelDb = contexto.Area.FirstOrDefault(x => x.idArea == id);
                var model = AutoMapper.Mapper.Map<EditAreaViewModel>(modelDb);
                
                return View("../Generic/_ViewGenEdit", model);
            }
        }
        [HttpPost]
        public ActionResult Edit(EditAreaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Area.FirstOrDefault(x => x.idArea == model.Id);
                if (
                    !contexto.Area.Where(
                            x =>
                                x.idArea != modelDb.idArea)
                        .Any(
                            x =>
                                x.name == model.name
                               ))
                {
                    contexto.Entry(AutoMapper.Mapper.Map(model, modelDb)).State = EntityState.Modified;
                    contexto.SaveChanges();
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} {model.name} Editada",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.name}",
                        Success = false
                    };
                    return Edit(model.Id);
                }

            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                var model = servicematenimientos.Area.Find(id);
                model.status = !model.status;
                return Json(servicematenimientos.SaveChanges()>0, JsonRequestBehavior.AllowGet);
            }
        }




    }

}