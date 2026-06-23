using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Helpers.Reflection;
using BaseTemplate.Models.HoraEntradaPorTurno;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoTurnos")]
    public class HoraEntradaPorTurnoController : BaseController
    {
        public ActionResult Index()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenList", servicematenimientos.HoraEntradaPorTurno.Select(AutoMapper.Mapper.Map<ListarHoraEntradaPorTurnoViewModel>).ToList());

            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            using (var servicematenimientos = new CoreRecursosHumanosEntities())
            {
                return View("../Generic/_ViewGenCreate", new CrearHoraEntradaPorTurnoViewModel
                {
                    Turno = new DropdownListSupport(GetListTurnosParaSelect(), "value", "text"),
                    TipoPlanilla = new DropdownListSupport(GetListTipoPlanillaParaSelect(), "value", "text")
                });
            }
        }

        [HttpPost]
        public ActionResult Create(CrearHoraEntradaPorTurnoViewModel model)
        {
            if (!ModelState.IsValid) return View("../Generic/_ViewGenCreate", model);

            using (var contexto = new CoreRecursosHumanosEntities())
            {
                if (contexto.HoraEntradaPorTurno.Any(x =>x.Estado && x.HoraEntrada == model.HoraEntrada && x.Fk_IdTipoPlanilla==model.TipoPlanilla.IdDropdown))
                {
                    TempData["ResponseMessage"] = Respuesta(false, $"Crear {ControllerContext.IdentifierPropertyName()}", "El registro ya es existente");
                    model.Turno = new DropdownListSupport(GetListTurnosParaSelect(), "value", "text");
                    model.TipoPlanilla = new DropdownListSupport(GetListTipoPlanillaParaSelect(), "value", "text");
                    return View("../Generic/_ViewGenCreate", model);
                }

                contexto.HoraEntradaPorTurno.Add(new HoraEntradaPorTurno {
                    Fk_IdTurno = model.Turno.IdDropdown,
                    Fk_IdTipoPlanilla = model.TipoPlanilla.IdDropdown,
                    HoraEntrada = new TimeSpan(model.HoraEntrada.Hours,0,0),
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                    Estado = true,
                });
                if (contexto.SaveChanges() > 0)
                {
                    TempData["ResponseMessage"] =Respuesta( true, $"Crear {ControllerContext.IdentifierPropertyName()}", "Creado exitosamente");
                    return RedirectToAction("Index");
                }

                TempData["ResponseMessage"] = Respuesta(false, $"Crear {ControllerContext.IdentifierPropertyName()}", "Error al crear, revisar campos");
                model.Turno = new DropdownListSupport(GetListTurnosParaSelect(), "value", "text");
                model.Turno.IdDropdown = model.Turno.IdDropdown;
                model.TipoPlanilla = new DropdownListSupport(GetListTipoPlanillaParaSelect(), "value", "text");
                model.TipoPlanilla.IdDropdown = model.TipoPlanilla.IdDropdown;
                return View("../Generic/_ViewGenCreate", model);


            }
        }


        [HttpGet]
        public ActionResult Edit(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {

                var model = contexto.HoraEntradaPorTurno.Find(id);
                var editModel = new EditarHoraEntradaPorTurnoViewModel
                {
                    Turno = new DropdownListSupport(GetListTurnosParaSelect(), "value", "text"),
                    TipoPlanilla = new DropdownListSupport(GetListTipoPlanillaParaSelect(), "value", "text"),
                    Id = model.Pk_IdHoraEntradaPorTurno,
                    HoraEntrada = model.HoraEntrada
                };
                editModel.Turno.IdDropdown = model.Fk_IdTurno;
                editModel.TipoPlanilla.IdDropdown = model.Fk_IdTipoPlanilla;
                return View("../Generic/_ViewGenEdit", editModel);
            }
        }


        [HttpPost]
        public ActionResult Edit(EditarHoraEntradaPorTurnoViewModel model)
    {
        using (var contexto = new CoreRecursosHumanosEntities())
        {
                if (!ModelState.IsValid) return View("../Generic/_ViewGenEdit", model);

                if (contexto.HoraEntradaPorTurno.Where(x =>x.Estado && x.Pk_IdHoraEntradaPorTurno != model.Id).Any(x => x.HoraEntrada == model.HoraEntrada && x.Fk_IdTipoPlanilla==model.TipoPlanilla.IdDropdown))
                {
                    TempData["ResponseMessage"] = Respuesta(false, $"Editar {ControllerContext.IdentifierPropertyName()}", "El registro ya es existente");
                    model.Turno = new DropdownListSupport(GetListTurnosParaSelect(), "value", "text");
                    model.TipoPlanilla = new DropdownListSupport(GetListTipoPlanillaParaSelect(), "value", "text");
                    return View("../Generic/_ViewGenEdit", model);
                }

                var modelEdit = contexto.HoraEntradaPorTurno.Find(model.Id);
                modelEdit.HoraEntrada = new TimeSpan(model.HoraEntrada.Hours, 0, 0);
                modelEdit.ModificadoPor = User.Identity.Name;
                modelEdit.FechaModificacion = DateTime.Now;
                modelEdit.Fk_IdTurno = model.Turno.IdDropdown;
                modelEdit.Fk_IdTipoPlanilla = model.TipoPlanilla.IdDropdown;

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
                    var model = contexto.HoraEntradaPorTurno.Find(id);
                    model.Estado = !model.Estado;
                    var estado = contexto.SaveChanges() > 0;
                    return Json(estado, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }















    }
}