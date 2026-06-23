using BaseTemplate.Classes;
using BaseTemplate.Classes.Reflection;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Models.Prestaciones;
using BaseTemplate.Models.Prestamo;
using BaseTemplate.Planilla;
using BaseTemplate.Prestaciones;
using BaseTemplate.Reportes.Prestaciones;
using BaseTemplate.Reportes.Prestaciones.Reports;
using BaseTemplate.Reportes.Prestamo;
using CrystalDecisions.Shared;
using Humanizer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoPrestaciones")]
    public class PrestacionesController : BaseController
    {
        // GET: Prestaciones
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult CargarPrestaciones()
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.Prestaciones.Where(x=>(x.EstadoPrestacion??false) && x.Personas.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListaPrestacionesViewModel>).ToList();
                return Json(lista, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult VerPrestacionesParaEmpleado()
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.ListaTipoRenuncia = GetListTipoRenunciaParaSelect();

            return View(new EncabezadoPrestacionesViewModel {FechaRetiro = DateTime.Now, FechaAnuncio = DateTime.Now });
        }

        public ActionResult VerInfoEmpleadoParaPrestaciones(int id, int idTipoRenuncia, DateTime fechaRetiro, DateTime fechaAnuncio, int porcentajePagar)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(id);
                var model = CalculoPrestaciones.ObtenerInformacionBasicaParaCalcularPrestaciones(id, idTipoRenuncia, fechaRetiro, fechaAnuncio, porcentajePagar);
                //Calculos Prestaciones
                model.Cesantia = new CheckValueSupport((CalculoCesantia.CalcularCesantiaParaPrestaciones(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida)) * model.PorcentajeAPagar / 100);
                model.Preaviso = new CheckValueSupport(CalculoPreaviso.CalcularPreaviso(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida) * model.PorcentajeAPagar / 100);

                //Calculos Derechos
                model.DecimoCuarto = new CheckValueSupport(CalculoDecimoCuarto.CalcularDecimoCuarto(model.SueldoBase, model.FechaIngreso, model.FechaSalida));
                model.DecimoTercero = new CheckValueSupport(CalculoDecimoTercero.CalcularDecimoTercero(model.SueldoBase, model.FechaIngreso, model.FechaSalida));
                model.DiasTrabajadosPlanilla = new CheckValueSupport(Prestaciones.CalculoDiasTrabajados.CalcularDiasTrabajadosEnPlanilla(model.SueldoBase, model.IdEmpleado));
                model.Vacaciones = new CheckValueSupport(CalculoVacaciones.CalcularVacacionesEmpleadoPorAniosTrabajados(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida, model.IdEmpleado) + CalculoVacaciones.CalcularVacacionesEmpleadoProporcional(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida, model.IdEmpleado));
                model.AjusteHorasExtra = new CheckValueSupport(CalculoAjusteHorasExtra.CalcularAjusteHoraExtra(model.IdEmpleado, model.SueldoDiario));
                model.Indemnizacion = new CheckValueSupport(false, model.EsGeneroFemenino ? CalculoMotivoEmbarazo.CalcularIndemnizacion(model.SueldoPromedioDiario) : 0);
                model.PreNatal = new CheckValueSupport(false, model.EsGeneroFemenino ? CalculoMotivoEmbarazo.CalcularPreNatal(model.SueldoPromedioDiario) : 0);
                model.PostNatal = new CheckValueSupport(false, model.EsGeneroFemenino ? CalculoMotivoEmbarazo.CalcularPostNatal(model.SueldoPromedioDiario) : 0);
                model.Lactancia = new CheckValueSupport(false, model.EsGeneroFemenino ? CalculoMotivoEmbarazo.CalcularLactancia(model.SueldoPromedioDiario) : 0);
                model.ReservaLaboral = new CheckValueSupport(false,CalculoReservaLaboral.CalcularReservaLaboral(model.SueldoDiario, model.FechaIngreso, model.FechaSalida));
                model.OtrosIngresos = new CheckInputSupport();
                model.Bonos = new CheckValueSupport(CalculoBono.CalcularBonosParaPrestaciones(empleado).Monto);

                //Deducciones
                model.IHSS = new CheckValueSupport(CalculoDeducciones.CalcularDeduccionParaPrestaciones(GetConfiguracionId("Deduccion_IdIHSS"), empleado).Monto);
                model.ISR = new CheckValueSupport(CalculoDeducciones.CalcularDeduccionParaPrestaciones(GetConfiguracionId("Deduccion_IdISR"), empleado).Monto);
                model.Prestamo = new CheckValueSupport(CalculoPrestamo.CalcularSaldoPendienteDePrestamo(model.IdEmpleado));
                model.Adelantos = new CheckValueSupport(CalculoAdelantos.CalcularAdelantosParaPrestaciones(model.IdEmpleado));
                model.VacacionesAdelantadas = new CheckValueSupport(CalculoVacaciones.CalcularVacacionesEmpleadoAdelantadas(model.SueldoPromedio, model.FechaIngreso, model.FechaSalida, model.IdEmpleado));
                model.OtrasDeducciones = new CheckInputSupport();
                model =CalculoTipoRetiro.ValidacionesPorTipoRetiro(model);

                return PartialView(model);
            }


        }


        [HttpPost]
        public ActionResult GuardarPrestacionesDeEmpleado(InfoEmpleadoPrestacionesViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    if (context.Prestaciones.Any(x => x.IdPersona == model.IdEmpleado && x.EstadoPrestacion == true))
                    {
                        return MensajeRegistroExistente();
                    }

                    context.Prestaciones.Add(new DB.Prestaciones
                    {
                        IdPersona = model.IdEmpleado,
                        Fk_IdHistoricoContratoPorPersona = model.IdContrato,
                        IdTipoMotivoRetiro = model.IdTipoRenuncia,
                        PorcentajeAPagar = model.PorcentajeAPagar,
                        FechaContratacion = model.FechaIngreso,
                        FechaRetiro = model.FechaSalida,
                        FechaAnuncio = model.FechaAnuncio,
                        AniosLaborados = model.AniosLaborados,
                        MesesLaborados = model.MesesLaborados,
                        DiasLaborados = model.DiasLaborados,
                        SueldoBase = model.SueldoBase,
                        SueldoDiario = model.SueldoDiario,
                        SueldoPromedio = model.SueldoPromedio,
                        SueldoPromedioDiario = model.SueldoPromedioDiario,
                        SueldoPromedioExtra = model.SueldoPromedioExtra,
                        SueldoPromedioExtraDiario = model.SueldoPromedioExtraDiario,
                        SueldoPromedioMinisterio = model.SueldoPromedioMinisterio,
                        SueldoPromedioMinisterioDiario = model.SueldoPromedioMinisterioDiario,

                        Cesantia = !model.Cesantia.Checked ? 0 : model.Cesantia.Valor,
                        Preaviso = !model.Preaviso.Checked ? 0 : model.Preaviso.Valor,

                        DecimoCuarto = !model.DecimoCuarto.Checked ? 0 : model.DecimoCuarto.Valor,
                        DecimoTercero = !model.DecimoTercero.Checked ? 0 : model.DecimoTercero.Valor,
                        Vacaciones = !model.Vacaciones.Checked ? 0 : model.Vacaciones.Valor,
                        DiasLaboradosPeriodo = !model.DiasTrabajadosPlanilla.Checked ? 0 : model.DiasTrabajadosPlanilla.Valor,
                        AjusteHorasExtras = !model.AjusteHorasExtra?.Checked ?? false ? 0 : model.AjusteHorasExtra?.Valor,
                        Indemnizacion = !model.Indemnizacion.Checked ? 0 : model.Indemnizacion.Valor,
                        Lactancia = !model.Lactancia.Checked ? 0 : model.Lactancia.Valor,
                        Prenatal = !model.PreNatal.Checked ? 0 : model.PreNatal.Valor,
                        Postnatal = !model.PostNatal.Checked ? 0 : model.PostNatal.Valor,
                        ReservaLaboral = !model.ReservaLaboral.Checked?0:model.ReservaLaboral.Valor,
                        DescripcionOtrosIngresos = !model.OtrosIngresos.Checked?"": string.IsNullOrEmpty(model.OtrosIngresos.Descripcion)?"Otros":model.OtrosIngresos.Descripcion,
                        MontroOtrosIngresos = !model.OtrosIngresos.Checked?0:model.OtrosIngresos.Valor,
                        Bonos = !model.Bonos.Checked ? 0 : model.Bonos.Valor,

                        IHSS = !model.IHSS.Checked ? 0 : model.IHSS.Valor,
                        ISR = !model.ISR.Checked ? 0 : model.ISR.Valor,
                        Prestamo = !model.Prestamo.Checked ? 0 : model.Prestamo.Valor,
                        Adelanto = !model.Adelantos?.Checked ?? false ? 0 : model.Adelantos?.Valor,
                        VacacionesAdelanto = !model.VacacionesAdelantadas?.Checked ?? false ? 0 : model.VacacionesAdelantadas?.Valor,
                        DescripcionOtrasDeducciones = !model.OtrasDeducciones.Checked ? "" : string.IsNullOrEmpty(model.OtrasDeducciones.Descripcion) ? "Otros" : model.OtrasDeducciones.Descripcion,
                        MontoOtrasDeducciones = !model.OtrasDeducciones.Checked ? 0 : model.OtrasDeducciones.Valor,

                        TotalPagar = model.TOTALAPAGAR,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoPrestacion = true,

                    });

                    var result = context.SaveChanges() > 0;
                    return MensajeRespuesta(result, $"Prestaciones", result ? "Guardado Satisfactoriamente" : "Error al guardar");
                }
            }
            catch(Exception e)
            {
                return MensajeException(e);
            }
          
           
        }

        public ActionResult DeshabilitarPrestacion(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestacion = context.Prestaciones.Find(id);
                prestacion.EstadoPrestacion = false;
                var result = context.SaveChanges() > 0;
                return MensajeDeshabilitado(result);
            }
        }

        public ActionResult AutorizarPrestacion(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestacion = context.Prestaciones.Find(id);
                prestacion.PrestacionAprobada = true;
                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result,"Autorizar Prestacion","Autorizado exitosamente");
            }
        }


        [HttpGet]
        public JsonResult ObtenerPorcentajeAPagarTipoRetiro(int id)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                return Json(context.TipoMotivoRetiro.Find(id).PorcentajeAPagar ?? 100, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public ActionResult VerInformacionPrestacionExistente(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestacion = context.Prestaciones.Find(id);
                var modelo = AutoMapper.Mapper.Map<VerInformacionPrestacionExistenteViewModel>(prestacion);
                return View(modelo);
            }
        }

        [HttpPost]
        public ActionResult ImprimirCalculoPrestacionExistente(int id)
        {
            var reporte = new CalculoPrestacionesReport();
            reporte.ConfigureDatasource(id);
            TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetFiniquitoDePrestaciones(int id)
        {
            var reporte = new CartaFiniquitoSolvenciaPrestacionesReport();
            reporte.ConfigureDatasource(id);

            TempData["CrystalReportSource"] = reporte.GetReportStream(ExportFormatType.PortableDocFormat);
            return Json(true, JsonRequestBehavior.AllowGet);
        }


        


    }
}