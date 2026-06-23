using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.ConfiguracionHorasExtras;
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
    public class ConfiguracionHorasExtrasController : BaseController
    {
        // GET: ConfiguracionHorasExtras
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.ConfiguracionHorasExtras.Select(AutoMapper.Mapper.Map<ListarConfiguracionHorasExtrasViewModel>).ToList());

            }
        }
        [HttpGet]
        public ActionResult Create()
        {
                return View("../Generic/_ViewGenCreate", new CrearConfiguracionHorasExtrasViewModel()); 
        }

        [HttpPost]
        public ActionResult Create(CrearConfiguracionHorasExtrasViewModel model)
        {
            if (!ModelState.IsValid) return View("../Generic/_ViewGenCreate", model);
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (contexto.ConfiguracionHorasExtras.Any(x => x.EstadoConfiguracionHorasExtras && x.Descripcion == model.Descripcion))
                {
                    TempData["ResponseMessage"] = Respuesta(false, $"Crear {ControllerContext.IdentifierPropertyName()}", "El registro ya es existente");              
                    return View("../Generic/_ViewGenCreate", model);
                }
              
                    contexto.ConfiguracionHorasExtras.Add(new ConfiguracionHorasExtras {
                        Porcentaje = model.Porcentaje,
                        Monto = model.Monto,
                        Descripcion = model.Descripcion,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoConfiguracionHorasExtras = true
                    });
                    if (contexto.SaveChanges()>0) {
                    TempData["ResponseMessage"] = Respuesta(true, $"Crear {ControllerContext.IdentifierPropertyName()}", "Creado exitosamente");
                    return RedirectToAction("Index");
                    }

                      TempData["ResponseMessage"] = Respuesta(false, $"Crear {ControllerContext.IdentifierPropertyName()}", "Error al crear, revisar campos");   
                      return View("../Generic/_ViewGenCreate", model);

            }
        }


        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var model = contexto.ConfiguracionHorasExtras.Find(id);
                var editModel = new EditarConfiguracionHorasExtrasViewModel
                {            
                    Id = model.Pk_IdConfiguracionHorasExtras,
                    Monto = model.Monto??0,
                    Porcentaje = model.Porcentaje??0,
                    Descripcion = model.Descripcion
                };               
                return View("../Generic/_ViewGenEdit", editModel);
            }
        }


        [HttpPost]
        public ActionResult Edit(EditarConfiguracionHorasExtrasViewModel model)
        {
            if (!ModelState.IsValid) return View("../Generic/_ViewGenEdit", model);
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (contexto.ConfiguracionHorasExtras.Where(x=> x.Pk_IdConfiguracionHorasExtras != model.Id).Any(x => x.EstadoConfiguracionHorasExtras && x.Descripcion == model.Descripcion))
                {
                    TempData["ResponseMessage"] = Respuesta(false, $"Crear {ControllerContext.IdentifierPropertyName()}", "El registro ya es existente");
                    return View("../Generic/_ViewGenEdit", model);
                }

                var modelEdit = contexto.ConfiguracionHorasExtras.Find(model.Id);
                modelEdit.Descripcion = model.Descripcion;
                modelEdit.Porcentaje = model.Porcentaje;
                modelEdit.Monto = model.Monto;
                modelEdit.ModificadoPor = User.Identity.Name;
                modelEdit.FechaModificacion = DateTime.Now;             

                if (contexto.SaveChanges() > 0)
                {
                    TempData["ResponseMessage"] = Respuesta(true, $"Editar {ControllerContext.IdentifierPropertyName()}", "Editado exitosamente");
                    return RedirectToAction("Index");
                }

                TempData["ResponseMessage"] = Respuesta(false, $"Editar {ControllerContext.IdentifierPropertyName()}", "Error al editar");
                return View("../Generic/_ViewGenEdit", model);

            }
        }


        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                using (var contexto = new CoreRecursosHumanosEntities())
                {
                    var model = contexto.ConfiguracionHorasExtras.Find(id);
                    model.EstadoConfiguracionHorasExtras = !model.EstadoConfiguracionHorasExtras;
                    var estado = contexto.SaveChanges() > 0;
                    return Json(estado, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpGet]
        public ActionResult AsignarConfiguracionHorasExtraAEmpleado(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(IdPersona);
                return PartialView(new AsignarConfiguracionAEmpleadoViewModel { IdUsuario = IdPersona, ConPagoHoraExtraNormal = true});
            }
        }

        [HttpGet]
        public JsonResult CargarConfiguracionesParaSeleccion(int IdUsuario)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var Lista = context.ConfiguracionHorasExtras.Where(x => x.EstadoConfiguracionHorasExtras).Select(x => new ListaAsignarConfiguracionAEmpleadoViewModel
                {
                    Configuracion = x.Descripcion,
                    Id = x.Pk_IdConfiguracionHorasExtras,
                    Seleccionado = x.ConfiguracionHorasExtrasPorPersona.Any(z => z.EstadoConfiguracionHorasExtrasPorPersona && z.Fk_IdPersonas == IdUsuario)
                }).ToList();
                var jsonResult = Json(Lista, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = Int32.MaxValue;
                return jsonResult;
            }
        }

        [HttpPost]
        public ActionResult GuardarSeleccionConfiguracionesPorEmpleado(int IdUsuario,bool ConPagoHoraExtraNormal, List<ListaAsignarConfiguracionAEmpleadoViewModel> Lista)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(IdUsuario);
                empleado.PagoHoraExtraNormal = ConPagoHoraExtraNormal;

                var ListaConfiguracionesPorUsuario = context.ConfiguracionHorasExtrasPorPersona.Where(x => x.EstadoConfiguracionHorasExtrasPorPersona && x.Fk_IdPersonas == IdUsuario).ToList();
                context.ConfiguracionHorasExtrasPorPersona.RemoveRange(ListaConfiguracionesPorUsuario);

                foreach (var detalle in Lista.Where(x => x.Seleccionado))
                {
                    context.ConfiguracionHorasExtrasPorPersona.Add(new ConfiguracionHorasExtrasPorPersona
                    {
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoConfiguracionHorasExtrasPorPersona = true,
                        Fk_IdConfiguracionHorasExtras = detalle.Id,
                        Fk_IdPersonas = IdUsuario,
                        FechaAplicacion = DateTime.Now
                    });

                }
                return Json(context.SaveChanges() > 0, JsonRequestBehavior.AllowGet);
            }
        }







    }
}