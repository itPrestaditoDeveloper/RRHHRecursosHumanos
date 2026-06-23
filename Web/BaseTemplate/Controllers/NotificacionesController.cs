using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Hubs;
using BaseTemplate.Models.Hubs;
using BaseTemplate.Models.Notificaciones;
using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [System.Web.Mvc.Authorize]
    public class NotificacionesController : BaseController
    {
        // GET: Notificaciones
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult VerNotificacionesEnHeader()
        {
            using (var dbContext = new CoreRecursosHumanosEntities())
            {
                return PartialView(CargarListaNotificaciones().Take(20).ToList());
            }
        }

        public ActionResult VerTodasNotificaciones()
        {
            return View(CargarListaNotificaciones());
        }

        public ActionResult VerInfoNotificacion(int idNotificacion)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var notificationSent = context.NotificacionRRHHPorUsuario.Find(idNotificacion);
                notificationSent.Revisado = true;
                context.SaveChanges();

                var model = new NotificacionViewModel {
                    NombreIcono = notificationSent.NotificacionRRHH.TipoNotificacionRRHH.IconoClase,
                    CuerpoDelMensaje = notificationSent.NotificacionRRHH.CuerpoDelMensaje,
                    Titulo = notificationSent.NotificacionRRHH.Titulo,
                    FechaHoraCreada = notificationSent.NotificacionRRHH.FechaHoraCreada,
                    Fk_IdEmpleado = notificationSent.NotificacionRRHH.Fk_IdEmpleado,
                    Fk_IdTipoNotificacion = notificationSent.NotificacionRRHH.Fk_IdTipoNotificacion,
                    Pk_IdNotificacion = notificationSent.NotificacionRRHH.Pk_IdNotificacion,
                    FechaCreacion = notificationSent.NotificacionRRHH.FechaCreacion,
                };
                return PartialView(model);
            }
        }

        public List<NotificacionViewModel> CargarListaNotificaciones()
        {

            return new List<NotificacionViewModel>();
            //using (var dbContext = new CoreRecursosHumanosEntities())
            //{
            //    var listaNotificaciones = new List<NotificacionViewModel>();
            //    var FechaLimite = DateTime.Now.Date.AddDays(-20);
            //    foreach (var notificationSent in dbContext.NotificacionRRHHPorUsuario.Where(x=>x.Estado && x.UserName==User.Identity.Name && (x.NotificacionRRHH.Personas.ContratoEspecial==UserConfigurationManager.ConAccesoContratoEspecial || x.NotificacionRRHH.Fk_IdEmpleado==null) && x.FechaCreacion> FechaLimite).ToList())
            //    {
            //        if (User.IsInRole(notificationSent.NotificacionRRHH.TipoNotificacionRRHH.Privilegio))
            //        {
            //            listaNotificaciones.Add(new NotificacionViewModel
            //            {
            //                Pk_IdNotificacion = notificationSent.Pk_NotificacionPorUsuario,
            //                NombreIcono = notificationSent.NotificacionRRHH.TipoNotificacionRRHH.IconoClase,
            //                CuerpoDelMensaje = notificationSent.NotificacionRRHH.CuerpoDelMensaje,
            //                Titulo = notificationSent.NotificacionRRHH.Titulo,
            //                FechaHoraCreada = notificationSent.NotificacionRRHH.FechaHoraCreada,
            //                Fk_IdEmpleado = notificationSent.NotificacionRRHH.Fk_IdEmpleado,
            //                Fk_IdTipoNotificacion = notificationSent.NotificacionRRHH.Fk_IdTipoNotificacion,
            //                FechaCreacion = notificationSent.NotificacionRRHH.FechaCreacion,
            //                FueLeido = notificationSent.Revisado
            //            });
            //        }
            //    }

            //    return listaNotificaciones.OrderByDescending(x => x.FechaCreacion).ToList();
            //}
        }

        public JsonResult VerCantidadNotificacionesSinLeer()
        {
            using (var dbContext = new CoreRecursosHumanosEntities())
            {
                var FechaLimite = DateTime.Now.Date.AddDays(-20);
                var lista = dbContext.NotificacionRRHHPorUsuario.Where(x => x.Estado && x.UserName==User.Identity.Name && !x.Revisado && (x.NotificacionRRHH.Personas.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial || x.NotificacionRRHH.Fk_IdEmpleado==null) && x.FechaCreacion > FechaLimite).ToList();

                return Json(lista.Count(), JsonRequestBehavior.AllowGet);
            }
        }




        //public ActionResult CrearNotificacion()
        //{
        //    using (var dbContext = new CoreRecursosHumanosEntities())
        //    {
        //        var notificacion = dbContext.NotificacionRRHH.Add(new NotificacionRRHH
        //        {
        //            Fk_IdTipoNotificacion = 1,
        //            Titulo = "Test notificacion No." + dbContext.NotificacionRRHH.Where(x => x.EstadoNotificacion).Count(),
        //            CuerpoDelMensaje = "testeando",
        //            CreadoPor = User.Identity.Name,
        //            ModificadoPor = User.Identity.Name,
        //            FechaCreacion = DateTime.Now,
        //            FechaHoraCreada = DateTime.Now,
        //            FechaModificacion = DateTime.Now,
        //            EstadoNotificacion = true,
        //        });
        //        var ListaUsuarios =ConfiguracionesManager.ObtenerUsuariosConPrivilegio("rrhh_AccesoNotificaciones");

        //        ListaUsuarios.ForEach(x => {
        //            notificacion.NotificacionRRHHPorUsuario.Add(new NotificacionRRHHPorUsuario
        //            {
        //                UserName = x,
        //                CreadoPor = User.Identity.Name,
        //                ModificadoPor = User.Identity.Name,
        //                FechaCreacion = DateTime.Now,
        //                FechaModificacion = DateTime.Now,
        //                Estado = true,
        //            });
        //        });

        //        var result = dbContext.SaveChanges() > 0;
        //        if (result)
        //        {
        //            var hubContext = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();
        //            hubContext.Clients.Users(ListaUsuarios).reloadInbox();
                    
        //        }
        //        return Json(result, JsonRequestBehavior.AllowGet);
        //    }
        //}
    }
}