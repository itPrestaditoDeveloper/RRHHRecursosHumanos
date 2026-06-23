using BaseTemplate.DB;
using BaseTemplate.Models.Historial;
using BaseTemplate.Models.Historicos;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Models.Planilla.ImprimirPlanilla;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize]
    public class ListarHistorialController : Controller
    {
        /// <summary>
        /// Generar listas a partir del IdPersona y despliegue en modal's
        /// </summary>
        /// <param name="IdPersona"></param>
        /// <returns></returns>
        #region Listas de historicos
        [HttpGet]
        public JsonResult GetListHistoricoContrato(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var list = context.HistoricoContratoPorPersona
                        .Where(x => x.Fk_IdPersonas == IdPersona)
                        .Select(AutoMapper.Mapper.Map<HistoricoContratoPorPersonaViewModel>).ToList();
                    var res = Json(list, JsonRequestBehavior.AllowGet);
                    return res;
                }
                catch (Exception e)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }
        [HttpGet]
        public JsonResult GetListHistoricoEmpleo(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var list = context.HistoricoEmpleoPorPersona
                        .Where(x => x.Fk_IdPersonas == IdPersona)
                        .Select(AutoMapper.Mapper.Map<HistoricoEmpleoPorPersonaViewModel>).ToList();
                    var res = Json(list, JsonRequestBehavior.AllowGet);
                    return res;
                }
                catch (Exception e)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }
        [HttpGet]
        public JsonResult GetListHistoricoPuesto(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var list = context.HistoricoPuestoPorPersona
                        .Where(x => x.Fk_IdPersonas == IdPersona)
                        .Select(AutoMapper.Mapper.Map<HistoricoPuestoPorPersonaViewModel>).OrderByDescending(z=>z.FechaCreacion).ToList();

                    for(var i=0; i < list.Count; i++)
                    {
                        if (i + 1 <list.Count)
                            list[i].PuestoAnterior = list[i + 1].Puesto;
                    }
                    var res = Json(list, JsonRequestBehavior.AllowGet);
                    return res;
                }
                catch (Exception e)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }
        [HttpGet]
        public JsonResult GetListHistoricoSueldo(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var list = context.HistoricoSueldoPorPersona
                        .Where(x => x.Fk_IdPersonas == IdPersona)
                        .Select(AutoMapper.Mapper.Map<HistoricoSueldoPorPersonaViewModel>).OrderByDescending(z=>z.FechaCreacion).ToList();

                    for (var i = 0; i < list.Count; i++)
                    {
                        if (i + 1 < list.Count)
                            list[i].SueldoAnterior = list[i + 1].Monto;
                    }

                    var res = Json(list, JsonRequestBehavior.AllowGet);
                    return res;
                }
                catch (Exception e)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }
        [HttpGet]
        public JsonResult GetListHistoricoTurno(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var list = context.HistoricoTurnoPorPersona
                        .Where(x => x.Fk_IdPersona == IdPersona)
                        .Select(AutoMapper.Mapper.Map<HistoricoTurnoPorPersonaViewModel>).OrderByDescending(z => z.FechaCreacion).ToList();

                    for (var i = 0; i < list.Count; i++)
                    {
                        if (i + 1 < list.Count)
                            list[i].TurnoAnterior = list[i + 1].Turno;
                    }


                    var res = Json(list, JsonRequestBehavior.AllowGet);
                    return res;
                }
                catch (Exception e)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }
        #endregion
        #region Generacion de modales
        public ActionResult ModalHistoricoContrato(int IdPersona)
        {
            return PartialView(IdPersona);
        }
        public ActionResult ModalHistoricoEmpleo(int IdPersona)
        {
            return PartialView(IdPersona);
        }
        public ActionResult ModalHistoricoPuesto(int IdPersona)
        {
            return PartialView(IdPersona);
        }
        public ActionResult ModalHistoricoSueldo(int IdPersona)
        {
            return PartialView(IdPersona);
        }
        public ActionResult ModalHistoricoTurno(int IdPersona)
        {
            return PartialView(IdPersona);
        }



        #endregion


        #region deduccion e ingreso
        public ActionResult ModalHistoricoDeducciones(int IdPersona)
        {
            var modelHistorialPlanilla = new HistorialDeduccionesPorPersonaViewModel();
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
               
                    var personaModel = context.Personas.Find(IdPersona);
                    modelHistorialPlanilla = new HistorialDeduccionesPorPersonaViewModel
                    {
                        //FechaInicial = planilla.FechaInicial,
                        //FechaFinal = planilla.FechaFinal,
                        NombrePersona = personaModel.Nombre + " " + personaModel.Apellido,
                        CodEmpleado = personaModel.CodigoEmpleado.Value.ToString(),
                        IdPersona = personaModel.Pk_IdPersonas,
                        ListaDetalleHistorico = new List<ListaPlanillaHistorialDeduccionPorPersona>()
  
                    };

                    var listDeduccionesDePlanillas = context.DeduccionesPorDetallePlanilla
                        .Where(x => x.DetallePlanilla.Fk_IdPersonas == IdPersona && x.Estado && x.DetallePlanilla.EstadoDetallePlanilla && x.DetallePlanilla.Planilla.EstadoPlanilla)
                        .ToList();

                    modelHistorialPlanilla.ListaDetalleDeduccionesEncabezado = listDeduccionesDePlanillas.GroupBy(z => z.Fk_IdDeducciones).Select(x => new ListaIngresoDeduccionesPorPersonaViewModel { Descripcion = x.First().Deducciones.Descripcion, IdIngresoDeduccion = x.First().Fk_IdDeducciones }).ToList();

                    var listaPlanillasPorPersona = context.DetallePlanilla.Where(z => z.Fk_IdPersonas == IdPersona && z.EstadoDetallePlanilla && z.Planilla.EstadoPlanilla).ToList();

                    foreach( var detalle in listaPlanillasPorPersona)
                    {
                        var model = new ListaPlanillaHistorialDeduccionPorPersona();
                        model.IdPlanilla = detalle.Fk_IdPlanilla;
                        model.IdDetallePlanilla = detalle.Pk_IdDetallePlanilla;
                        model.DescripcionPlanilla = detalle.Planilla.Descripcion;
                        model.FechaInicial = detalle.Planilla.FechaInicial;
                        model.FechaFinal = detalle.Planilla.FechaFinal;
                        model.ListaDetalleDeducciones = new List<ListaIngresoDeduccionesPorPersonaViewModel>();
                       // model.ListaDetalleIngresos = new List<ListaIngresoDeduccionesPorPersonaViewModel>();

                        foreach(var deduccion in modelHistorialPlanilla.ListaDetalleDeduccionesEncabezado)
                        {
                            
                            var Monto = detalle.DeduccionesPorDetallePlanilla.FirstOrDefault(x => x.Fk_IdDeducciones == deduccion.IdIngresoDeduccion && x.Estado)?.Monto ?? 0;

                            var modelDeduccion = new ListaIngresoDeduccionesPorPersonaViewModel
                            {
                                IdIngresoDeduccion = deduccion.IdIngresoDeduccion,
                                Descripcion = deduccion.Descripcion,
                                Monto = Monto
                            };
                            model.ListaDetalleDeducciones.Add(modelDeduccion);

                        }

                        modelHistorialPlanilla.ListaDetalleHistorico.Add(model);

                    }

                   

                }
             
            }
            catch (Exception e)
            {
               
            }

            return PartialView(modelHistorialPlanilla);
        }


        #endregion


    }
}
