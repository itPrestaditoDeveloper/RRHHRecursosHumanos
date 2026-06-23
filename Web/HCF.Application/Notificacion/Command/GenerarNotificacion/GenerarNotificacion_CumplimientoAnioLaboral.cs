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
   public  class GenerarNotificacion_CumplimientoAnioLaboral : IGenerarNotificacion
    {
        private readonly IServicioConfiguracion _configurationService;
        private readonly ICrearNotificacionCommand _crearNotificacionCommand;
        private readonly IConfiguracionFecha _configuracioFecha;

        public GenerarNotificacion_CumplimientoAnioLaboral( IServicioConfiguracion configurationService, ICrearNotificacionCommand crearNotificacionCommand, IConfiguracionFecha configuracioFecha)
        {
            _configurationService = configurationService;
            _crearNotificacionCommand = crearNotificacionCommand;
            _configuracioFecha = configuracioFecha;
        }

        public bool Ejecutar()
        {
            using (var context = new HCFEntitiesApplication())
            {
                var fechaInicial = DateTime.Now;
                var CantDiasAEvaluar = _configurationService.GetConfiguration<int>("CantidadDiasAEvaluar_NotificacionCumpleanosLaboral");
                var ListaNotificaciones = new List<CrearNotificacionModel>();
                var tipoNotificacion = context.TipoNotificacionRRHH.Find(_configurationService.GetConfiguration<int>("TipoNotificacion_IdCumplimientoAnioLaboral"));

                context.Personas.Where(x => x.EstadoContrato && x.EstadoPersona).ToList().ForEach(x => {
                    var FechaContrato = (x.HistoricoContratoPorPersona.FirstOrDefault(z => z.EstadoHistoricoContratoPorPersona).FechaInicio ?? DateTime.Now);
                    var FechaContratoActual = new DateTime(fechaInicial.Year, FechaContrato.Month, FechaContrato.Day);
                    if (FechaContratoActual >= fechaInicial && (FechaContratoActual - fechaInicial).Days < CantDiasAEvaluar)
                    {
                        var Plantilla = new PlantillaNotificacionModel {nombre = $"{x.Nombre} {x.Apellido}",fecha = FechaContratoActual,anio = CalculoCantidadAniosCumplidosEnContrato(x)};
                       
                        ListaNotificaciones.Add(new CrearNotificacionModel
                        {
                            Fk_IdTipoNotificacion = tipoNotificacion.Pk_IdTipoNotificacion,
                            Titulo = !string.IsNullOrEmpty(tipoNotificacion.PlantillaTitulo) ?  ConvertirPlantillaNotificacion.ReemplazarVariables(tipoNotificacion.PlantillaTitulo, Plantilla): $"Cumplimiento Año Laboral de {Plantilla.nombre}"  ,
                            CuerpoDelMensaje = !string.IsNullOrEmpty(tipoNotificacion.PlantillaCuerpoDelMensaje) ? ConvertirPlantillaNotificacion.ReemplazarVariables(tipoNotificacion.PlantillaCuerpoDelMensaje, Plantilla):$"Su contrato cumplira {Plantilla.anio} años el {Plantilla.fecha.ToString("dd/MM/yyyy")}",
                            CreadoPor = "Bot_WindowService",
                            Fk_IdEmpleado = x.Pk_IdPersonas,
                        });
                    }

                });

                return _crearNotificacionCommand.Ejecutar(ListaNotificaciones);

              
            }
        }

        public int CalculoCantidadAniosCumplidosEnContrato(DB.Personas persona)
        {
            return (int)Math.Ceiling(_configuracioFecha.GetAniosLaborablesHastaHoy(persona.HistoricoContratoPorPersona.FirstOrDefault(z => z.EstadoHistoricoContratoPorPersona).FechaInicio ?? new DateTime()));
        }



    }
}
