using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.SrvMantenimientos;
using BaseTemplate.Models.TipoGenero;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Base;


namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoGeneroController : Controller
    {
        // GET: TipoGenero
        public ActionResult Index()
        {
            using (var servicemantenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicemantenimientos.GetListaTipoGenero().Select(AutoMapper.Mapper.Map<ListarTipoGeneroViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoGeneroViewModel { });
        }
        [HttpPost]
        public ActionResult Create(CrearTipoGeneroViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var response = servicematenimientos.CrearTipoGenero(AutoMapper.Mapper.Map<CrearTipoGeneroWs>(model));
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
                var response = servicematenimientos.CambiarEstadoTipoGeneroByIdTipoGenero(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoGeneroViewModel>(servicematenimientos.GetTipoGeneroById(id)));
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarTipoGeneroViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.EditarTipoGenero(AutoMapper.Mapper.Map<EditTipoGeneroWs>(model));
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
