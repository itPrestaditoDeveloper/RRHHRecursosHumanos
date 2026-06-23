using BaseTemplate.Classes;
using BaseTemplate.Classes.Definitions;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Permisos;
using BaseTemplate.Prestaciones;
using BaseTemplate.Reportes.Permisos;
using BaseTemplate.Reportes.Permisos.Reports;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoPermisos")]
    public class PermisoController : BaseController
    {
        // GET: Permiso
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult CargarListaPermisos()
        {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var lista = Json(context.Permisos.Where(x=>x.Personas.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial).Select(x=> new ListaPermisoViewModel {
                        Pk_IdPermisos = x.Pk_IdPermisos,
                        Fk_IdEmpleado = x.Fk_IdEmpleado,
                        Fk_IdTipoPermiso = x.Fk_IdTipoPermiso,
                        CodEmpleado = x.Personas.CodigoEmpleado??0,
                        NombreEmpleado =  x.Personas.Nombre + " "+ x.Personas.Apellido,
                        DescripcionTipoPermiso = x.TipoPermiso.Descripcion,
                        FechaHoraSalida = x.FechaHoraSalida,
                        FechaHoraRegreso = x.FechaHoraRegreso,
                        Motivo = x.Motivo,
                        Estado = x.Estado,
                        FechaSolicitud = x.FechaSolicitud,
                        TiempoSolicitado = x.TiempoSolicitado,
                        ConGoceDeSalario = x.ConGoceDeSalario,
                        PermisoAutorizado = x.PermisoAutorizado
                    }).ToList(), JsonRequestBehavior.AllowGet);
                    lista.MaxJsonLength = Int32.MaxValue;
                    return lista;
                }
        }
        

        public JsonResult EsTipoPermisoDia(int id)
        {
            var idTipoPermisoDia = GetConfiguracionId("TipoPermiso_IdPermisoDia");
            return Json(idTipoPermisoDia == id, JsonRequestBehavior.AllowGet);
                
        }

        [HttpGet]
        public ActionResult CrearPermiso()
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.ListaTipoPermiso = GetListTipoPermisoParaSelect();
            return View(new CrearPermisoViewModel { FechaHoraSalida = DateTime.Now, FechaHoraRegreso = DateTime.Now, FechaSolicitud = DateTime.Now, ConGoceDeSalario=true });
        }

        [HttpPost]
        public JsonResult CrearPermiso(CrearPermisoViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                   
                    var EsTipoPermisoDia = model.Fk_IdTipoPermiso == GetConfiguracionId("TipoPermiso_IdPermisoDia");

                    var permiso = context.Permisos.Add(new Permisos
                    {
                        Fk_IdEmpleado = model.Fk_IdEmpleado,
                        Fk_IdTipoPermiso = model.Fk_IdTipoPermiso,
                        FechaSolicitud = DateTime.Now,
                        Motivo = model.Motivo ?? "",
                        TiempoSolicitado = EsTipoPermisoDia ? (model.FechaHoraRegreso - model.FechaHoraSalida).Days : (model.HoraRegreso - model.HoraSalida).Hours,

                        FechaHoraSalida = EsTipoPermisoDia ? model.FechaHoraSalida : model.FechaHoraSalida.Date.Add(model.HoraSalida),
                        FechaHoraRegreso = EsTipoPermisoDia ? model.FechaHoraRegreso : model.FechaHoraSalida.Date.Add(model.HoraRegreso),
                        Pk_IdPermisos = model.Fk_IdTipoPermiso,
                        Estado = true,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        ConGoceDeSalario = EsTipoPermisoDia ? model.ConGoceDeSalario : true,
                        PermisoAutorizado = false
                    });

                    var ResultadoFechaDisponible = ObtenerFechasLaborables.ValidarRangoDeFechasDisponiblesParaSolicitud(model.Fk_IdEmpleado, TipoRegistroDiarioDefinition.Permiso, permiso.FechaHoraSalida, permiso.FechaHoraRegreso);
                    if(!ResultadoFechaDisponible.Resultado) return MensajeRespuesta(false,"Crear Permiso", ResultadoFechaDisponible.Mensaje);


                    return MensajeCrear(context.SaveChanges() > 0);
                }
            }
            catch(Exception e)
            {
                return MensajeException(e);
            }
            
        }

        [HttpGet]
        public ActionResult EditarPermiso(int id)
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.ListaTipoPermiso = GetListTipoPermisoParaSelect();
            using(var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Permisos.Find(id);
                return View("CrearPermiso",new CrearPermisoViewModel {
                    Pk_IdPermisos = model.Pk_IdPermisos,
                    FechaHoraSalida = model.FechaHoraSalida,
                    FechaHoraRegreso = model.FechaHoraRegreso,
                    FechaSolicitud = model.FechaSolicitud,
                    EsEditar = true,
                    Fk_IdEmpleado = model.Fk_IdEmpleado,
                    Fk_IdTipoPermiso = model.Fk_IdTipoPermiso,
                    HoraRegreso = model.FechaHoraRegreso.TimeOfDay,
                    HoraSalida = model.FechaHoraSalida.TimeOfDay,
                    Motivo = model.Motivo,
                    TiempoSolicitado = model.TiempoSolicitado,
                    ConGoceDeSalario = model.ConGoceDeSalario
                });
            }
            
        }

        [HttpPost]
        public ActionResult EditarPermiso(CrearPermisoViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var EsTipoPermisoDia = model.Fk_IdTipoPermiso == GetConfiguracionId("TipoPermiso_IdPermisoDia");
                    var permisoDB = context.Permisos.Find(model.Pk_IdPermisos);

                    if(permisoDB.FechaHoraSalida.Date!=model.FechaHoraSalida.Date || permisoDB.FechaHoraRegreso.Date!= model.FechaHoraSalida.Date)
                    {
                        var ResultadoFechaDisponible = 
                            ObtenerFechasLaborables.ValidarRangoDeFechasDisponiblesParaSolicitud(model.Fk_IdEmpleado, TipoRegistroDiarioDefinition.Permiso, model.FechaHoraSalida, model.FechaHoraRegreso, permisoDB?.Pk_IdPermisos);
                        if (!EsTipoPermisoDia) ResultadoFechaDisponible = 
                                ObtenerFechasLaborables.ValidarRangoDeFechasDisponiblesParaSolicitud(model.Fk_IdEmpleado, TipoRegistroDiarioDefinition.Permiso, model.FechaHoraSalida.Date.Add(model.HoraSalida), model.FechaHoraSalida.Date.Add(model.HoraRegreso), permisoDB?.Pk_IdPermisos);

                        if (!ResultadoFechaDisponible.Resultado) return MensajeRespuesta(false, "Editar Permiso", ResultadoFechaDisponible.Mensaje);
                    }


                    permisoDB.Fk_IdEmpleado = model.Fk_IdEmpleado;
                    permisoDB.Fk_IdTipoPermiso = model.Fk_IdTipoPermiso;
                    permisoDB.FechaHoraSalida = EsTipoPermisoDia ? model.FechaHoraSalida : model.FechaHoraSalida.Date.Add(model.HoraSalida);
                    permisoDB.FechaHoraRegreso = EsTipoPermisoDia ? model.FechaHoraRegreso : model.FechaHoraSalida.Date.Add(model.HoraRegreso);
                    permisoDB.TiempoSolicitado = EsTipoPermisoDia ? (model.FechaHoraRegreso - model.FechaHoraSalida).Days : (model.HoraRegreso - model.HoraSalida).Hours;
                    permisoDB.Motivo = model.Motivo;
                    permisoDB.ModificadoPor = User.Identity.Name;
                    permisoDB.FechaModificacion = DateTime.Now;
                    permisoDB.ConGoceDeSalario = model.ConGoceDeSalario;
                    return MensajeEditar(context.SaveChanges() > 0);

                }
            }
            catch(Exception e)
            {
                return MensajeException(e);
            }
           

        }


        public ActionResult VerInfoEmpleadoParaPermiso(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(id);

                return PartialView(new VerInfoEmpleadoParaPermisoViewModel
                {
                    Puesto = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral.DescripcionCargoLaboral,
                    CodidoEmpleado = empleado.CodigoEmpleado ?? 0,
                    Area = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral.Departament.Area.name,
                    DiasVacacionesDisponibles = CalculoVacaciones.CalcularDiasVacacionesDisponibles(id)                 
                });
            }
        }


        public ActionResult DeshabilitarPermiso(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Permisos.Find(id);
                model.Estado = false;
                var result = context.SaveChanges() > 0;
                return MensajeDeshabilitado(result);
            }
        }

        public ActionResult AutorizarPermiso(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var permiso = context.Permisos.Find(id);
                permiso.PermisoAutorizado = true;


                if (permiso.Fk_IdTipoPermiso == GetConfiguracionId("TipoPermiso_IdPermisoDia"))
                {
                    var fechaInicialDeCiclo = permiso.FechaHoraSalida;
                    var listaRegistroDiasTrabajados = context.ResumenHorasTrabajadas.Where(z => z.Estado && !z.ConsideradoEnPlanilla__ && z.Fk_IdEmpleado == permiso.Fk_IdEmpleado && z.FechaRegistro >= fechaInicialDeCiclo);
                    var idTipoRegistroPermiso = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdPermiso");

                    for (var i = 1; i <=permiso.TiempoSolicitado; i++)
                    {
                        var registroDia = listaRegistroDiasTrabajados.FirstOrDefault(x => x.FechaRegistro == fechaInicialDeCiclo);
                        if (registroDia != null)
                        {
                            registroDia.JornadaConfirmada = true;
                            registroDia.Fk_IdTipoRegistroDiario = idTipoRegistroPermiso;
                        }
                        else
                        {
                            context.ResumenHorasTrabajadas.Add(new ResumenHorasTrabajadas
                            {
                                Fk_IdTurno = null,
                                Fk_IdEmpleado = permiso.Fk_IdEmpleado,
                                CreadoPor = User.Identity.Name,
                                ModificadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                FechaModificacion = DateTime.Now,
                                Observaciones = "Creado por Permiso Autorizado",
                                Estado = true,
                                FechaRegistro = fechaInicialDeCiclo,
                                FechaHoraEntrada = null,
                                FechaHoraSalida = null,
                                FechaHoraEntradaRedondeada = null,
                                FechaHoraSalidaRedondeada = null,
                                JornadaConfirmada = true,
                                Fk_IdTipoRegistroDiario = idTipoRegistroPermiso,

                            });
                        }
                        fechaInicialDeCiclo = fechaInicialDeCiclo.AddDays(1);

                    }


                }





                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result, "Autorizar Permiso", "Autorizado exitosamente");
            }
        }

        public ActionResult ImprimirSolicitudPermiso(int id)
        {
            var report = new PermisoReport();
            report.ConfigureDatasource(id);
                //reporte.FileName = "SolicitudPrestamo-" + model.NombreEmpleado;
                TempData["CrystalReportSource"] = report.GetReportStream(ExportFormatType.PortableDocFormat);
                return Json(true, JsonRequestBehavior.AllowGet);

        }


    }
}