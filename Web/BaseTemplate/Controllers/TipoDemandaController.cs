using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.TipoDemanda;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class TipoDemandaController : Controller
    {
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                try
                {
                    return View("../Generic/_ViewGenList", servicematenimientos.TipoDemanda.Select(AutoMapper.Mapper.Map<ListarTipoDemandaViewModel>).ToList());
                }
                catch (Exception ex)
                {
                    return View();
                }

            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenCreate", new CrearTipoDemandaViewModel());
            }
        }
        [HttpPost]
        public ActionResult Create(CrearTipoDemandaViewModel model)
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
                        if (contexto.TipoDemanda.Any(i => i.Descripcion == model.Descripcion && i.Estado))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El Tipo de Demanda : {model.Descripcion}, ya  existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }

                        contexto.TipoDemanda.Add(AutoMapper.Mapper.Map<TipoDemanda>(model));

                        if (contexto.SaveChanges() > 0)
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Tipo Demanda",
                                Message = $"Creado satisfactoriamente",
                                Success = true
                            };
                            return Index();
                        }

                        TempData["ResponseMessage"] = new ResponseMessageViewModel
                        {
                            Title = "Error",
                            Message = $"Error al crear el Tipo Demanda",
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
                var modeldb = context.TipoDemanda.Find(id);
                modeldb.Estado = !modeldb.Estado;
                return Json(context.SaveChanges() > 0, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.TipoDemanda.Find(id);
                var model = new EditarTipoDemandaViewModel { Id = modeldb.Pk_IdTipoDemanda, Descripcion = modeldb.Descripcion};
                return View("../Generic/_ViewGenEdit", model);
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarTipoDemandaViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var modeldb = context.TipoDemanda.Find(model.Id);
                modeldb.Descripcion = model.Descripcion;
               

                if (context.SaveChanges() > 0)
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Tipo Demanda",
                        Message = "Editado exitosamente",
                        Success = true
                    };
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ResponseMessage"] = new ResponseMessageViewModel
                    {
                        Title = "Editar Tipo Demanda",
                        Message = "Error al editar",
                        Success = false
                    };
                    return View("../Generic/_ViewGenEdit", model);
                }

            }


        }

    }
}