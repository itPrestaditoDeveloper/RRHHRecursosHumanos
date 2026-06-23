using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.EstadoCivil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.SrvMantenimientos;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class EstadoCivilController : Controller
    {
        // GET: EstadoCivil
        public ActionResult Index()
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.GetListaEstadoCivil().Select(AutoMapper.Mapper.Map<ListarEstadoCivilViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearEstadoCivilViewModel { });
        }
        [HttpPost]
        public ActionResult Create(CrearEstadoCivilViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var response = servicematenimientos.CrearEstadoCivil(AutoMapper.Mapper.Map<CrearEstadoCivilWs>(model));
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
                var response = servicematenimientos.CambiarEstadoEstadoCivilByIdEstadoCivil(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarEstadoCivilViewModel>(servicematenimientos.GetEstadoCivilById(id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarEstadoCivilViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
               var response = servicematenimientos.EditarEstadoCivil(AutoMapper.Mapper.Map<EditarEstadoCivilWs>(model));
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
                    return View("../Generic/_ViewGenEdit", model);
                }
                
            }
            
        
        }
    }
}