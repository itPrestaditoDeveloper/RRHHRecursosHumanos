using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Models.Configuracion;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    public class ConfiguracionController : Controller
    {
        // GET: Configuracion
        public ActionResult Index()
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                var lista = contexto.Configuraciones.Select(x => new ListarConfiguracionesViewModel
                {
                    Id = x.IdConfiguracion,
                    Llave = x.Llave,
                    Valor = x.ValorLlave
                }).ToList();

                foreach(var a in lista)
                {
                    a.Estado = new StatusSupport(true,"Eliminar","");
                }
                return View("../Generic/_ViewGenList", lista);
            }
            
        }


        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearConfiguracionViewModel { });
        }


        [HttpPost]
        public ActionResult Create(CrearConfiguracionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("../Generic/_ViewGenCreate", model);
            }
            else
            {
                using(var contexto = new CoreRecursosHumanosEntities())
                {

                    var modelDb = new Configuraciones
                    {
                        Llave = model.Llave,
                        ValorLlave = model.Valor
                    };

                    contexto.Configuraciones.Add(modelDb);
                    contexto.SaveChanges();

                    return RedirectToAction("Index");
                }
                
            }
        }



        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Configuraciones.FirstOrDefault(x => x.IdConfiguracion == id);
                return View("../Generic/_ViewGenEdit", new EditarConfiguracionViewModel
                {
                    Id = modelDb.IdConfiguracion,
                    Valor = modelDb.ValorLlave,
                    Llave = modelDb.Llave
                });
            }
        }


        [HttpPost]
        public ActionResult Edit(EditarConfiguracionViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Configuraciones.FirstOrDefault(i => i.IdConfiguracion == model.Id);
                modelDb.Llave = model.Llave;
                modelDb.ValorLlave = model.Valor;

                
                if(contexto.SaveChanges() > 0)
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
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var modelDb = contexto.Configuraciones.FirstOrDefault(i => i.IdConfiguracion == id);
                contexto.Configuraciones.Remove(modelDb);
                if(contexto.SaveChanges() > 0)
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }
                
            }
        }


    }
}