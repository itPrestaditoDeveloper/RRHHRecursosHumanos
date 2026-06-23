using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Incapacidad
{
    public class ListarIncapacidadesViewModel
    {
        public int IdIncapacidades { get; set; }
        public int IdPersona { get; set; }
        public int IdTipoPresuncionDeRiesgos { get; set; }
        public int IdTipoInstitucionMedica { get; set; }
        public int CantidadDias { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }
        public DateTime FechaRegreso { get; set; }
        public string Motivo { get; set; }
        public bool EsDictamen { get; set; }
        public bool RefrendadaPorIHSS { get; set; }
        public bool EmpresaPaga_Porcentaje100 { get; set; }
        public decimal MontoDias_Porcentaje100 { get; set; }
        public decimal MontoSueldoSegunLey_Porcentaje34 { get; set; }
        public decimal MontoExcedenteDeSalario { get; set; }
        public decimal TotalAPagarEmpresa { get; set; }
        public decimal MontoSueldoSegunLey_Porcentaje66 { get; set; }
        public decimal TotalAPagar_Porcentaje100 { get; set; }
        public decimal MontoPagoDiario { get; set; }
        public bool PagoPorCheque { get; set; }
        public int CantidadDiasPorCheque { get; set; }
        public decimal TotalAPagarPorCheque { get; set; }
        public DateTime FechaInicioPorCheque { get; set; }
        public DateTime FechaFinalPorCheque { get; set; }
        public int IdEstadoGeneral { get; set; }
        public List<ListDocumentosPorIncapacidadViewModel> DocumentosPorIncapacidad { get; set; }
        public bool EstadoIncapacidad { get; set; }
        public int CantidadDeCuotas { get; set; }
        public decimal CuotaPorPlanilla { get; set; }


        public int CodigoEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public string InstitucionMedica { get; set; }
        public string PresuncionDeRiesgos { get; set; }
        public string EstadoGeneral { get; set; }
        public bool EsEstadoAprobado { get; set; }
        public bool EsEstadoCancelado { get; set; }
        public string AprobadoPor { get; set; }
        public DateTime FechaAprobacion { get; set; }

        public bool Seleccionado { get; set; }
        public bool Vista { get; set; }

    }
}