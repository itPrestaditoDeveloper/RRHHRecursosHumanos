using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Models.BancoRRHH;
using BaseTemplate.Models.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoMantenimiento")]
    public class BancoRRHHController : Controller
    {
        // GET: BancoRRHH
        public ActionResult Index()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", contexto.BancoRRHH.Select(AutoMapper.Mapper.Map<ListarBancoRRHHViewModel>).ToList());
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View("../Generic/_ViewGenCreate", new CrearBancoRRHHViewModel { Telefono = new MaskedImputSupport("", "9999-9999") });
        }

        [HttpPost]
        public ActionResult Create(CrearBancoRRHHViewModel model)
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
                        var modelDb = AutoMapper.Mapper.Map<BancoRRHH>(model);
                        if (contexto.BancoRRHH.Any(i => i.NombreBanco == model.Nombre && i.EstadoBanco))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El banco {model.Nombre} ya  existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenCreate", model);
                        }
                        else
                        {
                            contexto.BancoRRHH.Add(modelDb);

                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Bancos",
                                    Message = $"Creado satisfactoriamente",
                                    Success = true
                                };
                                return Index();
                            }
                            else
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Error",
                                    Message = $"Error al crear el banco",
                                    Success = false
                                };
                                return View("../Generic/_ViewGenCreate", model);
                            }
                        }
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


        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenEdit", AutoMapper.Mapper.Map<EditarBancoRRHHViewModel>(contexto.BancoRRHH.FirstOrDefault(x => x.IdBanco == id)));
            }
        }

        [HttpPost]
        public ActionResult Edit(EditarBancoRRHHViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        return View("../Generic/_ViewGenEdit", model);
                    }
                    else
                    {
                        var modelDb = contexto.BancoRRHH.FirstOrDefault(x => x.IdBanco == model.Id);
                        if (contexto.BancoRRHH.Where(x => x.IdBanco != model.Id).Any(x => x.EstadoBanco && x.NombreBanco == model.Nombre))
                        {
                            TempData["ResponseMessage"] = new ResponseMessageViewModel
                            {
                                Title = "Error",
                                Message = $"El banco  {model.Nombre} ya existe",
                                Success = false
                            };
                            return View("../Generic/_ViewGenEdit", model);
                        }
                        else
                        {
                            contexto.Entry(AutoMapper.Mapper.Map(model, modelDb)).State = EntityState.Modified;
                            if (contexto.SaveChanges() > 0)
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Bancos",
                                    Message = $"Modificado satisfactoriamente",
                                    Success = true
                                };
                                return Index();
                            }
                            else
                            {
                                TempData["ResponseMessage"] = new ResponseMessageViewModel
                                {
                                    Title = "Error",
                                    Message = $"Error al modificador el banco",
                                    Success = false
                                };
                                return View("../Generic/_ViewGenEdit", model);
                            }
                        }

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
                    return View("../Generic/_ViewGenEdit", model);
                }
            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                using(var contexto = new CoreRecursosHumanosEntities())
                {
                    var modelDb = contexto.BancoRRHH.FirstOrDefault(x => x.IdBanco == id);
                    if (!modelDb.CuentaBancaria.Any(i => i.EstadoCuentaBancaria))
                    {
                        modelDb.EstadoBanco = !modelDb.EstadoBanco;
                        contexto.SaveChanges();
                        return Json(true, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(false, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

    }
}