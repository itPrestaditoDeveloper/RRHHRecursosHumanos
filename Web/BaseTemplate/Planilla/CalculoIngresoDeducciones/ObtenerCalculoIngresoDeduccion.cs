using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Helpers;
using BaseTemplate.Planilla.VariablesPlanilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BaseTemplate.Models.Planilla;

namespace BaseTemplate.Planilla
{
    public class ObtenerCalculoIngresoDeduccion
    {
        public static List<ListaIngresoDeduccionesPorPersonaViewModel> ObtenerListaDeduccionesPorEmpleado(CrearDetallePlanillaViewModel DetallePlanillaEmpleado)
        {
            var CalculoDeduccion = new CalculosParaPlanilla();
            using (var context = new CoreRecursosHumanosEntities())
            {
             
                var persona = context.Personas.Find(DetallePlanillaEmpleado.Fk_IdPersonas);
                var sueldoPorPersona = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);
                var listaDeducciones = persona.DeduccionesPorPersona.Where(x => x.EstadoDeduccionesPorPersona && x.Deducciones.EstadoDeduccion).ToList();
               
                var lista = new List<ListaIngresoDeduccionesPorPersonaViewModel>();
                foreach (var item in listaDeducciones)
                {
                    var PorRecurrencia = item.Deducciones.DeduccionesPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == DetallePlanillaEmpleado.IdTipoPlanilla && x.Estado);
                    if (!DeduccionAplicaEnPlanillaActual(PorRecurrencia, DetallePlanillaEmpleado.NumeroPlanillaAlMes) || !ItemSinVencimiento(DetallePlanillaEmpleado.FechaInicial,PorRecurrencia.FechaFinal)) continue;

                    var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(item.Deducciones);
                    ModelIngresoDeduccion.IdTipoPlanilla = sueldoPorPersona.Fk_IdTipoPlanilla;
                    ModelIngresoDeduccion.ValorDivision = (PorRecurrencia)?.TotalPlanillasAlMes ?? 1;
                    ModelIngresoDeduccion.Salario = sueldoPorPersona?.Monto ?? 0;

                    ModelIngresoDeduccion.IdPersona = persona.Pk_IdPersonas;
                    ModelIngresoDeduccion.EsIngreso = false;
                    ModelIngresoDeduccion.ListaResumenHorasTrabajadas = DetallePlanillaEmpleado.ListaResumenHorasTrabajadas;
                    ModelIngresoDeduccion.FechaInicialPlanilla = DetallePlanillaEmpleado.FechaInicial;
                    ModelIngresoDeduccion.FechaFinalPlanilla = DetallePlanillaEmpleado.FechaFinal;
                    ModelIngresoDeduccion.CuentaContable = DetallePlanillaEmpleado.EsAreaAdministrativo ? item.Deducciones.CuentaContablePorPlanilla?.CuentaContableAdmin??"" : item.Deducciones.CuentaContablePorPlanilla?.CuentaContableVenta??"";

                    var modelo = CalculoDeduccion.Calcular(ModelIngresoDeduccion);
                    if (modelo.Monto > 0) lista.Add(modelo);
                }

                return lista;
            }
        }

        public static List<ListaIngresoDeduccionesPorPersonaViewModel> ObtenerListaIngresosPorEmpleado(CrearDetallePlanillaViewModel DetallePlanillaEmpleado)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var CalculoIngreso = new CalculosParaPlanilla();
                //var persona = context.Personas.Find(DetallePlanillaEmpleado.Fk_IdPersonas);
                //var sueldoPorPersona = persona.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);
               
                var listaIngresos = context.IngresosPorPersona.Where(x => x.EstadoIngresosPorPersona && x.Ingresos.EstadoIngreso && x.Fk_IdPersonas == DetallePlanillaEmpleado.Fk_IdPersonas).ToList();

                var lista = new List<ListaIngresoDeduccionesPorPersonaViewModel>();
                foreach (var item in listaIngresos)
                {
                    var PorRecurrencia = item.Ingresos.IngresosPorRecurrenciaTipoPlanilla.FirstOrDefault(x => x.Fk_IdTipoPlanilla == DetallePlanillaEmpleado.IdTipoPlanilla && x.Estado);
                    if (!IngresoAplicaEnPlanillaActual(PorRecurrencia, DetallePlanillaEmpleado.NumeroPlanillaAlMes) || !ItemSinVencimiento(DetallePlanillaEmpleado.FechaInicial, PorRecurrencia.FechaFinal)) continue;

                    var ModelIngresoDeduccion = AutoMapper.Mapper.Map<IngresoDeduccionModel>(item.Ingresos);
                    ModelIngresoDeduccion.IdTipoPlanilla = DetallePlanillaEmpleado.IdTipoPlanilla;// sueldoPorPersona.Fk_IdTipoPlanilla;
                    ModelIngresoDeduccion.ValorDivision = (PorRecurrencia)?.TotalPlanillasAlMes ?? 1;
                    ModelIngresoDeduccion.Salario = DetallePlanillaEmpleado.Sueldo;// sueldoPorPersona?.Monto ?? 0;
                    ModelIngresoDeduccion.IdPersona = DetallePlanillaEmpleado.Fk_IdPersonas;// persona.Pk_IdPersonas;
                    ModelIngresoDeduccion.EsIngreso = true;
                    ModelIngresoDeduccion.ListaResumenHorasTrabajadas = DetallePlanillaEmpleado.ListaResumenHorasTrabajadas;
                    ModelIngresoDeduccion.FechaInicialPlanilla = DetallePlanillaEmpleado.FechaInicial;
                    ModelIngresoDeduccion.FechaFinalPlanilla = DetallePlanillaEmpleado.FechaFinal;
                    ModelIngresoDeduccion.CuentaContable = DetallePlanillaEmpleado.EsAreaAdministrativo ? item.Ingresos.CuentaContablePorPlanilla?.CuentaContableAdmin ?? "" : item.Ingresos.CuentaContablePorPlanilla?.CuentaContableVenta ?? "";

                    var modelo = CalculoIngreso.Calcular(ModelIngresoDeduccion);
                    if (modelo.Monto > 0) lista.Add(modelo);
                }

                return lista;
            }
        }


        static bool DeduccionAplicaEnPlanillaActual(DeduccionesPorRecurrenciaTipoPlanilla deduccion, int NumeroPlanilla)
        {
            if (deduccion == null) return false;
            switch (NumeroPlanilla)
            {
                case 1: return deduccion.P1;
                case 2: return deduccion.P2;
                case 3: return deduccion.P3;
                case 4: return deduccion.P4;
                case 5: return deduccion.P5;
                default: return false;
            }
               
        }

        static bool IngresoAplicaEnPlanillaActual(IngresosPorRecurrenciaTipoPlanilla ingreso, int NumeroPlanilla)
        {
            if (ingreso == null) return false;

            switch (NumeroPlanilla)
            {
                case 1: return ingreso.P1;
                case 2: return ingreso.P2;
                case 3: return ingreso.P3;
                case 4: return ingreso.P4;
                case 5: return ingreso.P5;
                default: return false;
            }

        }


        static bool ItemSinVencimiento(DateTime FechaInicioPlanilla, DateTime FechaFinalItem)
        {
            return FechaInicioPlanilla.Date < FechaFinalItem.Date;
        }

    }
}