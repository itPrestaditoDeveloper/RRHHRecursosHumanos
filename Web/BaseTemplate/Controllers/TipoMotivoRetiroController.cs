using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoMotivoRetiro;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoMotivoRetiroController : Controller
    {
        // GET: TipoMotivoRetiro
        public ActionResult Index()
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.GetListaTipoMotivoRetiro().Select(AutoMapper.Mapper.Map<ListarTipoMotivoRetiroViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoMotivoRetiroViewModel { });
        }
        [HttpPost]
        public ActionResult Create(CrearTipoMotivoRetiroViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var response = servicematenimientos.CrearTipoMotivoRetiro(AutoMapper.Mapper.Map<CrearTipoMotivoRetiroWs>(model));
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
                var response = servicematenimientos.CambiarEstadoTipoMotivoRetiro(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoMotivoRetiroViewModel>(servicematenimientos.GetTipoMotivoRetiroById(id)));
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarTipoMotivoRetiroViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.EditarTipoMotivoRetiro(AutoMapper.Mapper.Map<EditarTipoMotivoRetiroWs>(model));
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