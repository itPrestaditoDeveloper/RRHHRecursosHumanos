using BaseTemplate.DB;
using BaseTemplate.Models.Contabilidad;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Models.Planilla.ImprimirPlanilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    public class ContabilidadController : BaseController
    {
        // GET: Contabilidad
        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public ActionResult ViewGenerarPartidaPorPlanilla(int Id)
        {
           
            using (var context = new CoreRecursosHumanosEntities())
            {
                var planilla = context.Planilla.Find(Id);

                var idPlanillaQuincenal = GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
               

               var  modelPlanilla = new ImprimirPlanillaViewModel
                {
                    Pk_IdPlanilla = planilla.Pk_IdPlanilla,
                    FechaInicial = planilla.FechaInicial,
                    FechaFinal = planilla.FechaFinal,
                    // CantidadEmpleados = planilla.CantidadEmpleados,
                    Codigo = planilla.Codigo,
                    Descripcion = "Planilla " + planilla.TipoPlanilla.Descripcion + " No." + planilla.Codigo,
                    Encabezado = "PRESTADITO S.A. de C.V.",
                    EsPlanillaQuincenal = planilla.Fk_IdTipoPlanilla == idPlanillaQuincenal,
                    Fk_IdTipoPlanilla = planilla.Fk_IdTipoPlanilla,
                    NombreTipoPlanilla = planilla.TipoPlanilla.Descripcion,
                    Observacion = "Observacion: Cargada Fiscalmente en " + planilla.FechaInicial.ToString("MMMM") + " de " + planilla.FechaInicial.Year,
                    
                };

                modelPlanilla.ListaDetallePlanilla = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).Select(AutoMapper.Mapper.Map<CrearDetallePlanillaViewModel>).ToList();
                modelPlanilla.CantidadEmpleados = modelPlanilla.ListaDetallePlanilla.Count();
                modelPlanilla.TotalAPagar = modelPlanilla.ListaDetallePlanilla.Sum(x => x.TotalAPagar);
                modelPlanilla.DetalleInfoEncabezado = planilla.Descripcion+", Correlativo: " + planilla.CorrelativoPlanilla+
                    "        , Fecha: " + planilla.FechaInicial.ToString("dd/MM/yyyy") + " - " + planilla.FechaFinal.ToString("dd/MM/yyyy") +
                    "        , No. Empleados: " + modelPlanilla.CantidadEmpleados +
                    "        , Total a Pagar Lps. :  " + modelPlanilla.TotalAPagar;

                ////Plantillas para ingresos y deducciones
                //modelPlanilla.ListaDetalleIngresosEncabezado = context.Ingresos.Where(x => x.EstadoIngreso && x.AfectaPlanilla).Select(x => new ListaIngresoDeduccionesPorPersonaViewModel { Descripcion = x.Descripcion, IdIngresoDeduccion = x.Pk_IdIngresos }).ToList();


                var model = new CrearPartidaViewModel
                {
                    IdPlanilla = modelPlanilla.Pk_IdPlanilla,
                    fdFechaPartida = planilla.FechaFinal,
                    fnValorPartida = modelPlanilla.TotalAPagar,
                    fcTipoPartida = "PLA",
                    fcOrigen = "RH",
                    fcCreador = User.Identity.Name,
                    fiIDUsuarioCreador = 1,
                    fiIDEmpresa = 1,
                    fcEstadoPartida = "A",
                    fiMoneda = 1,
                    fcReferencia = "Planilla "+planilla.CorrelativoPlanilla,
                    fcSinopsis = modelPlanilla.DetalleInfoEncabezado,
                    ListaDetalle = new List<CrearDetallePartidaViewModel>(),
                   
                };

                var countRow = 1;

                if(planilla.ClasePlanilla != "Comision")
                {
                    foreach (var item in modelPlanilla.ListaDetallePlanilla)
                    {

                        //sueldos y salarios
                        var modelDebe = new CrearDetallePartidaViewModel
                        {
                            fiIDFila = countRow,
                            fcCuentaContable = item.CuentaContableSueldoEmpleado ?? item.CuentaContableComision,
                            DescripcionCuenta = item.CuentaContableSueldoEmpleado == "2120-01-03" ? "Decimo Cuarto Mes" : (item.CuentaContableSueldoEmpleado == "2120-01-02" ? "Decimo Tercer Mes" : "Sueldos y Salarios"),
                            fcReferenciaDetalle = "Empleado: " + item.NombrePersona,
                            fcDebitooCredito = "D",
                            fnDebito = item.Sueldo,
                            fcCentrodeCosto = item.CentroCosto,
                            fcDocumento = "Planilla " + planilla.CorrelativoPlanilla,
                            fcAuxiliar = "RH",
                            fcAuxiliarCodigo = item.Identidad,
                            TieneAuxiliar = true,
                            fnTasadeCambio = 1,
                            fcFondo = "0001",
                            fcPrograma = "0001",
                            fcOrigen = "RH",
                            IdMoneda = 1,
                        };

                        model.ListaDetalle.Add(modelDebe);
                        countRow++;
                    }


                   

                }
          

                

                var listaIngresos = context.IngresosPorDetallePlanilla.Where(z => z.Estado && z.DetallePlanilla.EstadoDetallePlanilla &&  z.DetallePlanilla.Fk_IdPlanilla == planilla.Pk_IdPlanilla).ToList();

                var listaIngresosAgrupadaPorCuentaContable = listaIngresos.GroupBy(z => (z.CuentaContable, z.DetallePlanilla.Personas.HistoricoEmpresaPorPersonas.First(x => x.EstadoHistoricoEmpresaPorPersonas).CompaniaRRHH.CodCentroCosto)).ToList();

                foreach (var item in listaIngresosAgrupadaPorCuentaContable)
                {
                    //sueldos y salarios
                    var modelHaber = new CrearDetallePartidaViewModel
                    {
                        fiIDFila = countRow,
                        fcCuentaContable = item.Key.CuentaContable,
                        DescripcionCuenta = item.First().Ingresos.Descripcion,
                        fcReferenciaDetalle = "Ingreso: " + item.First().Ingresos.Descripcion,
                        fcDebitooCredito = "D",
                        fnDebito = item.Sum(z => z.Monto),
                        fcCentrodeCosto = item.Key.CodCentroCosto,
                        fcDocumento = "Planilla " + planilla.CorrelativoPlanilla,
                        fcAuxiliar = "RH",
                        fcAuxiliarCodigo = "",
                        TieneAuxiliar = true,
                        fnTasadeCambio = 1,
                        fcFondo = "0001",
                        fcPrograma = "0001",
                        fcOrigen = "RH",
                        IdMoneda = 1,
                    };

                    model.ListaDetalle.Add(modelHaber);
                    countRow++;
                }

                var listaDeducciones = context.DeduccionesPorDetallePlanilla.Where(z => z.Estado && z.DetallePlanilla.EstadoDetallePlanilla  && z.DetallePlanilla.Fk_IdPlanilla == planilla.Pk_IdPlanilla).ToList();

                var listaDeduccionAgrupadaPorCuentaContable = listaDeducciones.GroupBy(z => (z.CuentaContable , z.DetallePlanilla.Personas.HistoricoEmpresaPorPersonas.First(x=>x.EstadoHistoricoEmpresaPorPersonas).CompaniaRRHH.CodCentroCosto )).ToList();

                foreach (var item in listaDeduccionAgrupadaPorCuentaContable)
                {
                    //sueldos y salarios
                    var modelHaber = new CrearDetallePartidaViewModel {
                        fiIDFila = countRow,
                        fcCuentaContable = item.Key.CuentaContable,
                        DescripcionCuenta = item.First().Deducciones.Descripcion,
                        fcReferenciaDetalle = "Deduccion: " + item.First().Deducciones.Descripcion,
                        fcDebitooCredito = "C",
                        fnCredito = item.Sum(z=>z.Monto),
                        fcCentrodeCosto = item.Key.CodCentroCosto,
                        fcDocumento = "Planilla " + planilla.CorrelativoPlanilla,
                        fcAuxiliar = "RH",
                        fcAuxiliarCodigo = "",
                        TieneAuxiliar = true,
                        fnTasadeCambio = 1,
                        fcFondo = "0001",
                        fcPrograma = "0001",
                        fcOrigen = "RH",
                        IdMoneda = 1,
                    };
                   
                    model.ListaDetalle.Add(modelHaber);
                    countRow++;
                }

                //Sueldos y salarios por pagar
                var modelSueldoPorPagar = new CrearDetallePartidaViewModel
                {
                    fiIDFila = countRow,
                    fcCuentaContable = "2120-01-01",
                    DescripcionCuenta = "Sueldos y Salarios por Pagar",
                    fcReferenciaDetalle = "Deduccion: Sueldos y Salarios por Pagar",
                    fcDebitooCredito = "C",
                    fnCredito = model.ListaDetalle.Sum(z => z.fnDebito) - model.ListaDetalle.Sum(z => z.fnCredito),
                    fcCentrodeCosto = "0100",
                    fcDocumento = "Planilla " + planilla.CorrelativoPlanilla,
                    fcAuxiliar = "RH",
                    fcAuxiliarCodigo = "",
                    TieneAuxiliar = true,
                    fnTasadeCambio = 1,
                    fcFondo = "0001",
                    fcPrograma = "0001",
                    fcOrigen = "RH",
                    IdMoneda = 1,
                };
                model.ListaDetalle.Add(modelSueldoPorPagar);

                countRow++;

                return PartialView(model);
            }

        }



        [HttpPost]
        public ActionResult ConfirmarPlanillaYEnviarAContabilidad(CrearPartidaViewModel model)
        {
            try
            {
                var PartidaCreada = "";
                using (var conexion = new CoreAdministrativoEntities())
                {
                    var result = conexion.sp_PartidaDiario_CrearMaestro(
                     113,
                     model.fiIDUsuarioCreador,
                     model.fiIDEmpresa,
                     model.fdFechaPartida,
                     model.fcLote ?? "",
                     model.fcReferencia ?? "",
                     model.fcSinopsis,
                     model.fcTipoPartida,
                     model.fcEstadoPartida,
                     (short)model.fiMoneda,
                     model.fcCreador,
                     DateTime.Now,
                     model.fcOrigen ?? "",
                     model.ListaDetalle.Sum(z => z.fnDebito),
                     model.fcPartidaSeguimiento ?? ""
                     );
                    PartidaCreada = result.FirstOrDefault();
                }

                using (var conexion = new CoreAdministrativoEntities())
                {
                    var countRow = 1;

                    foreach (var row in model.ListaDetalle)
                    {
                        var resultDetail = conexion.sp_PartidaDiario_CrearDetalle(
                        113,
                        model.fiIDUsuarioCreador,
                        model.fiIDEmpresa,
                        PartidaCreada,
                        model.fdFechaPartida,
                        countRow,
                        row.fcCuentaContable ?? "",
                        row.fcAuxiliar ?? "",
                        row.fcAuxiliarCodigo ?? "",
                        row.fnDebito,
                        row.fnCredito,
                        row.fnDebito > 0 ? "D" : "C",
                        row.fnTasadeCambio,
                        model.fcEstadoPartida,
                        model.fcTipoPartida,
                        row.fcFondo ?? "",
                        row.fcCentrodeCosto ?? "",
                        row.fcPrograma ?? "",
                        row.fcDocumento ?? "",
                        row.fcOrigen ?? "",
                        row.fcReferenciaDetalle ?? "",
                        false
                        );

                        countRow++;
                    }

                }


                using (var conexion = new CoreRecursosHumanosEntities())
                {
                    var planilla = conexion.Planilla.Find(model.IdPlanilla);
                    planilla.PartidaContable = PartidaCreada;
                    planilla.FechaCreacionPartida = DateTime.Now;

                    conexion.SaveChanges();
                }

                return MensajeRespuesta(!string.IsNullOrEmpty(PartidaCreada), "Planilla confirmada", "Envio a contabilidad");
            }
            catch(Exception ex)
            {
                return MensajeException(ex);
            }


        }


    }
}