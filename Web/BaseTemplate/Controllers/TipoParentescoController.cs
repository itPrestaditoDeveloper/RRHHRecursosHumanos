using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoParentesco;
using BaseTemplate.Models.Turno;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoParentescoController : Controller
    {
        // GET: TipoParentesco
        public ActionResult Index()
        {
            using (var servicemantenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicemantenimientos.GetListaTipoParentesco().Select(AutoMapper.Mapper.Map<ListarTipoParentescoViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoParentescoViewModel { });
        }
        [HttpPost]
        public ActionResult Create(CrearTipoParentescoViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var response = servicematenimientos.CrearTipoParentesco(AutoMapper.Mapper.Map<CrearTipoParentescoWs>(model));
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
                var response = servicematenimientos.CambiarEstadoTipoParentescoById(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoParentescoViewModel>(servicematenimientos.GetTipoParentescoById(id)));
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarTipoParentescoViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.EditarTipoParentesco(AutoMapper.Mapper.Map<EditTipoParentescoWs>(model));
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