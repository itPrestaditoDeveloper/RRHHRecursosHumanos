using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Feriados;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class FeriadosController : BaseController
    {
        // GET: Feriados
        public ActionResult Index()
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList",contexto.Feriado.Select(AutoMapper.Mapper.Map<ListarFeriadosViewModel>).ToList());
            }
        }


        [HttpGet]
        public ActionResult Create()
        {
            return View("~/Views/Feriados/_frmFeriados.cshtml", new CrearFeriadosViewModel());
        }

        [HttpPost]
        public ActionResult Create(CrearFeriadosViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        return MensajeRespuesta(false, "Crear Feriado", "Modelo no valido.");
                        //return View("../Generic/_ViewGenCreate", model);
                    }
                    else
                    {
                        var modelDb = AutoMapper.Mapper.Map<Feriado>(model);
                        if (contexto.Feriado.Any(i => ((i.Descripcion == model.Descripcion && i.EsRecurrente) || i.Fecha == model.Fecha) && i.Estado))
                        {
                            //TempData["ResponseMessage"] = new ResponseMessageViewModel
                            //{
                            //    Title = "Error",
                            //    Message = $"Fecha Feriado {model.Descripcion} ya existe",
                            //    Success = false
                            //};
                            return MensajeRespuesta(false, "Error", $"Fecha Feriado {model.Descripcion} ya existe");
                        }
                        else
                        {
                            contexto.Feriado.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                //TempData["ResponseMessage"] = new ResponseMessageViewModel
                                //{
                                //    Title = "Feriado",
                                //    Message = $"Creado satisfactoriamente",
                                //    Success = true
                                //};
                                return MensajeRespuesta(true, "Feriado", "Creado satisfactoriamente");
                            }
                            else
                            {
                                //TempData["ResponseMessage"] = new ResponseMessageViewModel
                                //{
                                //    Title = "Error",
                                //    Message = $"Error al crear la fecha feriado",
                                //    Success = false
                                //};
                                return MensajeRespuesta(false, "Error", "Error al crear la fecha feriado");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //TempData["ResponseMessage"] = new ResponseMessageViewModel
                    //{
                    //    Title = "Error",
                    //    Message = $"{ ex.InnerException?.Message ?? ex.Message }",
                    //    Success = false
                    //};

                    return MensajeRespuesta(false, "Error", $"{ ex.InnerException?.Message ?? ex.Message }");
                    //return View("../Generic/_ViewGenCreate", model);
                }
            }
        }


        [HttpGet]
        public ActionResult Edit(int id)
        {
            using(var contexto = new CoreRecursosHumanosEntities())
            {
                return View("~/Views/Feriados/_frmFeriados.cshtml", AutoMapper.Mapper.Map<EditarFeriadosViewModel>(contexto.Feriado.FirstOrDefault(i => i.Pk_IdFeriado == id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarFeriadosViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        //return View("../Generic/_ViewGenEdit", model);
                        return MensajeRespuesta(false, "Crear Feriado", "Modelo no valido.");

                    }
                    else
                    {
                        var modelDb = contexto.Feriado.FirstOrDefault(x => x.Pk_IdFeriado == model.Id);
                        if (contexto.Feriado.Where(x => x.Pk_IdFeriado != model.Id).Any(i => ((i.Descripcion == model.Descripcion && i.EsRecurrente) || i.Fecha == model.Fecha) && i.Estado))
                        {
                            //TempData["ResponseMessage"] = new ResponseMessageViewModel
                            //{
                            //    Title = "Error",
                            //    Message = $"Feriado {model.Descripcion} ya existe",
                            //    Success = false
                            //};
                            //return View("../Generic/_ViewGenEdit", model);

                            return MensajeRespuesta(false, "Error", $"Fecha Feriado {model.Descripcion} ya existe");

                        }
                        else
                        {
                            contexto.Entry(AutoMapper.Mapper.Map(model, modelDb)).State = EntityState.Modified;
                            if (contexto.SaveChanges() > 0)
                            {
                                //TempData["ResponseMessage"] = new ResponseMessageViewModel
                                //{
                                //    Title = "Feriado",
                                //    Message = $"Modificado satisfactoriamente",
                                //    Success = true
                                //};
                                //return Index();
                                return MensajeRespuesta(true, "Feriado", "Modificado satisfactoriamente");

                            }
                            else
                            {
                                //TempData["ResponseMessage"] = new ResponseMessageViewModel
                                //{
                                //    Title = "Error",
                                //    Message = $"Error al modificador el Feriado",
                                //    Success = false
                                //};
                                //return View("../Generic/_ViewGenEdit", model);
                                return MensajeRespuesta(false, "Error", "Error al crear la fecha feriado");

                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    //TempData["ResponseMessage"] = new ResponseMessageViewModel
                    //{
                    //    Title = "Error",
                    //    Message = $"{ ex.InnerException?.Message ?? ex.Message }",
                    //    Success = false
                    //};
                    //return View("../Generic/_ViewGenEdit", model);

                    return MensajeRespuesta(false, "Error", $"{ ex.InnerException?.Message ?? ex.Message }");
                }
            }
        }


        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                using (var contexto = new CoreRecursosHumanosEntities())
                {
                    var modelDb = contexto.Feriado.FirstOrDefault(x => x.Pk_IdFeriado == id);

                    if (contexto.Feriado.Where(x => x.Pk_IdFeriado != id).Any(i => ((i.Descripcion == modelDb.Descripcion && i.EsRecurrente) || i.Fecha == modelDb.Fecha)) && modelDb.Estado == false)
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }

                    //if (!modelDb.va.Any(i => i.EstadoDeduccion) && !modelDb.Ingresos.Any(i => i.EstadoIngreso))
                    //{
                    modelDb.Estado = !modelDb.Estado;
                    contexto.SaveChanges();
                    return Json(true, JsonRequestBehavior.AllowGet);
                    //}
                    //else
                    //{
                    //    return Json(false, JsonRequestBehavior.AllowGet);
                    //}
                }
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
    }
}