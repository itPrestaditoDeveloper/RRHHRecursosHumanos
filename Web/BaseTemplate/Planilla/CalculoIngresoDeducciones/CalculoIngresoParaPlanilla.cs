using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla
{
    public class CalculoIngresoParaPlanilla
    {
        public ListaIngresoDeduccionesPorPersonaViewModel RetornarCalculo(IngresoDeduccionModel item, decimal monto)
        {
            var model = new ListaIngresoDeduccionesPorPersonaViewModel
            {
                IdIngresoDeduccion = item.Id,
                IdPersona = item.IdPersona,
                Descripcion = item.Descripcion,
                Monto = monto <= 0 ? 0 : monto / item.ValorDivision
            };
            return model;

        }

        public ListaIngresoDeduccionesPorPersonaViewModel Evaluacion_CalculoCode(IngresoDeduccionModel item)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var empleado = contexto.Personas.Find(item.IdPersona);

                if (item.Id == ConfiguracionesManager.GetConfiguracionId("Ingresos_IdFeriado")) {
                    item.ValorDivision = 1;
                    return RetornarCalculo(item, CalculoFeriado(item));
                } 

                if (item.Id == ConfiguracionesManager.GetConfiguracionId("Ingresos_IdAjusteDeDias")) {
                    item.ValorDivision = 1;
                    return RetornarCalculo(item, CalculoAjusteDia(item, empleado));
                } 

                if (item.Id == ConfiguracionesManager.GetConfiguracionId("Ingreso_IdIncapacidad"))
                {
                    item.ValorDivision = 1;
                    return RetornarCalculo(item, CalculoIncapacidad(item, empleado));
                }

                return RetornarCalculo(item, 0);
            }
        }


        //Feriado
        decimal CalculoFeriado(IngresoDeduccionModel item)
        {
            var idTipoIngreso_Feriado = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdFeriado");
            return item.ListaResumenHorasTrabajadas != null ? item.ListaResumenHorasTrabajadas.Where(x => x.Fk_IdTipoRegistroDiario == idTipoIngreso_Feriado && x.FechaHoraIngreso != null).ToList().Sum(x => x.SueldoOrdinarioPorDia) : 0m;
        }

        //AjustePorDia
        decimal CalculoAjusteDia(IngresoDeduccionModel item, Personas empleado)
        {
            var TipoRegistroDiario_IdAsistencia = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdAsistencia");
            var ListaDiasTrabajadosSinPagarDePlanillaPasada = empleado.ResumenHorasTrabajadas.Where(x => x.Estado && x.FechaRegistro < item.FechaInicialPlanilla && !x.FuePagado && !x.ConsideradoEnPlanilla__ && x.Fk_IdTipoRegistroDiario == TipoRegistroDiario_IdAsistencia).ToList();
            var MontoSueldoDiario = item.Salario / 30m;
           
            return ListaDiasTrabajadosSinPagarDePlanillaPasada.Count() * MontoSueldoDiario;

        }

        //Incapacidad
        decimal CalculoIncapacidad(IngresoDeduccionModel item, Personas empleado)
        {
            var TipoRegistroDiario_IdIncapacidad = ConfiguracionesManager.GetConfiguracionId("TipoRegistroDiario_IdIncapacidad");
            var ListaDiasIncapacidad = item.ListaResumenHorasTrabajadas.Where(x => x.Estado && x.Fk_IdTipoRegistroDiario == TipoRegistroDiario_IdIncapacidad).ToList();
            var totalAPagar = 0m;
            using(var context = new CoreRecursosHumanosEntities())
            {
                var idEstadoAprobado = ConfiguracionesManager.GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
                var ListaIncapacidadesPorDiaEmpleado = context.DiasPorIncapacidad.Where(x => x.Estado && x.Confirmado && x.Incapacidades.Fk_IdEstadoGeneral == idEstadoAprobado && x.Incapacidades.Fk_IdPersonas==item.IdPersona).ToList();
                foreach (var registro in ListaDiasIncapacidad)
                {
                    var diaIncapacidad = ListaIncapacidadesPorDiaEmpleado.FirstOrDefault(x => x.FechaIncapacidad == registro.FechaRegistro);
                    if (diaIncapacidad != null) totalAPagar += diaIncapacidad.MontoAPagarEmpresa??0;
                }
            }
            return totalAPagar ;

        }





    }
}