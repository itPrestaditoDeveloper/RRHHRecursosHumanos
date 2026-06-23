
using HCF.Application.Configuracion.Queries;
using HCF.Application.DB;
using HCF.Application.Helpers.Feriados;
using HCF.Application.ResumenHorasTrabajadas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.ResumenHorasTrabajadas.Commands
{
   public class ActualizarResumenHorasTrabajadas : IActualizarResumenHorasTrabajadas
    {
        int ValorRedondeoHoras = 0;
        private readonly IServicioConfiguracion _configurationService;
        private readonly IObtenerListaDeFeriadosQuery _obtenerListaDeFeriadosQuery;

        public ActualizarResumenHorasTrabajadas(IServicioConfiguracion configurationService, IObtenerListaDeFeriadosQuery obtenerListaDeFeriadosQuery)
        {
            _configurationService = configurationService;
            _obtenerListaDeFeriadosQuery = obtenerListaDeFeriadosQuery;
        }

        public bool Ejecutar(string username)
        {
            try
            {
                ValorRedondeoHoras = _configurationService.GetConfiguration<int>("CifraRedondeoRegistroEntradaSalida");
                var CantDiasAEvaluar = _configurationService.GetConfiguration<int>("CantidadDiasAEvaluar_ResumenHorasTrabajadas");
                var fechaInicioEvaluacion = DateTime.Now.AddDays(-CantDiasAEvaluar).Date.Add(new TimeSpan(0, 0, 0));

                var TipoRegistroDiario_IdAsistencia = _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdAsistencia");
                var TipoRegistroDiario_IdAusencia = _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdAusencia");

                var ConfiguracionHE_IdConPagoHorasExtra = _configurationService.GetConfiguration<int>("ConfiguracionHE_IdConPagoHorasExtra");
                var TipoPlanilla_IdPlanillaSemanal = _configurationService.GetConfiguration<int>("TipoPlanilla_IdPlanillaSemanal");

                var RegistroBiometrico_KeyEntrada = _configurationService.GetConfiguration<int>("RegistroBiometrico_KeyEntrada");
                var RegistroBiometrico_KeySalida = _configurationService.GetConfiguration<int>("RegistroBiometrico_KeySalida");

                var IdPersonaContratada = _configurationService.GetConfiguration<int>("keyTipoPersonaContratada");

                using (var context = new HCFEntitiesApplication())
                {
                    var listaDBBiometric = context.RegistroBiometricoPorPersonas.Where(x => x.EstadoRegistroBiometricoPorPersonas && x.FechaHoraRegistro > fechaInicioEvaluacion).Select(x => new ListarRegistrosDbPorUsuarioViewModel {IdRegistro=x.Pk_IdRegistroBiometricoPorPersonas, CodigoEmpleado = x.Personas.CodigoEmpleado ?? 0, IdEmpleado = x.Fk_IdPersona, FechaHoraRegistro = x.FechaHoraRegistro ?? DateTime.Now, TipoRegistro = x.TipoRegistro ?? 0 }).ToList();
                    var listaResumenHorasTrabajadas = context.ResumenHorasTrabajadas.Where(x => x.Estado && x.FechaRegistro >= fechaInicioEvaluacion).Select(x => new ListaResumenHorasTrabajadasViewModel { Id = x.Pk_IdResumenHorasTrabajadas, IdEmpleado = x.Fk_IdEmpleado, FechaHoraIngreso = x.FechaRegistro, FechaHoraIngresoRedondeada = x.FechaHoraEntradaRedondeada, FechaHoraSalida = x.FechaHoraSalida, FechaHoraSalidaRedondeada = x.FechaHoraSalidaRedondeada, Confirmado = x.JornadaConfirmada, IdTurno = x.Fk_IdTurno ?? 0, Estado = x.Estado, Fk_IdTipoRegistroDiario = x.Fk_IdTipoRegistroDiario, FechaRegistro = x.FechaRegistro }).ToList();

                    var listaEmpleados = context.Personas.Where(x => x.EstadoPersona && x.EstadoContrato && x.Fk_IdTipoPersona== IdPersonaContratada).ToList();
                    foreach (var empleado in listaEmpleados)
                    {
                        var listaRegistroPorEmpleado = listaDBBiometric.Where(x => x.CodigoEmpleado == empleado.CodigoEmpleado).ToList();
                        var IdTipoPlanillaEmpleado = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                        var fechaHoraRangoInicial = fechaInicioEvaluacion;
                           
                        for (var i = 0; i <= CantDiasAEvaluar; i++)
                        {
                            var fechaHoraRangoFinal = fechaHoraRangoInicial.AddDays(1);
                            var listaRegistroEntradaDiario = listaRegistroPorEmpleado.Where(x => x.FechaHoraRegistro > fechaHoraRangoInicial && x.FechaHoraRegistro < fechaHoraRangoFinal && x.TipoRegistro == RegistroBiometrico_KeyEntrada).ToList(); //configuracion
                                                                                                                                                                                                                                                        //NO tiene registros de entrada////////////////////////////////////////////////////////////////////////////////////////////////////
                            //NO tiene registros de entrada////////////////////////////////////////////////////////////////////////////////////////////////////

                            if (!listaRegistroEntradaDiario.Any())  //No Tiene registro de entrada
                            {
                                var Registro = listaResumenHorasTrabajadas.FirstOrDefault(x => x.IdEmpleado == empleado.Pk_IdPersonas && x.FechaRegistro == fechaHoraRangoInicial && x.Estado);
                                if (Registro != null) {
                                    if (!Registro.Confirmado){
                                        context.ResumenHorasTrabajadas.Find(Registro.Id).Fk_IdTipoRegistroDiario = ObtenerTipoRegistroDiario(empleado.Pk_IdPersonas, fechaHoraRangoInicial, TipoRegistroDiario_IdAusencia);
                                    }            
                                }
                                else context.ResumenHorasTrabajadas.Add(ObtenerRegistroDiario(empleado.Pk_IdPersonas, fechaHoraRangoInicial, TipoRegistroDiario_IdAusencia));
                                fechaHoraRangoInicial = fechaHoraRangoFinal; continue;
                            }


                            //Si tiene registros de entrada////////////////////////////////////////////////////////////////////////////////////////////////////

                            //Se obtiene el registro de entrada
                            var registroEntradaDiario = listaRegistroEntradaDiario.OrderBy(x => x.FechaHoraRegistro).ToList().FirstOrDefault();
                            var FechaRegistroEntradaDiario = registroEntradaDiario.FechaHoraRegistro;
                            var FechaRegistroEntradaDiarioRedondeado = RedondeoHorasExtras(FechaRegistroEntradaDiario);
                          

                            //Se obtiene el turno dependiendo de la hora de entrada y tipo de planilla
                           // var TurnoObtenido =  context.HoraEntradaPorTurno.FirstOrDefault(x => x.Estado && x.Fk_IdTipoPlanilla==IdTipoPlanillaEmpleado && x.HoraEntrada.Hours == FechaRegistroEntradaDiarioRedondeado.Hour).Turno;

                            //Se obtiene el turno del empleado
                            var TurnoObtenido = empleado.HistoricoTurnoPorPersona.FirstOrDefault(z=>z.EstadoHistoricoTurnoPorPersona).Turno;

                            //Hora Limite de Busqueda
                            var FechaHoraLimiteBusquedaSalida = FechaRegistroEntradaDiarioRedondeado.AddHours(12);

                            //Se obtiene el registro de Salida
                            var listaRegistroSalidaDiario = listaRegistroPorEmpleado.Where(x => x.FechaHoraRegistro > FechaRegistroEntradaDiario && x.FechaHoraRegistro < FechaHoraLimiteBusquedaSalida && x.TipoRegistro == RegistroBiometrico_KeySalida).ToList();//configuracion
                            var registroSalidaDiario = listaRegistroSalidaDiario.OrderByDescending(x => x.FechaHoraRegistro).ToList().FirstOrDefault();
                            var conRegistroSalidaNormal = registroSalidaDiario != null;

                            if (!conRegistroSalidaNormal) //Se extiende las horas de busqueda del registro de salida
                            {
                                FechaHoraLimiteBusquedaSalida = FechaHoraLimiteBusquedaSalida.AddHours(6);
                                listaRegistroSalidaDiario = listaRegistroPorEmpleado.Where(x => x.FechaHoraRegistro > FechaRegistroEntradaDiario && x.FechaHoraRegistro < FechaHoraLimiteBusquedaSalida && x.TipoRegistro == RegistroBiometrico_KeySalida).ToList();//configuracion
                                registroSalidaDiario = listaRegistroSalidaDiario.OrderByDescending(x => x.FechaHoraRegistro).ToList().FirstOrDefault();
                            }

                            ///Guardar Registro
                            var registroExistente = listaResumenHorasTrabajadas.FirstOrDefault(x => x.Estado && x.IdEmpleado == empleado.Pk_IdPersonas && x.FechaRegistro == FechaRegistroEntradaDiarioRedondeado.Date); //ojo se modifico x.fecharegistro
                            if (registroExistente != null)
                            {
                                if (!registroExistente.Confirmado)
                                {
                                    var registroEnDB = context.ResumenHorasTrabajadas.Find(registroExistente.Id);
                                    registroEnDB.FechaHoraEntrada = FechaRegistroEntradaDiario;
                                    registroEnDB.FechaHoraEntradaRedondeada = FechaRegistroEntradaDiarioRedondeado;
                                    registroEnDB.FechaHoraSalida = registroSalidaDiario?.FechaHoraRegistro ?? (DateTime?)null;
                                    registroEnDB.FechaHoraSalidaRedondeada = registroSalidaDiario != null ? RedondeoHorasExtras(registroSalidaDiario.FechaHoraRegistro) : (DateTime?)null;
                                    registroEnDB.Fk_IdRegistroBiometricoSalida = registroSalidaDiario?.IdRegistro;
                                    registroEnDB.Fk_IdTipoRegistroDiario = ObtenerTipoRegistroDiario(empleado.Pk_IdPersonas, FechaRegistroEntradaDiarioRedondeado.Date, TipoRegistroDiario_IdAsistencia);
                                    registroEnDB.Fk_IdTurno = TurnoObtenido.Pk_IdTurno;
                                    registroEnDB.ModificadoPor = username;
                                    registroEnDB.FechaModificacion = DateTime.Now;

                                    if (registroSalidaDiario != null)
                                    {
                                        registroEnDB.JornadaConfirmada = true;
                                        registroEnDB.Observaciones = "Confirmado";
                                    }
                                }
                            }
                            else
                            {
                                var ResumenHorasTrabajadas = new DB.ResumenHorasTrabajadas
                                {
                                    Fk_IdEmpleado = empleado.Pk_IdPersonas,
                                    FechaHoraEntrada = FechaRegistroEntradaDiario,
                                    FechaHoraSalida = registroSalidaDiario?.FechaHoraRegistro ?? (DateTime?)null,
                                    FechaHoraEntradaRedondeada = FechaRegistroEntradaDiarioRedondeado,
                                    FechaHoraSalidaRedondeada = registroSalidaDiario != null ? RedondeoHorasExtras(registroSalidaDiario.FechaHoraRegistro) : (DateTime?)null,
                                    Fk_IdRegistroBiometricoEntrada = registroEntradaDiario.IdRegistro,
                                    Fk_IdRegistroBiometricoSalida = registroSalidaDiario?.IdRegistro??(int?)null,
                                    CreadoPor = username,
                                    ModificadoPor = username,
                                    FechaCreacion = DateTime.Now,
                                    FechaModificacion = DateTime.Now,
                                    Estado = true,
                                    Fk_IdTurno = TurnoObtenido.Pk_IdTurno,
                                    JornadaConfirmada = conRegistroSalidaNormal,
                                    Observaciones = conRegistroSalidaNormal ? "Confirmado" : "Revisar registro de salida",
                                    FechaRegistro = FechaRegistroEntradaDiarioRedondeado.Date,
                                    Fk_IdTipoRegistroDiario = ObtenerTipoRegistroDiario(empleado.Pk_IdPersonas, FechaRegistroEntradaDiarioRedondeado.Date, TipoRegistroDiario_IdAsistencia),
                                };
                                context.ResumenHorasTrabajadas.Add(ResumenHorasTrabajadas);
                            }

                            fechaHoraRangoInicial = fechaHoraRangoFinal;
                        }
                    }
                   return context.SaveChanges()>0;
                }       
            }
            catch (Exception e)
            {
                return false;
            }

        }


        /// helpers

        public DB.ResumenHorasTrabajadas ObtenerRegistroDiario(int idEmpleado, DateTime fechaRegistro, int IdTipoRegistroGeneral)
        {
            var RegistroDiario = new DB.ResumenHorasTrabajadas
            {
                Fk_IdEmpleado = idEmpleado,
                FechaRegistro = fechaRegistro.Date,
                Fk_IdTipoRegistroDiario = ObtenerTipoRegistroDiario(idEmpleado, fechaRegistro, IdTipoRegistroGeneral),
                CreadoPor = "Bot_WindowService",
                ModificadoPor = "Bot_WindowService",
                FechaCreacion = DateTime.Now,
                FechaModificacion = DateTime.Now,
                Estado = true,
            };

            return RegistroDiario;
        }

        public int ObtenerTipoRegistroDiario(int IdEmpleado, DateTime FechaHoraIngreso, int IdTipoRegistroGeneral)
        {
            var IdTipoRegistro = EvaluarTipoRegistroDiario(IdEmpleado, FechaHoraIngreso);
            return IdTipoRegistro > 0 ? IdTipoRegistro : IdTipoRegistroGeneral;
        }

        int EvaluarTipoRegistroDiario(int IdEmpleado, DateTime FechaRegistro)
        {
            using (var context = new HCFEntitiesApplication())
            {
                //Dia Libre - Domingo
                if (FechaRegistro.DayOfWeek == DayOfWeek.Sunday)
                {
                    return _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdDiaLibre");

                    //if (context.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona && x.Fk_IdPersonas == IdEmpleado).Fk_IdTipoPlanilla == _configurationService.GetConfiguration<int>("TipoPlanilla_IdPlanillaQuincenal"))
                    //{
                    //    return _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdDiaLibre");
                    //}

                }

                var EstadoAprobado = _configurationService.GetConfiguration<int>("EstadoGeneral_IdEstadoGeneralAprobado");

                //Vacaciones
                var ListaVacaciones = context.DetalleVacaciones.Where(x => x.Estado && x.Fk_IdEstadoGeneral == EstadoAprobado && x.Vacaciones.Fk_IdPersonas == IdEmpleado).ToList();
                if (ListaVacaciones.Any(x => x.FechaInicio.Date <= FechaRegistro.Date && FechaRegistro.Date <= x.FechaFinal.Date))
                {
                    return _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdVacaciones");
                }

                //Permisos
                // var IdPermisoDia = ConfiguracionesManager.GetConfiguracionId("TipoPermiso_IdPermisoDia");
                var ListaPermisos = context.Permisos.Where(x => x.Estado && x.Fk_IdEmpleado == IdEmpleado).ToList();
                if (ListaPermisos.Any(x => x.FechaHoraSalida.Date <= FechaRegistro.Date && FechaRegistro.Date < x.FechaHoraRegreso.Date))
                {
                    return _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdPermiso");
                }

                //Incapacidad

                var ListaIncapacidad = context.Incapacidades.Where(x => x.Estado && x.Fk_IdEstadoGeneral == EstadoAprobado && x.Fk_IdPersonas == IdEmpleado).ToList();
                if (ListaIncapacidad.Any(x => x.FechaInicio.Date <= FechaRegistro.Date && FechaRegistro.Date <= x.FechaFinal.Date))
                {
                    return _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdIncapacidad");
                }

                //feriados
                var listaFeriados = _obtenerListaDeFeriadosQuery.Ejecutar();// GetListFeriados();
                if (listaFeriados.Any(j => j.Fecha.Date == FechaRegistro.Date)) return _configurationService.GetConfiguration<int>("TipoRegistroDiario_IdFeriado");
            }

            return 0;
        }

        DateTime RedondeoHorasExtras(DateTime Fecha)
        {
            Fecha = Fecha.AddSeconds(-(Fecha.Second));
            return Fecha.Minute <= ValorRedondeoHoras ? Fecha.AddMinutes(-(Fecha.Minute)) : Fecha.AddMinutes((60) - Fecha.Minute);
        }
    }
}
