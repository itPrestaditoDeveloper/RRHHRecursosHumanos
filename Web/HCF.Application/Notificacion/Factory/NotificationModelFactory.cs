using HCF.Application.Configuracion.Queries;
using HCF.Application.Helpers.Fechas;
using HCF.Application.Notificacion.Command.CrearNotificacion;
using HCF.Application.Notificacion.Command.GenerarNotificacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Notificacion.Factory
{
    public class NotificationModelFactory : INotificationModelFactory
    {
        private readonly IServicioConfiguracion _configurationService;
        private readonly ICrearNotificacionCommand _crearNotificacionCommand;
        private readonly IConfiguracionFecha _configuracioFecha;

        public NotificationModelFactory(
            IServicioConfiguracion configurationService,
            ICrearNotificacionCommand crearNotificacionCommand,
            IConfiguracionFecha configuracioFecha
            )
        {
            _configurationService = configurationService;
            _crearNotificacionCommand = crearNotificacionCommand;
            _configuracioFecha = configuracioFecha;
        }

        public IGenerarNotificacion GetInstance(string tipoNotificacion)
        {
            switch (tipoNotificacion)
            {
                case "Cumpleanios":
                    return new GenerarNotificacion_Cumpleanios(_configurationService,_crearNotificacionCommand );

                case "CumplimientoAnioLaboral":
                    return new GenerarNotificacion_CumplimientoAnioLaboral(_configurationService, _crearNotificacionCommand, _configuracioFecha);

                case "VencimientoContrato":
                    return new GenerarNotificacion_VencimientoContrato(_configurationService, _crearNotificacionCommand, _configuracioFecha);

                default:
                    return default(IGenerarNotificacion);
            }
        }
    }
}
