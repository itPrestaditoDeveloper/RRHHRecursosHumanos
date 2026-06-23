using BaseTemplate.Classes.Definitions;
using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Prestaciones;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class CalcularPlanilla
    {
       

        public static async Task<List<CrearDetallePlanillaViewModel>> ObtenerListaDetallePlanilla(DateTime FechaInicial, DateTime FechaFinal, int idTipoPlanilla, int NumeroPlanillaAlMes, int? IdArea)
        {
            UserConfigurationManager UserConfigurationManager = new UserConfigurationManager();
            var idPlanillaQuincenal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var idPlanillaSemanal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal");
            var idTipoRegistro_Ausencia = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdAusencia");

            var idArea_Administrativo = ConfiguracionesManager.GetConfiguracionId("Area_IdAdmnistrativo");

            var CuentaContable_SueldoEmpleado = ConfiguracionesManager.GetConfiguracionId("CuentaContablePlanilla_IdSueldoSalario");
            var CuentaContable_HoraExtra = ConfiguracionesManager.GetConfiguracionId("CuentaContablePlanilla_IdHoraExtras");

            using (var context = new CoreRecursosHumanosEntities())
            {
                FechaFinal = FechaFinal.AddDays(1);
                var IdPersonaContratada = ConfiguracionesManager.GetConfiguracionId("keyTipoPersonaContratada");
                var ListaEmpleadosPlanilla = await context.Personas.Where(x =>
                x.ContratoEspecial== UserConfigurationManager.ConAccesoContratoEspecial 
                && x.EstadoContrato 
                && x.EstadoPersona 
                && x.Fk_IdTipoPersona== IdPersonaContratada 
                && x.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla == idTipoPlanilla 
                && (x.FechaContratacion ?? DateTime.Now) <= FechaFinal
                ).ToListAsync();

                if (IdArea > 0)
                {
                    ListaEmpleadosPlanilla = ListaEmpleadosPlanilla.Where(z => z.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral.Departament.IdArea == IdArea).ToList();
                }


                var ListaDetallePlanilla = new List<CrearDetallePlanillaViewModel>();

                var ListaCuentasContablesParaPlanilla = context.CuentaContablePorPlanilla.Where(z => z.Estado).ToList();

                var CuentaContableSueldo = ListaCuentasContablesParaPlanilla.FirstOrDefault(x => x.IdCuentasContablePorPlanilla == CuentaContable_SueldoEmpleado);
                var CuentaContableHorasExtra = ListaCuentasContablesParaPlanilla.FirstOrDefault(x => x.IdCuentasContablePorPlanilla == CuentaContable_HoraExtra);


                foreach (var empleado in ListaEmpleadosPlanilla)
                {
                    var sueldoEmpleado = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);
                    var tipoPlanilla = sueldoEmpleado.TipoPlanilla;
                    var tipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).TipoContrato;
                    var cargoLaboral = empleado.HistoricoPuestoPorPersona.FirstOrDefault(z => z.EstadoHistorialPuestoPorPersona).CargoLaboral;
                    //Informacion Basica
                    var FechaContratoInicial = empleado.FechaContratacion ?? empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).FechaInicio ?? new DateTime();

                    var DetallePlanilla = new CrearDetallePlanillaViewModel
                    {
                        Fk_IdPersonas = empleado.Pk_IdPersonas,
                        Identidad = empleado.NumeroIdentidad,
                        CodEmpleado = empleado.CodigoEmpleado ?? 0,
                        NombrePersona = empleado.Nombre + " " + empleado.Apellido,
                        NombrePlanilla = tipoPlanilla.Descripcion,
                        IdTipoPlanilla = tipoPlanilla.Pk_IdTipoPlanilla,
                        NombreTipoContrato = tipoContrato.Descripcion,
                        
                        IdTipoContrato = tipoContrato.Pk_IdTipoContrato,
                        FechaContratoInicial = FechaContratoInicial,
                        FechaFinal = FechaFinal,
                        FechaInicial = FechaInicial,
                        EsPlanillaQuincenal = idTipoPlanilla == idPlanillaQuincenal,
                        NumeroPlanillaAlMes = NumeroPlanillaAlMes,
                        EsAreaAdministrativo = cargoLaboral.Departament.IdArea == idArea_Administrativo,
                        NombreArea = cargoLaboral.Departament.Area.name,
                        Sueldo = sueldoEmpleado.Monto / 30m,  
                        SueldoMensual = sueldoEmpleado.Monto,
                        ClaseDetallePlanilla = "Quincenal"
                    };

                    DetallePlanilla.CuentaContableSueldoEmpleado = DetallePlanilla.EsAreaAdministrativo? CuentaContableSueldo?.CuentaContableAdmin ?? "" : CuentaContableSueldo?.CuentaContableVenta ?? "";
                    DetallePlanilla.CuentaContableHorasExtra = DetallePlanilla.EsAreaAdministrativo ? CuentaContableHorasExtra?.CuentaContableAdmin ?? "" : CuentaContableHorasExtra?.CuentaContableVenta ?? "";

                    //Dias-HorasTrabajadas
                    var ListaResumenDiasTrabajados = empleado.ResumenHorasTrabajadas.Where(x => x.Estado && !x.ConsideradoEnPlanilla__ && !x.FuePagado && x.FechaRegistro >= FechaInicial && x.FechaRegistro < FechaFinal).ToList();

                    if (DetallePlanilla.EsPlanillaQuincenal) { DetallePlanilla = CalculoDiasTrabajados.CalcularSueldoAPagarPorDiasTrabajados_PlanillaQuincenal(DetallePlanilla, ListaResumenDiasTrabajados, context, idTipoRegistro_Ausencia, FechaInicial); }
                    else{ DetallePlanilla = CalculoDiasTrabajados.CalcularSueldoAPagarPorDiasTrabajados_PlanillaSemanal(DetallePlanilla, ListaResumenDiasTrabajados, context, idTipoRegistro_Ausencia); }

                    //Horas Extra
                    DetallePlanilla = CalculoHorasExtra.CalculasHorasExtraEmpleadoPlanilla(DetallePlanilla, context);

                    //Ingresos
                    DetallePlanilla.ListaDetalleIngresos = ObtenerCalculoIngresoDeduccion.ObtenerListaIngresosPorEmpleado(DetallePlanilla);
                    DetallePlanilla.OtrosIngresos = DetallePlanilla.ListaDetalleIngresos.Sum(x => x.Monto);

                    //Deducciones
                    DetallePlanilla.ListaDetalleDeducciones = ObtenerCalculoIngresoDeduccion.ObtenerListaDeduccionesPorEmpleado(DetallePlanilla);
                    DetallePlanilla.TotalDeducciones = DetallePlanilla.ListaDetalleDeducciones.Sum(x => x.Monto);

                    //Totales
                    DetallePlanilla.TotalDevengado = DetallePlanilla.Sueldo + DetallePlanilla.OtrosIngresos + (DetallePlanilla.TotalHorasExtra ?? 0) + (DetallePlanilla.TotalAjusteHorasExtra ?? 0);
                    DetallePlanilla.TotalAPagar = Math.Round((DetallePlanilla.TotalDevengado - DetallePlanilla.TotalDeducciones),2);
                    DetallePlanilla.TotalAPagar = DetallePlanilla.TotalAPagar < 0 ? 0 : DetallePlanilla.TotalAPagar;
                    ListaDetallePlanilla.Add(DetallePlanilla);

                }
                return ListaDetallePlanilla;
            }
        }


        public  static async Task<List<CrearDetallePlanillaViewModel>> ObtenerListaDetallePlanillaExtra(DateTime FechaInicial, DateTime FechaFinal, int idTipoPlanilla, string clasePlanilla, int? IdArea)
        {
            UserConfigurationManager UserConfigurationManager = new UserConfigurationManager();
            var idPlanillaQuincenal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var idPlanillaSemanal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal");

            var CuentaContable_SueldoEmpleado = ConfiguracionesManager.GetConfiguracionId("CuentaContablePlanilla_IdSueldoSalario");
            if (clasePlanilla == ClasePlanillaDefinition.DecimoCuarto) CuentaContable_SueldoEmpleado = ConfiguracionesManager.GetConfiguracionId("CuentaContablePlanilla_IdSueldoDecimoCuarto");
            if (clasePlanilla == ClasePlanillaDefinition.DecimoTercero) CuentaContable_SueldoEmpleado = ConfiguracionesManager.GetConfiguracionId("CuentaContablePlanilla_IdSueldoDecimoTercero");

            var CuentaContable_HoraExtra = ConfiguracionesManager.GetConfiguracionId("CuentaContablePlanilla_IdHoraExtras");

            using (var context = new CoreRecursosHumanosEntities())
            {
               
                var IdPersonaContratada = ConfiguracionesManager.GetConfiguracionId("keyTipoPersonaContratada");
                var ListaEmpleadosPlanilla = await context.Personas.Where(x => x.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial && x.EstadoContrato && x.EstadoPersona && x.Fk_IdTipoPersona == IdPersonaContratada && x.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla == idTipoPlanilla && (x.FechaContratacion ?? DateTime.Now) <= FechaFinal).ToListAsync();
                if (IdArea > 0)
                {
                    ListaEmpleadosPlanilla = ListaEmpleadosPlanilla.Where(z => z.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral.Departament.IdArea == IdArea).ToList();
                }

                var ListaDetallePlanilla = new List<CrearDetallePlanillaViewModel>();
                var ListaCuentasContablesParaPlanilla = context.CuentaContablePorPlanilla.Where(z => z.Estado).ToList();

                var CuentaContableSueldo = ListaCuentasContablesParaPlanilla.FirstOrDefault(x => x.IdCuentasContablePorPlanilla == CuentaContable_SueldoEmpleado);
                var CuentaContableHorasExtra = ListaCuentasContablesParaPlanilla.FirstOrDefault(x => x.IdCuentasContablePorPlanilla == CuentaContable_HoraExtra);
                
                foreach (var empleado in ListaEmpleadosPlanilla)
                {
  
                    var FechaContratoInicial = empleado.FechaContratacion ?? empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).FechaInicio??new DateTime();
                    var sueldoEmpleado = empleado.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona);
                    var DetallePlanilla = new CrearDetallePlanillaViewModel
                    {
                        Fk_IdPersonas = empleado.Pk_IdPersonas,
                        Identidad = empleado.NumeroIdentidad,
                        CodEmpleado = empleado.CodigoEmpleado ?? 0,
                        NombrePersona = empleado.Nombre + " " + empleado.Apellido,
                        NombrePlanilla = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion,
                        IdTipoPlanilla = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla,
                        NombreTipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).TipoContrato.Descripcion,
                        IdTipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).Fk_IdTipoContrato,
                        FechaContratoInicial = FechaContratoInicial,
                        FechaFinal = FechaFinal,
                        FechaInicial = FechaInicial,
                        EsPlanillaQuincenal = idTipoPlanilla == idPlanillaQuincenal,
                        NumeroPlanillaAlMes = 0,
                        //Sueldo x Dia
                        Sueldo = sueldoEmpleado.Monto,
                        SueldoMensual = sueldoEmpleado.Monto,
                        SueldoAcumuladoAnual = sueldoEmpleado.Monto*12,
                        ClaseDetallePlanilla = clasePlanilla
                    };

                    //Es catorceavo o terceavo
                    //if (clasePlanilla == "Decimotercero")
                    //    DetallePlanilla.Sueldo = Decimal.Round(CalculoDecimoTercero.CalcularDecimoTercero(DetallePlanilla.Sueldo, FechaContratoInicial, FechaFinal), 2);
                    //else if (clasePlanilla == "Decimocuarto")
                    //    DetallePlanilla.Sueldo = Decimal.Round(CalculoDecimoCuarto.CalcularDecimoCuarto(DetallePlanilla.Sueldo, FechaContratoInicial, FechaFinal), 2);
                    //else
                    //    DetallePlanilla.Sueldo = DetallePlanilla.Sueldo;

                    DetallePlanilla.TotalDevengado = DetallePlanilla.SueldoAcumuladoAnual / 12;
                    DetallePlanilla.TotalAPagar = DetallePlanilla.TotalDevengado;
                    DetallePlanilla.TotalAPagar = DetallePlanilla.TotalAPagar < 0 ? 0 : DetallePlanilla.TotalAPagar;

                    DetallePlanilla.ListaDetalleIngresos = new List<ListaIngresoDeduccionesPorPersonaViewModel>();
                    DetallePlanilla.ListaDetalleDeducciones = new List<ListaIngresoDeduccionesPorPersonaViewModel>();

                    DetallePlanilla.CuentaContableSueldoEmpleado = DetallePlanilla.EsAreaAdministrativo ? CuentaContableSueldo?.CuentaContableAdmin ?? "" : CuentaContableSueldo?.CuentaContableVenta ?? "";
                    DetallePlanilla.CuentaContableHorasExtra = DetallePlanilla.EsAreaAdministrativo ? CuentaContableHorasExtra?.CuentaContableAdmin ?? "" : CuentaContableHorasExtra?.CuentaContableVenta ?? "";


                    ListaDetallePlanilla.Add(DetallePlanilla);
          
                }
                return ListaDetallePlanilla;
            }
        }


        public static async Task<List<CrearDetallePlanillaViewModel>> ObtenerListaDetallePlanillaComisiones(DateTime FechaInicial, DateTime FechaFinal, int idTipoPlanilla, int NumeroPlanillaAlMes, int? IdArea)
        {
            UserConfigurationManager UserConfigurationManager = new UserConfigurationManager();
            var idPlanillaQuincenal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            var idArea_Administrativo = ConfiguracionesManager.GetConfiguracionId("Area_IdAdmnistrativo");

            using (var context = new CoreRecursosHumanosEntities())
            {
                FechaFinal = FechaFinal.AddDays(1);
                var IdPersonaContratada = ConfiguracionesManager.GetConfiguracionId("keyTipoPersonaContratada");
               
                var ListaEmpleadosPlanilla = await context.Personas.Where(x =>
                x.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial
                && x.EstadoContrato
                && x.EstadoPersona
                && x.Fk_IdTipoPersona == IdPersonaContratada
                && x.HistoricoSueldoPorPersona.FirstOrDefault(z => z.EstadoHistoricoSueldoPorPesona).Fk_IdTipoPlanilla == idTipoPlanilla
                && (x.FechaContratacion ?? DateTime.Now) <= FechaFinal
                ).Select(z=>z.Pk_IdPersonas).ToListAsync();


                var idIngreso_ComisionVentas = ConfiguracionesManager.GetConfiguracionId("Ingreso_IdComisionVenta");
                var idIngreso_ComisionCobros = ConfiguracionesManager.GetConfiguracionId("Ingreso_IdComisionCobro");

                var IngresoComisionVentas = context.Ingresos.Find(idIngreso_ComisionVentas);
                var IngresoComisionCobros = context.Ingresos.Find(idIngreso_ComisionCobros);

                var listaPersonasPorIngresoComisionVenta = IngresoComisionVentas.IngresosPorPersona.Where(z => z.EstadoIngresosPorPersona && ListaEmpleadosPlanilla.Any(x=>x == z.Fk_IdPersonas)).Select(z=>z.Personas).ToList();
                var listaPersonasPorIngresoComisionCobros = IngresoComisionCobros.IngresosPorPersona.Where(z => z.EstadoIngresosPorPersona && ListaEmpleadosPlanilla.Any(x => x == z.Fk_IdPersonas)).Select(z => z.Personas).ToList();

                var ListaDetallePlanilla = new List<CrearDetallePlanillaViewModel>();

                foreach (var empleado in listaPersonasPorIngresoComisionVenta)
                {
                    var sueldoEmpleado = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);
                    var tipoPlanilla = sueldoEmpleado.TipoPlanilla;
                    var tipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).TipoContrato;
                    var cargoLaboral = empleado.HistoricoPuestoPorPersona.FirstOrDefault(z => z.EstadoHistorialPuestoPorPersona).CargoLaboral;

                    var DetallePlanilla = new CrearDetallePlanillaViewModel
                    {
                        Fk_IdPersonas = empleado.Pk_IdPersonas,
                        Identidad = empleado.NumeroIdentidad,
                        CodEmpleado = empleado.CodigoEmpleado ?? 0,
                        NombrePersona = empleado.Nombre + " " + empleado.Apellido,
                        NombrePlanilla = tipoPlanilla.Descripcion,
                        IdTipoPlanilla = tipoPlanilla.Pk_IdTipoPlanilla,
                        NombreTipoContrato = tipoContrato.Descripcion,

                        IdTipoContrato = tipoContrato.Pk_IdTipoContrato,
                        FechaContratoInicial = empleado.FechaContratacion ?? DateTime.Now,
                        FechaFinal = FechaFinal,
                        FechaInicial = FechaInicial,
                        EsPlanillaQuincenal = idTipoPlanilla == idPlanillaQuincenal,
                        NumeroPlanillaAlMes = NumeroPlanillaAlMes,
                       
                        EsAreaAdministrativo = cargoLaboral.Departament.IdArea == idArea_Administrativo,
                        NombreArea = cargoLaboral.Departament.Area.name,
                        TotalMontoManual = 0,
                        CuentaContableComision = IngresoComisionVentas.CuentaContablePorPlanilla.CuentaContableVenta,
                        ClaseDetallePlanilla = "COMISION VENTA",
                        IdIngresoDeduccion = IngresoComisionVentas.Pk_IdIngresos,
                        SueldoMensual = sueldoEmpleado.Monto
                    };
                    ListaDetallePlanilla.Add(DetallePlanilla);

                }



                foreach (var empleado in listaPersonasPorIngresoComisionCobros)
                {
                    var sueldoEmpleado = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);
                    var tipoPlanilla = sueldoEmpleado.TipoPlanilla;
                    var tipoContrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona).TipoContrato;
                    var cargoLaboral = empleado.HistoricoPuestoPorPersona.FirstOrDefault(z => z.EstadoHistorialPuestoPorPersona).CargoLaboral;

                    var DetallePlanilla = new CrearDetallePlanillaViewModel
                    {
                        Fk_IdPersonas = empleado.Pk_IdPersonas,
                        Identidad = empleado.NumeroIdentidad,
                        CodEmpleado = empleado.CodigoEmpleado ?? 0,
                        NombrePersona = empleado.Nombre + " " + empleado.Apellido,
                        NombrePlanilla = tipoPlanilla.Descripcion,
                        IdTipoPlanilla = tipoPlanilla.Pk_IdTipoPlanilla,
                        NombreTipoContrato = tipoContrato.Descripcion,

                        IdTipoContrato = tipoContrato.Pk_IdTipoContrato,
                        FechaContratoInicial = empleado.FechaContratacion ?? DateTime.Now,
                        FechaFinal = FechaFinal,
                        FechaInicial = FechaInicial,
                        EsPlanillaQuincenal = idTipoPlanilla == idPlanillaQuincenal,
                        NumeroPlanillaAlMes = NumeroPlanillaAlMes,

                        EsAreaAdministrativo = cargoLaboral.Departament.IdArea == idArea_Administrativo,
                        NombreArea = cargoLaboral.Departament.Area.name,
                        TotalMontoManual = 0,
                        CuentaContableComision = IngresoComisionCobros.CuentaContablePorPlanilla.CuentaContableVenta,
                        ClaseDetallePlanilla = "COMISION COBROS",
                        IdIngresoDeduccion = IngresoComisionCobros.Pk_IdIngresos,
                        SueldoMensual = sueldoEmpleado.Monto
                    };
                    ListaDetallePlanilla.Add(DetallePlanilla);

                }





                return ListaDetallePlanilla;
            }
        }



        

    }
}