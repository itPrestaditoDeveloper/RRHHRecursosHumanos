using BaseTemplate.Classes;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Turno;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.RegistroHorasExtra
{
    public class CalculoRegistroHoraExtra
    {

        public static bool EmpleadoConConfiguracionHorasExtra(Personas persona, string Configuracion)
        {
            var Configuracion_Id = ConfiguracionesManager.GetConfiguracionId(Configuracion);
            return persona.ConfiguracionHorasExtrasPorPersona.Any(x => x.EstadoConfiguracionHorasExtrasPorPersona && x.Fk_IdConfiguracionHorasExtras == Configuracion_Id);
        }

        public static List<ListaDetalleTurnoViewModel> ObtenerListaDetalleTurnosPorHoraExtra(int IdTurno, DateTime horaEntrada)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var ListaFechaHoraDetalle = new List<ListaDetalleTurnoViewModel>();
                var ListaTurnoDetalle = contexto.DetalleTurno.Where(x => x.Estado && x.Fk_IdTurno == IdTurno);

                foreach (var detalleturno in ListaTurnoDetalle)
                {
                    var DetallehoraEntrada = horaEntrada.Date.Add(new TimeSpan(detalleturno.InicioHoraExtra.Hours, 0, 0));
                    var DetalleFinalEntrada = (detalleturno.FinalHoraExtra.Hours - detalleturno.InicioHoraExtra.Hours) <= 0 ? DetallehoraEntrada.AddDays(1).Date.Add(new TimeSpan(detalleturno.FinalHoraExtra.Hours, 0, 0)) : DetallehoraEntrada.Date.Add(new TimeSpan(detalleturno.FinalHoraExtra.Hours, 0, 0));
                    var HorasTotalDetalle = DetalleFinalEntrada - DetallehoraEntrada;

                    for (var h = 0; h < HorasTotalDetalle.Hours; h++)
                    {
                        foreach (var dia in detalleturno.DetalleTurnoPorDia.Where(x => x.Estado).ToList())
                        {
                            ListaFechaHoraDetalle.Add(new ListaDetalleTurnoViewModel
                            {
                                FechaHoraExtra = DetallehoraEntrada,
                                Descripción = detalleturno.Descripción,
                                Pk_IdDetalleTurno = detalleturno.Pk_IdDetalleTurno,
                                Fk_IdDetalleTurnoPorDia = dia.Pk_IdDetalleTurnoPorDia,
                                IndiceDia = dia.Dia.Indice,

                                Porcentaje = detalleturno.Porcentaje,
                                MontoPermanente = detalleturno.MontoPermanente,
                                MontoTemporal = detalleturno.MontoTemporal,
                                CantHorasExtras = 1
                            });
                        }
                        DetallehoraEntrada = DetallehoraEntrada.AddHours(1);
                    }
                }

                return ListaFechaHoraDetalle;
            }

        }

        public static List<ListaDetalleTurnoViewModel> ObtenerDetalleHorasExtraPorHoraTrabajada(List<ListaDetalleTurnoViewModel> ListaFechaHoraExtraDetalleTurno, List<DateTime> ListaFechaHoraTrabajadas)
        {
            var ListaDetalleTurnoPorHoraExtraSeleccionada = new List<ListaDetalleTurnoViewModel>();
            foreach (var DiaHoraTrabajado in ListaFechaHoraTrabajadas)
            {

                var DetalleTurnoHoraExtra = ListaFechaHoraExtraDetalleTurno.Where(x => x.IndiceDia == (int)DiaHoraTrabajado.DayOfWeek && x.FechaHoraExtra.Hour == DiaHoraTrabajado.Hour).ToList();
                if (!DetalleTurnoHoraExtra.Any()) continue;
                ListaDetalleTurnoPorHoraExtraSeleccionada.AddRange(DetalleTurnoHoraExtra);
            }
            return ListaDetalleTurnoPorHoraExtraSeleccionada;
        }

        public static List<ListaDetalleTurnoViewModel> AgruparListaHorasExtraTrabajadasPorDetalleTurno(List<ListaDetalleTurnoViewModel> ListaHorasExtraTrabajadas)
        {
            return ListaHorasExtraTrabajadas.GroupBy(x => x.Pk_IdDetalleTurno).Select(x => new ListaDetalleTurnoViewModel
            {
                CantHorasExtras = x.Sum(z => z.CantHorasExtras),
                Pk_IdDetalleTurno = x.FirstOrDefault().Pk_IdDetalleTurno,
                Fk_IdDetalleTurnoPorDia = x.FirstOrDefault().Fk_IdDetalleTurnoPorDia,
                Descripción = x.FirstOrDefault().Descripción,
                Porcentaje = x.FirstOrDefault().Porcentaje,
                MontoPermanente = x.FirstOrDefault().MontoPermanente,
                MontoTemporal = x.FirstOrDefault().MontoTemporal,
            }).ToList(); ;
        }

        public static void GuardarHorasExtraEspecial_AntesdeEntradaTurno(ResumenHorasTrabajadas resumenHora, CoreRecursosHumanosEntities context)
        {
            var FechaHoraEntradaTurno = (resumenHora.FechaHoraEntradaRedondeada ?? new DateTime()).Date.Add(resumenHora.Turno.HoraEntrada);

            var ListaRangoHorasConPagoHEAntesDeLas7 = ConfiguracionesManager.GetConfiguracion("ConfiguracionHE_RangoHorasConPagoHEAntesDeLas7").Split(',').ToList().Select(x => FechaHoraEntradaTurno.Date.Add(new TimeSpan(Convert.ToInt32(x), 0, 0))).ToList();
            var Configuracion_Id = ConfiguracionesManager.GetConfiguracionId("ConfiguracionHE_IdConPagoHorasExtraAntesDeLas7");
            var Config = resumenHora.Personas.ConfiguracionHorasExtrasPorPersona.FirstOrDefault(x => x.EstadoConfiguracionHorasExtrasPorPersona && x.Fk_IdConfiguracionHorasExtras == Configuracion_Id);

            var ListaFechaHoraTrabajadasCompletas = ObtenerFechasLaborables.ObtenerListaDeHorasEntreRangoDeFechas(resumenHora.FechaHoraEntradaRedondeada ?? new DateTime(), resumenHora.FechaHoraSalidaRedondeada ?? new DateTime());

            var ListaDetalleTurnoPorHoraExtraSeleccionada = new List<ListaDetalleTurnoViewModel>();
            foreach (var DiaHoraTrabajado in ListaFechaHoraTrabajadasCompletas)
            {
                if (!ListaRangoHorasConPagoHEAntesDeLas7.Any(x => x.Hour == DiaHoraTrabajado.Hour)) continue;
                var HoraExtraValida = ListaRangoHorasConPagoHEAntesDeLas7.FirstOrDefault(x => x.Hour == DiaHoraTrabajado.Hour);
                ListaDetalleTurnoPorHoraExtraSeleccionada.Add(new ListaDetalleTurnoViewModel
                {
                    FechaHoraExtra = HoraExtraValida,
                    Descripción = "Horas Extra antes de la entrada del turno (7am)",
                    Porcentaje = Config.ConfiguracionHorasExtras.Porcentaje ?? 0,
                    MontoPermanente = Config.ConfiguracionHorasExtras.Monto,
                    MontoTemporal = Config.ConfiguracionHorasExtras.Monto,
                    CantHorasExtras = 1
                });
            }

            if (!(ListaDetalleTurnoPorHoraExtraSeleccionada.Count > 0)) return;

            var listafinalHorasExtra = AgruparListaHorasExtraTrabajadasPorDetalleTurno(ListaDetalleTurnoPorHoraExtraSeleccionada);
            context.ResumenPagoHorasExtra.Add(new ResumenPagoHorasExtra
            {
                Fk_IdResumenHorasTrabajadas = resumenHora.Pk_IdResumenHorasTrabajadas,
                Fk_IdDetalleTurnoPorDia = null,
                CreadoPor = HttpContext.Current.User.Identity.Name,
                ModificadoPor = HttpContext.Current.User.Identity.Name,
                FechaCreacion = DateTime.Now,
                FechaModificacion = DateTime.Now,
                Estado = true,
                CantidadHoras = listafinalHorasExtra.FirstOrDefault().CantHorasExtras,
                Monto = listafinalHorasExtra.FirstOrDefault().MontoPermanente ?? 0,
                Porcentaje = listafinalHorasExtra.FirstOrDefault().Porcentaje ?? 0,
                Total = (listafinalHorasExtra.FirstOrDefault().MontoPermanente ?? 0) * listafinalHorasExtra.FirstOrDefault().CantHorasExtras,
                Observaciones = listafinalHorasExtra.FirstOrDefault().Descripción
            });
            var listaFinalHorasExtraFeriado = GetHorasExtrasTrabajadasDiasFeriado(ListaDetalleTurnoPorHoraExtraSeleccionada);
            if (!(listaFinalHorasExtraFeriado.Count > 0)) return;
            var listaFinalHorasExtraFeriadoAgrupado = AgruparListaHorasExtraTrabajadasPorDetalleTurno(listaFinalHorasExtraFeriado);

            context.ResumenPagoHorasExtra.Add(new ResumenPagoHorasExtra
            {
                Fk_IdResumenHorasTrabajadas = resumenHora.Pk_IdResumenHorasTrabajadas,
                Fk_IdDetalleTurnoPorDia = null,
                CreadoPor = HttpContext.Current.User.Identity.Name,
                ModificadoPor = HttpContext.Current.User.Identity.Name,
                FechaCreacion = DateTime.Now,
                FechaModificacion = DateTime.Now,
                Estado = true,
                CantidadHoras = listaFinalHorasExtraFeriadoAgrupado.FirstOrDefault().CantHorasExtras,
                Monto = listaFinalHorasExtraFeriadoAgrupado.FirstOrDefault().MontoPermanente ?? 0,
                Porcentaje = listaFinalHorasExtraFeriadoAgrupado.FirstOrDefault().Porcentaje ?? 0,
                Total = (listaFinalHorasExtraFeriadoAgrupado.FirstOrDefault().MontoPermanente ?? 0) * listaFinalHorasExtraFeriadoAgrupado.FirstOrDefault().CantHorasExtras,
                Observaciones = listaFinalHorasExtraFeriadoAgrupado.FirstOrDefault().Descripción
            });
        }

        public static List<ListaDetalleTurnoViewModel> GetHorasExtrasTrabajadasDiasFeriado(List<ListaDetalleTurnoViewModel> listHoras)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var fechasFeriados = ObtenerFechasLaborables.GetListFeriados();// contexto.Feriado.Where(x => x.Estado).Select(AutoMapper.Mapper.Map<ListarFeriadosViewModel>).ToList();
                var listHorasExtrasTrabajadasDiasFeriados = new List<ListaDetalleTurnoViewModel>();
                fechasFeriados.ForEach(x =>
                {
                    var listaHorasExtraFeriados = new List<ListaDetalleTurnoViewModel>();
                    if (x.EsTodoElDia)
                    {
                        listHorasExtrasTrabajadasDiasFeriados.AddRange(listHoras.Where(i => i.FechaHoraExtra.Date == x.Fecha).ToList());
                    }
                    else
                    {
                        listHorasExtrasTrabajadasDiasFeriados.AddRange(listHoras.Where(i => i.FechaHoraExtra.Date == x.Fecha && i.FechaHoraExtra.TimeOfDay >= x.HoraInicio && i.FechaHoraExtra.TimeOfDay < x.HoraFinal));
                    }
                });
                listHorasExtrasTrabajadasDiasFeriados.ForEach(x => x.Descripción = "Horas extras duplicadas por feriado");
                return listHorasExtrasTrabajadasDiasFeriados;
            }
        }


        public static void AgregarResumenPagoHoras(CoreRecursosHumanosEntities context, ResumenHorasTrabajadas resumen, List<ListaDetalleTurnoViewModel> listaHoras)
        {
            try
            {
                var ConTipoContratoPermanente = (resumen.Personas.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona)?.Fk_IdTipoContrato ?? 0) == 1; //configuracion Tipo contrato Permanente = 1
                var conPagoHoraExtraNormal = true;// resumen.Personas.PagoHoraExtraNormal ?? false;
                var salarioBasePorHora = resumen.Personas.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona)?.MontoPorHora ?? 0;

                foreach (var DetalleTurnoSeleccionado in listaHoras)
                {
                    ///Calculos
                    var montoDetalle = ConTipoContratoPermanente ? DetalleTurnoSeleccionado.MontoPermanente ?? 0 : DetalleTurnoSeleccionado.MontoTemporal ?? 0;
                    var porcentaje = DetalleTurnoSeleccionado.Porcentaje ?? 0;
                    var salarioPorHoraExtra = conPagoHoraExtraNormal ? salarioBasePorHora * (1 + (porcentaje / 100)) : montoDetalle;

                    context.ResumenPagoHorasExtra.Add(new ResumenPagoHorasExtra
                    {
                        Fk_IdResumenHorasTrabajadas = resumen.Pk_IdResumenHorasTrabajadas,
                        Fk_IdDetalleTurnoPorDia = DetalleTurnoSeleccionado.Fk_IdDetalleTurnoPorDia,
                        CreadoPor = HttpContext.Current.User.Identity.Name,
                        ModificadoPor = HttpContext.Current.User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        Estado = true,
                        CantidadHoras = DetalleTurnoSeleccionado.CantHorasExtras,
                        Monto = conPagoHoraExtraNormal ? salarioBasePorHora : montoDetalle,
                        Porcentaje = porcentaje,
                        Total = salarioPorHoraExtra * DetalleTurnoSeleccionado.CantHorasExtras,
                        Observaciones = DetalleTurnoSeleccionado.Descripción
                    });
                }


            }
            catch (Exception ex)
            {

            }



        }



        //public static List<ListaDetalleTurnoViewModel> VerificarHorasTardiasYRestarlasDeHorasExtra(ResumenHorasTrabajadas resumenHora, List<ListaDetalleTurnoViewModel> ListaHorasExtraTrabajadas)
        //{
        //    if (!(ListaHorasExtraTrabajadas.Count > 0)) return ListaHorasExtraTrabajadas;

        //    var HoraEntradaReal = resumenHora.FechaHoraEntradaRedondeada ?? new DateTime();
        //    var HoraEntradaTurno = (resumenHora.FechaHoraEntradaRedondeada ?? new DateTime()).Date.Add(resumenHora.Turno.HoraEntrada);
        //    TimeSpan DiferenciaHoras = HoraEntradaReal.Subtract(HoraEntradaTurno);
        //    if (DiferenciaHoras.Hours > 0)
        //    {
        //        var totalHoras = DiferenciaHoras.Hours;
        //        while (totalHoras > 0)
        //        {
        //            if (ListaHorasExtraTrabajadas.Count > 0)
        //            {
        //                ListaHorasExtraTrabajadas.Remove(ListaHorasExtraTrabajadas.FirstOrDefault());
        //            }

        //            totalHoras = totalHoras - 1;
        //        }
        //    }

        //    return ListaHorasExtraTrabajadas;
        //}




    }
}