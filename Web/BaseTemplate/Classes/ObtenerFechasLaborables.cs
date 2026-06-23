using BaseTemplate.Classes.Definitions;

using BaseTemplate.Classes.ResponseModel;
using BaseTemplate.Common;
using BaseTemplate.Controllers;
using BaseTemplate.DB;
using BaseTemplate.Models.Feriados;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes
{
    public static class ObtenerFechasLaborables
    {
        static BaseController funcionesBase = new BaseController();

        static int PrimerAnio;
        static int SegundoAnio;
        static int TercerAnio;
        static int CuartoAnioMas;

        static ObtenerFechasLaborables()
        {
            PrimerAnio = Convert.ToInt32(funcionesBase.GetConfiguracion("Vacaciones_PrimerAnio"));
            SegundoAnio = Convert.ToInt32(funcionesBase.GetConfiguracion("Vacaciones_SegundoAnio"));
            TercerAnio = Convert.ToInt32(funcionesBase.GetConfiguracion("Vacaciones_TercerAnio"));
            CuartoAnioMas = Convert.ToInt32(funcionesBase.GetConfiguracion("Vacaciones_CuartoAnioMas"));
        }

        public static int GetDiasLaborablesHastaHoy(DateTime FechaInicio)
        {
            var TotalDias = (DateTime.Now.Date - FechaInicio.Date).Days > 0 ? (DateTime.Now.Date - FechaInicio.Date).Days + 1 : 0;
            var listaFechas = Enumerable.Range(0, TotalDias).Select(x => FechaInicio.AddDays(x)).ToList();
            var AgrupadoDeMeses = listaFechas.GroupBy(x => new { x.Year, x.Month }).ToList();
            var DiasLaboralesHastaHoy = AgrupadoDeMeses.Sum(x => DateTime.DaysInMonth(x.Key.Year, x.Key.Month) == x.Count() ? 30 : x.Count());
            return DiasLaboralesHastaHoy;
        }

        public static int GetDiasLaborablesRangoDeFechas(DateTime FechaInicio,DateTime FechaFinal)
        {
            var TotalDias = (FechaFinal.Date - FechaInicio.Date).Days > 0 ? (FechaFinal.Date - FechaInicio.Date).Days + 1 : 0;
            var listaFechas = Enumerable.Range(0, TotalDias).Select(x => FechaInicio.AddDays(x)).ToList();
            var AgrupadoDeMeses = listaFechas.GroupBy(x => new { x.Year, x.Month }).ToList();
            var DiasLaboralesHastaHoy = AgrupadoDeMeses.Sum(x => DateTime.DaysInMonth(x.Key.Year, x.Key.Month) == x.Count() ? 30 : x.Count());
            return DiasLaboralesHastaHoy;
        }

        public static decimal GetAniosLaborablesHastaHoy(DateTime FechaInicio) => GetDiasLaborablesHastaHoy(FechaInicio) / 360m;
        public static decimal GetAniosLaborablesRangoDeFechas(DateTime FechaInicio, DateTime FechaFinal) => GetDiasLaborablesRangoDeFechas(FechaInicio, FechaFinal) / 360m;

        public static DateTime UltimoAniversario(DateTime FechaContratacion)
        {
            while (FechaContratacion.AddYears(1) <= DateTime.Now)
            {
                FechaContratacion = FechaContratacion.AddYears(1);
            }
            return FechaContratacion;
        }

        public static List<DateTime> GetFechasDeVacaciones(DateTime FechaInicio, int Dias)
        {
            return Enumerable.Range(0, Dias).Select(x => FechaInicio.AddDays(x)).ToList();
        }


        public static List<DateTime> ObtenerListaDeHorasEntreRangoDeFechas(DateTime horaEntrada, DateTime horaSalida)
        {
            var ListaFechaHoraTrabajadas = new List<DateTime>(); //Se obtiene una lista con la hora y fecha trabajadas
            var HorasTrabajadas = horaSalida - horaEntrada;
            var HoraDeTrabajo = horaEntrada;
            for (var h = 0; h < HorasTrabajadas.Hours; h++)
            {
                ListaFechaHoraTrabajadas.Add(HoraDeTrabajo);
                HoraDeTrabajo = HoraDeTrabajo.AddHours(1);
            }
            return ListaFechaHoraTrabajadas;
        }

        public static List<ListarFeriadosViewModel> GetListFeriados()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var listaferiados = contexto.Feriado.Where(x => x.Estado).Select(AutoMapper.Mapper.Map<ListarFeriadosViewModel>).ToList();
                var hoy = DateTime.Now.Date;
                var feriadosSiguientes = listaferiados.Where(x => x.Fecha.Date <= hoy && x.EsRecurrente).Select(x => new ListarFeriadosViewModel { Id = x.Id, Descripcion = x.Descripcion + " " + (x.Fecha.Year + ((hoy.Year - x.Fecha.Year) == 0 ? 1 : hoy.Year - x.Fecha.Year)), EsRecurrente = x.EsRecurrente, Estado = x.Estado, EsTodoElDia = x.EsTodoElDia, Fecha = x.Fecha.AddYears(((hoy.Year - x.Fecha.Year) == 0 ? 1 : hoy.Year - x.Fecha.Year)), HoraFinal = x.HoraFinal, HoraInicio = x.HoraInicio }).ToList();
                listaferiados.AddRange(feriadosSiguientes);
                return listaferiados;
            }
        }

        public static int GetDiasLaboradosEnTotalEntreRangoDeFechas(DateTime fechaInicio, DateTime fechaFinal)
        {
            var Intervalo = fechaFinal - fechaInicio;
            return Intervalo.Days;
        }



        public static ResponseDiaDisponibleParaSolicitudViewModel ValidarRangoDeFechasDisponiblesParaSolicitud(int IdPersona, string TipoRegistroDiario, DateTime FechaInicio, DateTime FechaFinal, int? idExistingRegistry = null)
        {
            var TotalDias = (FechaFinal.Date - FechaInicio.Date).Days > 0 ? (FechaFinal.Date - FechaInicio.Date).Days + 1 : 1;
            var listaFechasSolicitadas = Enumerable.Range(0, TotalDias).Select(x => FechaInicio.AddDays(x)).ToList();

            var idVacacion = TipoRegistroDiario.Equals(TipoRegistroDiarioDefinition.Vacaciones, StringComparison.OrdinalIgnoreCase) ? idExistingRegistry : null;
            var idPermiso = TipoRegistroDiario.Equals(TipoRegistroDiarioDefinition.Permiso, StringComparison.OrdinalIgnoreCase) ? idExistingRegistry : null;
            var idIncapacidad = TipoRegistroDiario.Equals(TipoRegistroDiarioDefinition.Incapacidad, StringComparison.OrdinalIgnoreCase) ? idExistingRegistry : null;

            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(IdPersona);

                    var IdEstadoCancelado = ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCancelado");

                ///VACACIONES
                var listaVacaciones = context.DetalleVacaciones.Where(z => 
                z.Estado 
                && z.Fk_IdEstadoGeneral != IdEstadoCancelado 
                && z.Vacaciones.Fk_IdPersonas == IdPersona
                && z.Pk_IdDetalleVacaciones != idVacacion
                ).ToList();

                foreach(var vacacion in listaVacaciones)
                {
                    var TotalDiasDeVacacion = (vacacion.FechaFinal.Date - vacacion.FechaInicio.Date).Days > 0 ? (vacacion.FechaFinal.Date - vacacion.FechaInicio.Date).Days + 1 : 0;
                    var listaFechasDeVacacion = Enumerable.Range(0, TotalDiasDeVacacion).Select(x => vacacion.FechaInicio.AddDays(x)).ToList();

                    var VacacionExistente = listaFechasDeVacacion.Any(z => listaFechasSolicitadas.Any(x => x.Date == z.Date));
                    if(VacacionExistente)
                    return new ResponseDiaDisponibleParaSolicitudViewModel(false, "Fecha no disponible, debido a solicitud de vacacion existente.");

                }


                var listaIncapacidades = empleado.Incapacidades.Where(z => z.Estado && z.Fk_IdEstadoGeneral != IdEstadoCancelado && z.Pk_IdIncapacidades != idIncapacidad).ToList();
                foreach (var incapacidad in listaIncapacidades)
                {
                    var TotalDiasIncapacidad = (incapacidad.FechaFinal.Date - incapacidad.FechaInicio.Date).Days > 0 ? (incapacidad.FechaFinal.Date - incapacidad.FechaInicio.Date).Days + 1 : 0;
                    var listaFechasDeIncapacidad = Enumerable.Range(0, TotalDias).Select(x => incapacidad.FechaInicio.AddDays(x)).ToList();

                    var IncapacidadExistente = listaFechasDeIncapacidad.Any(z => listaFechasSolicitadas.Any(x => x.Date == z.Date));
                    if (IncapacidadExistente)
                        return new ResponseDiaDisponibleParaSolicitudViewModel(false, "Fecha no disponible, debido a solicitud de incapacidad existente.");

                }

                var listaPermisos = empleado.Permisos.Where(z => z.Estado && z.Pk_IdPermisos != idPermiso).ToList();
                foreach (var permiso in listaPermisos)
                {
                    var TotalDiasPermiso = (permiso.FechaHoraRegreso.Date - permiso.FechaHoraSalida.Date).Days > 0 ? (permiso.FechaHoraRegreso.Date - permiso.FechaHoraSalida.Date).Days + 1 : 0;
                    var listaFechasDePermiso = Enumerable.Range(0, TotalDias).Select(x => permiso.FechaHoraSalida.AddDays(x)).ToList();

                    var PermisoExistente = listaFechasDePermiso.Any(z => listaFechasSolicitadas.Any(x => x.Date == z.Date));
                    if (PermisoExistente)
                        return new ResponseDiaDisponibleParaSolicitudViewModel(false, "Fecha no disponible, debido a solicitud de permiso existente.");

                }

            }



                return new ResponseDiaDisponibleParaSolicitudViewModel(true, "Fecha disponible");
        }

        //public static int GetCantidadVacaciones(DateTime FechaInicio)
        //{
        //    var anios = Convert.ToInt32(decimal.Truncate(GetAniosLaborablesHastaHoy(FechaInicio)));
        //    if(anios == 1)
        //    {
        //        return PrimerAnio;
        //    }

        //    if(anios == 2)
        //    {
        //        return PrimerAnio + SegundoAnio;
        //    }

        //    if(anios == 3)
        //    {
        //        return PrimerAnio + SegundoAnio + TercerAnio;
        //    }

        //    if(anios >= 4)
        //    {
        //        return PrimerAnio + SegundoAnio + TercerAnio + (CuartoAnioMas * (anios - 3));
        //    }
        //    return 0;
        //}

        //public static int GetCantidadVacacionesProporcionales(DateTime FechaInicio)
        //{
        //    var anios = Convert.ToInt32(decimal.Truncate(GetAniosLaborablesHastaHoy(FechaInicio)));
        //    if (anios == 1)
        //    {
        //        return SegundoAnio;
        //    }

        //    if (anios == 2)
        //    {
        //        return TercerAnio;
        //    }

        //    if (anios >= 3)
        //    {
        //        return CuartoAnioMas;
        //    }
        //    return PrimerAnio;
        //}




    }
}