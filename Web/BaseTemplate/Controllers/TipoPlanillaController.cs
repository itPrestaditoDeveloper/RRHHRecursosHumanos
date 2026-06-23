using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoPlanilla;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoPlanillaController : Controller
    {
        // GET: TipoPlanilla
        public ActionResult Index()
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.GetListaTipoPlanilla().Select(AutoMapper.Mapper.Map<ListarTipoPlanillaViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoPlanillaViewModel { });
        }
        [HttpPost]
        public ActionResult Create(CrearTipoPlanillaViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var response = servicematenimientos.CrearTipoPlanilla(AutoMapper.Mapper.Map<CrearTipoPlanillaWs>(model));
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
                var response = servicematenimientos.CambiarEstadoTipoPlanillaById(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarTipoPlanillaViewModel>(servicematenimientos.GetTipoPlanillaById(id)));
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarTipoPlanillaViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
               
                var response = servicematenimientos.EditarTipoPlanilla(AutoMapper.Mapper.Map<EditarTipoPlanillaWs>(model));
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