using BaseTemplate.Common;
using BaseTemplate.Models.Prestaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Prestaciones
{
    public class CalculoTipoRetiro
    {
        public static InfoEmpleadoPrestacionesViewModel ValidacionesPorTipoRetiro(InfoEmpleadoPrestacionesViewModel model)
        {
            var idRenuncia = ConfiguracionesManager.GetConfiguracionId("TipoMotivoRetiro_IdRenuncia");
            var idDespido = ConfiguracionesManager.GetConfiguracionId("TipoMotivoRetiro_IdDespido");
            var idAbandono = ConfiguracionesManager.GetConfiguracionId("TipoMotivoRetiro_IdAbandono");
            var idMutuoAcuerdo = ConfiguracionesManager.GetConfiguracionId("TipoMotivoRetiro_IdMutuoAcuerdo");
            var idMuerteAccidental = ConfiguracionesManager.GetConfiguracionId("TipoMotivoRetiro_IdMuerteAccidental");
            var idMuerteLaboral = ConfiguracionesManager.GetConfiguracionId("TipoMotivoRetiro_IdMuerteLaboral");

            if (model.IdTipoRenuncia == idRenuncia)
            {
                model.Cesantia.Checked = false;
                model.ReservaLaboral.Checked = true;
                model.CantDiasPreavisoPorLey = (int)Math.Floor(CalculoPreaviso.CalcularCantidadDiasPreaviso(model.FechaIngreso, model.FechaSalida));
                model.CantDiasPreavisoCumplidosPorEmpleado = (model.FechaSalida.Date - model.FechaAnuncio.Date).Days;
                if (model.CantDiasPreavisoPorLey > model.CantDiasPreavisoCumplidosPorEmpleado)
                {
                    var DiasFaltantes = model.CantDiasPreavisoPorLey - model.CantDiasPreavisoCumplidosPorEmpleado;
                    model.Preaviso.Valor = model.Preaviso.Valor - ((DiasFaltantes / 2m) * model.SueldoPromedioDiario);
                }

            }

            if (model.IdTipoRenuncia == idAbandono)
            {
                model.Cesantia.Checked = false;
                model.Preaviso.Checked = false;
            }

            if (model.IdTipoRenuncia == idMuerteAccidental)
            {
                model.Preaviso.Checked = false;


            }

            if (model.IdTipoRenuncia == idMuerteLaboral)
            {
                model.Cesantia.Checked = false;
                model.Preaviso.Checked = false;
                var DiasPorMuerteLaboral = ConfiguracionesManager.GetConfiguracionId("Prestaciones_TotalDiasPorMuerteLaboral");
                model.DiasTrabajadosPlanilla.Valor = model.DiasTrabajadosPlanilla.Valor + model.SueldoPromedioDiario * (decimal)DiasPorMuerteLaboral;
            }

            return model;
        }



    }
}