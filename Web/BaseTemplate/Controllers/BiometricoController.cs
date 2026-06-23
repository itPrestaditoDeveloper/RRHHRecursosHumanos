using BaseTemplate.Classes.Reflection;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Biometrico;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class BiometricoController : Controller
    {
        // GET: Biometrico
        public ActionResult Index()
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.GetListaBiometricos().Select(AutoMapper.Mapper.Map<ListarBiometricoViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearBiometricoViewModel { MacAddres = new MaskedImputSupport("", "**-**-**-**-**-**") });
        }
        [HttpPost]
        public ActionResult Create(CrearBiometricoViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                if (!ModelState.IsValid)
                {
                    return View("../Generic/_ViewGenCreate", model);
                }
                else
                {
                    var newmodel = AutoMapper.Mapper.Map<CrearBiometricoWs>(model);
                  
                    var response = servicematenimientos.CrearBiometrico(newmodel);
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
                var response = servicematenimientos.CambiarEstadoBiometricoById(id);
                return Json(response.Cambiado, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarBiometricoViewModel>(servicematenimientos.GetBiometricoById(id)));
            }
        }
        [HttpPost]
        public ActionResult Edit(EditarBiometricoViewModel model)
        {
            using (var servicematenimientos = new SrvMantenimientosClient())
            {
                var response = servicematenimientos.EditarBiometrico(AutoMapper.Mapper.Map<EditarBiometricoWs>(model));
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