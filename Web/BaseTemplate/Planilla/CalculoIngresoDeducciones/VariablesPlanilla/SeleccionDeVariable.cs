using BaseTemplate.Common;
using BaseTemplate.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class SeleccionDeVariable : FuncionesDeVariables
    {
       
     public decimal ObtenerValorDeVariable(Variable variable, IngresoDeduccionModel item, decimal valorDevuelto)
     {
          
            switch (variable.Descripcion)
            {
                case "SALARIO":
                    return ObtenerSalario(item);

                case "VALOR_ISR_ANUAL_COLEGIOABOGADO":
                    return ObtenerMontoVariable_DeduccionPorPersona(variable.Descripcion, ConfiguracionesManager.GetConfiguracionId("Deduccion_IdISR_ColegioAbogado"), item.IdPersona);

                case "VALOR_ISR_ANUAL_COLEGIOPERITO":
                    return ObtenerMontoVariable_DeduccionPorPersona(variable.Descripcion, ConfiguracionesManager.GetConfiguracionId("Deduccion_IdISR_ColegioPerito"), item.IdPersona);

                case "GASTOS MEDICOS":
                    return ObtenerMontoGastosMedicos("GASTOS MEDICOS");

                case "ENF_MAT":
                    return ObtenerMontoEnfermedad_Maternidad(item, valorDevuelto);

                case "IVM":
                    return ObtenerMontoVariableInvalidez(item, valorDevuelto);

                case "VALOR DEVUELTO":
                    return valorDevuelto;

                case "SALARIO MINIMO":
                    return ObtenerSalarioMinimo();

                default:
                    return 0;

            }
          
        }
    }
}