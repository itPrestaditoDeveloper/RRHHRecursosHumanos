using BaseTemplate.Classes;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Turno;
using BaseTemplate.SrvMantenimientos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoTurnos")]
    public class TurnoController : BaseController
    {
        // GET: Turno
        public ActionResult IndexTurno()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return View();
            }
        }

        public ActionResult CargarListaTurno()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.Turno.Where(z=>z.EstadoTurno).Select(x => new ListarTurnoViewModel
                {
                    Descripcion = x.Descripcion,
                    Estado = x.EstadoTurno,
                    HoraEntrada = x.HoraEntrada,
                    HoraSalida = x.HoraSalida,
                    Id = x.Pk_IdTurno,

                }).ToList();

                return Json(lista, JsonRequestBehavior.AllowGet);
            }
 
        }

        public ActionResult VerDetalleTurno(int idTurno)
        {
            ViewBag.Id = idTurno;
            return PartialView();
        }


        [HttpGet]
        public ActionResult CrearTurno()
        {
            return View(new CrearTurnoViewModel());
        }

        [HttpGet]
        public JsonResult CargarListaDetalleTurno(int Id)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.DetalleTurno.Where(x => x.Estado && x.Fk_IdTurno == Id).Select(x=> new CrearDetalleTurnoViewModel {
                    Fk_IdTurno = x.Fk_IdTurno,
                    Pk_IdDetalleTurno = x.Pk_IdDetalleTurno,
                    Descripción = x.Descripción,
                    //MontoPermanente = x.MontoPermanente,
                    //MontoTemporal = x.MontoTemporal,
                    Porcentaje = x.Porcentaje,
                    InicioHoraExtra = x.InicioHoraExtra,
                    FinalHoraExtra = x.FinalHoraExtra,
                    
                    ListaDias = x.DetalleTurnoPorDia.Where(z=>z.Estado).Select(z=>z.Dia.Indice).ToList()
                }).ToList();
                return Json(lista, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult CrearTurno(CrearTurnoViewModel model)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var ListaDias = context.Dia.Where(x => x.Estado).ToList();
                var turno = context.Turno.Add(AutoMapper.Mapper.Map<Turno>(model));   

                model.ListaDetalle.ForEach(x => 
                {

                    var detalleTurno = AutoMapper.Mapper.Map<DetalleTurno>(x);
                    turno.DetalleTurno.Add(detalleTurno);

                    if (x.ListaDias != null)
                    {
                        x.ListaDias.ToList().ForEach(z =>
                        {
                            detalleTurno.DetalleTurnoPorDia.Add(new DetalleTurnoPorDia
                            {
                                Fk_IdDia = ListaDias.FirstOrDefault(a => a.Indice == z)?.Pk_IdDia??0,
                                CreadoPor = User.Identity.Name,
                                ModifcadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                FechaModifcacion = DateTime.Now,
                                Estado = true,
                            });

                        });
                    }
                    
                });
                return MensajeCrear(context.SaveChanges() > 0);// Json(context.SaveChanges()>0, JsonRequestBehavior.AllowGet);
            }       
        }


        [HttpGet]
        public ActionResult EditarTurno(int Id)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var turno = context.Turno.Find(Id);

                return View("CrearTurno", new CrearTurnoViewModel {
                    Descripcion = turno.Descripcion,
                    TotalHorasOrdinarias = turno.TotalHorasOrdinarias,
                    HoraEntrada = turno.HoraEntrada,
                    HoraSalida = turno.HoraSalida,
                    EsEditar = true,
                    Id = turno.Pk_IdTurno
                });
            }
        }

        [HttpPost]
        public ActionResult EditarTurno(CrearTurnoViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var ListaDias = context.Dia.Where(x => x.Estado).ToList();

                var turno = context.Turno.Find(model.Id);
                turno.Descripcion = model.Descripcion;
                turno.TotalHorasOrdinarias = model.TotalHorasOrdinarias;
                turno.HoraEntrada = model.HoraEntrada;
                turno.HoraSalida = model.HoraSalida;

                turno.DetalleTurno.ToList().ForEach(x => { x.Estado = false; });

                model.ListaDetalle.ForEach(x => {
                    var detalle = context.DetalleTurno.Find(x.Pk_IdDetalleTurno);
                    if(detalle != null && x.Pk_IdDetalleTurno>0)
                    {
                        detalle.Estado = true;
                        detalle.Descripción = x.Descripción;
                        detalle.MontoPermanente = x.MontoPermanente;
                        detalle.MontoTemporal = x.MontoTemporal;
                        detalle.Porcentaje = x.Porcentaje;
                        detalle.InicioHoraExtra = x.InicioHoraExtra;
                        detalle.FinalHoraExtra = x.FinalHoraExtra;
                        detalle.FechaModificacion = DateTime.Now;
                        detalle.ModificadoPor = User.Identity.Name;

                        detalle.DetalleTurnoPorDia.ToList().ForEach(z => { z.Estado = false; });
                        if (x.ListaDias != null)
                        {
                            x.ListaDias.ToList().ForEach(a => {
                                var detalleDia = detalle.DetalleTurnoPorDia.FirstOrDefault(q => q.Dia?.Indice == a);
                                if (detalleDia != null)
                                {
                                    detalleDia.Estado = true;
                                    detalleDia.ModifcadoPor = User.Identity.Name;
                                    detalleDia.FechaModifcacion = DateTime.Now;
                                }
                                else
                                {
                                    detalle.DetalleTurnoPorDia.Add(new DetalleTurnoPorDia
                                    {
                                        Fk_IdDia = ListaDias.FirstOrDefault(s => s.Indice == a)?.Pk_IdDia ?? 0,
                                        CreadoPor = User.Identity.Name,
                                        ModifcadoPor = User.Identity.Name,
                                        FechaCreacion = DateTime.Now,
                                        FechaModifcacion = DateTime.Now,
                                        Estado = true,
                                    });
                                }

                            });
                        }
               
                    }
                    else
                    {
                        var detalleTurno = AutoMapper.Mapper.Map<DetalleTurno>(x);
                        turno.DetalleTurno.Add(detalleTurno);

                        if (x.ListaDias != null)
                        {
                            x.ListaDias.ToList().ForEach(z =>
                            {
                                detalleTurno.DetalleTurnoPorDia.Add(new DetalleTurnoPorDia
                                {
                                    Fk_IdDia = ListaDias.FirstOrDefault(a => a.Indice == z)?.Pk_IdDia ?? 0,
                                    CreadoPor = User.Identity.Name,
                                    ModifcadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    FechaModifcacion = DateTime.Now,
                                    Estado = true,
                                });

                            });
                        }
                      
                    }
                });

                return MensajeEditar(context.SaveChanges() > 0);
            }
        }


        [HttpPost]
        public ActionResult DeshabilitarTurno(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Turno.Find(id);

                if(model.DetalleTurno.Any(x=>x.Estado && x.DetalleTurnoPorDia.Any(z=> z.Estado && z.ResumenPagoHorasExtra.Any(c=>c.Estado))))
                {
                    return MensajeRespuesta(false, "Deshabilitar no disponible", "El turno tiene registros activos, no es posible deshabilitarlo");
                }

                model.EstadoTurno = false;
                model.DetalleTurno.ToList().ForEach(x => { x.Estado = false;
                    x.DetalleTurnoPorDia.ToList().ForEach(z => { z.Estado = false; });
                });

                return MensajeDeshabilitado(context.SaveChanges() > 0);
            }
        }





    }
}