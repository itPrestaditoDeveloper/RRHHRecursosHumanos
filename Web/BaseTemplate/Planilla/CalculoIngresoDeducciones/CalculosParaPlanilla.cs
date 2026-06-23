using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using BaseTemplate.Planilla.VariablesPlanilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class CalculosParaPlanilla
    {
        public CalculoDeFormula calculosFormula = new CalculoDeFormula();

        int idTipoCalculoSimple { get; set; }
        int idTipoCalculoEscalonado { get; set; }
        int idTipoCalculoAcumulado { get; set; }
        int idTipoCalculoCustom { get; set; }
        int idTipoCalculoCode { get; set; }

        int IdTipoPlanillaSemanal { get; set; }
        int IdTipoPlanillaQuincenal { get; set; }


        public CalculosParaPlanilla()
        {
            idTipoCalculoSimple = ConfiguracionesManager.GetConfiguracionId("TipoCalculo_IdSimple");
            idTipoCalculoEscalonado = ConfiguracionesManager.GetConfiguracionId("TipoCalculo_IdEscalonado");
            idTipoCalculoAcumulado = ConfiguracionesManager.GetConfiguracionId("TipoCalculo_IdAcumulado");
            idTipoCalculoCustom = ConfiguracionesManager.GetConfiguracionId("TipoCalculo_IdCustom");
            idTipoCalculoCode = ConfiguracionesManager.GetConfiguracionId("TipoCalculo_IdCode");

            IdTipoPlanillaSemanal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaSemanal");
            IdTipoPlanillaQuincenal = ConfiguracionesManager.GetConfiguracionId("TipoPlanilla_IdPlanillaQuincenal");
            
        }



        public ListaIngresoDeduccionesPorPersonaViewModel Calcular(IngresoDeduccionModel item)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                if (item.Fk_IdTipoCalculo == idTipoCalculoSimple)
                {
                    return Evaluacion_CalculoSimple(item);
                }

                if (item.Fk_IdTipoCalculo == idTipoCalculoCustom)
                {
                    return Evaluacion_CalculoCustom(item);
                }

                if (item.Fk_IdTipoCalculo == idTipoCalculoEscalonado)
                {
                    return Evaluacion_CalculoEscalonado(item);
                }

                if (item.Fk_IdTipoCalculo == idTipoCalculoAcumulado)
                {
                    return Evaluacion_CalculoAcumulado(item);
                }

                if (item.Fk_IdTipoCalculo == idTipoCalculoCode)
                {
                    return Evaluacion_CalculoCode(item);
                }

                return RetornarCalculo(item, 0);
            }
        }

        public ListaIngresoDeduccionesPorPersonaViewModel RetornarCalculo(IngresoDeduccionModel item, decimal monto)
        {
            var model = new ListaIngresoDeduccionesPorPersonaViewModel
            {
                IdIngresoDeduccion = item.Id,
                IdPersona = item.IdPersona,
                Descripcion = item.Descripcion,
                Monto = monto <= 0 ? 0: decimal.Round((monto / item.ValorDivision),2),
                CuentaContable = item.CuentaContable
            };
            return model;

        }

        public ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoSimple(IngresoDeduccionModel item)
        {

            return RetornarCalculo(item, (item.Monto ?? 0));
        }

        public ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoCustom(IngresoDeduccionModel item)
        {
            return RetornarCalculo(item, calculosFormula.CalcularFormula(item.FormulaResultado, item, 0));
        }

        public ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoEscalonado(IngresoDeduccionModel item)
        {
            var ValorAComparar = calculosFormula.CalcularFormula(item.FormulaValorAComparar, item, 0);
            decimal valorDevuelto = 0;
            foreach (var rango in item.ListaDetalle)
            {
                var rangoPorcentaje = rango.Porcentaje / 100;
                if (ValorAComparar >= rango.MontoInicial && ValorAComparar <= rango.MontoFinal)
                {
                    if (rango.Porcentaje != null && rango.Porcentaje > 0)
                    {
                        valorDevuelto = ValorAComparar * rangoPorcentaje ?? 0;
                    }
                    else
                    {
                        valorDevuelto = rango.Monto ?? 0;
                    }
                }
            }

            var MontoFinal = calculosFormula.CalcularFormula(item.FormulaResultado, item, valorDevuelto);
            return RetornarCalculo(item, MontoFinal);
        }

        public ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoAcumulado(IngresoDeduccionModel item)
        {
            var ValorAComparar = calculosFormula.CalcularFormula(item.FormulaValorAComparar, item, 0);
            decimal valorDevuelto = 0;

            foreach (var rango in item.ListaDetalle)
            {
                var rangoPorcentaje = rango.Porcentaje / 100;
                if (ValorAComparar > rango.MontoInicial)
                {
                    if (ValorAComparar >= rango.MontoFinal)
                    {
                        var valorRango = (rango.MontoFinal - rango.MontoInicial) * rangoPorcentaje ?? 0;
                        valorDevuelto += (rango.MontoFinal - rango.MontoInicial) * rangoPorcentaje ?? 0;
                    }
                    else
                    {
                        var valorRango = (ValorAComparar - rango.MontoInicial) * rangoPorcentaje ?? 0;
                        valorDevuelto += (ValorAComparar - rango.MontoInicial) * rangoPorcentaje ?? 0;
                    }
                }

            }

            var MontoFinal = calculosFormula.CalcularFormula(item.FormulaResultado, item, valorDevuelto);
            return RetornarCalculo(item, MontoFinal);


        }

        public ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoCode(IngresoDeduccionModel item)
        {
            if (item.EsIngreso)
            {
                var CalculoIngreso = new CalculoIngresoParaPlanilla();
                return CalculoIngreso.Evaluacion_CalculoCode(item);
            }

               var Calculo = new CalculoDeduccionParaPlanilla();
               return Calculo.Evaluacion_CalculoCode(item); 
           
        }

        
    }
}