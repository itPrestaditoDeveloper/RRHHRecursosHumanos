using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BaseTemplate.Models.Planilla;
using BaseTemplate.DB;
using BaseTemplate.Models.RegistroEntradaSalidaEmpleado;
using BaseTemplate.Classes;
using BaseTemplate.Common;

namespace BaseTemplate.Planilla
{
    public class CalculoDiasTrabajados
    {
       public static CrearDetallePlanillaViewModel CalcularSueldoAPagarPorDiasTrabajados_PlanillaSemanal(CrearDetallePlanillaViewModel DetallePlanilla, List<ResumenHorasTrabajadas> ListaResumenDiasTrabajados, CoreRecursosHumanosEntities context, int idTipoRegistro_Ausencia)
        {
            var ListaResumenDiasTrabajadasFinal = new List<ListaResumenHorasTrabajadasViewModel>();
            foreach (var JornadaTrabajada in ListaResumenDiasTrabajados)
            {
                decimal SueldoOrdinarioDiario = 0;
                if (JornadaTrabajada.Fk_IdTipoRegistroDiario != idTipoRegistro_Ausencia)
                {
                    if (JornadaTrabajada.FechaHoraEntradaRedondeada != null && JornadaTrabajada.FechaHoraSalidaRedondeada != null)
                    {
                        var FechaHoraEntrada_Jornada = JornadaTrabajada.FechaHoraEntradaRedondeada ?? new DateTime();
                        var FechaHoraSalida_Jornada = JornadaTrabajada.FechaHoraSalidaRedondeada ?? new DateTime();

                        var FechaHoraEntrada_Turno = FechaHoraEntrada_Jornada.Date.Add(JornadaTrabajada.Turno.HoraEntrada);
                        var FechaHoraSalida_Turno = FechaHoraEntrada_Turno.AddHours(JornadaTrabajada.Turno.TotalHorasOrdinarias ?? 0);

                        var ListaDeHorasTrabajadas = ObtenerFechasLaborables.ObtenerListaDeHorasEntreRangoDeFechas(FechaHoraEntrada_Jornada, FechaHoraSalida_Jornada);
                        var ListaHorasJornadaOrdinariaDelTurno = ObtenerFechasLaborables.ObtenerListaDeHorasEntreRangoDeFechas(FechaHoraEntrada_Turno, FechaHoraSalida_Turno);

                        var TotalHorasOrdinariasTrabajadas = ListaHorasJornadaOrdinariaDelTurno.Where(x => ListaDeHorasTrabajadas.Any(z => z == x)).ToList().Count();
                        SueldoOrdinarioDiario = (DetallePlanilla.Sueldo / JornadaTrabajada.Turno.TotalHorasOrdinarias ?? 0) * TotalHorasOrdinariasTrabajadas;
                    }
                    else
                    {
                        SueldoOrdinarioDiario = DetallePlanilla.Sueldo;

                        //Permiso
                        if (JornadaTrabajada.Fk_IdTipoRegistroDiario == ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdPermiso") && !EsTipoRegistroPermisoConGoceSueldo(DetallePlanilla.Fk_IdPersonas, JornadaTrabajada.FechaRegistro))
                        {
                            SueldoOrdinarioDiario = 0;
                            
                        }

                        //Incapacidad
                        if (JornadaTrabajada.Fk_IdTipoRegistroDiario == ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdIncapacidad"))
                        {
                            SueldoOrdinarioDiario = 0;
                        }

                        //Vacaciones
                        if (JornadaTrabajada.Fk_IdTipoRegistroDiario == ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdVacaciones"))
                        {
                            SueldoOrdinarioDiario = 0;
                        }

                    }
                }

                ListaResumenDiasTrabajadasFinal.Add(new ListaResumenHorasTrabajadasViewModel
                {
                    Id = JornadaTrabajada.Pk_IdResumenHorasTrabajadas,
                    CodEmpleado = JornadaTrabajada.Personas.CodigoEmpleado ?? 0,
                    IdEmpleado = JornadaTrabajada.Fk_IdEmpleado,
                    Empleado = JornadaTrabajada.Personas.Nombre + " " + JornadaTrabajada.Personas.Apellido,
                    FechaHoraIngreso = JornadaTrabajada.FechaHoraEntrada,
                    FechaHoraSalida = JornadaTrabajada.FechaHoraSalida,
                    FechaHoraIngresoRedondeada = JornadaTrabajada.FechaHoraEntradaRedondeada,
                    FechaHoraSalidaRedondeada = JornadaTrabajada.FechaHoraSalidaRedondeada,
                    Estado = JornadaTrabajada.Estado,
                    Confirmado = JornadaTrabajada.JornadaConfirmada,
                    Observacion = JornadaTrabajada.Observaciones,
                    NombreTurno = JornadaTrabajada.Turno != null ? JornadaTrabajada.Turno.Descripcion : "",
                    SueldoOrdinarioPorDia = SueldoOrdinarioDiario,
                    Fk_IdTipoRegistroDiario = JornadaTrabajada.Fk_IdTipoRegistroDiario,
                    NombreTipoRegistroDiario = JornadaTrabajada.TipoRegistroDiario.Descripcion,
                    FechaRegistro = JornadaTrabajada.FechaRegistro,
                    IdTurno = JornadaTrabajada.Fk_IdTurno ?? 0
                });
            }

            // DetallePlanilla.TotalHorasTrabajadas = 0; //pendiente
            DetallePlanilla.TotalDiasTrabajados = ListaResumenDiasTrabajadasFinal.Where(x => x.Fk_IdTipoRegistroDiario != idTipoRegistro_Ausencia).Count();
            DetallePlanilla.Sueldo = ListaResumenDiasTrabajadasFinal.Sum(x => x.SueldoOrdinarioPorDia);
            DetallePlanilla.ListaResumenHorasTrabajadas = ListaResumenDiasTrabajadasFinal;

            return DetallePlanilla;

        }

        public static CrearDetallePlanillaViewModel CalcularSueldoAPagarPorDiasTrabajados_PlanillaQuincenal(CrearDetallePlanillaViewModel DetallePlanilla, List<ResumenHorasTrabajadas> ListaResumenDiasTrabajados, CoreRecursosHumanosEntities context, int IdTipoRegistro_Ausencia, DateTime fechaInicialPlanilla)
        {
            var ListaResumenDiasTrabajadasFinal = new List<ListaResumenHorasTrabajadasViewModel>();
            foreach (var JornadaTrabajada in ListaResumenDiasTrabajados)
            {
                ListaResumenDiasTrabajadasFinal.Add(new ListaResumenHorasTrabajadasViewModel
                {
                    Id = JornadaTrabajada.Pk_IdResumenHorasTrabajadas,
                    CodEmpleado = JornadaTrabajada.Personas.CodigoEmpleado ?? 0,
                    IdEmpleado = JornadaTrabajada.Fk_IdEmpleado,
                    Empleado = JornadaTrabajada.Personas.Nombre + " " + JornadaTrabajada.Personas.Apellido,
                    FechaHoraIngreso = JornadaTrabajada.FechaHoraEntrada,
                    FechaHoraSalida = JornadaTrabajada.FechaHoraSalida,
                    FechaHoraIngresoRedondeada = JornadaTrabajada.FechaHoraEntradaRedondeada,
                    FechaHoraSalidaRedondeada = JornadaTrabajada.FechaHoraSalidaRedondeada,
                    Estado = JornadaTrabajada.Estado,
                    Confirmado = JornadaTrabajada.JornadaConfirmada,
                    Observacion = JornadaTrabajada.Observaciones,
                    NombreTurno = JornadaTrabajada.Turno != null ? JornadaTrabajada.Turno.Descripcion : "",
                    Fk_IdTipoRegistroDiario = JornadaTrabajada.Fk_IdTipoRegistroDiario,
                    NombreTipoRegistroDiario = JornadaTrabajada.TipoRegistroDiario.Descripcion,
                    FechaRegistro = JornadaTrabajada.FechaRegistro,
                    SueldoOrdinarioPorDia = DetallePlanilla.Sueldo,
                    IdTurno = JornadaTrabajada.Fk_IdTurno ?? 0
                });
            }

            DetallePlanilla.TotalDiasTrabajados = 15 - TotalDiasADeducirParaQuincenales(DetallePlanilla, ListaResumenDiasTrabajadasFinal, IdTipoRegistro_Ausencia, fechaInicialPlanilla);
            DetallePlanilla.Sueldo = DetallePlanilla.Sueldo * DetallePlanilla.TotalDiasTrabajados;
            DetallePlanilla.ListaResumenHorasTrabajadas = ListaResumenDiasTrabajadasFinal;

            return DetallePlanilla;

        }




        static bool EsTipoRegistroPermisoConGoceSueldo(int idEmpleado, DateTime FechaRegistro)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var IdTipoPermisoDiario = ConfiguracionesManager.GetConfiguracionId("TipoPermiso_IdPermisoDia");
                var permiso = context.Permisos.FirstOrDefault(x => x.Estado && x.Fk_IdTipoPermiso== IdTipoPermisoDiario && x.Fk_IdEmpleado == idEmpleado && x.FechaHoraSalida <= FechaRegistro.Date && FechaRegistro.Date < x.FechaHoraRegreso);
                return permiso?.ConGoceDeSalario ?? false;
            }
        }



        static int TotalDiasADeducirParaQuincenales(CrearDetallePlanillaViewModel DetallePlanilla, List<ListaResumenHorasTrabajadasViewModel> ListaResumenDiasTrabajados,int IdTipoRegistro_Ausencia, DateTime FechaInicialPlanilla)
        {
            
            //Ausencias
            var ListaAusencias = ListaResumenDiasTrabajados.Where(x => x.Fk_IdTipoRegistroDiario == IdTipoRegistro_Ausencia || x.FechaRegistro.Date < DetallePlanilla.FechaContratoInicial.Date).ToList();

            //Permiso Sin Goce De Salario
            var IdTipoRegistroPermiso = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdPermiso");
            var TotalDiasPermisoSinGoceSalario = 0;
            ListaResumenDiasTrabajados.Where(x => x.Fk_IdTipoRegistroDiario == IdTipoRegistroPermiso).ToList().ForEach(x => {
                if (!EsTipoRegistroPermisoConGoceSueldo(x.IdEmpleado, x.FechaRegistro))
                {
                    TotalDiasPermisoSinGoceSalario += 1;
                    x.NombreTipoRegistroDiario = x.NombreTipoRegistroDiario + " (Sin goce de Salario)";
                    x.SueldoOrdinarioPorDia = 0;
                   
                }
            });

            //Incapacidades (Se deduce porque se paga como un ingreso extra)
            var IdTipoRegistroIncapacidad = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdIncapacidad");
            var totalDiasIncapacidad = 0;
            ListaResumenDiasTrabajados.Where(x => x.Fk_IdTipoRegistroDiario == IdTipoRegistroIncapacidad).ToList().ForEach(x => {
                totalDiasIncapacidad += 1;
            });


            //Vacaciones
            var IdTipoRegistroVacacion = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdVacaciones");
            var totalDiasVacacion = 0;
            ListaResumenDiasTrabajados.Where(x => x.Fk_IdTipoRegistroDiario == IdTipoRegistroVacacion).ToList().ForEach(x => {
                totalDiasVacacion += 1;
            });

            //Si es empleado nuevo y no cumple la quincena completa de laborar en la empresa
            var DiasSinTrabajarPorNuevoIngreso = 0;
            if(DetallePlanilla.FechaContratoInicial> FechaInicialPlanilla)
            {
               DiasSinTrabajarPorNuevoIngreso = (DetallePlanilla.FechaContratoInicial - FechaInicialPlanilla).Days;
            }


            return (ListaAusencias.Count() + TotalDiasPermisoSinGoceSalario + totalDiasIncapacidad + totalDiasVacacion+ DiasSinTrabajarPorNuevoIngreso);
        }

    }
}