using BaseTemplate.Classes.Reflection;
using BaseTemplate.Common;
using BaseTemplate.Models.Prestaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoPrestaciones
    {
        public static InfoEmpleadoPrestacionesViewModel ObtenerInformacionBasicaParaCalcularPrestaciones(int id, int idTipoRenuncia, DateTime fechaRetiro, DateTime fechaAnuncio, int porcentajePagar)
        {
            using(var context = new DB.CoreRecursosHumanosEntities())
            {
                var tipoRenuncia = context.TipoMotivoRetiro.Find(idTipoRenuncia);
                var empleado = context.Personas.Find(id);
                var cargoLaboral = empleado.HistoricoPuestoPorPersona.FirstOrDefault(x => x.EstadoHistorialPuestoPorPersona).CargoLaboral;
                var sueldo = empleado.HistoricoSueldoPorPersona.FirstOrDefault(x => x.EstadoHistoricoSueldoPorPesona);
                var contrato = empleado.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona);
                var FechaContratoInicial = contrato.FechaInicio ?? new DateTime();
                var idGeneroFemenino = ConfiguracionesManager.GetConfiguracionId("TipoGenero_idGeneroFemenino");

                var model = new InfoEmpleadoPrestacionesViewModel
                {
                    //empleado
                    NombreEmpleado = $"{empleado.Nombre} {empleado.Apellido}",
                    NumIdentidad = empleado.NumeroIdentidad,
                    CodigoEmpleado = empleado.CodigoEmpleado ?? 0,
                    IdEmpleado = empleado.Pk_IdPersonas,
                    IdContrato = contrato.Pk_IdHistoricoContratoPorEmpleado,
                    Genero = empleado.TipoGenero.Descripcion,
                    EsGeneroFemenino = empleado.Fk_IdTipoGenero == idGeneroFemenino,

                    Puesto = cargoLaboral.DescripcionCargoLaboral,
                    Area = cargoLaboral.Departament.Area.name,
                    TipoContrato = contrato.TipoContrato.Descripcion,
                    TipoPlanilla = sueldo.TipoPlanilla.Descripcion,
                    TipoRenuncia = tipoRenuncia.Descripcion,
                    IdTipoRenuncia = tipoRenuncia.Pk_IdTipoMotivoRetiro,

                    //fecha
                    FechaIngreso = FechaContratoInicial,
                    FechaSalida = fechaRetiro,
                    FechaAnuncio = fechaAnuncio,
                    AniosLaborados = CalculoDiasTrabajados.ObtenerAniosLaboradosParaPrestacion(FechaContratoInicial, fechaRetiro),
                    MesesLaborados = CalculoDiasTrabajados.ObtenerMesesLaboradosParaPrestacion(FechaContratoInicial, fechaRetiro),
                    DiasLaborados = CalculoDiasTrabajados.ObtenerDiasLaboradosParaPrestacion(FechaContratoInicial, fechaRetiro),

                    //sueldo
                    SueldoBase = sueldo.Monto,
                    SueldoDiario = decimal.Round(sueldo.Monto / 30m,2),
                    SueldoPromedio = decimal.Round( CalculoSueldo.CalcularSueldoPromedio(sueldo.Monto),2),
                    SueldoPromedioDiario = decimal.Round( CalculoSueldo.CalcularSueldoPromedioDiario(sueldo.Monto),2),
                };

                ///Sueldo Extra
                model.SueldoPromedioExtra = CalculoSueldo.CalcularSueldoPromedioExtra(model.SueldoPromedio, empleado.Pk_IdPersonas);
                model.SueldoPromedioExtraDiario = model.SueldoPromedioExtra / 30m;
                model.SueldoPromedioMinisterio = (model.SueldoPromedioExtra * 14m) / 12m;
                model.SueldoPromedioMinisterioDiario = model.SueldoPromedioMinisterio / 30m;
                model.PorcentajeAPagar = porcentajePagar;
                return model;
            }
           
        }

        public static decimal CalcularPrestacionesParaSolicitudPrestamo(int idEmpleado)
        {
            using(var context = new DB.CoreRecursosHumanosEntities())
            {             
                var model = CalculoPrestaciones.ObtenerInformacionBasicaParaCalcularPrestaciones(idEmpleado, ConfiguracionesManager.GetConfiguracionId("TipoMotivoRetiro_IdDespido"), DateTime.Now, DateTime.Now, 100);
                //Calculos Prestaciones
                var Cesantia = CalculoCesantia.CalcularCesantiaParaPrestaciones(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida);
                var Preaviso = CalculoPreaviso.CalcularPreaviso(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida);
                var DecimoCuarto = CalculoDecimoCuarto.CalcularDecimoCuarto(model.SueldoBase, model.FechaIngreso, model.FechaSalida);
                var DecimoTercero = CalculoDecimoTercero.CalcularDecimoTercero(model.SueldoBase, model.FechaIngreso, model.FechaSalida);
                var Vacaciones = CalculoVacaciones.CalcularVacacionesEmpleadoPorAniosTrabajados(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida, model.IdEmpleado) + CalculoVacaciones.CalcularVacacionesEmpleadoProporcional(model.SueldoPromedioDiario, model.FechaIngreso, model.FechaSalida, model.IdEmpleado);
                return Cesantia + Preaviso + DecimoCuarto + DecimoTercero + Vacaciones;

            }
        }



    
    }
}