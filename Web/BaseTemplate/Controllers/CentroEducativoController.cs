using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.CentrosEducativos;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class CentroEducativoController : BaseController
    {
        public int Id { get; private set; }

        // GET: CentroEducativo
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                var lista = servicematenimientos.CentroEducativo.ToList();
                return View("../Generic/_ViewGenList", lista.Select(x=> new ListarCentroEducativoViewModel {
                    Id =x.Pk_IdCentroEducativo,
                    Nombre = x.Nombre,
                    NivelEducativo = x.NivelEducativo.Descripcion,
                    Telefono = x.Telefono,
                    Direccion = x.Direccion,
                    Estado = new StatusSupport(x.EstadoCentroEducativo) }).ToList());
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearCentroEducativoViewModel {
                IdNivelEducativo  = new DropdownListSupport(GetListNivelEducativoParaSelect(), "value", "text")
            });
        }

        [HttpPost]
        public ActionResult Create(CrearCentroEducativoViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    context.CentroEducativo.Add(new DB.CentroEducativo
                    {
                        Fk_IdNivelEducativo = model.IdNivelEducativo.IdDropdown,
                        Nombre = model.Nombre,
                        Direccion = model.Direccion,
                        Telefono = model.Telefono,
                        CreadoPor = User.Identity.Name,
                        EstadoCentroEducativo = true,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        ModificadoPor = User.Identity.Name,
                        
                    });
                    if (context.SaveChanges() > 0)
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = "Crear Centro Educativo",
                            Message = "Creado exitosamente",
                            Success = true
                        };
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = "Crear Centro Educativo",
                            Message = "Error al crear",
                            Success = false
                        };
                        return View("../Generic/_ViewGenCreate", model);
                    }
                }
            }
        }
        [HttpPost]
        public JsonResult Delete(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.CentroEducativo.Find(id);
                modeldb.EstadoCentroEducativo = !modeldb.EstadoCentroEducativo;
                return Json(context.SaveChanges() > 0, JsonRequestBehavior.AllowGet);

            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.CentroEducativo.Find(id);
                var modelEdit = new CrearCentroEducativoViewModel
                {
                    Id = model.Pk_IdCentroEducativo,
                    Nombre = model.Nombre,
                    Direccion = model.Direccion,
                    Telefono = model.Telefono
                };
                modelEdit.IdNivelEducativo = new DropdownListSupport(GetListNivelEducativoParaSelect(), "value", "text");
                modelEdit.IdNivelEducativo.IdDropdown = model.Fk_IdNivelEducativo ?? 0;
                return View("../Generic/_ViewGenEdit", modelEdit);
            }
        }

        [HttpPost]
        public ActionResult Edit(CrearCentroEducativoViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.CentroEducativo.Find(model.Id);
                modeldb.Nombre = model.Nombre;
                modeldb.Telefono = model.Telefono;
                modeldb.Direccion = model.Direccion;
                modeldb.Fk_IdNivelEducativo = model.IdNivelEducativo.IdDropdown;

                if (context.SaveChanges() > 0)
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Centro Educativo",
                        Message = "Editado exitosamente",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Centro Educativo",
                        Message = "Error al editar",
                        Success = false
                    };
                    return View("../Generic/_ViewGenEdit", model);
                }

            }


        }
    }
}
