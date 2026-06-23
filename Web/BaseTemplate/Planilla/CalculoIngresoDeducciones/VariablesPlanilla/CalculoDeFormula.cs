using BaseTemplate.DB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla.VariablesPlanilla
{
    public class CalculoDeFormula : SeleccionDeVariable
    {      
        public decimal CalcularFormula(string formula, IngresoDeduccionModel item, decimal valorDevuelto)
        {
            if (!ValidarFormular(formula)) 
                return 0;

            using (var context = new CoreRecursosHumanosEntities())
            {
                var ListaVariables = context.Variable.Where(x => x.Estado).ToList();
                foreach (var vari in ListaVariables)
                {
                    if (formula.Contains("{" + vari.Descripcion + "}"))
                    {
                        formula = formula.Replace("{" + vari.Descripcion + "}", ObtenerValorDeVariable(vari, item, valorDevuelto).ToString());
                    }
                }
            }
            return EvaluarExpresion(formula);
        }



        decimal EvaluarExpresion(string expresion)
        {
            try{
                var dt = new DataTable();
                return Convert.ToDecimal(dt.Compute(expresion, ""));
            }
            catch{
                return 0;
            }

        }

        public bool ValidarFormular(string formula)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var ListaVariables = context.Variable.Where(x => x.Estado).ToList();
                    foreach (var vari in ListaVariables)
                    {
                        if (formula.Contains("{" + vari.Descripcion + "}"))
                        {
                            formula = formula.Replace("{" + vari.Descripcion + "}", (1).ToString());
                        }
                    }
                    var dt = new DataTable();
                    dt.Compute(formula, "");
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

    }
}