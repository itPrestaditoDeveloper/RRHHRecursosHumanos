using BaseTemplate.Models.Base;
using BaseTemplate.Models.Nacionalidad;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class NacionalidadController : Controller
    {
        // GET: Nacionalidad
        public ActionResult Index()
        {
            using (var serviceRrhh = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", serviceRrhh.GetNacionalidades().Select(AutoMapper.Mapper.Map<Models.Nacionalidad.ListarNacionalidadViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearNacionalidadViewModel());
        }

        [HttpPost]
        public ActionResult Create(CrearNacionalidadViewModel model)
        {
            if (!ModelState.IsValid) return View("../Generic/_ViewGenCreate", model);
            using (var serviceRrhh = new SrvMantenimientosClient())
            {
                var response = serviceRrhh.CrearNacionalidad(AutoMapper.Mapper.Map<CrearNacionalidadWs>(model));
                TempData["ResponseMessage"] = new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success };
                if (response.Success)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var serviceRrhh = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarNacionalidadViewModel>(serviceRrhh.GetEditNacionalidadById(id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarNacionalidadViewModel model)
        {
            if (!ModelState.IsValid) return View("../Generic/_ViewGenEdit", model);
            using (var serviceRrhh = new SrvMantenimientosClient())
            {
                var response = serviceRrhh.EditNacionalidad(AutoMapper.Mapper.Map<EditarNacionalidadWs>(model));
                TempData["ResponseMessage"] = new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success };
                if (response.Success)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View("../Generic/_ViewGenEdit", model);
                }
            }
        }


        [HttpPost]
        public JsonResult Delete(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.CambiarEstadoNacionalidadById(id);
                return Json(response.Success, JsonRequestBehavior.AllowGet);
            }
        }
    }
}