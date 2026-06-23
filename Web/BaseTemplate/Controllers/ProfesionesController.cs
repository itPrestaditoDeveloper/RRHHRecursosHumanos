using BaseTemplate.Classes.Reflection;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Profesiones;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class ProfesionesController : Controller
    {
        // GET: Profesiones
        public ActionResult Index()
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.GetListaProfesion().Select(AutoMapper.Mapper.Map<ListarProfesionesViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenCreate", new CrearProfesionesViewModel { NivelEducativo = new DropdownListSupport(servicematenimientos.GetListaNivelEducativo().Where(x => x.EstadoNivelEducativo), "Pk_IdNivelEducativo", "Descripcion") });
            }
        }
        [HttpPost]
        public ActionResult Create(CrearProfesionesViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var response = servicematenimientos.CrearProfesion(AutoMapper.Mapper.Map<CrearProfesionWs>(model));
                    if (response.Creado)
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = response.Titulo,
                            Message = response.Mensaje,
                            Success = response.Creado
                        };
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = response.Titulo,
                            Message = response.Mensaje,
                            Success = response.Creado
                        };
                        model.NivelEducativo = new DropdownListSupport(servicematenimientos.GetListaNivelEducativo().Where(x => x.EstadoNivelEducativo), "Pk_IdNivelEducativo", "Descripcion");
                        return View("../Generic/_ViewGenCreate", model);
                    }
                }
            }
        }
        [HttpPost]
        public JsonResult Delete(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.CambiarEstadoProfesionById(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var profesion = servicematenimientos.GetTipoProfesionById(id);
                var model = AutoMapper.Mapper.Map<EditarProfesionesViewModel>(servicematenimientos.GetTipoProfesionById(id));
                model.NivelEducativo = new DropdownListSupport(servicematenimientos.GetListaNivelEducativo().Where(x => x.EstadoNivelEducativo), "Pk_IdNivelEducativo", "Descripcion");
                model.NivelEducativo.IdDropdown = profesion.IdNivelEducativo;
                return View("../Generic/_ViewGenEdit", model);
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarProfesionesViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.EditarProfesion(AutoMapper.Mapper.Map<EditarProfesionWs>(model));
                if (response.Editado)
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = response.Titulo,
                        Message = response.Mensaje,
                        Success = response.Editado
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = response.Titulo,
                        Message = response.Mensaje,
                        Success = response.Editado
                    };
                    model.NivelEducativo = new DropdownListSupport(servicematenimientos.GetListaNivelEducativo().Where(x => x.EstadoNivelEducativo), "Pk_IdNivelEducativo", "Descripcion");
                    return View("../Generic/_ViewGenEdit", model);
                }
            }

        }
    }
}