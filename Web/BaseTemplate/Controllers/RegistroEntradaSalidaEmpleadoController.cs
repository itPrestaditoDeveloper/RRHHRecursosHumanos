using BaseTemplate.Classes;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.RegistroEntradaSalidaEmpleado;
using BaseTemplate.Models.Turno;
using BaseTemplate.Models.UsuarioBiometrico;
//using HCF.Application.ResumenHorasTrabajadas.Commands;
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
    [Authorize(Roles = "rrhh_AccesoRegistrosHorasTrabajadas")]
    public class RegistroEntradaSalidaEmpleadoController : BaseController
    {
        //private readonly IActualizarResumenHorasTrabajadas _actualizarResumenHorasTrabajadas;

        public RegistroEntradaSalidaEmpleadoController()
        {
            
        }

        //public RegistroEntradaSalidaEmpleadoController(IActualizarResumenHorasTrabajadas actualizarResumenHorasTrabajadas)
        //{
        //    _actualizarResumenHorasTrabajadas = actualizarResumenHorasTrabajadas;
        //}

        public ActionResult VerListaResumenHorasTrabajadas()
        {
            ViewBag.IdAusencia = GetConfiguracionId("TipoRegistroDiario_IdAusencia");
            return View();
        }

        public JsonResult CargarResumenHorasTrabajadas()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var FechaInicial = DateTime.Now.AddDays(-30);
                var listaPersonas = Json(context.ResumenHorasTrabajadas.Where(x=>x.Personas.ContratoEspecial==UserConfigurationManager.ConAccesoContratoEspecial && x.FechaRegistro>FechaInicial).Select(x => new ListaResumenHorasTrabajadasViewModel
                {
                    Id = x.Pk_IdResumenHorasTrabajadas,
                    CodEmpleado = x.Personas.CodigoEmpleado ?? 0,
                    IdEmpleado = x.Fk_IdEmpleado,
                    Empleado = x.Personas.Nombre + " " + x.Personas.Apellido,
                    FechaRegistro = x.FechaRegistro,
                    FechaHoraIngreso = x.FechaHoraEntrada,
                    FechaHoraSalida = x.FechaHoraSalida,
                    FechaHoraIngresoRedondeada = x.FechaHoraEntradaRedondeada,
                    FechaHoraSalidaRedondeada = x.FechaHoraSalidaRedondeada,
                    Estado = x.Estado,
                    Confirmado = x.JornadaConfirmada,
                    Observacion = x.Observaciones,
                    Fk_IdTipoRegistroDiario = x.Fk_IdTipoRegistroDiario,
                    NombreTipoRegistroDiario = x.TipoRegistroDiario.Descripcion,
                    IdTurno = x.Fk_IdTurno??0,
                    NombreTurno = x.Turno != null ? x.Turno.Descripcion : "",
                    NombreTipoPlanilla = x.Personas.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion
                    
                }).ToList(), JsonRequestBehavior.AllowGet);
                listaPersonas.MaxJsonLength = Int32.MaxValue;
                return listaPersonas;

            }
        }

        //public JsonResult ActualizarResumenHorasTrabajadas()
        //{
           
        //    //return Json(CalculoRegistroHorasTrabajadas.ActualizarResumenHorasTrabajadas(), JsonRequestBehavior.AllowGet);
        //    return Json(_actualizarResumenHorasTrabajadas.Ejecutar(User.Identity.Name), JsonRequestBehavior.AllowGet);

        //}

        public ActionResult DeshabilitarRegistroHorasTrabajadas(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.ResumenHorasTrabajadas.Find(id);

                if (model.ResumenPagoHorasExtra.Any(x => x.Estado))
                {
                    model.ResumenPagoHorasExtra.ToList().ForEach(X => { X.Estado = false; X.Observaciones = "La jornada fue deshabilitada"; });
                    //return MensajeRespuesta(false, "Deshabilitar no disponible", "El resumen de horas trabajadas tiene registros activos, no es posible deshabilitarlo");
                }

                model.Estado = false;
                model.JornadaConfirmada = false;

                return MensajeDeshabilitado(context.SaveChanges() > 0);
            }
        }

        public ActionResult ConfirmarRegistroHorasTrabajadas(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.ResumenHorasTrabajadas.Find(id);

                if (model.FechaHoraSalida == null || model.FechaHoraSalidaRedondeada == null)
                {
                    return MensajeRespuesta(false, "Confirmar no disponible", "La Fecha y Hora de salida no esta registrado");
                }
                model.JornadaConfirmada = true;
                model.Observaciones = "Registro Confirmado";
                return MensajeRespuesta(context.SaveChanges() > 0, "Registro Confirmado", "");
            }
        }

        public ActionResult CrearResumenHorasTrabajadas()
        {
            ViewBag.ListaTurno = GetListTurnosParaSelect();
            return PartialView(new CrearResumenHorasTrabajadasViewModel());
        }

        public ActionResult EditarResumentHorasTrabajadas(int Id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                ViewBag.ListaTurno = GetListTurnosParaSelect();
                var model = context.ResumenHorasTrabajadas.Find(Id);

                return PartialView("CrearResumenHorasTrabajadas", new CrearResumenHorasTrabajadasViewModel
                {
                    Fk_IdEmpleado = model.Fk_IdEmpleado,
                    Fk_IdTurno = model.Fk_IdTurno ?? 0,
                    Pk_IdResumenHorasTrabajadas = model.Pk_IdResumenHorasTrabajadas,
                    FechaHoraIngreso =model.FechaHoraEntrada?? model.FechaRegistro,
                    FechaHoraSalida = model.FechaHoraSalida ?? model.FechaHoraEntrada ?? new DateTime(),
                    FechaHoraIngresoRedondeada = model.FechaHoraEntradaRedondeada ?? model.FechaRegistro,
                    FechaHoraSalidaRedondeada = model.FechaHoraSalidaRedondeada ?? model.FechaRegistro,
                    HoraSalida = (model.FechaHoraSalida ??  new DateTime()).TimeOfDay,
                    HoraEntrada = (model.FechaHoraEntrada ?? new DateTime()).TimeOfDay,
                    Observaciones = model.Observaciones,
                    ConHorasExtrasCalculadas = model.ResumenPagoHorasExtra.Any(x=>x.Estado)
                });
            }
        }

        public ActionResult GuardarResumenHorasTrabajadas(CrearResumenHorasTrabajadasViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var TipoRegistroDiario_IdAsistencia = GetConfiguracionId("TipoRegistroDiario_IdAsistencia");
                var modelDB = context.ResumenHorasTrabajadas.Find(model.Pk_IdResumenHorasTrabajadas);
                if(modelDB.ConsideradoEnPlanilla__) return MensajeRespuesta(false, "Error al editar", "El registro ya fue considerado en una planilla, no es permitido editarlo.");

                modelDB.Estado = false;
                modelDB.ModificadoPor = User.Identity.Name;
                modelDB.FechaModificacion = DateTime.Now;
                modelDB.Observaciones = "Editado por usuario: " + User.Identity.Name;
               

                modelDB.ResumenPagoHorasExtra.Where(x => x.Estado).ToList().ForEach(x => { x.Estado = false; });



                model.FechaHoraIngreso = model.FechaHoraIngreso.Add(model.HoraEntrada);
                model.FechaHoraSalida = model.FechaHoraSalida.Add(model.HoraSalida);
                if (model.FechaHoraSalida < model.FechaHoraIngreso) return MensajeRespuesta(false,"Error al editar",  "La fecha/hora de salida es menor a la hora de entrada");

                var registroEntrada = context.RegistroBiometricoPorPersonas.Add(new RegistroBiometricoPorPersonas
                {
                    Fk_IdPersona = modelDB.Fk_IdEmpleado,
                    FechaHoraRegistro = model.FechaHoraIngreso,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    EstadoRegistroBiometricoPorPersonas = true,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                    TipoRegistro = 0,
                    MachineNumber = 1
                });

                var registroSalida = context.RegistroBiometricoPorPersonas.Add(new RegistroBiometricoPorPersonas
                {
                    Fk_IdPersona = modelDB.Fk_IdEmpleado,
                    FechaHoraRegistro = model.FechaHoraSalida,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    EstadoRegistroBiometricoPorPersonas = true,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                    TipoRegistro = 1,
                    MachineNumber = 1
                });

                var nuevoModel = context.ResumenHorasTrabajadas.Add(new ResumenHorasTrabajadas {
                    Fk_IdTurno = model.Fk_IdTurno,
                    Fk_IdEmpleado = modelDB.Fk_IdEmpleado,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                    Observaciones= "Creado por usuario",
                    Estado = true,
                    FechaRegistro = modelDB.FechaRegistro,
                    FechaHoraEntrada = model.FechaHoraIngreso,
                    FechaHoraSalida = model.FechaHoraSalida,
                    FechaHoraEntradaRedondeada = RedondeoHorasExtras(model.FechaHoraIngreso),
                    FechaHoraSalidaRedondeada = RedondeoHorasExtras(model.FechaHoraSalida),
                    JornadaConfirmada = true,
                    Fk_IdTipoRegistroDiario = TipoRegistroDiario_IdAsistencia
                    //Fk_IdRegistroBiometricoEntrada = registroEntrada.Pk_IdRegistroBiometricoPorPersonas,
                    //Fk_IdRegistroBiometricoSalida = registroSalida.Pk_IdRegistroBiometricoPorPersonas,
                });
               
                //nuevoModel.Fk_IdTipoRegistroDiario = _actualizarResumenHorasTrabajadas.ObtenerTipoRegistroDiario(modelDB.Fk_IdEmpleado, nuevoModel.FechaHoraEntrada?.Date??new DateTime(), TipoRegistroDiario_IdAsistencia);
                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result, result ? "Editado exitosamente" : "Error al editar", result ? "Registro editado" : "No se ha podido editar");
            }
        }

        [HttpGet]
        public ActionResult EditarTipoRegistroDiario(int Id)
        {     
            using (var context = new CoreRecursosHumanosEntities())
            {
                ViewBag.ListaTipoRegistro = GetListTipoRegistroParaSelectEnVentanaDeResumenHorasTrabajadas();
                var model = context.ResumenHorasTrabajadas.Find(Id);
                return PartialView(new CrearResumenHorasTrabajadasViewModel
                {
                    Fk_IdEmpleado = model.Fk_IdEmpleado,
                    Pk_IdResumenHorasTrabajadas = model.Pk_IdResumenHorasTrabajadas,
                    Fk_IdTipoRegistroDiario= model.Fk_IdTipoRegistroDiario
                       
                });
            }
        }

        [HttpPost]
        public ActionResult EditarTipoRegistroDiario(CrearResumenHorasTrabajadasViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
               
                var registro = context.ResumenHorasTrabajadas.Find(model.Pk_IdResumenHorasTrabajadas);
                registro.Fk_IdTipoRegistroDiario = model.Fk_IdTipoRegistroDiario;
                registro.JornadaConfirmada = true;
                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result, result ? "Registro Modificado Exitosamente" : "Error al modificar", "");

            }
        }


        public ActionResult BuscarRegistrosPorEmpleado()
        {
            ViewBag.ListaEmpleados = GetListEmpleadoParaSelect();
            ViewBag.IdAusencia = GetConfiguracionId("TipoRegistroDiario_IdAusencia");
            ViewBag.ListarTipoRegistroDiario = GetListTipoRegistroParaSelect();
            return View();
        }

        public JsonResult CargarRegistroEmpleadosPorIdEmpleado(int idEmpleado, DateTime fechaInicio, DateTime fechaFinal)
        {

            using(var context = new CoreRecursosHumanosEntities())
            {
                var listaPersonas = Json(context.ResumenHorasTrabajadas.Where(x =>x.Estado && x.Fk_IdEmpleado==idEmpleado && fechaInicio <= x.FechaRegistro && x.FechaRegistro <= fechaFinal).Select(x => new ListaResumenHorasTrabajadasViewModel
                {
                    Id = x.Pk_IdResumenHorasTrabajadas,
                    CodEmpleado = x.Personas.CodigoEmpleado ?? 0,
                    IdEmpleado = x.Fk_IdEmpleado,
                    Empleado = x.Personas.Nombre + " " + x.Personas.Apellido,
                    FechaRegistro = x.FechaRegistro,
                    FechaHoraIngreso = x.FechaHoraEntrada,
                    FechaHoraSalida = x.FechaHoraSalida,
                    FechaHoraIngresoRedondeada = x.FechaHoraEntradaRedondeada,
                    FechaHoraSalidaRedondeada = x.FechaHoraSalidaRedondeada,
                    Estado = x.Estado,
                    Confirmado = x.JornadaConfirmada,
                    Observacion = x.Observaciones,
                    Fk_IdTipoRegistroDiario = x.Fk_IdTipoRegistroDiario,
                    NombreTipoRegistroDiario = x.TipoRegistroDiario.Descripcion,
                    IdTurno = x.Fk_IdTurno ?? 0,
                    NombreTurno = x.Turno != null ? x.Turno.Descripcion : "",
                    NombreTipoPlanilla = x.Personas.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion,
                    ConsideradoEnPlanilla = x.ConsideradoEnPlanilla__,
                    

                }).ToList(), JsonRequestBehavior.AllowGet);
                listaPersonas.MaxJsonLength = Int32.MaxValue;
                return listaPersonas;
            }
        }



        #region Carga Masiva
        public ActionResult CargaHorasTrabajadas()
        {
            return View();
        }

        public ResumenHorasTrabajadasViewModel GetResumenHorasTrabajadasRowCargaMasiva(DataRow row)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var codEmpleado = row.GetDataRowValue<int>("IdEmpleado") ?? -1;
                    var empleado = context.Personas.FirstOrDefault(x=> x.CodigoEmpleado== codEmpleado && x.EstadoContrato && x.EstadoPersona);
                    var resp = new ResumenHorasTrabajadasViewModel();

                    var FechaEntrada = row.GetDataRowValue<DateTime>("FechaEntrada")??new DateTime() ;
                    var FechaSalida = row.GetDataRowValue<DateTime>("FechaSalida")??new DateTime() ;
                    var horaEntrada = row.GetDataRowValue<DateTime>("HoraEntrada");
                    var horaSalida = row.GetDataRowValue<DateTime>("HoraSalida");

                    resp.EsValido = FechaEntrada != new DateTime() & FechaSalida != new DateTime() && empleado != null && horaEntrada != null && horaSalida != null;
                    resp.Observacion = !resp.EsValido ? "Error en campo, revisar fila." : "";
                    resp.IdEmpleado = empleado != null ? empleado.Pk_IdPersonas : 0;
                    resp.CodEmpleado = codEmpleado;
                    resp.Empleado = empleado != null ? empleado.Nombre + " " + empleado.Apellido : "Empleado No Existente: (" + row.GetTextFromRow("NombreEmpleado") + ")";
                    resp.FechaHoraIngreso =new DateTime(FechaEntrada.Year, FechaEntrada.Month, FechaEntrada.Day, horaEntrada?.Hour??0, horaEntrada?.Minute??0, 0);
                    resp.FechaHoraSalida = new DateTime(FechaSalida.Year, FechaSalida.Month, FechaSalida.Day, horaSalida?.Hour??0, horaSalida?.Minute??0, 0);
                    //resp.FechaHoraIngresoRedondeada = RedondeoHorasExtras(resp.FechaHoraIngreso);// resp.FechaHoraIngreso.Minute <= ValorRedondeoHoras ? resp.FechaHoraIngreso.AddMinutes(-(resp.FechaHoraIngreso.Minute)) : resp.FechaHoraIngreso.AddMinutes((60) - resp.FechaHoraIngreso.Minute);
                    //resp.FechaHoraSalidaRedondeada = RedondeoHorasExtras(resp.FechaHoraSalida); //resp.FechaHoraSalida.Minute <= ValorRedondeoHoras ? resp.FechaHoraSalida.AddMinutes(-(resp.FechaHoraSalida.Minute)) : resp.FechaHoraSalida.AddMinutes((60) - resp.FechaHoraSalida.Minute);

                    return resp;
                }
            }
            catch (Exception ex)
            {
                return new ResumenHorasTrabajadasViewModel();
            }
        }

        [HttpPost]
        public JsonResult CrearCargaMasivoHorasTrabajadas(HttpPostedFileBase File)
        {
            if (File == null) return Json(new List<ResumenHorasTrabajadasViewModel>(), JsonRequestBehavior.AllowGet);
            var direccionDelArchivoTemporal = Server.MapPath(ConfigurationManager.AppSettings["DirectoryPathTemporary"] + File.FileName);
            File.SaveAs(direccionDelArchivoTemporal);
            using (var connectionOleDb = new OleDbConnection(string.Format(ConfigurationManager.ConnectionStrings["ExcelConnectionString"].ConnectionString, direccionDelArchivoTemporal, "Yes")))
            {
                connectionOleDb.Open();
                var dataTableInformacionCargada = new DataTable();
                var nombreTablaALeer = connectionOleDb.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null)?.Rows[0]["TABLE_NAME"].ToString() ?? "";
                new OleDbDataAdapter(new OleDbCommand($"select * from [{nombreTablaALeer}]", connectionOleDb)).Fill(dataTableInformacionCargada);
                connectionOleDb.Close();
                System.IO.File.Delete(direccionDelArchivoTemporal);
                var listData = Json(dataTableInformacionCargada.Rows.Cast<DataRow>().ToList().Select(GetResumenHorasTrabajadasRowCargaMasiva).ToList(), JsonRequestBehavior.AllowGet);
                listData.MaxJsonLength = Int32.MaxValue;
                return listData;
            }
        }

        [HttpPost]
        public ActionResult GuardarCargaMasivaHorasTrabajadas(List<ResumenHorasTrabajadasViewModel> ListaHorasTrabajadas)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var idPlanillaSemanal = GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal");
                var TipoRegistroDiario_IdAsistencia = GetConfiguracionId("TipoRegistroDiario_IdAsistencia");
                var ListaNoValidos = new List<ResumenHorasTrabajadasViewModel>();
                var listaFeriados =ObtenerFechasLaborables.GetListFeriados();
                foreach (var detalle in ListaHorasTrabajadas)
                {
                    if (!detalle.EsValido)
                    {
                        ListaNoValidos.Add(detalle);
                        continue;
                    }

                    var persona = context.Personas.Find(detalle.IdEmpleado);
                    var IdTipoPlanillaEmpleado = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla;
                   

                    var registroExistente = context.ResumenHorasTrabajadas.FirstOrDefault(x => x.Fk_IdEmpleado == detalle.IdEmpleado && x.FechaRegistro == detalle.FechaHoraIngreso.Date && x.Estado);
                    if (registroExistente != null)
                    {
                        registroExistente.Observaciones = "Editado con Excel";
                        registroExistente.FechaHoraEntrada = detalle.FechaHoraIngreso;
                        registroExistente.FechaHoraSalida = detalle.FechaHoraSalida;
                        registroExistente.FechaHoraEntradaRedondeada = RedondeoHorasExtras(detalle.FechaHoraIngreso);
                        registroExistente.FechaHoraSalidaRedondeada = RedondeoHorasExtras(detalle.FechaHoraSalida);
                        registroExistente.Fk_IdTurno = context.HoraEntradaPorTurno.FirstOrDefault(x => x.Estado && x.Fk_IdTipoPlanilla == IdTipoPlanillaEmpleado && x.HoraEntrada.Hours == detalle.FechaHoraIngreso.Hour).Fk_IdTurno;
                        registroExistente.JornadaConfirmada = true;
                        registroExistente.FuePagado = false;
                        registroExistente.ModificadoPor = User.Identity.Name;
                        registroExistente.FechaModificacion = DateTime.Now;
                        registroExistente.Fk_IdTipoRegistroDiario = TipoRegistroDiario_IdAsistencia;// _actualizarResumenHorasTrabajadas.ObtenerTipoRegistroDiario(persona.Pk_IdPersonas, detalle.FechaHoraIngreso.Date, TipoRegistroDiario_IdAsistencia);

                        //if (!registroExistente.JornadaConfirmada)
                        //{
                        //    registroExistente.Observaciones = "Editado con Excel";
                        //    registroExistente.FechaHoraEntrada = detalle.FechaHoraIngreso;
                        //    registroExistente.FechaHoraSalida = detalle.FechaHoraSalida;
                        //    registroExistente.FechaHoraEntradaRedondeada = RedondeoHorasExtras(detalle.FechaHoraIngreso);
                        //    registroExistente.FechaHoraSalidaRedondeada = RedondeoHorasExtras(detalle.FechaHoraSalida);
                        //    registroExistente.Fk_IdTurno = context.HoraEntradaPorTurno.FirstOrDefault(x => x.Estado && x.Fk_IdTipoPlanilla == IdTipoPlanillaEmpleado && x.HoraEntrada.Hours == detalle.FechaHoraIngresoRedondeada.Hour).Fk_IdTurno;
                        //    registroExistente.JornadaConfirmada = true;
                        //    registroExistente.FuePagado = false;
                        //    registroExistente.ModificadoPor = User.Identity.Name;
                        //    registroExistente.FechaModificacion = DateTime.Now;
                        //    registroExistente.Fk_IdTipoRegistroDiario = _actualizarResumenHorasTrabajadas.ObtenerTipoRegistroDiario(persona.Pk_IdPersonas, detalle.FechaHoraIngreso.Date, TipoRegistroDiario_IdAsistencia);
                        //}
                        //else
                        //{
                        //    detalle.Observacion = "Registro Confirmado, no puede editarse";
                        //    detalle.EsValido = false;
                        //    ListaNoValidos.Add(detalle);
                        //}
                    }
                    else
                    {
                        var ResumenHorasTrabajadas = new ResumenHorasTrabajadas
                        {
                            Fk_IdEmpleado = detalle.IdEmpleado,
                            FechaHoraEntrada = detalle.FechaHoraIngreso,
                            FechaHoraSalida = detalle.FechaHoraSalida,
                            FechaHoraEntradaRedondeada = RedondeoHorasExtras(detalle.FechaHoraIngreso),
                            FechaHoraSalidaRedondeada = RedondeoHorasExtras(detalle.FechaHoraSalida),
                            CreadoPor = User.Identity.Name,
                            ModificadoPor = User.Identity.Name,
                            FechaCreacion = DateTime.Now,
                            FechaModificacion = DateTime.Now,
                            Estado = true,
                            Fk_IdTurno = context.HoraEntradaPorTurno.FirstOrDefault(x => x.Estado && x.Fk_IdTipoPlanilla == IdTipoPlanillaEmpleado && x.HoraEntrada.Hours == detalle.FechaHoraIngreso.Hour).Fk_IdTurno,
                            Observaciones = "Creado con excel",
                            JornadaConfirmada = true,
                            FechaRegistro = detalle.FechaHoraIngreso.Date,
                            Fk_IdTipoRegistroDiario = TipoRegistroDiario_IdAsistencia// _actualizarResumenHorasTrabajadas.ObtenerTipoRegistroDiario(detalle.IdEmpleado, detalle.FechaHoraIngreso.Date, TipoRegistroDiario_IdAsistencia)
                        };
                        context.ResumenHorasTrabajadas.Add(ResumenHorasTrabajadas);
                    }

                }
                var result = context.SaveChanges();
                return Json(new { Lista = ListaNoValidos, Respuesta = Respuesta(result > 0, "Guardar Carga Masiva", result > 0 ? "Se guardaron " + result + " registros." : "Error al guardar") }, JsonRequestBehavior.AllowGet);
            }

        }


        #endregion

        [HttpGet]
        public JsonResult GetInformacionNuevoRegistro(int idPersona, int idTipoRegistroDiario, DateTime fechaInicio, DateTime fechaFinal)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var persona = context.Personas.FirstOrDefault(i => i.Pk_IdPersonas == idPersona);
                var turno = persona.HistoricoTurnoPorPersona.FirstOrDefault(x => x.EstadoHistoricoTurnoPorPersona).Turno;
                var tipoRegistro = context.TipoRegistroDiario.FirstOrDefault(x => x.Pk_IdTipoRegistroDiario == idTipoRegistroDiario);

                var TotalDias = (fechaFinal.Date - fechaInicio.Date).Days > 0 ? (fechaFinal.Date - fechaInicio.Date).Days + 1 : 0;
                var listaFechas = Enumerable.Range(0, TotalDias).Select(x => fechaInicio.AddDays(x)).ToList();

                if (!listaFechas.Any())
                {
                    listaFechas.Add(fechaInicio);
                }
                var registros = new List<ListaResumenHorasTrabajadasViewModel>();

                foreach(var fecha in listaFechas)
                {
                    if(!context.ResumenHorasTrabajadas.Any(x => x.Estado && x.Fk_IdEmpleado == persona.Pk_IdPersonas && x.FechaRegistro == fecha))
                    {
                        var model = new ListaResumenHorasTrabajadasViewModel
                        {
                            CodEmpleado = persona.CodigoEmpleado ?? 0,
                            IdEmpleado = persona.Pk_IdPersonas,
                            Empleado = persona.Nombre + " " + persona.Apellido,
                            FechaRegistro = fecha,
                            FechaHoraIngreso = fecha.AddHours(8),
                            FechaHoraIngresoRedondeada = fecha.AddHours(8),
                            FechaHoraSalidaRedondeada = fecha.AddHours(17),
                            FechaHoraSalida = fecha.AddHours(17),
                            Estado = true,
                            Confirmado = false,
                            Observacion = "",
                            Fk_IdTipoRegistroDiario = tipoRegistro.Pk_IdTipoRegistroDiario,
                            NombreTipoRegistroDiario = tipoRegistro.Descripcion,
                            IdTurno = persona.HistoricoTurnoPorPersona.FirstOrDefault(x => x.EstadoHistoricoTurnoPorPersona).Fk_IdTurno,
                            NombreTurno = turno.Descripcion,
                            NombreTipoPlanilla = "",
                            ConsideradoEnPlanilla = false,
                            Id = 0
                        };

                        registros.Add(model);
                    }
                    
                }

                return Json(registros, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GuardarRegistroDiario(List<ListaResumenHorasTrabajadasViewModel> model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                try {
                    foreach (var registro in model)
                    {
                        if(!context.ResumenHorasTrabajadas.Any(x=>x.Estado && x.Fk_IdEmpleado == registro.IdEmpleado && x.FechaRegistro == registro.FechaRegistro))
                        {
                            var modelDb = new ResumenHorasTrabajadas
                            {
                                Fk_IdEmpleado = registro.IdEmpleado,
                                FechaHoraEntrada = registro.FechaHoraIngreso,
                                FechaHoraSalida = registro.FechaHoraSalida,
                                FechaHoraEntradaRedondeada = registro.FechaHoraIngresoRedondeada,
                                FechaHoraSalidaRedondeada = registro.FechaHoraSalidaRedondeada,
                                Estado = true,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                Fk_IdTurno = registro.IdTurno,
                                JornadaConfirmada = false,
                                Observaciones = "",
                                FuePagado = false,
                                ConsideradoEnPlanilla__ = false,
                                FechaRegistro = registro.FechaRegistro,
                                Fk_IdTipoRegistroDiario = registro.Fk_IdTipoRegistroDiario
                            };
                            context.ResumenHorasTrabajadas.Add(modelDb);
                        }
                    }
                    if (context.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Mensaje = "Registros guardados exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Mensaje = "Error de red" }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch(Exception ex)
                {
                    return Json(new { Estado = false, Mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
                }
                
                
            }
                
        }

    }
}