//using BaseTemplate.DB;
using HCF.Application.Configuracion.Queries;
using HCF.Application.DB;
using HCF.Application.Helpers.Fechas;
using HCF.Application.Helpers.Notificaciones;
using HCF.Application.Notificacion.Command.CrearNotificacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Notificacion.Command.GenerarNotificacion
{
    public class GenerarNotificacion_VencimientoContrato : IGenerarNotificacion
    {
        private readonly IServicioConfiguracion _configurationService;
        private readonly ICrearNotificacionCommand _crearNotificacionCommand;
        private readonly IConfiguracionFecha _configuracioFecha;

        public GenerarNotificacion_VencimientoContrato(
            IServicioConfiguracion configurationService,
            ICrearNotificacionCommand crearNotificacionCommand,
            IConfiguracionFecha configuracioFecha
            )
        {
            _configurationService = configurationService;
            _crearNotificacionCommand = crearNotificacionCommand;
            _configuracioFecha = configuracioFecha;
        }

        public bool Ejecutar()
        {
            try
            {
                using (var context = new HCFEntitiesApplication())
                {
                    var IdTipoContratoTemporal = _configurationService.GetConfiguration<int>("TipoContrato_IdTemporal");
                    var fechaInicial = DateTime.Now.Date;
                    var CantDiasAEvaluar = _configurationService.GetConfiguration<int>("CantidadDias_NotificacionVencimientoContrato");
                    var ListaNotificaciones = new List<CrearNotificacionModel>();
                    var tipoNotificacion = context.TipoNotificacionRRHH.Find(_configurationService.GetConfiguration<int>("TipoNotificacion_IdVencimientoContrato"));

                    context.Personas.Where(x => x.EstadoContrato && x.EstadoPersona && IdTipoContratoTemporal == x.HistoricoContratoPorPersona.FirstOrDefault(z => z.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato).ToList().ForEach(x => {
                        var Contrato = x.HistoricoContratoPorPersona.FirstOrDefault(z => z.EstadoHistoricoContratoPorPersona);
                        var FechaVencimientoContrato = Contrato.FechaFinal ?? new DateTime();
                        if (FechaVencimientoContrato >= fechaInicial && (FechaVencimientoContrato - fechaInicial).Days <= CantDiasAEvaluar)
                        {
                            var Plantilla = new PlantillaNotificacionModel { nombre = $"{x.Nombre} {x.Apellido}", fecha = FechaVencimientoContrato, anio = 0 };
                            ListaNotificaciones.Add(new CrearNotificacionModel
                            {
                                Fk_IdTipoNotificacion = tipoNotificacion.Pk_IdTipoNotificacion,
                                Titulo = !string.IsNullOrEmpty(tipoNotificacion.PlantillaTitulo) ? ConvertirPlantillaNotificacion.ReemplazarVariables(tipoNotificacion.PlantillaTitulo, Plantilla) :$"Vencimiento de Contrato de {x.Nombre} {x.Apellido}",
                                CuerpoDelMensaje = !string.IsNullOrEmpty(tipoNotificacion.PlantillaCuerpoDelMensaje) ? ConvertirPlantillaNotificacion.ReemplazarVariables(tipoNotificacion.PlantillaCuerpoDelMensaje, Plantilla) : $"Contrato Temporal, vencera el {FechaVencimientoContrato.ToString("dd/MM/yyyy")}",
                                CreadoPor = "Bot_WindowService",
                                Fk_IdEmpleado = x.Pk_IdPersonas,
                            });

                            if(FechaVencimientoContrato.Date == DateTime.Now.Date) //Persona se deshabilita para retiro
                            {
                                x.EstadoContrato = false;
                                x.EstadoPersona = false;
                            }
                        }

                    });
                    return _crearNotificacionCommand.Ejecutar(ListaNotificaciones);

                }
            }
            catch(Exception e)
            {
                return false;
            }
           
        }

    }
}
