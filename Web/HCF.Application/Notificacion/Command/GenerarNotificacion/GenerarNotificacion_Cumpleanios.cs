using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HCF.Application.Notificacion.Command.CrearNotificacion;
using HCF.Application.Configuracion.Queries;

using HCF.Application.DB;
using HCF.Application.Helpers.Notificaciones;

namespace HCF.Application.Notificacion.Command.GenerarNotificacion
{
    class GenerarNotificacion_Cumpleanios : IGenerarNotificacion
    {
        private readonly IServicioConfiguracion _configurationService;
        private readonly ICrearNotificacionCommand _crearNotificacionCommand;

        public GenerarNotificacion_Cumpleanios(IServicioConfiguracion configurationService, ICrearNotificacionCommand crearNotificacionCommand)
        {
            _configurationService = configurationService;
            _crearNotificacionCommand = crearNotificacionCommand;
        }

        public bool Ejecutar()
        {
            try {
                using (var context = new HCFEntitiesApplication())
                {
                    var fechaInicial = DateTime.Now.Date;
                    var CantDiasAEvaluar = _configurationService.GetConfiguration<int>("CantidadDiasAEvaluar_NotificacionCumpleanios");
                    var ListaNotificaciones = new List<CrearNotificacionModel>();
                    var tipoNotificacion = context.TipoNotificacionRRHH.Find(_configurationService.GetConfiguration<int>("TipoNotificacion_IdCumpleanios"));
                    context.Personas.Where(x => x.EstadoContrato && x.EstadoPersona).ToList().ForEach(x => {
                        var FechaCumpleanosEnAnioActual =  new DateTime(fechaInicial.Year, x.FechaNacimiento.Month, x.FechaNacimiento.Day);
                        if (FechaCumpleanosEnAnioActual >= fechaInicial && (FechaCumpleanosEnAnioActual - fechaInicial).Days < CantDiasAEvaluar)
                        {
                            var Plantilla = new PlantillaNotificacionModel { nombre = $"{x.Nombre} {x.Apellido}", fecha = FechaCumpleanosEnAnioActual, anio = CalculoCantidadAniosCumplidos(x.FechaNacimiento) };
                            ListaNotificaciones.Add(new CrearNotificacionModel
                            {
                                Fk_IdTipoNotificacion = tipoNotificacion.Pk_IdTipoNotificacion,
                                Titulo =!string.IsNullOrEmpty(tipoNotificacion.PlantillaTitulo)?ConvertirPlantillaNotificacion.ReemplazarVariables(tipoNotificacion.PlantillaTitulo, Plantilla): $"Cumpleaños de {x.Nombre} {x.Apellido}",
                                CuerpoDelMensaje = !string.IsNullOrEmpty(tipoNotificacion.PlantillaCuerpoDelMensaje) ? ConvertirPlantillaNotificacion.ReemplazarVariables(tipoNotificacion.PlantillaCuerpoDelMensaje, Plantilla): "El cumpleaños es el " + FechaCumpleanosEnAnioActual.ToString("dd/MM/yyyy") ,
                                CreadoPor = "Bot_WindowService",
                                Fk_IdEmpleado = x.Pk_IdPersonas,
                            });

                          
                        }
                    });

                    return _crearNotificacionCommand.Ejecutar(ListaNotificaciones);

                }
            } catch(Exception e)
            {
                return false;
            }

        }

        public static int CalculoCantidadAniosCumplidos(DateTime fechaInicio)
        {
            return (int)Math.Ceiling((DateTime.Now - fechaInicio).Days / 365m);
        }
    }
}
