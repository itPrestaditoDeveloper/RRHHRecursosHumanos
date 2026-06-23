using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Compania;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class CompaniaController : BaseController
    {
        // GET: Idiomas
        public ActionResult Index()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.CompaniaRRHH.ToList();
                return View("../Generic/_ViewGenList", lista.Select(x=> new ListarCompaniaViewModel {Id=x.IdCompaniaRRHH, NombreCompania=x.NombreCompania,NombreBiometrico = (x.Biometrico?.CodigoBiometrico??"")+" - "+x.Biometrico?.Descripcion??"", Estado= new StatusSupport(x.Estado) , CodCentroCosto = x.CodCentroCosto}).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearCompaniaViewModel {
             IdBiometrico=   new DropdownListSupport(GetListBiometricoParaSelect(), "value", "text")
        });
        }
        [HttpPost]
        public ActionResult Create(CrearCompaniaViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    context.CompaniaRRHH.Add(new CompaniaRRHH {
                        NombreCompania = model.NombreCompania,
                        Fk_IdBiometrico = model.IdBiometrico.IdDropdown,
                        CreadoPor = User.Identity.Name,
                        Estado = true,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        ModificadoPor = User.Identity.Name,
                        CodCentroCosto = model.CodCentroCosto
                        
                    });

                    if (context.SaveChanges() > 0)
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = "Crear Centro de Costo",
                            Message = "Creado exitosamente",
                            Success = true
                        };
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = "Centro de Costo",
                            Message = "Error al crear",
                            Success = false
                        };
                        model.IdBiometrico = new DropdownListSupport(GetListBiometricoParaSelect(), "value", "text");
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
                var modeldb = context.CompaniaRRHH.Find(id);
                modeldb.Estado = !modeldb.Estado;
                return Json(context.SaveChanges() > 0, JsonRequestBehavior.AllowGet);
 
            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.CompaniaRRHH.Find(id);
                var model = new EditarCompaniaViewModel { Id = modeldb.IdCompaniaRRHH, NombreCompania = modeldb.NombreCompania };
                model.IdBiometrico = new DropdownListSupport(GetListBiometricoParaSelect(), "value", "text");
                model.IdBiometrico.IdDropdown = modeldb.Fk_IdBiometrico;
                model.CodCentroCosto = modeldb.CodCentroCosto;
                return View("../Generic/_ViewGenEdit", model);
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarCompaniaViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.CompaniaRRHH.Find(model.Id);
                modeldb.NombreCompania = model.NombreCompania;
                modeldb.Fk_IdBiometrico = model.IdBiometrico.IdDropdown;
                modeldb.CodCentroCosto = model.CodCentroCosto;

                if (context.SaveChanges()>0)
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Centro de Costo",
                        Message = "Editado exitosamente",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Centro de Costo",
                        Message = "Error al editar",
                        Success = false
                    };
                    model.IdBiometrico = new DropdownListSupport(GetListBiometricoParaSelect(), "value", "text");
                    return View("../Generic/_ViewGenEdit", model);
                }

            }


        }
    }
}