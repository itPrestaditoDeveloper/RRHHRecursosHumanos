using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Area;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.CuentaContablePorPlanilla;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace BaseTemplate.Controllers
{
    public class CuentaContablePorPlanillaController : BaseController
    {
        // GET: CuentaContablePorPlanilla
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                try
                {
                    return View("../Generic/_ViewGenList", servicematenimientos.CuentaContablePorPlanilla.Select(AutoMapper.Mapper.Map<ListaCuentaContablePorPlanillaViewModel>).ToList());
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
                return View("../Generic/_ViewGenCreate", new CrearCuentaContablePorPlanillaViewModel());
            }
        }


        [HttpPost]
        public ActionResult Create(CrearCuentaContablePorPlanillaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (!contexto.CuentaContablePorPlanilla.Any(x => x.DescripcionCuentaContable == model.DescripcionCuentaContable))
                {
                    contexto.CuentaContablePorPlanilla.Add(AutoMapper.Mapper.Map<CuentaContablePorPlanilla>(model));
                    contexto.SaveChanges();
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} {model.DescripcionCuentaContable} creado",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.DescripcionCuentaContable}",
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
                var modelDb = contexto.CuentaContablePorPlanilla.FirstOrDefault(x => x.IdCuentasContablePorPlanilla == id);
                var model = AutoMapper.Mapper.Map<EditarCuentaContablePorPlanillaViewModel>(modelDb);

                return View("../Generic/_ViewGenEdit", model);
            }
        }


        [HttpPost]
        public ActionResult Edit(EditarCuentaContablePorPlanillaViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.CuentaContablePorPlanilla.FirstOrDefault(x => x.IdCuentasContablePorPlanilla == model.Id);
                if (
                    !contexto.CuentaContablePorPlanilla.Where(
                            x =>
                                x.IdCuentasContablePorPlanilla != modelDb.IdCuentasContablePorPlanilla)
                        .Any(
                            x =>
                                x.DescripcionCuentaContable == model.DescripcionCuentaContable
                               ))
                {
                    contexto.Entry(AutoMapper.Mapper.Map(model, modelDb)).State = EntityState.Modified;
                    contexto.SaveChanges();
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} {model.DescripcionCuentaContable} Editada",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.DescripcionCuentaContable}",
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
                var model = servicematenimientos.CuentaContablePorPlanilla.Find(id);
                model.Estado = !model.Estado;
                return Json(servicematenimientos.SaveChanges() > 0, JsonRequestBehavior.AllowGet);
            }
        }













    }
}