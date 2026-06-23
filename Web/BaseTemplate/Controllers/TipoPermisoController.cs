using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoPermisos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoPermisoController : Controller
    {
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                try
                {
                    return View("../Generic/_ViewGenList", servicematenimientos.TipoPermiso.Select(AutoMapper.Mapper.Map<ListarTipoPermisoViewModel>).ToList());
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
                return View("../Generic/_ViewGenCreate", new CrearTipoPermisoViewModel());
            }
        }
        [HttpPost]
        public ActionResult Create(CrearTipoPermisoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (!contexto.TipoPermiso.Any(x => x.Descripcion == model.Descripcion && x.Estado))
                {
                    contexto.TipoPermiso.Add(
                        new TipoPermiso {
                            Descripcion = model.Descripcion,
                            Estado = true,
                            CreadoPor = User.Identity.Name,
                            ModificadoPor = User.Identity.Name,
                            FechaCreacion = DateTime.Now,
                            FechaModificacion = DateTime.Now
                    });
                    contexto.SaveChanges();
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} {model.Descripcion} creado",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Crear {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.Descripcion}",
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
                var modelDb = contexto.TipoPermiso.FirstOrDefault(x => x.Pk_IdTipoPermiso == id);
                var model = new EditarTipoPermisoViewModel { Id = modelDb.Pk_IdTipoPermiso, Descripcion = modelDb.Descripcion }; 
                return View("../Generic/_ViewGenEdit", model);
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarTipoPermisoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.TipoPermiso.FirstOrDefault(x => x.Pk_IdTipoPermiso == model.Id);
                if (contexto.TipoPermiso.Where(x =>x.Pk_IdTipoPermiso != modelDb.Pk_IdTipoPermiso).Any( x =>x.Descripcion == model.Descripcion))
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                        Message = $"{ControllerContext.IdentifierPropertyName()} existente {model.Descripcion}",
                        Success = false
                    };
                    return Edit(model.Id);
                   
                }
                modelDb.Descripcion = model.Descripcion;
                contexto.SaveChanges();
                TempData["ResponseMessage"] = new ResponseMessageViewModel
                {
                    Title = $"Editar {ControllerContext.IdentifierPropertyName()}",
                    Message = $"{ControllerContext.IdentifierPropertyName()} {model.Descripcion} Editada",
                    Success = true
                };
                return RedirectToAction("Index");

            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                var model = servicematenimientos.TipoPermiso.Find(id);
                model.Estado = !model.Estado;
                return Json(servicematenimientos.SaveChanges() > 0, JsonRequestBehavior.AllowGet);
            }
        }
    }
}