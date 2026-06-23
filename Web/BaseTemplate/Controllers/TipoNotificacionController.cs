using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoNotificacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoNotificacionController : Controller
    {
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.TipoNotificacionRRHH.Select(AutoMapper.Mapper.Map<ListarTipoNotificacionViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearTipoNotificacionViewModel());
        }
        [HttpPost]
        public ActionResult Create(CrearTipoNotificacionViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        return View("../Generic/_ViewGenCreate", model);
                    }
                    else
                    {
                        if (contexto.TipoNotificacionRRHH.Any(i => i.Descripcion == model.Descripcion && i.EstadoTipoNotificacion))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de Notificacion : {model.Descripcion}, ya  existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }

                            contexto.TipoNotificacionRRHH.Add(AutoMapper.Mapper.Map<TipoNotificacionRRHH>(model));

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Tipo Notificacion",
                                    Message = $"Creado satisfactoriamente",
                                    Success = true
                                };
                                return Index();
                            }
                     
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Error",
                                    Message = $"Error al crear el Tipo Notificacion",
                                    Success = false
                                };
                                return View("../Generic/_ViewGenCreate", model);
                            
                        
                    }
                }
                catch (Exception ex)
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Error",
                        Message = $"{ ex.InnerException?.Message ?? ex.Message }",
                        Success = false
                    };
                    return View("../Generic/_ViewGenCreate", model);
                }
            }
        }


        [HttpPost]
        public JsonResult Delete(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.TipoNotificacionRRHH.Find(id);
                modeldb.EstadoTipoNotificacion = !modeldb.EstadoTipoNotificacion;
                return Json(context.SaveChanges() > 0, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.TipoNotificacionRRHH.Find(id);
                var model = new EditarTipoNotificacioViewModel { Id = modeldb.Pk_IdTipoNotificacion, Descripcion = modeldb.Descripcion, IconoClase = modeldb.IconoClase, PlantillaCuerpoDelMensaje =modeldb.PlantillaCuerpoDelMensaje, PlantillaTitulo=modeldb.PlantillaTitulo, Privilegio = modeldb.Privilegio };
                return View("../Generic/_ViewGenEdit", model);
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarTipoNotificacioViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.TipoNotificacionRRHH.Find(model.Id);
                modeldb.Descripcion = model.Descripcion;
                modeldb.IconoClase = model.IconoClase;
                modeldb.PlantillaTitulo = model.PlantillaTitulo;
                modeldb.PlantillaCuerpoDelMensaje = model.PlantillaCuerpoDelMensaje;
                modeldb.Privilegio = model.Privilegio;

                if (context.SaveChanges() > 0)
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Tipo Notificacion",
                        Message = "Editado exitosamente",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Tipo Notificacion",
                        Message = "Error al editar",
                        Success = false
                    };
                    return View("../Generic/_ViewGenEdit", model);
                }

            }


        }


    }
}