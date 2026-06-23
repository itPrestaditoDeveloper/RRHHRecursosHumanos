using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Departamento;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class DepartamentoController : BaseController
    {
        // GET: Departamento
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.Departament.Where(x => x.status).Select(AutoMapper.Mapper.Map<ListDepartamentoViewModel>).ToList());

            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenCreate", new CreateDepartamentoViewModel
                {
                    Area = new DropdownListSupport(GetListArea(), "idArea", "name")
                });
            }
        }
        [HttpPost]
        public ActionResult Create(CreateDepartamentoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (!contexto.Departament.Any(x => x.name == model.name && x.IdArea == model.Area.IdDropdown))
                {
                    var res = new Departament
                    {
                        name = model.name,
                        createdBy = User.Identity.Name,
                        modifiedBy = User.Identity.Name,
                        creationDate = DateTime.Now,
                        modificationDate = DateTime.Now,
                        status = true,
                        IdArea = model.Area.IdDropdown
                    };                   
                    contexto.Departament.Add(res);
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
                    model.Area =
                        new DropdownListSupport(
                        GetListArea(), "idArea", "name");
                    model.Area.IdDropdown = model.Area.IdDropdown;
                    return View("../Generic/_ViewGenCreate", model);

                }

            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                //var modelDb = contexto.Departament.FirstOrDefault(x => x.idDepartament == id);
                //var model = AutoMapper.Mapper.Map<EditDepartamentoViewModel>(modelDb);
                //model.Area = new DropdownListSupport(GetListCompania(), "idArea", "name");
                //model.Area.IdDropdown = modelDb.Area1.idArea;
                var model = contexto.Departament.Find(id);
                var editModel = new EditDepartamentoViewModel {
                    Area = new DropdownListSupport(GetListArea(), "idArea", "name"),
                    Id = model.idDepartament,
                    name = model.name
                };
                editModel.Area.IdDropdown = Convert.ToInt32(model.IdArea);
                return View("../Generic/_ViewGenEdit", editModel);
            }
        }
        [HttpPost]
        public ActionResult Edit(EditDepartamentoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Departament.FirstOrDefault(x => x.idDepartament == model.Id);
                if (!contexto.Departament.Where(x => x.idDepartament != modelDb.idDepartament).Any(x =>x.name == model.name && x.IdArea == model.Area.IdDropdown))
                {
                    var modelEdit = contexto.Departament.Find(model.Id);
                    modelEdit.name = model.name;
                    modelEdit.modifiedBy = User.Identity.Name;
                    modelEdit.modificationDate = DateTime.Now;
                    modelEdit.IdArea = model.Area.IdDropdown;
                    var res=  contexto.SaveChanges()>0;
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
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                using (var transaccion = contexto.Database.BeginTransaction())
                {
                    try
                    {
                        var model = contexto.Departament.FirstOrDefault(x => x.idDepartament == id);
                        model.status = !model.status;

                        contexto.SaveChanges();
                        contexto.Entry(model).State = EntityState.Modified;
                        var estado = contexto.SaveChanges() > 0;
                        if (model.status) transaccion.Commit();
                        return Json(estado, JsonRequestBehavior.AllowGet);
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }
                }
            }
        }
    }
}