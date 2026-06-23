using BaseTemplate.Classes;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Feriados;
using BaseTemplate.Models.ResumenPagoHorasExtra;
using BaseTemplate.Models.Turno;
using BaseTemplate.RegistroHorasExtra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoRegistrosHorasTrabajadas")]
    public class PagoHorasExtraController : BaseController
    {
        // GET: PagoHorasExtra
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult CargarListaPagoHorasExtra()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = Json(context.ResumenPagoHorasExtra.Where(x=> x.ResumenHorasTrabajadas.Personas.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListarPagoHorasExtraViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }


        //public ActionResult EditarPagoHorasExtra(int Id)
        //{
        //    using (var context = new CoreRecursosHumanosEntities())
        //    {
        //        var x = context.ResumenPagoHorasExtra.Find(Id);

        //        var model = new ListarPagoHorasExtraViewModel
        //        {
        //            Pk_IdResumenPagoHorasExtra = x.Pk_IdResumenPagoHorasExtra,
        //            Fk_IdDetalleTurnoPorDia = x.Fk_IdDetalleTurnoPorDia,
        //            Fk_IdResumenHorasTrabajadas = x.Fk_IdResumenHorasTrabajadas,
        //            CantidadHoras = x.CantidadHoras,
        //            Monto = x.Monto,
        //            Porcentaje = x.Porcentaje,
        //            Total = x.Total,
        //            FuePagado = x.FuePagado,
        //            NombreEmpleado = x.ResumenHorasTrabajadas.Personas.Nombre + " " + x.ResumenHorasTrabajadas.Personas.Apellido,
        //            NombreTurno = x.DetalleTurnoPorDia.DetalleTurno.Turno.Descripcion,
        //            Estado = x.Estado,
        //            FechaIngreso = x.ResumenHorasTrabajadas.FechaHoraIngreso
        //        };
        //        return View(model);
        //    }
        //}

       

        public ActionResult ActualizarResumenPagoHorasExtra()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {        
                var CantDiasAEvaluar = GetConfiguracionId("CantidadDiasAEvaluar_ActualizarPagoHorasExtra");
                var fechaInicioEvaluacion = DateTime.Now.AddDays(-CantDiasAEvaluar).Date.Add(new TimeSpan(0, 0, 0));
                var ListaResumenHorasTrabajadas = context.ResumenHorasTrabajadas.Where(x => x.Estado && x.FechaHoraEntrada!=null && x.FechaHoraEntrada > fechaInicioEvaluacion && x.JornadaConfirmada && x.Personas.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial).ToList();
                var IdTurnoSemanalDiurno = GetConfiguracionId("Turno_IdTurnoDiurnoSemanal");
                // if (ListaResumenHorasTrabajadas.Any(x => (x.JornadaConfirmada ?? false)==false)) return MensajeRespuesta(false, "Actualizar Resumen Pago Horas Extra", "No es posible actualizar, existen registros de horas trabajadas sin confirmar");

                foreach (var resumenHora in ListaResumenHorasTrabajadas)
                {
                    if (resumenHora.ResumenPagoHorasExtra.Any(x => x.Estado)) continue;
                    if (!CalculoRegistroHoraExtra.EmpleadoConConfiguracionHorasExtra(resumenHora.Personas, "ConfiguracionHE_IdConPagoHorasExtra")) continue; //Empleado Con Pago de Horas Extra

                    var FechaHoraEntradaTurno = (resumenHora.FechaHoraEntradaRedondeada ?? new DateTime()).Date.Add(resumenHora.Turno.HoraEntrada);
                    var ListaFechaHoraTrabajadas = ObtenerFechasLaborables.ObtenerListaDeHorasEntreRangoDeFechas(FechaHoraEntradaTurno, resumenHora.FechaHoraSalidaRedondeada ?? new DateTime()); //Se obtiene una lista con la hora y fecha trabajadas          
                    var ListaFechaHoraExtraDetalleTurno = CalculoRegistroHoraExtra.ObtenerListaDetalleTurnosPorHoraExtra(resumenHora.Fk_IdTurno ?? 0, FechaHoraEntradaTurno);// Obtiene lista de todas las horas extra por turno
                    var ListaHorasExtraTrabajadas = CalculoRegistroHoraExtra.ObtenerDetalleHorasExtraPorHoraTrabajada(ListaFechaHoraExtraDetalleTurno, ListaFechaHoraTrabajadas); //Obtener match entre las horas trabajadas y el rango de horas extra en la db

                    if (CalculoRegistroHoraExtra.EmpleadoConConfiguracionHorasExtra(resumenHora.Personas, "ConfiguracionHE_IdConPagoHorasExtraAntesDeLas7") && (resumenHora.FechaHoraEntradaRedondeada ?? new DateTime()) < FechaHoraEntradaTurno && resumenHora.Fk_IdTurno == IdTurnoSemanalDiurno)
                    {
                        CalculoRegistroHoraExtra.GuardarHorasExtraEspecial_AntesdeEntradaTurno(resumenHora, context);
                    }
                    
                    // ListaHorasExtraTrabajadas = VerificarHorasTardiasYRestarlasDeHorasExtra(resumenHora, ListaHorasExtraTrabajadas);
                    if (!(ListaHorasExtraTrabajadas.Count > 0)) continue;

                    if (CalculoRegistroHoraExtra.EmpleadoConConfiguracionHorasExtra(resumenHora.Personas, "ConfiguracionHE_IdConPagoHorasExtraDespuesDeLas17") && resumenHora.Fk_IdTurno == IdTurnoSemanalDiurno)
                    {
                        var HoraAEliminar16 = ListaHorasExtraTrabajadas.FirstOrDefault(x => x.FechaHoraExtra.Hour == 16); //Obtener hora extra de las 4 de la tarde
                        var HoraAEliminar15 = ListaHorasExtraTrabajadas.FirstOrDefault(x => x.FechaHoraExtra.Hour == 15); //Obtener hora extra de las 3 de la tarde
                        if (HoraAEliminar16 != null) ListaHorasExtraTrabajadas.Remove(HoraAEliminar16);
                        if (HoraAEliminar15 != null) ListaHorasExtraTrabajadas.Remove(HoraAEliminar15);
                    }

                    if (CalculoRegistroHoraExtra.EmpleadoConConfiguracionHorasExtra(resumenHora.Personas, "ConfiguracionHE_IdConPagoHorasExtraDespuesDeLas16") && resumenHora.Fk_IdTurno == IdTurnoSemanalDiurno)
                    {
                        var HoraAEliminar15 = ListaHorasExtraTrabajadas.FirstOrDefault(x => x.FechaHoraExtra.Hour == 15); //Obtener hora extra de las 4 de la tarde
                        if (HoraAEliminar15 != null) ListaHorasExtraTrabajadas.Remove(HoraAEliminar15); 
                    }

                    //Nota: Se comento porque el cambio de turno se realiza a las 12:pm(Hora Almuerzo) entonces no es correcto restarle esta hora, la validacion correspondiente se hara desde la ventana de turnos. 
                    //if (!CalculoRegistroHoraExtra.EmpleadoConConfiguracionHorasExtra(resumenHora.Personas, "ConfiguracionHE_IdConPagoHoraExtraAlmuerzo"))
                    //{
                    //    var HoraAEliminar = ListaHorasExtraTrabajadas.FirstOrDefault(x => x.FechaHoraExtra.Hour == 12); //Si no tiene la configuracion no Obtiene hora extra de almuerzo 
                    //    if (HoraAEliminar != null) ListaHorasExtraTrabajadas.Remove(HoraAEliminar);
                    //}

                    var ResumenListaHorasExtraTrabajadas = CalculoRegistroHoraExtra.AgruparListaHorasExtraTrabajadasPorDetalleTurno(ListaHorasExtraTrabajadas);
                    CalculoRegistroHoraExtra.AgregarResumenPagoHoras(context, resumenHora, ResumenListaHorasExtraTrabajadas);

                    if(resumenHora.Fk_IdTipoRegistroDiario == GetConfiguracionId("TipoRegistroDiario_IdFeriado"))
                    {
                        var ResumenListaHorasExtraFeriadoTrabajadas = CalculoRegistroHoraExtra.AgruparListaHorasExtraTrabajadasPorDetalleTurno(CalculoRegistroHoraExtra.GetHorasExtrasTrabajadasDiasFeriado(ListaHorasExtraTrabajadas));
                        CalculoRegistroHoraExtra.AgregarResumenPagoHoras(context, resumenHora, ResumenListaHorasExtraFeriadoTrabajadas);
                    }
                }
                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result, "Actualizar Resumen Pago Horas Extra", result ? "Actualizado exitosamente" : "No hay registros para actualizar");
            }
        }


        public ActionResult DeshabilitarPagoHoraExtra()
        {
            return View();
        }


    

    }
}