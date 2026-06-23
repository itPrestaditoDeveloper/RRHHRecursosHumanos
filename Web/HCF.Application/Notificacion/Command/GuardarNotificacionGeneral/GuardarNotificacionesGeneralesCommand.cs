using HCF.Application.Configuracion.Queries;
using HCF.Application.Helpers.Fechas;
using HCF.Application.Notificacion.Command.CrearNotificacion;
using HCF.Application.Notificacion.Command.GenerarNotificacion;
using HCF.Application.Notificacion.Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Client;

namespace HCF.Application.Notificacion.Command.GuardarNotificacionGeneral
{
   public class GuardarNotificacionesGeneralesCommand : IGuardarNotificacionesGeneralesCommand
    {
        private readonly INotificationModelFactory _notificationModelFactory;

        public GuardarNotificacionesGeneralesCommand(INotificationModelFactory notificationModelFactory  )
        {
            _notificationModelFactory = notificationModelFactory;
        }

        public void Ejecutar()
        {
            var ListaTiposNotificaciones = new List<IGenerarNotificacion>
                {
                   _notificationModelFactory.GetInstance("Cumpleanios"),
                   _notificationModelFactory.GetInstance("CumplimientoAnioLaboral"),
                   _notificationModelFactory.GetInstance("VencimientoContrato")                  
                };

            ListaTiposNotificaciones.ForEach(x =>
            {
                x.Ejecutar();
            });

           // var ListaUsuarios = ObtenerUsuariosConPrivilegio("rrhh_AccesoNotificaciones");

           // var hubConnection = new HubConnection("http://rrhh.middlewarehn.com/signalr");

           // var connectionProxy = hubConnection.CreateHubProxy("notificationHub");
           //// stockTickerHubProxy.On<Stock>("UpdateStockPrice", stock => Console.WriteLine("Stock update for {0} new price {1}", stock.Symbol, stock.Price));

           // hubConnection.Start();

           // connectionProxy.Invoke("reloadInbox");

           // //var hubContext = GlobalHost.ConnectionManager.GetHubContext<AppNotificationHub>();
           // //    hubContext.Clients.Users(ListaUsuarios).reloadInbox();
        }

        List<string> ObtenerUsuariosConPrivilegio(string privilegio)
        {
            using (var CentralWS = new ServiceReferenceApplicationAuthenticacion.AuthenticationClient())
            {
                return CentralWS.GetListUserNamesByAspRole(privilegio).ToList();

            }
        }
    }
}
