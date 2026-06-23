using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoPersona;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoPersonaController : Controller
    {
        //GET : TipoPersona
        public ActionResult Index()
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.GetListaTipoPersona().Select(AutoMapper.Mapper.Map<ListTipoPersonaViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoPersonaViewModel { });
        }
        [HttpPost]
        public ActionResult Create(CrearTipoPersonaViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var response = servicematenimientos.CrearTipoPersona(AutoMapper.Mapper.Map<CrearTipoPersonaWs>(model));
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
                var response = servicematenimientos.CambiarEstadoTipoPersonaById(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoPersonaViewModel>(servicematenimientos.GetTipoPersonaById(id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarTipoPersonaViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.EditarTipoPersona(AutoMapper.Mapper.Map<EditarTipoPersonaWs>(model));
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
                    return View("../Generic/_ViewGenEdit", model);
                }

            }


        }
    }
}