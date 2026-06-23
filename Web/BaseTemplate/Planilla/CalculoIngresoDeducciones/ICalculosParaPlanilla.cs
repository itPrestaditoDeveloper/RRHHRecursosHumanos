using BaseTemplate.Models.Planilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseTemplate.Planilla
{
    interface ICalculosParaPlanilla
    {
        ListaIngresoDeduccionesPorPersonaViewModel Calcular(IngresoDeduccionModel item);

        ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoSimple(IngresoDeduccionModel item);

        ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoCustom(IngresoDeduccionModel item);

        ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoEscalonado(IngresoDeduccionModel item);

        ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoAcumulado(IngresoDeduccionModel item);

        ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoCode(IngresoDeduccionModel item);

        ListaIngresoDeduccionesPorPersonaViewModel RetornarCalculo(IngresoDeduccionModel item, decimal monto);

    }
}
