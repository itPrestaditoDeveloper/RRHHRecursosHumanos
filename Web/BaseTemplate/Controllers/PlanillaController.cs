using BaseTemplate.App_Helper;
using BaseTemplate.App_Service.EmailService;
using BaseTemplate.Classes;
using BaseTemplate.Classes.Definitions;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Feriados;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Models.Planilla.ImprimirPlanilla;
using BaseTemplate.Models.RegistroEntradaSalidaEmpleado;
using BaseTemplate.Models.ResumenPagoHorasExtra;
using BaseTemplate.Planilla;
using BaseTemplate.Planilla.Modelos;
using BaseTemplate.Reportes.Planilla;
using BaseTemplate.Reportes.Planilla.Reports;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoPlanilla")]
    public class PlanillaController : BaseController
    {

        public ActionResult IndexPlanilla()
        {
            ViewBag.IdTipoContrato_Permanente = GetConfiguracionId("TipoContrato_IdPermanente");
            ViewBag.IdTipoContrato_Temporal = GetConfiguracionId("TipoContrato_IdTemporal");
            ViewBag.EsContratoEspecial = UserConfigurationManager.ConAccesoContratoEspecial;
            return View();
        }

        public JsonResult CargarListaPlanillaSemanal()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var idPlanillaSemanal = GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal");
                var lista = Json(context.Planilla.Where(x => x.EstadoPlanilla && x.Fk_IdTipoPlanilla == idPlanillaSemanal && x.PlanillaEspecial == UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListarPlanillaViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        public JsonResult CargarListaPlanillaQuincenal()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var idPlanillaQuincenal = GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
                var lista = Json(context.Planilla.Where(x => x.EstadoPlanilla && x.Fk_IdTipoPlanilla == idPlanillaQuincenal && x.PlanillaEspecial == UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListarPlanillaViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        public ActionResult VerInformacionDePlanilla(int Id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(Id);
                return View(new CrearPlanillaViewModel
                {
                    Pk_IdPlanilla = planilla.Pk_IdPlanilla,
                    FechaInicial = planilla.FechaInicial,
                    FechaFinal = planilla.FechaFinal,
                    CantidadEmpleados = planilla.DetallePlanilla.Count(x => x.EstadoDetallePlanilla),
                    Codigo = planilla.Codigo,
                    TotalAPagar = planilla.TotalAPagar,
                    Descripcion = planilla.Descripcion,
                });
            }
        }

        public JsonResult CargarListaDetallePlanillaSemanal(int IdPlanilla)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var listaPlanilla = context.DetallePlanilla.Where(x => x.EstadoDetallePlanilla && x.Fk_IdPlanilla == IdPlanilla).Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();
                //var idTipoPlanilla = listaPlanilla.FirstOrDefault().IdTipoPlanilla;
                //var IdDeduccion_IhssEmpresa = GetConfiguracionId("Deduccion_IdIhssEmpresa");
                //var deduccion = context.Deducciones.Find(IdDeduccion_IhssEmpresa);
                //var CalculoDeduccion = new CalculosParaPlanilla();


                //var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(deduccion);

                //var PorRecurrencia = deduccion.DeduccionesPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == idTipoPlanilla && x.Estado);

                //ModelIngresoDeduccion.IdTipoPlanilla = idTipoPlanilla;
                //ModelIngresoDeduccion.ValorDivision = (PorRecurrencia)?.TotalPlanillasAlMes ?? 1;
                //foreach (var detalle in listaPlanilla)
                //{
                //    ModelIngresoDeduccion.Salario = detalle.Sueldo;
                //    ModelIngresoDeduccion.IdPersona = detalle.Fk_IdPersonas;
                //    var modelo = CalculoDeduccion.Calcular(ModelIngresoDeduccion);

                //    detalle.TotalAPagarIHSSEmpresa = modelo.Monto;
                //}


                var lista = Json(listaPlanilla, JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        public ActionResult VerDetallePlanilaIngresosDeducciones(int idDetallePlanilla)
        {
            return PartialView(new CrearDetalleIngresosDeduccionesViewModel { IdDetalle = idDetallePlanilla });
        }

        public ActionResult Ingresos_CargarListaDetallePlanilaPorEmpleado(int Id) //IdDetalle
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.IngresosPorDetallePlanilla.Where(x => x.Estado && x.Fk_IdDetallePlanilla == Id).Select(x => new ListaIngresoDeduccionesPorPersonaViewModel
                {
                    Pk_IdIngresosDeduccionPorDetallePlanilla = x.Pk_IdIngresosPorDetallePlanilla,
                    Descripcion = x.Ingresos.Descripcion,
                    CuentaContable = x.CuentaContable,
                    Observacion = x.Observacion ?? "",
                    Monto = x.Monto
                }).ToList();

                return Json(lista, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Deducciones_CargarListaDetallePlanilaPorEmpleado(int Id) //IdDetalle
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.DeduccionesPorDetallePlanilla.Where(x => x.Estado && x.Fk_IdDetallePlanilla == Id).Select(x => new ListaIngresoDeduccionesPorPersonaViewModel
                {
                    Pk_IdIngresosDeduccionPorDetallePlanilla = x.Pk_IdDeduccionesPorDetallePlanilla,
                    Descripcion = x.Deducciones.Descripcion,
                    CuentaContable = x.CuentaContable,
                    Observacion = x.Observacion ?? "",
                    Monto = x.Monto
                }).ToList();

                return Json(lista, JsonRequestBehavior.AllowGet);
            }
        }


        public async Task<JsonResult> EnviarCorreoComprobante(int IdPlanilla, int IdDetallePlanilla, int IdEmpleado)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
               
                    var respuesta = await EnviarCorreoPlanilla(IdPlanilla, IdDetallePlanilla, IdEmpleado);

                    var parametros = respuesta.GetType();

                    var error = (List<string>)parametros.GetProperty("error").GetValue(respuesta, null);
                    var mensaje = (string)parametros.GetProperty("Mensaje").GetValue(respuesta, null);
                    var Estado = (bool)parametros.GetProperty("Estado").GetValue(respuesta, null);
                    //var _emailTemplateService = new EmailTemplateService();
                    //var modelCorreo = new SendEmailViewModel();

                    //var empleado = contexto.Personas.FirstOrDefault(x => x.Pk_IdPersonas == IdEmpleado);
                    //var planilla = contexto.Planilla.FirstOrDefault(x => x.Pk_IdPlanilla == IdPlanilla);
                    //if (string.IsNullOrEmpty(empleado.CorreoElectronicoLaboral))
                    //{
                    //    return Json(new { Estado = false, Mensaje = $"El correo al empleado { empleado.Nombre } {empleado.Apellido } no pudo ser enviado" }, JsonRequestBehavior.AllowGet);
                    //}

                    //modelCorreo.DestinationEmail = empleado.CorreoElectronicoLaboral;
                    //modelCorreo.Subject = $"{planilla.Descripcion} para {empleado.Nombre} {empleado.Apellido}.pdf";


                    //var report = new ComprobantePagoPlanillaPorPersonaReport();
                    //report.ConfigureDatasource(new { IdPlanilla, IdDetallePlanilla });

                    //var reporte = report.GetReportStream(ExportFormatType.PortableDocFormat);// reportDocument.ExportToStream(ExportFormatType.PortableDocFormat);

                    //modelCorreo.Attachment = new Attachment(reporte, $"{planilla.Descripcion} para {empleado.Nombre} {empleado.Apellido}.pdf");

                    ////var memoryStream = new MemoryStream();
                    ////reporte.CopyTo(memoryStream);
                    ////var reporteHMTL = memoryStream.ToArray();

                    //modelCorreo.Body = $"Hola: {empleado.Nombre} {empleado.Apellido} <br/><br/>Adjunto encontrara su boleta de pago <br/><br/>Nota: Favor no responder este correo, cualquier consulta al respecto avocarse a Recursos Humanos. <br/><br/>Saludos.";

                    //var respuesta = await _emailTemplateService.EnviarPlanilla(modelCorreo);
                    if (Estado)
                    {
                        return Json(new { Estado = respuesta, Mensaje = "Planilla enviada" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = respuesta, Mensaje = "Error de red" }, JsonRequestBehavior.AllowGet);
                    }

            }
        }



        public async Task<JsonResult> EnviarCorreosComprobantesPlanilla(int IdPlanilla)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
               
                    var respuesta = await EnviarCorreoPlanilla(IdPlanilla);
                    //var _emailTemplateService = new EmailTemplateService();
                    //var modelCorreo = new SendEmailViewModel();
                    


                    var parametros = respuesta.GetType();

                    var error = (List<string>)parametros.GetProperty("error").GetValue(parametros, null);
                    var mensaje = (string)parametros.GetProperty("Mensaje").GetValue(parametros, null);
                    var Estado = (bool)parametros.GetProperty("Estado").GetValue(parametros, null);

                    ////var empleado = contexto.Personas.FirstOrDefault(x => x.Pk_IdPersonas == IdEmpleado);
                    //var planilla = contexto.Planilla.FirstOrDefault(x => x.Pk_IdPlanilla == IdPlanilla);

                    ////var empleados = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).Select(x => x.Fk_IdPersonas).ToList();
                    //var detalle = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).ToList();
                    //foreach (var detallePlanilla in detalle)
                    //{
                    //    var empleado = detallePlanilla.Personas;


                    //    if (string.IsNullOrEmpty(empleado.CorreoElectronicoLaboral))
                    //    {
                    //        error.Add($"El correo al empleado { empleado.Nombre } {empleado.Apellido } no pudo ser enviado <br/>");
                    //        continue;
                    //    }

                    //    modelCorreo.DestinationEmail = empleado.CorreoElectronicoLaboral;
                    //    modelCorreo.Subject = $"Comprobante planilla #{planilla.CorrelativoPlanilla} - {empleado.Nombre} {empleado.Apellido}.pdf";


                    //    var report = new ComprobantePagoPlanillaPorPersonaReport();
                    //    report.ConfigureDatasource(new { IdPlanilla, IdDetallePlanilla = detallePlanilla.Pk_IdDetallePlanilla });

                    //    var reporte = report.GetReportStream(ExportFormatType.PortableDocFormat);// reportDocument.ExportToStream(ExportFormatType.PortableDocFormat);



                    //    modelCorreo.Attachment = new Attachment(reporte, $"Comprobante planilla #{planilla.CorrelativoPlanilla} - {empleado.Nombre} {empleado.Apellido}.pdf");

                    //    //var memoryStream = new MemoryStream();
                    //    //reporte.CopyTo(memoryStream);
                    //    //var reporteHMTL = memoryStream.ToArray();

                    //    modelCorreo.Body = $"Hola: {empleado.Nombre} {empleado.Apellido} <br/><br/>Adjunto encontrara su boleta de pago <br/><br/>Nota: Favor no responder este correo, cualquier consulta al respecto avocarse a Recursos Humanos. <br/><br/>Saludos."; 

                    //    await _emailTemplateService.EnviarPlanilla(modelCorreo);
                    //}
                    return Json(new { Estado = true, Mensaje = "Planilla enviada", error }, JsonRequestBehavior.AllowGet);

                
            }
        }


        





        #region Crear Planilla

        public ActionResult CrearPlanillaPorArea(int idArea)
        {

            var idPlanillaQuincenal = GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var Correlativo_Planilla = GetCorrelativo("Correlativo_PlanillaQuincenal");
            ViewBag.ListaNumeroPlanilla = new List<SelectListItem> { new SelectListItem { Text = "1. Primera Planilla", Value = 1.ToString() }, new SelectListItem { Text = "2. Segunda Planilla", Value = 2.ToString() } };

            var fechaHoy = DateTime.Now.Date.Add(new TimeSpan(0, 0, 0));

            using (var context = new CoreRecursosHumanosEntities())
            {
                var areaModel = context.Area.Find(idArea);
                var model = new CrearPlanillaViewModel
                {
                    Codigo = Correlativo_Planilla,
                    CorrelativoPlanilla = DateTime.Now.Year + "-" + Correlativo_Planilla,
                    Fk_IdTipoPlanilla = idPlanillaQuincenal,
                    EsPlanillaQuincenal = true,
                    IdArea = idArea,
                    DescripcionArea = areaModel.name,
                    ClasePlanilla = "Quincenal"
                };

                if (fechaHoy.Day > 15)
                {
                    model.FechaFinal = new DateTime(fechaHoy.Year, fechaHoy.Month, DateTime.DaysInMonth(fechaHoy.Year, fechaHoy.Month));
                    model.FechaInicial = new DateTime(model.FechaFinal.Year, model.FechaFinal.Month, 16);
                    model.NumeroPlanillaAlMes = 2;
                    model.Descripcion = "Planilla Quincenal #2, " + "Area " + areaModel.name;
                }
                else
                {
                    model.FechaFinal = new DateTime(fechaHoy.Year, fechaHoy.Month, 15);
                    model.FechaInicial = new DateTime(model.FechaFinal.Year, model.FechaFinal.Month, 1);
                    model.NumeroPlanillaAlMes = 1;
                    model.Descripcion = "Planilla Quincenal #1, " + "Area " + areaModel.name;
                }

                return View(model);

            }
        }

        public async Task<JsonResult> CalcularDetallePlanilla(DateTime FechaInicial, DateTime FechaFinal, int idTipoPlanilla, int NumeroPlanillaAlMes, int? IdArea)
        {
            var ListaDetallePlanilla = await CalcularPlanilla.ObtenerListaDetallePlanilla(FechaInicial, FechaFinal, idTipoPlanilla, NumeroPlanillaAlMes, IdArea);
            var listajson = Json(ListaDetallePlanilla, JsonRequestBehavior.AllowGet);
            listajson.MaxJsonLength = Int32.MaxValue;
            return listajson;
        }

        public ActionResult VerListaResumenHorasTrabajadasPorEmpleadoParaCrearPlanilla(List<ListaResumenHorasTrabajadasViewModel> lista)
        {
            lista = (lista ?? new List<ListaResumenHorasTrabajadasViewModel>()).OrderBy(x => x.FechaRegistro).ToList();
            return PartialView(lista);
        }

        public ActionResult VerListaHorasExtraPorEmpleadoParaCrearPlanilla(List<ListarPagoHorasExtraViewModel> lista)
        {
            lista = (lista ?? new List<ListarPagoHorasExtraViewModel>()).OrderBy(x => x.FechaIngreso).ToList();
            var listaAgrupadaPorDia = lista.GroupBy(x => x.FechaIngreso.DayOfYear).ToList();
            return PartialView(listaAgrupadaPorDia);
        }

        public ActionResult VerDetallePlanilaIngresosDeduccionesParaCrearPlanilla(CrearDetallePlanillaViewModel Detalle)
        {
            return PartialView(Detalle);
        }

        [HttpPost]
        public ActionResult CrearPlanilla(CrearPlanillaViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                if (context.Planilla.Any(x =>
                x.PlanillaEspecial == UserConfigurationManager.ConAccesoContratoEspecial &&
                x.EstadoPlanilla && !(x.FueAutorizado ?? false) &&
                x.Fk_IdTipoPlanilla == model.Fk_IdTipoPlanilla &&
                x.IdArea == model.IdArea &&
                x.ClasePlanilla == model.ClasePlanilla)) return MensajeRespuesta(false, "No se puede crear la Planilla", "Hay una planilla pendiente sin autorizar");

                var codigo = GetCorrelativo(model.EsPlanillaQuincenal ? "Correlativo_PlanillaQuincenal" : "Correlativo_PlanillaSemanal");
                var Correlativo_Planilla = DateTime.Now.Year + "-" + codigo;

                var PlanillaNueva = context.Planilla.Add(AutoMapper.Mapper.Map<DB.Planilla>(model));
                PlanillaNueva.PlanillaEspecial = UserConfigurationManager.ConAccesoContratoEspecial;
                PlanillaNueva.TotalAPagar = model.ListaDetallePlanilla.Sum(x => x.TotalAPagar);
                PlanillaNueva.Codigo = codigo;
                PlanillaNueva.CorrelativoPlanilla = Correlativo_Planilla;
                PlanillaNueva.NumeroPlanillaAlMes = model.NumeroPlanillaAlMes;
                PlanillaNueva.CantidadEmpleados = model.ListaDetallePlanilla.Count;
                PlanillaNueva.IdArea = model.IdArea > 0 ? model.IdArea : (int?)null;
                PlanillaNueva.UsuarioCreadorPlanilla = User.Identity.Name;
                PlanillaNueva.ClasePlanilla = model.ClasePlanilla;

                foreach (var detalle in model.ListaDetallePlanilla)
                {
                    var detallePlanilla = AutoMapper.Mapper.Map<DetallePlanilla>(detalle);

                    if (detalle.ListaDetalleIngresos != null)
                        detalle.ListaDetalleIngresos.ToList().ForEach(x =>
                        {
                            detallePlanilla.IngresosPorDetallePlanilla.Add(AutoMapper.Mapper.Map<IngresosPorDetallePlanilla>(x));
                        });

                    if (detalle.ListaDetalleDeducciones != null)
                        detalle.ListaDetalleDeducciones.Where(x => x != null).ToList().ForEach(x =>
                        {
                            detallePlanilla.DeduccionesPorDetallePlanilla.Add(AutoMapper.Mapper.Map<DeduccionesPorDetallePlanilla>(x));

                            if (x.ListaDetallePrestamo != null)
                            {
                                x.ListaDetallePrestamo.ForEach(z =>
                                {

                                    detallePlanilla.DeduccionCuotaDePrestamoPorPlanilla.Add(AutoMapper.Mapper.Map<DeduccionCuotaDePrestamoPorPlanilla>(z));
                                });
                            }
                        });

                    if (detalle.ListaHorasExtraGeneral != null)
                        detalle.ListaHorasExtraGeneral.Where(x => x != null).ToList().ForEach(x =>
                        {
                            detallePlanilla.ResumenPagoHorasExtraPorPlanilla.Add(AutoMapper.Mapper.Map<ResumenPagoHorasExtraPorPlanilla>(x));
                        });

                    if (detalle.ListaResumenHorasTrabajadas != null)
                        detalle.ListaResumenHorasTrabajadas.Where(x => x != null).ToList().ForEach(x =>
                        {
                            detallePlanilla.ResumenHorasTrabajadasPorPlanilla.Add(AutoMapper.Mapper.Map<ResumenHorasTrabajadasPorPlanilla>(x));
                        });

                    PlanillaNueva.DetallePlanilla.Add(detallePlanilla);
                }

                var result = context.SaveChanges() > 0;
                if (result) SumarCorrelativo(model.EsPlanillaQuincenal ? "Correlativo_PlanillaQuincenal" : "Correlativo_PlanillaSemanal");

                return MensajeCrear(result);
            }

        }

        #endregion


        #region MANTENIMIENTO PLANILLA
        public ActionResult DeshabilitarPlanilla(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(id);
                planilla.EstadoPlanilla = false;
                //var result = true;
                var result = context.SaveChanges() > 0;
                return MensajeDeshabilitado(result);
            }
        }

        public ActionResult AutorizarPlanilla(int id, string autorizadoPor)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(id);
                planilla.FueAutorizado = true;
                planilla.AutorizadoPor = string.IsNullOrEmpty(autorizadoPor.Trim()) ? User.Identity.Name : autorizadoPor;
                planilla.FechaAutorizacion = DateTime.Now;
                planilla.ModificadoPor = User.Identity.Name;
                planilla.FechaModificacion = DateTime.Now;

                foreach (var detalle in planilla.DetallePlanilla)
                {
                    //Resumen Horas Trabajadas
                    var TipoRegistroDiario_IdIncapacidad = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdIncapacidad");
                    var idEstadoAprobado = ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
                    var ListaIncapacidadesPorDiaEmpleado = context.DiasPorIncapacidad.Where(x => x.Estado && x.Confirmado && x.Incapacidades.Fk_IdEstadoGeneral == idEstadoAprobado && x.Incapacidades.Fk_IdPersonas == detalle.Fk_IdPersonas).ToList();


                    detalle.ResumenHorasTrabajadasPorPlanilla.ToList().ForEach(x =>
                    {
                        x.ResumenHorasTrabajadas.FuePagado = true;
                        x.ResumenHorasTrabajadas.ConsideradoEnPlanilla__ = true;

                        //Incapacidad
                        if (x.ResumenHorasTrabajadas.Fk_IdTipoRegistroDiario == TipoRegistroDiario_IdIncapacidad)
                        {
                            var diaIncapacidad = ListaIncapacidadesPorDiaEmpleado.FirstOrDefault(z => z.FechaIncapacidad == x.ResumenHorasTrabajadas.FechaRegistro);
                            if (diaIncapacidad != null)
                            {
                                diaIncapacidad.Fk_IdDetallePlanilla = detalle.Pk_IdDetallePlanilla;
                                diaIncapacidad.FuePagado = true;
                            }
                        }

                        //Vacaciones


                    });

                    //horas Extra
                    detalle.ResumenPagoHorasExtraPorPlanilla.ToList().ForEach(x => { x.ResumenPagoHorasExtra.FuePagado = true; });

                    //Ajuste Horas Trabajadas en planillas pasadas

                    detalle.Personas.ResumenHorasTrabajadas.Where(x => x.Estado && !x.FuePagado && !x.ConsideradoEnPlanilla__ && x.FechaRegistro <= planilla.FechaInicial).ToList().ForEach(x =>
                    {
                        x.FuePagado = true;
                        x.ConsideradoEnPlanilla__ = true;
                        x.ResumenPagoHorasExtra.ToList().ForEach(z => { z.FuePagado = true; }

                        );
                    });


                    //Deducciones Prestamo
                    if (detalle.DeduccionCuotaDePrestamoPorPlanilla.Any(x => x.Estado))
                    {
                        detalle.DeduccionCuotaDePrestamoPorPlanilla.Where(x => x.Estado).ToList().ForEach(x =>
                        {
                            x.Prestamo.DetallePrestamo.Add(AutoMapper.Mapper.Map<DetallePrestamo>(x));
                            ActualizarEstadoPrestamo(x.Fk_IdPrestamo);
                        });
                    }
                }
                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result, "Autorizar Planilla", result ? "Autorizado exitosamente" : "Error al autorizar");
            }
        }

        public JsonResult DeshabilitarDetallePlanilla(int IdDetallePlanilla)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var detallePlanilla = context.DetallePlanilla.Find(IdDetallePlanilla);
                detallePlanilla.EstadoDetallePlanilla = false;

                detallePlanilla.Planilla.TotalAPagar -= detallePlanilla.TotalAPagar;
                detallePlanilla.Planilla.CantidadEmpleados -= 1;
                var result = context.SaveChanges();
                return MensajeDeshabilitado(result > 0);

            }
        }


        #endregion


        ///calculos

        #region VISTA PREVIA
        public ActionResult VistaResumenPlanilla(int Id, int? IdTipoContrato)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var idPlanillaQuincenal = GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
                var planilla = context.Planilla.Find(Id);
                var TipoContrato = context.TipoContrato.Find(IdTipoContrato ?? 0);
                var modelPlanilla = new ImprimirPlanillaViewModel
                {
                    Pk_IdPlanilla = planilla.Pk_IdPlanilla,
                    FechaInicial = planilla.FechaInicial,
                    FechaFinal = planilla.FechaFinal,
                    // CantidadEmpleados = planilla.CantidadEmpleados,
                    Codigo = planilla.Codigo,
                    Descripcion = "Reporte de Planilla: " + planilla.TipoPlanilla.Descripcion + " " + (TipoContrato?.Descripcion ?? "") + " No." + planilla.Codigo,
                    Encabezado = "PRESTADITO S.A. DE C.V.",
                    EsPlanillaQuincenal = planilla.Fk_IdTipoPlanilla == idPlanillaQuincenal,
                    Fk_IdTipoPlanilla = planilla.Fk_IdTipoPlanilla,
                    NombreTipoPlanilla = planilla.TipoPlanilla.Descripcion,
                    Observacion = "Observacion: Cargada Fiscalmente en " + planilla.FechaInicial.ToString("MMMM") + " de " + planilla.FechaInicial.Year,
                };
                //if (IdTipoContrato != null)
                //{
                //    modelPlanilla.ListaDetallePlanilla = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla && x.Personas.HistoricoContratoPorPersona.FirstOrDefault(z => z.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato == IdTipoContrato).Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();
                //}
                //else
                //{
                //    modelPlanilla.ListaDetallePlanilla = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();
                //}

                modelPlanilla.CantidadEmpleados = planilla.DetallePlanilla.Count(x => x.EstadoDetallePlanilla);
                modelPlanilla.TotalAPagar = planilla.DetallePlanilla.Sum(x => x.TotalAPagar);
                modelPlanilla.DetalleInfoEncabezado = "Observacion: Cargada Fiscalmente en " + planilla.FechaInicial.ToString("MMMM") + " de " + planilla.FechaInicial.Year +
                    "        Fecha: " + planilla.FechaInicial.ToString("dd/MM/yyyy") + " - " + planilla.FechaFinal.ToString("dd/MM/yyyy") +
                    "        No. Empleados: " + modelPlanilla.CantidadEmpleados +
                    "        Total a Pagar Lps. :  " + modelPlanilla.TotalAPagar;
                //Plantillas para ingresos y deducciones

                return View(modelPlanilla);

            }
        }


        public ActionResult VistaPreliminarPlanilla(int Id, int? IdTipoContrato)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var idPlanillaQuincenal = GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
                var planilla = context.Planilla.Find(Id);
                var TipoContrato = context.TipoContrato.Find(IdTipoContrato ?? 0);
                var modelPlanilla = new ImprimirPlanillaViewModel
                {
                    Pk_IdPlanilla = planilla.Pk_IdPlanilla,
                    FechaInicial = planilla.FechaInicial,
                    FechaFinal = planilla.FechaFinal,
                    // CantidadEmpleados = planilla.CantidadEmpleados,
                    Codigo = planilla.Codigo,
                    Descripcion = planilla.Descripcion + " " + (TipoContrato?.Descripcion ?? "") + " No." + planilla.Codigo,
                    Encabezado = "PRESTADITO S.A. de C.V.",
                    EsPlanillaQuincenal = planilla.Fk_IdTipoPlanilla == idPlanillaQuincenal,
                    Fk_IdTipoPlanilla = planilla.Fk_IdTipoPlanilla,
                    NombreTipoPlanilla = planilla.TipoPlanilla.Descripcion,
                    Observacion = "Observacion: Cargada Fiscalmente en " + planilla.FechaInicial.ToString("MMMM") + " de " + planilla.FechaInicial.Year,
                    ClasePlanilla = planilla.ClasePlanilla,
                    IdArea = planilla.IdArea ?? 0
                };
                if (IdTipoContrato != null)
                {
                    modelPlanilla.ListaDetallePlanilla = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla && x.Personas.HistoricoContratoPorPersona.FirstOrDefault(z => z.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato == IdTipoContrato).Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();
                }
                else
                {
                    modelPlanilla.ListaDetallePlanilla = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();
                }

                modelPlanilla.CantidadEmpleados = modelPlanilla.ListaDetallePlanilla.Count();
                modelPlanilla.TotalAPagar = modelPlanilla.ListaDetallePlanilla.Sum(x => x.TotalAPagar);
                modelPlanilla.DetalleInfoEncabezado = "Observacion: Cargada Fiscalmente en " + planilla.FechaInicial.ToString("MMMM") + " de " + planilla.FechaInicial.Year +
                    "        Fecha: " + planilla.FechaInicial.ToString("dd/MM/yyyy") + " - " + planilla.FechaFinal.ToString("dd/MM/yyyy") +
                    "        No. Empleados: " + modelPlanilla.CantidadEmpleados +
                    "        Total a Pagar Lps. :  " + modelPlanilla.TotalAPagar;
                //Plantillas para ingresos y deducciones
                modelPlanilla.ListaDetalleIngresosEncabezado = context.Ingresos.Where(x => x.EstadoIngreso && x.AfectaPlanilla).Select(x => new ListaIngresoDeduccionesPorPersonaViewModel { Descripcion = x.Descripcion, IdIngresoDeduccion = x.Pk_IdIngresos }).ToList();
                modelPlanilla.ListaDetalleDeduccionesEncabezado = context.Deducciones.Where(x => x.EstadoDeduccion && x.AfectaPlanilla).Select(x => new ListaIngresoDeduccionesPorPersonaViewModel { Descripcion = x.Descripcion, IdIngresoDeduccion = x.Pk_IdDeducciones }).ToList();



                //reducir columnas con valores totales 0
                foreach (var detallePlanilla in modelPlanilla.ListaDetallePlanilla)
                {
                    modelPlanilla.ListaDetalleIngresosEncabezado.ForEach(z =>
                    {
                        z.Monto += detallePlanilla.ListaDetalleIngresos.Where(x => x.IdIngresoDeduccion == z.IdIngresoDeduccion).Sum(x => x.Monto);
                    });
                    modelPlanilla.ListaDetalleDeduccionesEncabezado.ForEach(z =>
                    {
                        z.Monto += detallePlanilla.ListaDetalleDeducciones.Where(x => x.IdIngresoDeduccion == z.IdIngresoDeduccion).Sum(x => x.Monto);
                    });
                }

                modelPlanilla.ListaDetalleIngresosEncabezado = modelPlanilla.ListaDetalleIngresosEncabezado.Where(z => z.Monto > 0).ToList();
                modelPlanilla.ListaDetalleDeduccionesEncabezado = modelPlanilla.ListaDetalleDeduccionesEncabezado.Where(z => z.Monto > 0).ToList();



                //Recorrer ingreso / deduccion por empleado
                foreach (var detalle in modelPlanilla.ListaDetallePlanilla)
                {

                    modelPlanilla.ListaDetalleIngresosEncabezado.ForEach(z =>
                    {
                        z.Monto = detalle.ListaDetalleIngresos.Where(x => x.IdIngresoDeduccion == z.IdIngresoDeduccion).Sum(x => x.Monto);
                    });
                    modelPlanilla.ListaDetalleDeduccionesEncabezado.ForEach(z =>
                    {
                        z.Monto = detalle.ListaDetalleDeducciones.Where(x => x.IdIngresoDeduccion == z.IdIngresoDeduccion).Sum(x => x.Monto);
                    });

                    detalle.ListaDetalleIngresos = modelPlanilla.ListaDetalleIngresosEncabezado.Select(x => new ListaIngresoDeduccionesPorPersonaViewModel { Descripcion = x.Descripcion, IdIngresoDeduccion = x.IdIngresoDeduccion, Monto = x.Monto }).ToList();
                    detalle.ListaDetalleDeducciones = modelPlanilla.ListaDetalleDeduccionesEncabezado.Select(x => new ListaIngresoDeduccionesPorPersonaViewModel { Descripcion = x.Descripcion, IdIngresoDeduccion = x.IdIngresoDeduccion, Monto = x.Monto }).ToList();

                }

                return View(modelPlanilla);

            }
        }

        [HttpGet]
        public ActionResult EditarPlanilla(int Id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
             try
             {
                 var idplanilla = context.DetallePlanilla.Where(x=> x.Pk_IdDetallePlanilla== Id).Select(x=>x.Fk_IdPlanilla).FirstOrDefault();
                 ViewBag.IdPlanilla = idplanilla;
                 var modelDb = context.DetallePlanilla.Find(Id);               
                return View("EditarPlanilla", new CrearDetallePlanillaViewModel
                {
                    Pk_IdDetallePlanilla = Id,
                    TotalDiasTrabajados = modelDb.TotalDiasTrabajados,
                    TotalDevengado = modelDb.TotalDevengado,
                    Sueldo = modelDb.Sueldo,
                    TotalAPagar = modelDb.TotalAPagar                  
                });

            }
            catch (Exception e)
             {
                    return MensajeException(e);
             }

            }
        }

        [HttpPost]
        public ActionResult EditarPlanilla(CrearDetallePlanillaViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    try
                    {
                        var planilla = context.DetallePlanilla.Find(model.Pk_IdDetallePlanilla);
                        if (planilla != null)
                        {
                            planilla.TotalDiasTrabajados = model.TotalDiasTrabajados;
                            planilla.TotalDevengado = model.TotalDevengado;
                            planilla.Sueldo = model.Sueldo;
                            planilla.TotalAPagar = model.TotalAPagar;
                            planilla.ModificadoPor = User.Identity.Name;
                            planilla.FechaModificacion = DateTime.Now;
                            var result = context.SaveChanges()> 0;
                            return MensajeEditar(result);
                        }

                        return MensajeRespuesta(false, "Editar registro", "Registro no encontrado.");
                    }
                    catch (Exception e)
                    {
                        return MensajeException(e);
                    }
                }
            }

            return MensajeRespuesta(false, "Editar registro", "Datos del modelo no son válidos.");
        }


        [HttpPost]
        public ActionResult ImprimirComprobantePagoPlanilla(int IdPlanilla)
        {
            var report = new ComprobantePagoPlanillaPorPersonaReport();
            report.ConfigureDatasource(IdPlanilla);

            TempData["CrystalReportSource"] = report.GetReportStream(ExportFormatType.PortableDocFormat);// reportDocument.ExportToStream(ExportFormatType.PortableDocFormat);
            //GetReportePlanilla(IdPlanilla);
            return Json(true, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public ActionResult ImprimirComprobantePagoPlanillaDetalle(int IdPlanilla, int IdDetallePlanilla)
        {
            var report = new ComprobantePagoPlanillaPorPersonaReport();
            report.ConfigureDatasource(new { IdPlanilla, IdDetallePlanilla });

            TempData["CrystalReportSource"] = report.GetReportStream(ExportFormatType.PortableDocFormat);// reportDocument.ExportToStream(ExportFormatType.PortableDocFormat);
            //GetReportePlanilla(new { IdPlanilla, IdDetallePlanilla });
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public HttpPostedFileBase GenerarArchivo(int IdPlanilla, int IdDetallePlanilla, string fileName)
        {
            var report = new ComprobantePagoPlanillaPorPersonaReport();
            report.ConfigureDatasource(new { IdPlanilla, IdDetallePlanilla });
            var DocumentoComprobante = new MemoryStream();
            var comprobante = report.GetReportStream(ExportFormatType.PortableDocFormat);
            comprobante.CopyTo(DocumentoComprobante);
            return new MemoryPostedFile(DocumentoComprobante.ToArray(), fileName);
        } 


        public async Task<JsonResult> EnviarComprobanteWhatsapp(int IdPlanilla, int IdDetallePlanilla, int IdEmpleado)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var planilla = contexto.Planilla.FirstOrDefault(x => x.Pk_IdPlanilla == IdPlanilla);
                var detallePlanilla = planilla.DetallePlanilla.FirstOrDefault(x => x.Pk_IdDetallePlanilla == IdDetallePlanilla);
                var empleado = detallePlanilla.Personas;

                if (String.IsNullOrEmpty(empleado.TelefonoMovil))
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }

                var fileName = $"Boleta de pago - {detallePlanilla.Pk_IdDetallePlanilla} {empleado.Nombre} {empleado.Apellido}.pdf";
                var archivo = GenerarArchivo(IdPlanilla, IdDetallePlanilla, fileName);
                await RobChatService.UploadFileServer148(archivo);

                var mensaje = $"Hola {empleado.Nombre} {empleado.Apellido}, \n\nAdjunto encontrara su boleta de pago correspondiente a {planilla.Descripcion}. \n\nNota: Favor no responder este correo, cualquier consulta al respecto comunicarse con Recursos Humanos. \n\nSaludos.";


                if (String.IsNullOrEmpty(empleado.TelefonoMovil))
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }

                await RobChatService.EnviarWhatsapp(empleado.TelefonoMovil.Replace("-",""), mensaje, $"https://orion.novanetgroup.com/Documento/WA/{fileName}");

                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }


        #endregion


        #region COMISIONES


        public ActionResult CrearPlanillaComisiones()
        {
            var idPlanillaQuincenal = GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var Correlativo_Planilla = GetCorrelativo("Correlativo_PlanillaQuincenal");
            ViewBag.ListaNumeroPlanilla = new List<SelectListItem> { new SelectListItem { Text = "1. Primera Planilla", Value = 1.ToString() }, new SelectListItem { Text = "2. Segunda Planilla", Value = 2.ToString() } };

            var fechaHoy = DateTime.Now.Date.Add(new TimeSpan(0, 0, 0));
            var model = new CrearPlanillaViewModel
            {
                Codigo = Correlativo_Planilla,
                CorrelativoPlanilla = DateTime.Now.Year + "-" + Correlativo_Planilla,
                Fk_IdTipoPlanilla = idPlanillaQuincenal,
                EsPlanillaQuincenal = true,
                NumeroPlanillaAlMes = 2,

                FechaFinal = new DateTime(fechaHoy.Year, fechaHoy.Month, DateTime.DaysInMonth(fechaHoy.Year, fechaHoy.Month)),
                FechaInicial = new DateTime(fechaHoy.Year, fechaHoy.Month, 1),
                Descripcion = "Planilla de Comisiones " + fechaHoy.ToString("MMMM") + " " + fechaHoy.Year,
                ClasePlanilla = "COMISIONES"
            };

            return View(model);
        }


        public async Task<JsonResult> CalcularDetallePlanillaComisiones(DateTime FechaInicial, DateTime FechaFinal, int idTipoPlanilla, int NumeroPlanillaAlMes, int? IdArea)
        {
            var ListaDetallePlanilla = await CalcularPlanilla.ObtenerListaDetallePlanillaComisiones(FechaInicial, FechaFinal, idTipoPlanilla, NumeroPlanillaAlMes, IdArea);

            var listajson = Json(ListaDetallePlanilla, JsonRequestBehavior.AllowGet);
            listajson.MaxJsonLength = Int32.MaxValue;
            return listajson;
        }


        [HttpPost]
        public ActionResult CrearPlanillaComisiones(CrearPlanillaViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                if (context.Planilla.Any(x =>
                x.PlanillaEspecial == UserConfigurationManager.ConAccesoContratoEspecial &&
                x.EstadoPlanilla && !(x.FueAutorizado ?? false) &&
                x.Fk_IdTipoPlanilla == model.Fk_IdTipoPlanilla &&
                x.IdArea == model.IdArea &&
                x.ClasePlanilla == model.ClasePlanilla
                )) return MensajeRespuesta(false, "No se puede crear la Planilla", "Hay una planilla pendiente sin autorizar");

                var codigo = GetCorrelativo(model.EsPlanillaQuincenal ? "Correlativo_PlanillaQuincenal" : "Correlativo_PlanillaSemanal");
                var Correlativo_Planilla = DateTime.Now.Year + "-" + codigo;

                model.ListaDetallePlanilla = model.ListaDetallePlanilla.Where(z => z.TotalMontoManual > 0).ToList();

                var PlanillaNueva = context.Planilla.Add(AutoMapper.Mapper.Map<DB.Planilla>(model));
                PlanillaNueva.PlanillaEspecial = UserConfigurationManager.ConAccesoContratoEspecial;
                PlanillaNueva.TotalAPagar = model.ListaDetallePlanilla.Sum(x => x.TotalMontoManual);
                PlanillaNueva.Codigo = codigo;
                PlanillaNueva.CorrelativoPlanilla = Correlativo_Planilla;
                PlanillaNueva.NumeroPlanillaAlMes = model.NumeroPlanillaAlMes;
                PlanillaNueva.CantidadEmpleados = model.ListaDetallePlanilla.Count;
                PlanillaNueva.IdArea = model.IdArea > 0 ? model.IdArea : (int?)null;
                PlanillaNueva.ClasePlanilla = "Comision";

                foreach (var detalle in model.ListaDetallePlanilla)
                {
                    var detallePlanilla = AutoMapper.Mapper.Map<DetallePlanilla>(detalle);
                    detallePlanilla.TotalAPagar = detalle.TotalMontoManual;
                    detallePlanilla.TotalDevengado = detalle.TotalMontoManual;

                    var detalleComision = new ListaIngresoDeduccionesPorPersonaViewModel
                    {
                        IdPersona = detalle.Fk_IdPersonas,
                        Descripcion = detalle.ClaseDetallePlanilla,
                        Monto = detalle.TotalMontoManual,
                        CuentaContable = detalle.CuentaContableComision,
                        IdIngresoDeduccion = detalle.IdIngresoDeduccion
                    };

                    detallePlanilla.IngresosPorDetallePlanilla.Add(AutoMapper.Mapper.Map<IngresosPorDetallePlanilla>(detalleComision));


                    PlanillaNueva.DetallePlanilla.Add(detallePlanilla);
                }

                var result = context.SaveChanges() > 0;
                if (result) SumarCorrelativo(model.EsPlanillaQuincenal ? "Correlativo_PlanillaQuincenal" : "Correlativo_PlanillaSemanal");

                return MensajeCrear(result);
            }

        }

        #endregion


        #region Ingreso/Deduccion Manual
        [HttpGet]
        public ActionResult AgregarIngresoDeduccionManualPlanilla(int idPlanilla, bool esIngreso)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(idPlanilla);

                var idTipoCalculoManual = GetConfiguracionId("TipoCalculo_IdManual");
                if (esIngreso)
                {
                    ViewBag.ListaIngresosManual = context.Ingresos.Where(z => z.EstadoIngreso && z.AfectaPlanilla).Select(z => new SelectListItem { Text = z.Descripcion, Value = z.Pk_IdIngresos.ToString() }).ToList();
                }
                else
                {
                    ViewBag.ListaIngresosManual = context.Deducciones.Where(z => z.EstadoDeduccion && z.AfectaPlanilla).Select(z => new SelectListItem { Text = z.Descripcion, Value = z.Pk_IdDeducciones.ToString() }).ToList();

                }

                return View(new CrearIngresoDeduccionManualViewModel
                {
                    Pk_IdPlanilla = planilla.Pk_IdPlanilla,
                    FechaInicial = planilla.FechaInicial,
                    FechaFinal = planilla.FechaFinal,
                    CantidadEmpleados = planilla.DetallePlanilla.Count(x => x.EstadoDetallePlanilla),
                    Codigo = planilla.Codigo,
                    CorrelativoPlanilla = planilla.CorrelativoPlanilla,
                    Descripcion = planilla.Descripcion,
                    EsIngreso = esIngreso
                });
            }
        }

        [HttpGet]
        public ActionResult VerListaDetallePlanillaParaAgregarIngresoDeduccionManual(int idPlanilla, bool esIngreso, int idIngresoDeduccion)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(idPlanilla);
                var idTipoCalculo_Manual = ConfiguracionesManager.GetConfiguracionId("TipoCalculo_IdManual");

                var EsPermitidoRecalcular = false;
                var DescripcionItem = "";
                if (esIngreso)
                {
                    var ingresoModel = context.Ingresos.Find(idIngresoDeduccion);
                    EsPermitidoRecalcular = ingresoModel.Fk_IdTipoCalculo != idTipoCalculo_Manual;
                    DescripcionItem = ingresoModel.Descripcion;
                }
                else
                {
                    var deduccionModel = context.Deducciones.Find(idIngresoDeduccion);
                    EsPermitidoRecalcular = deduccionModel.Fk_IdTipoCalculo != idTipoCalculo_Manual;
                    DescripcionItem = deduccionModel.Descripcion;
                }

                return PartialView(new CrearIngresoDeduccionManualViewModel
                {
                    Pk_IdPlanilla = planilla.Pk_IdPlanilla,
                    FechaInicial = planilla.FechaInicial,
                    FechaFinal = planilla.FechaFinal,
                    CantidadEmpleados = planilla.DetallePlanilla.Count(x => x.EstadoDetallePlanilla),
                    Codigo = planilla.Codigo,
                    Descripcion = planilla.Descripcion,
                    EsIngreso = esIngreso,
                    IdIngresoDeduccion = idIngresoDeduccion,
                    PermitidoRecalcular = EsPermitidoRecalcular,
                    DescripcionIngresoDeduccion = esIngreso ? context.Ingresos.Find(idIngresoDeduccion).Descripcion : context.Deducciones.Find(idIngresoDeduccion).Descripcion
                });
            }
        }

        public JsonResult CargarListaDetallePlanillaParaIngresoDeduccionManual(int idPlanilla, bool esIngreso, int idIngresoDeduccion)
        {


            using (var context = new CoreRecursosHumanosEntities())
            {
                var listaDetallePlanilla = context.DetallePlanilla.Where(x => x.EstadoDetallePlanilla && x.Fk_IdPlanilla == idPlanilla).ToList();//  .Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();

                var ListaDetallePlanillaFiltrada = new List<CrearDetalleIngresosDeduccionesViewModel>();
                foreach (var detallePlanilla in listaDetallePlanilla)
                {

                    if (esIngreso)
                    {
                        var tieneAsignado = detallePlanilla.Personas.IngresosPorPersona.Any(x => x.EstadoIngresosPorPersona && x.Fk_IdIngresos == idIngresoDeduccion);
                        if (tieneAsignado)
                        {
                            var ingresoDetalle = detallePlanilla.IngresosPorDetallePlanilla.FirstOrDefault(z => z.Estado && z.Fk_IdIngresos == idIngresoDeduccion) ?? new IngresosPorDetallePlanilla();

                            var model = new CrearDetalleIngresosDeduccionesViewModel
                            {
                                IdDetalle = detallePlanilla.Pk_IdDetallePlanilla,
                                Fk_IdPersonas = detallePlanilla.Fk_IdPersonas,
                                CodEmpleado = detallePlanilla.Personas.CodigoEmpleado ?? 0,
                                NombrePersona = detallePlanilla.Personas.Nombre + " " + detallePlanilla.Personas.Apellido,

                                Pk_IdIngresosDeduccionPorDetallePlanilla = ingresoDetalle.Pk_IdIngresosPorDetallePlanilla,
                                Fk_IdIngresosDeduccion = idIngresoDeduccion,
                                TotalMontoManual = ingresoDetalle.Monto,
                                CuentaContable = ingresoDetalle.CuentaContable,
                                Observacion = ingresoDetalle.Observacion ?? ""
                            };

                            ListaDetallePlanillaFiltrada.Add(model);
                        }

                    }
                    else
                    {
                        var tieneAsignado = detallePlanilla.Personas.DeduccionesPorPersona.Any(x => x.EstadoDeduccionesPorPersona && x.Fk_IdDeduccion == idIngresoDeduccion);
                        if (tieneAsignado)
                        {
                            var deduccionDetalle = detallePlanilla.DeduccionesPorDetallePlanilla.FirstOrDefault(z => z.Estado && z.Fk_IdDeducciones == idIngresoDeduccion) ?? new DeduccionesPorDetallePlanilla();

                            var model = new CrearDetalleIngresosDeduccionesViewModel
                            {
                                IdDetalle = detallePlanilla.Pk_IdDetallePlanilla,
                                Fk_IdPersonas = detallePlanilla.Fk_IdPersonas,
                                CodEmpleado = detallePlanilla.Personas.CodigoEmpleado ?? 0,
                                NombrePersona = detallePlanilla.Personas.Nombre + " " + detallePlanilla.Personas.Apellido,

                                Pk_IdIngresosDeduccionPorDetallePlanilla = deduccionDetalle.Pk_IdDeduccionesPorDetallePlanilla,
                                Fk_IdIngresosDeduccion = idIngresoDeduccion,
                                TotalMontoManual = deduccionDetalle.Monto,
                                CuentaContable = deduccionDetalle.CuentaContable,
                                Observacion = deduccionDetalle.Observacion ?? ""
                            };

                            ListaDetallePlanillaFiltrada.Add(model);
                        }
                    }
                }
                var lista = Json(ListaDetallePlanillaFiltrada, JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        public ActionResult CrearDetallePlanilla_IngresoDeduccionManual(CrearIngresoDeduccionManualViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {

                var idArea_Administrativo = ConfiguracionesManager.GetConfiguracionId("Area_IdAdmnistrativo");
                foreach (var detalle in model.ListaDetalleIngresoDeduccionParaCrearPlanillaManual)
                {
                    var cargoLaboral = context.HistoricoPuestoPorPersona.FirstOrDefault(z => z.EstadoHistorialPuestoPorPersona && z.Fk_IdPersonas == detalle.Fk_IdPersonas).CargoLaboral;

                    if (model.EsIngreso) //ingreso
                    {
                        if (detalle.Pk_IdIngresosDeduccionPorDetallePlanilla > 0) //editar
                        {
                            var registro = context.IngresosPorDetallePlanilla.Find(detalle.Pk_IdIngresosDeduccionPorDetallePlanilla);
                            registro.Monto = detalle.TotalMontoManual;
                            registro.Observacion = detalle.Observacion;

                            registro.Estado = detalle.TotalMontoManual > 0;
                        }
                        else //crear
                        {
                            var ingresoModel = context.Ingresos.Find(detalle.Fk_IdIngresosDeduccion);

                            if (detalle.TotalMontoManual > 0)
                                context.IngresosPorDetallePlanilla.Add(new IngresosPorDetallePlanilla
                                {
                                    Fk_IdDetallePlanilla = detalle.IdDetalle,
                                    Fk_IdIngresos = detalle.Fk_IdIngresosDeduccion,
                                    Monto = detalle.TotalMontoManual,
                                    Estado = true,
                                    CreadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    ModifcadoPor = User.Identity.Name,
                                    FechaModificacion = DateTime.Now,
                                    CuentaContable = cargoLaboral.Departament.IdArea == idArea_Administrativo ? ingresoModel.CuentaContablePorPlanilla.CuentaContableAdmin : ingresoModel.CuentaContablePorPlanilla.CuentaContableVenta,
                                    Observacion = detalle.Observacion
                                });
                        }
                    }
                    else  //deduccion
                    {
                        if (detalle.Pk_IdIngresosDeduccionPorDetallePlanilla > 0) //editar
                        {
                            var registro = context.DeduccionesPorDetallePlanilla.Find(detalle.Pk_IdIngresosDeduccionPorDetallePlanilla);
                            registro.Monto = detalle.TotalMontoManual;
                            registro.Observacion = detalle.Observacion;
                            registro.Estado = detalle.TotalMontoManual > 0;
                        }
                        else //crear
                        {
                            var deduccionModel = context.Deducciones.Find(detalle.Fk_IdIngresosDeduccion);

                            if (detalle.TotalMontoManual > 0)
                                context.DeduccionesPorDetallePlanilla.Add(new DeduccionesPorDetallePlanilla
                                {
                                    Fk_IdDetallePlanilla = detalle.IdDetalle,
                                    Fk_IdDeducciones = detalle.Fk_IdIngresosDeduccion,
                                    Monto = detalle.TotalMontoManual,
                                    Estado = true,
                                    CreadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    ModifcadoPor = User.Identity.Name,
                                    FechaModificacion = DateTime.Now,
                                    CuentaContable = cargoLaboral.Departament.IdArea == idArea_Administrativo ? deduccionModel.CuentaContablePorPlanilla.CuentaContableAdmin : deduccionModel.CuentaContablePorPlanilla.CuentaContableVenta,
                                    Observacion = detalle.Observacion
                                });
                        }




                    }
                }

                var result = context.SaveChanges() > 0;

                if (result)
                {
                    var listaDetallePlanilla = context.DetallePlanilla.Where(z => z.Fk_IdPlanilla == model.Pk_IdPlanilla && z.EstadoDetallePlanilla).ToList();

                    foreach (var DetallePlanilla in listaDetallePlanilla)
                    {
                        var totalIngresos = DetallePlanilla.IngresosPorDetallePlanilla.Where(z => z.Estado).Sum(z => z.Monto);
                        var totalDeducciones = DetallePlanilla.DeduccionesPorDetallePlanilla.Where(z => z.Estado).Sum(z => z.Monto);
                        DetallePlanilla.TotalDeducciones = totalDeducciones;

                        //Totales
                        DetallePlanilla.TotalDevengado = DetallePlanilla.Sueldo + totalIngresos + (DetallePlanilla.TotalHorasExtra ?? 0) + (DetallePlanilla.TotalAjusteHorasExtra ?? 0);
                        DetallePlanilla.TotalAPagar = Math.Round((DetallePlanilla.TotalDevengado - DetallePlanilla.TotalDeducciones), 2);
                        DetallePlanilla.TotalAPagar = DetallePlanilla.TotalAPagar < 0 ? 0 : DetallePlanilla.TotalAPagar;
                    }

                    var planilla = context.Planilla.Find(model.Pk_IdPlanilla);
                    planilla.TotalAPagar = listaDetallePlanilla.Sum(z => z.TotalAPagar);

                    context.SaveChanges();

                }

                return MensajeCrear(result);
            }


        }

        public JsonResult CargarListaRecalcularIngresoDeduccion(int idPlanilla, bool esIngreso, int idIngresoDeduccion)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var idArea_Administrativo = ConfiguracionesManager.GetConfiguracionId("Area_IdAdmnistrativo");
                var planilla = context.Planilla.Find(idPlanilla);
                var listaDetallePlanilla = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).ToList();//  .Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();

                var ListaDetallePlanillaFiltrada = new List<CrearDetalleIngresosDeduccionesViewModel>();
                foreach (var DetallePlanillaEmpleado in listaDetallePlanilla)
                {
                    var cargoLaboral = DetallePlanillaEmpleado.Personas.HistoricoPuestoPorPersona.FirstOrDefault(z => z.EstadoHistorialPuestoPorPersona).CargoLaboral;
                    var sueldoEmpleado = DetallePlanillaEmpleado.Personas.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);

                    if (esIngreso)
                    {
                        var tieneAsignado = DetallePlanillaEmpleado.Personas.IngresosPorPersona.Any(x => x.EstadoIngresosPorPersona && x.Fk_IdIngresos == idIngresoDeduccion);
                        if (tieneAsignado)
                        {
                            var ingresoModel = context.Ingresos.Find(idIngresoDeduccion);
                            var ingresoDetalle = DetallePlanillaEmpleado.IngresosPorDetallePlanilla.FirstOrDefault(z => z.Estado && z.Fk_IdIngresos == idIngresoDeduccion) ?? new IngresosPorDetallePlanilla();

                            //recalculo
                            var PorRecurrencia = ingresoModel.IngresosPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == DetallePlanillaEmpleado.Planilla.Fk_IdTipoPlanilla && x.Estado);

                            var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(ingresoModel);
                            ModelIngresoDeduccion.IdTipoPlanilla = DetallePlanillaEmpleado.Planilla.Fk_IdTipoPlanilla;
                            ModelIngresoDeduccion.ValorDivision = (PorRecurrencia)?.TotalPlanillasAlMes ?? 1;
                            ModelIngresoDeduccion.Salario = sueldoEmpleado.Monto / 30m;
                            ModelIngresoDeduccion.IdPersona = DetallePlanillaEmpleado.Fk_IdPersonas;
                            ModelIngresoDeduccion.EsIngreso = true;
                            ModelIngresoDeduccion.ListaResumenHorasTrabajadas = new List<ListaResumenHorasTrabajadasViewModel>();
                            ModelIngresoDeduccion.FechaInicialPlanilla = DetallePlanillaEmpleado.Planilla.FechaInicial;
                            ModelIngresoDeduccion.FechaFinalPlanilla = DetallePlanillaEmpleado.Planilla.FechaFinal;
                            ModelIngresoDeduccion.CuentaContable = cargoLaboral.Departament.IdArea == idArea_Administrativo ? ingresoModel.CuentaContablePorPlanilla?.CuentaContableAdmin ?? "" : ingresoModel.CuentaContablePorPlanilla?.CuentaContableVenta ?? "";

                            var CalculoIngreso = new CalculosParaPlanilla();
                            var modeloCalculado = CalculoIngreso.Calcular(ModelIngresoDeduccion);

                            var model = new CrearDetalleIngresosDeduccionesViewModel
                            {
                                IdDetalle = DetallePlanillaEmpleado.Pk_IdDetallePlanilla,
                                Fk_IdPersonas = DetallePlanillaEmpleado.Fk_IdPersonas,
                                CodEmpleado = DetallePlanillaEmpleado.Personas.CodigoEmpleado ?? 0,
                                NombrePersona = DetallePlanillaEmpleado.Personas.Nombre + " " + DetallePlanillaEmpleado.Personas.Apellido,

                                Pk_IdIngresosDeduccionPorDetallePlanilla = ingresoDetalle?.Pk_IdIngresosPorDetallePlanilla ?? 0,
                                Fk_IdIngresosDeduccion = idIngresoDeduccion,
                                TotalMontoManual = modeloCalculado.Monto,
                                CuentaContable = ModelIngresoDeduccion.CuentaContable,
                                Observacion = ingresoDetalle?.Observacion ?? ""
                            };

                            ListaDetallePlanillaFiltrada.Add(model);
                        }

                    }
                    else
                    {
                        var tieneAsignado = DetallePlanillaEmpleado.Personas.DeduccionesPorPersona.Any(x => x.EstadoDeduccionesPorPersona && x.Fk_IdDeduccion == idIngresoDeduccion);
                        if (tieneAsignado)
                        {
                            var deduccionModel = context.Deducciones.Find(idIngresoDeduccion);
                            var deduccionDetalle = DetallePlanillaEmpleado.DeduccionesPorDetallePlanilla.FirstOrDefault(z => z.Estado && z.Fk_IdDeducciones == idIngresoDeduccion) ?? new DeduccionesPorDetallePlanilla();

                            var PorRecurrencia = deduccionModel.DeduccionesPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == DetallePlanillaEmpleado.Planilla.Fk_IdTipoPlanilla && x.Estado);

                            var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(deduccionModel);
                            ModelIngresoDeduccion.IdTipoPlanilla = sueldoEmpleado.Fk_IdTipoPlanilla;
                            ModelIngresoDeduccion.ValorDivision = (PorRecurrencia)?.TotalPlanillasAlMes ?? 1;
                            ModelIngresoDeduccion.Salario = sueldoEmpleado?.Monto ?? 0;

                            if (planilla.ClasePlanilla == ClasePlanillaDefinition.Comision)
                            {
                                ModelIngresoDeduccion.Salario = DetallePlanillaEmpleado.TotalDevengado;
                                ModelIngresoDeduccion.ValorDivision = 1;
                            }


                            ModelIngresoDeduccion.IdPersona = DetallePlanillaEmpleado.Fk_IdPersonas;
                            ModelIngresoDeduccion.EsIngreso = false;
                            ModelIngresoDeduccion.ListaResumenHorasTrabajadas = new List<ListaResumenHorasTrabajadasViewModel>();
                            ModelIngresoDeduccion.FechaInicialPlanilla = DetallePlanillaEmpleado.Planilla.FechaInicial;
                            ModelIngresoDeduccion.FechaFinalPlanilla = DetallePlanillaEmpleado.Planilla.FechaFinal;
                            ModelIngresoDeduccion.CuentaContable = cargoLaboral.Departament.IdArea == idArea_Administrativo ? deduccionModel.CuentaContablePorPlanilla?.CuentaContableAdmin ?? "" : deduccionModel.CuentaContablePorPlanilla?.CuentaContableVenta ?? "";

                            var CalculoDeduccion = new CalculosParaPlanilla();
                            var modeloCalculado = CalculoDeduccion.Calcular(ModelIngresoDeduccion);

                            var model = new CrearDetalleIngresosDeduccionesViewModel
                            {
                                IdDetalle = DetallePlanillaEmpleado.Pk_IdDetallePlanilla,
                                Fk_IdPersonas = DetallePlanillaEmpleado.Fk_IdPersonas,
                                CodEmpleado = DetallePlanillaEmpleado.Personas.CodigoEmpleado ?? 0,
                                NombrePersona = DetallePlanillaEmpleado.Personas.Nombre + " " + DetallePlanillaEmpleado.Personas.Apellido,

                                Pk_IdIngresosDeduccionPorDetallePlanilla = deduccionDetalle?.Pk_IdDeduccionesPorDetallePlanilla ?? 0,
                                Fk_IdIngresosDeduccion = idIngresoDeduccion,
                                TotalMontoManual = modeloCalculado.Monto,
                                CuentaContable = ModelIngresoDeduccion.CuentaContable,
                                Observacion = deduccionDetalle.Observacion ?? ""
                            };

                            ListaDetallePlanillaFiltrada.Add(model);
                        }
                    }
                }
                var lista = Json(ListaDetallePlanillaFiltrada, JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        #endregion


        #region PLANILLA EXTRA
        public ActionResult CrearPlanillaExtraPorArea(int idArea, string clasePlanilla)
        {

            var idPlanillaQuincenal = GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var Correlativo_Planilla = GetCorrelativo("Correlativo_PlanillaQuincenal");

            var fechaHoy = DateTime.Now.Date.Add(new TimeSpan(0, 0, 0));

            using (var context = new CoreRecursosHumanosEntities())
            {
                var areaModel = context.Area.Find(idArea);
                var model = new CrearPlanillaViewModel
                {
                    Codigo = Correlativo_Planilla,
                    CorrelativoPlanilla = DateTime.Now.Year + "-" + Correlativo_Planilla,
                    Fk_IdTipoPlanilla = idPlanillaQuincenal,
                    EsPlanillaQuincenal = true,
                    IdArea = idArea,
                    DescripcionArea = areaModel.name,
                    ClasePlanilla = clasePlanilla,
                    NumeroPlanillaAlMes = 2,
                    Descripcion = $"Planilla de {clasePlanilla} {fechaHoy.Year}, " + "Area " + areaModel.name
                };

                if (clasePlanilla == "Decimocuarto")
                {
                    model.FechaInicial = new DateTime(fechaHoy.Year, 6, 1);
                    model.FechaFinal = new DateTime(fechaHoy.Year, 6, DateTime.DaysInMonth(fechaHoy.Year, 6));
                }
                if (clasePlanilla == "Decimotercero")
                {
                    model.FechaInicial = new DateTime(fechaHoy.Year, 12, 1);
                    model.FechaFinal = new DateTime(fechaHoy.Year, 12, DateTime.DaysInMonth(fechaHoy.Year, 12));
                }

                return View(model);

            }
        }

        public async Task<JsonResult> CalcularDetallePlanillaExtra(DateTime FechaInicial, DateTime FechaFinal, int idTipoPlanilla, string clasePlanilla, int? IdArea)
        {
            var ListaDetallePlanilla = await CalcularPlanilla.ObtenerListaDetallePlanillaExtra(FechaInicial, FechaFinal, idTipoPlanilla, clasePlanilla, IdArea);

            var listajson = Json(ListaDetallePlanilla, JsonRequestBehavior.AllowGet);
            listajson.MaxJsonLength = Int32.MaxValue;
            return listajson;
        }

        #endregion


        #region OTROS
        [HttpGet]
        public JsonResult DescargarArchivoBac(int IdPlanilla, bool EsPermanente)
        {
            var ArchivoElectronico = new ArchivoElectronicoBAC();
            var archivo = ArchivoElectronico.CrearArchivoElectronico(IdPlanilla, EsPermanente);
            TempData["ArchivoSource"] = archivo;
            TempData["FileName"] = ArchivoElectronico.NombreArchivo;
            ; return Json(true, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult EnviarArchivoBac(int IdPlanilla, bool EsPermanente)
        {
            var archivo = new ArchivoElectronicoBAC();
            var Resultado = archivo.EnviarArchivoElectronico(IdPlanilla, EsPermanente);
            if (Resultado)
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    context.LogEnvioArchivoPlanilla.Add(new LogEnvioArchivoPlanilla
                    {
                        ArchivoEnviado = archivo.ArchivoCreado,
                        NombreArchivoEnviado = archivo.NombreArchivo,
                        FechaEnvioArchivo = DateTime.Now,
                        EnviadoPor = User.Identity.Name,
                        Fk_IdPlanilla = IdPlanilla,
                        NumeroPlan = archivo.NumeroPlan,
                        NumeroEnvio = archivo.NumeroEnvio
                    });
                    context.SaveChanges();
                    ConfiguracionesManager.SumarCorrelativo(archivo.ConfiguracionNumeroEnvio);
                }
            }
            return MensajeRespuesta(Resultado, "Enviar Planilla al Banco", Resultado ? "Enviado Exitosamente" : "Error al Enviar");
        }
        #endregion


        #region ReportePlanilla

        public bool GetReportePlanilla(object parameter)
        {
            var idPlanilla = 0;
            var idDetallePlanilla = 0;
            var algo = parameter.GetType();
            if (parameter.GetType() == typeof(int))
            {
                idPlanilla = (int)parameter;
            }
            else
            {
                var parametros = parameter.GetType();
                idPlanilla = (int)parametros.GetProperty("IdPlanilla").GetValue(parameter, null);
                idDetallePlanilla = (int)parametros.GetProperty("IdDetallePlanilla").GetValue(parameter, null);
            }

            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(idPlanilla);
                var planillaDetalle = idDetallePlanilla == 0 ? planilla.DetallePlanilla : planilla.DetallePlanilla.Where(x => x.Pk_IdDetallePlanilla == idDetallePlanilla);

                var list = new List<RptComprobantePagoPlanillaModel>();
                var ListaIngresos = new List<RptDetalleIngresoDeduccionModel>();
                var ListaDeducciones = new List<RptDetalleIngresoDeduccionModel>();
                

                foreach (var detalle in planillaDetalle)
                {

                    var empleado = detalle.Personas;
                    var puesto = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona)?.CargoLaboral;

                    var model = new RptComprobantePagoPlanillaModel
                    {
                        IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                        Encabezado = "PRESTADITO S.A. de C.V.",
                        Titulo = "COMPROBANTE DE PAGO DE PLANILLA " + planilla.ClasePlanilla.ToUpper() + " No." + planilla.Codigo,
                        Fecha = planilla.FechaInicial.ToString("dd/MM/yyyy") + " - " + planilla.FechaFinal.ToString("dd/MM/yyyy"),
                        CodEmpleado = empleado.CodigoEmpleado ?? 0,
                        NombreEmpleado = empleado.Nombre + " " + empleado.Apellido,
                        Identidad = empleado.NumeroIdentidad,
                        Puesto = puesto?.DescripcionCargoLaboral,
                        Area = puesto?.Departament.name,
                        RecibiConforme = detalle.TotalAPagar,
                    };
                    list.Add(model);
                    //list.Add(model);


                    ListaIngresos.Add(new RptDetalleIngresoDeduccionModel
                    {
                        IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                        Descripcion = detalle.CuentaContableSueldoEmpleado == "2120-01-03" ? "Decimo Cuarto Mes" : detalle.CuentaContableSueldoEmpleado == "2120-01-02" ? "Dicimo Tercer Mes" : "Salario Ordinario",
                        Valor = detalle.Sueldo,
                        Total = detalle.TotalDevengado,
                        DescripcionTotal = "Total Devengado"
                    });
                    
                    if(detalle.CuentaContableSueldoEmpleado == "5120-01-01")
                    {
                        ListaIngresos.Add(new RptDetalleIngresoDeduccionModel
                        {
                            IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                            Descripcion = "Salario Extra Ordinario",
                            Valor = detalle.TotalHorasExtra + detalle.TotalAjusteHorasExtra ?? 0,
                            Total = detalle.TotalDevengado,
                            DescripcionTotal = "Total Devengado"
                        });


                        ListaIngresos.AddRange(detalle.IngresosPorDetallePlanilla.Where(x => x.Estado).Select(x => new RptDetalleIngresoDeduccionModel
                        {
                            IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                            Descripcion = x.Ingresos.Descripcion,
                            Valor = x.Monto,
                            Total = detalle.TotalDevengado,
                            DescripcionTotal = "Total Devengado"
                        }).ToList());
                    }
                    else
                    {
                        ListaIngresos.Add(new RptDetalleIngresoDeduccionModel());
                        ListaIngresos.AddRange(new List<RptDetalleIngresoDeduccionModel> { new RptDetalleIngresoDeduccionModel() });
                    }

                    
                    


                    var listaDeducciones = detalle.DeduccionesPorDetallePlanilla.Where(x => x.Estado).Select(x => new RptDetalleIngresoDeduccionModel
                    {
                        IdDetallePlanilla = detalle.Pk_IdDetallePlanilla,
                        Descripcion = x.Deducciones.Descripcion,
                        Valor = x.Monto,
                        Total = detalle.TotalDeducciones,
                        DescripcionTotal = "Total Deducciones"
                    }).ToList();

                    if(listaDeducciones == null)
                    {
                        listaDeducciones.Add(new RptDetalleIngresoDeduccionModel { IdDetallePlanilla = detalle.Pk_IdDetallePlanilla });
                    }
                    ListaDeducciones.AddRange(listaDeducciones);

                }

                using(var reporte = new RptComprobantePagoPlanillaPorPersona())
                {
                    reporte.SetDataSource(list);
                    reporte.Subreports[0].SetDataSource(ListaIngresos);
                    reporte.Subreports[1].SetDataSource(ListaDeducciones);
                    reporte.Refresh();
                    TempData["CrystalReportSource"] = reporte.ExportToStream(ExportFormatType.PortableDocFormat);
                    return true;
                }

            }
        }

        #endregion
    }

}