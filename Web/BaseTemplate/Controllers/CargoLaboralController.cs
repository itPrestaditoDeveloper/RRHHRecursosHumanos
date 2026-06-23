using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.CargoLaboral;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class CargoLaboralController : BaseController
    {
        // GET: CargoLaboral
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.CargoLaboral
                    .Where(x => x.Estado)
                    .Select(AutoMapper.Mapper.Map<ListCargoLaboralViewModel>)
                    .ToList());

            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenCreate", new CreateCargoLaboralViewModel
                {
                    Departamento = new DropdownListSupport(GetListDepartamento(), "idDepartament", "name")
                });
            }
        }
        [HttpPost]
        public ActionResult Create(CreateCargoLaboralViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (!contexto.CargoLaboral.Any(x => x.DescripcionCargoLaboral == model.DescripcionCargoLaboral && x.IdDepartamento == model.Departamento.IdDropdown))
                {
                    contexto.CargoLaboral.Add(AutoMapper.Mapper.Map<CargoLaboral>(model));
                    contexto.SaveChanges();
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} {model.DescripcionCargoLaboral} creado",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.DescripcionCargoLaboral}",
                        Success = false
                    };
                    model.Departamento =
                        new DropdownListSupport(
                        GetListDepartamento(), "idDepartament", "name");
                    model.Departamento.IdDropdown = model.Departamento.IdDropdown;
                    return View("../Generic/_ViewGenCreate", model);

                }

            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.CargoLaboral.FirstOrDefault(x => x.IdCargoLaboral == id);
                var model = AutoMapper.Mapper.Map<EditCargoLaboralViewModel>(modelDb);
                model.Departamento = new DropdownListSupport(GetListDepartamento(), "idDepartament", "name");
                model.Departamento.IdDropdown = modelDb.Departament.idDepartament;
                return View("../Generic/_ViewGenEdit", model);
            }
        }
         [HttpPost]
        public ActionResult Edit(EditCargoLaboralViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.CargoLaboral.FirstOrDefault(x => x.IdCargoLaboral == model.Id);
                if (
                    !contexto.CargoLaboral.Where(
                            x =>
                                x.IdCargoLaboral != modelDb.IdCargoLaboral)
                        .Any(
                            x =>
                                x.DescripcionCargoLaboral == model.DescripcionCargoLaboral &&
                                x.IdDepartamento == model.Departamento.IdDropdown))
                {
                    contexto.Entry(AutoMapper.Mapper.Map(model, modelDb)).State = EntityState.Modified;
                    contexto.SaveChanges();
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} {model.DescripcionCargoLaboral} Editada",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.DescripcionCargoLaboral}",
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
                    try
                    {
                        var model = contexto.CargoLaboral.FirstOrDefault(x => x.IdCargoLaboral == id);
                        model.Estado = !model.Estado;
                        var estado = contexto.SaveChanges() > 0;
                        return Json(estado, JsonRequestBehavior.AllowGet);
                    }
                    catch (Exception ex)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }
                
            }
        }
    }
}