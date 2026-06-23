using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.ContratoPersona;
using BaseTemplate.Models.Persona;
using BaseTemplate.Prestaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    public class ContratoPersonaController : BaseController
    {
        // GET: ContratoPersona
        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public ActionResult RecontratarEmpleado(int idEmpleado)
        {
            ViewBag.SelectTipoContrato = GetListTipoContratoParaSelect();
            ViewBag.SelectPuesto = GetListPuestoParaSelect();
            ViewBag.SelectTurno = GetListTurnosParaSelect();
            ViewBag.SelectTipoPlanilla = GetListTipoPlanillaParaSelect();
            using (var context = new CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(idEmpleado);
                empleado.ModificadoPor = User.Identity.Name;
                empleado.FechaModificacion = DateTime.Now;
                empleado.EstadoContrato = true;

                var cargoLaboral = empleado.CargoLaboral;// HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona)?.CargoLaboral1;
                var sueldo = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);
                var contrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona);
                var turno = empleado.HistoricoTurnoPorPersona.FirstOrDefault(x => x.EstadoHistoricoTurnoPorPersona);

                var FechaContratoInicial = contrato?.FechaInicio ?? new DateTime();
                var idTipoContratoTemporal = ConfiguracionesManager.GetConfiguracionId("TipoContrato_IdTemporal");
                var model = new RecontratarPersonaViewModel {
                    IdEmpleado = empleado.Pk_IdPersonas,
                    Nombre = $"{empleado.CodigoEmpleado} | {empleado.Nombre} {empleado.Apellido}",
                    CargoLaboral = cargoLaboral?.DescripcionCargoLaboral??"",
                    IdCargoLaboral = cargoLaboral?.IdCargoLaboral??0,
                    FechaContratacionInicial = FechaContratoInicial,
                    FechaContratacionFinal = contrato?.FechaFinal,
                    Salario = sueldo?.Monto??0,
                    Turno = turno?.Turno?.Descripcion??"",
                    IdTurno = turno?.Fk_IdTurno??0,
                    TipoContrato = contrato?.TipoContrato?.Descripcion??"",
                    IdTipoContrato = contrato?.Fk_IdTipoContrato??0,
                    IdTipoContratoTemporal = idTipoContratoTemporal,
                    IdTipoPlanilla = sueldo?.Fk_IdTipoPlanilla??0,
                };
                return PartialView(model);
            }
        }


        [HttpPost]
        public JsonResult RecontratarEmpleado(RecontratarPersonaViewModel model)
        {         
            using (var context = new DB.CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(model.IdEmpleado);
                empleado.EstadoContrato = true;
                empleado.EstadoPersona = true;
                empleado.FechaContratacion = model.FechaContratacionInicial;
                empleado.HistoricoContratoPorPersona.ToList().ForEach(x => { x.EstadoHistoricoContratoPorPersona = false; });
                empleado.HistoricoContratoPorPersona.Add(new HistoricoContratoPorPersona
                {
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaModificacion = DateTime.Now,
                    FechaCreacion = DateTime.Now,
                    EstadoHistoricoContratoPorPersona = true,
                    FechaInicio = model.FechaContratacionInicial,
                    FechaFinal = model.IdTipoContratoTemporal!=model.IdTipoContrato ? null: model.FechaContratacionFinal,
                    Fk_IdTipoContrato = model.IdTipoContrato,
                    Observaciones = model.Observacion
                });

                empleado.Fk_IdPuesto = model.IdCargoLaboral;
                empleado.HistoricoPuestoPorPersona.ToList().ForEach(x => { x.EstadoHistorialPuestoPorPersona = false; });
                empleado.HistoricoPuestoPorPersona.Add(new HistoricoPuestoPorPersona
                {
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaModificacion = DateTime.Now,
                    FechaCreacion = DateTime.Now,
                    EstadoHistorialPuestoPorPersona = true,
                    FechaInicio = model.FechaContratacionInicial,
                    Fk_IdPuesto = model.IdCargoLaboral,
                });

                empleado.HistoricoTurnoPorPersona.ToList().ForEach(x => { x.EstadoHistoricoTurnoPorPersona = false; });
                empleado.HistoricoTurnoPorPersona.Add(new HistoricoTurnoPorPersona {
                    Fk_IdTurno = model.IdTurno,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaModificacion = DateTime.Now,
                    FechaCreacion = DateTime.Now,
                    EstadoHistoricoTurnoPorPersona = true
                });

                empleado.HistoricoSueldoPorPersona.ToList().ForEach(x => { x.EstadoHistoricoSueldoPorPesona = false; });

                empleado.HistoricoSueldoPorPersona.Add(new HistoricoSueldoPorPersona {
                    Monto = model.Salario,
                    FechaPlanilla = model.FechaContratacionInicial,
                    Fk_IdTipoPlanilla = model.IdTipoPlanilla,
                    MontoPorHora = (model.Salario / 30) / 8,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                    EstadoHistoricoSueldoPorPesona = true });

                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result,"Recontratar Empleado", result ? "Empleado Re-Contratado exitosamente" : "Error al Recontratar");
            }
        }






        [HttpGet]
        public ActionResult ValidarFinalizacionContrato(int IdPersona)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var persona = context.Personas.Find(IdPersona);
                //si es permanente validar que tenga sus prestaciones calculadas y autorizadas.
                var contrato = persona.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona);
                if (contrato.Fk_IdTipoContrato == GetConfiguracionId("TipoContrato_IdPermanente"))
                {
                    var result = persona.Prestaciones.Any(x =>(contrato.Pk_IdHistoricoContratoPorEmpleado == (x.Fk_IdHistoricoContratoPorPersona??0)) && (x.EstadoPrestacion ?? false));
                    return MensajeRespuesta(result, result ? "Finalizacion de Contrato Disponible" : "Finalizar contrato no disponible", result ? "" : "Debido a su contrato permanente primero debe calcular las prestaciones");
                }

                return MensajeRespuesta(true, "Finalizacion de Contrato Disponible" , "");


            }
        }


        [HttpGet]
        public ActionResult FinalizarContrato(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var persona = context.Personas.Find(IdPersona);
                var contrato = persona.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona);
                var prestacion = persona.Prestaciones.FirstOrDefault(x => x.EstadoPrestacion??false);
                var totalPrestamo = CalculoPrestamo.CalcularSaldoPendienteDePrestamo(IdPersona);
                return PartialView(new FinalizarContratoViewModel
                {
                    IdPersona = IdPersona,
                    IdContrato = contrato.Pk_IdHistoricoContratoPorEmpleado,
                    NombreEmpleado = $"{persona.CodigoEmpleado} | {persona.Nombre} {persona.Apellido}",
                    FechaRetiro = prestacion?.FechaRetiro??DateTime.Now,
                    DiasPreaviso =prestacion==null?0: (prestacion.FechaRetiro?.Date- prestacion?.FechaAnuncio).Value.Days,
                    IdTipoRetiro = prestacion?.IdTipoMotivoRetiro??null,
                    DescripcionTipoRetiro = prestacion?.TipoMotivoRetiro?.Descripcion ?? "",
                    TienePrestamoPendiente = totalPrestamo > 0,
                    TotalPrestamoPendiente = totalPrestamo,
                    EsContratoPermanente = contrato.Fk_IdTipoContrato == GetConfiguracionId("TipoContrato_IdPermanente"),
                });
            }

        }



        [HttpPost]
        public JsonResult FinalizarContrato(FinalizarContratoViewModel model)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                context.RetirosPorEmpleado.Add(new RetirosPorEmpleado
                {
                    Fk_IdEmpleado = model.IdPersona,
                    Fk_IdHistoricoContratoPorPersona = model.IdContrato,
                    Fk_IdTipoMotivoRetiro = model.IdTipoRetiro,
                    DiasPreaviso = model.DiasPreaviso,
                    Motivo = model.Motivo,
                    FechaFinalContrato = model.FechaRetiro.Date,
                    Estado = true,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                });

                var persona = context.Personas.Find(model.IdPersona);
                persona.EstadoContrato = false;
                persona.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).FechaFinal = model.FechaRetiro.Date;
                var resultado = context.SaveChanges() > 0;
                return MensajeRespuesta(resultado, "Finalizacion de Contrato", resultado ? "Guardado Exitosamente" : "Error al Guardar");
            }
        }






    }
}