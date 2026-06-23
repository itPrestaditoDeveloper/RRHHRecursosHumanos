using HCF.Application.Configuracion.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using BaseTemplate.DB;
using HCF.Application.DB;

namespace HCF.Application.Notificacion.Command.CrearNotificacion
{
    public class CrearNotificacionCommand : ICrearNotificacionCommand
    {
        private readonly IServicioConfiguracion _configurationService;

        public CrearNotificacionCommand(IServicioConfiguracion configurationService)
        {
            _configurationService = configurationService;
        }


        public bool Ejecutar(List<CrearNotificacionModel> lista)
        {
            using(var context = new HCFEntitiesApplication())
            {
                foreach(var model in lista)
                {

                   if (context.NotificacionRRHH.Any(x => x.EstadoNotificacion && x.CuerpoDelMensaje == model.CuerpoDelMensaje)) continue;

                   var notificacion=  context.NotificacionRRHH.Add(new NotificacionRRHH
                    {
                        Fk_IdTipoNotificacion = model.Fk_IdTipoNotificacion,
                        Titulo = model.Titulo,
                        CuerpoDelMensaje = model.CuerpoDelMensaje,
                        CreadoPor = model.CreadoPor,
                        ModificadoPor = model.CreadoPor,
                        FechaCreacion = DateTime.Now,
                        FechaHoraCreada = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoNotificacion = true,
                        Fk_IdEmpleado = model.Fk_IdEmpleado
                    });


                    var ListaUsuarios = ObtenerUsuariosConPrivilegio("rrhh_AccesoNotificaciones");

                    ListaUsuarios.ForEach(x => {
                        notificacion.NotificacionRRHHPorUsuario.Add(new NotificacionRRHHPorUsuario {
                            UserName = x,
                            CreadoPor = model.CreadoPor,
                            ModificadoPor = model.CreadoPor,
                            FechaCreacion = DateTime.Now,
                            FechaModificacion = DateTime.Now,
                            Estado = true,
                        });
                    });
                }
                return context.SaveChanges()>0;
            }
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
