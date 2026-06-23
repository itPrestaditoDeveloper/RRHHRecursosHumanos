using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class EditarPersonaWs
    {
        public int IdPersona { get; set; }
        public int IdTipoPersona { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NumeroIdentidad { get; set; }
        public string Direccion { get; set; }
        public string TelefonoMovil { get; set; }
        public string TelefonoFijo { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public byte[] Fotografia { get; set; }
        public string UrlImagen { get; set; }
        public bool PoseeVehiculo { get; set; }
        public int IdGenero { get; set; }
        public int IdEstadoCivil { get; set; }
        public bool EstadoContrato { get; set; }
        public int IdPuesto { get; set; }
        public decimal SalarioBase { get; set; }
        public int IdNacionalidad { get; set; }
        public string CreadoPor { get; set; }
        public int CodigoEmpleado { get; set; }
        public decimal MontoPorHora { get; set; }
        public int IdTurno { get; set; }
        public int IdTipoContrato { get; set; }
        public int IdCompania { get; set; }

        public int IdTipoPanilla { get; set; }
        public DateTime FechaContratacionInicial { get; set; }
        public DateTime? FechaContratacionFinal { get; set; }

        public List<NivelEducativoPorPersonaWs> NivelesEducativos { get; set; }
        public List<FamiliaresPorPersonaWs> Familiares { get; set; }
        public List<AntecedentesPorPersonaWs> Antecedentes { get; set; }
        public List<ParientesPorPersonaWs> Parientes { get; set; }
        public List<ReferenciaPorPersonaWs> Referencias { get; set; }
        public List<DeduccionesPorPersonaWs> Deducciones { get; set; }
        public List<IngresosPorPersonaWs> Ingresos { get; set; }
        public List<DocumentosPorPersonaWs> Documentos { get; set; }
        public List<IdiomasPorPersonaWs> Idiomas { get; set; }

        public EnfermedadesPorPersonaWs Enfermedades { get; set; }
        public string ContactoEmergencia { get; set; }
        public string ParentezcoEmergencia { get; set; }
        public string TelefonoEmergencia { get; set; }

        public string CorreoElectronicoLaboral { get; set; }
        public string CorreoElectronicoPersonal { get; set; }
        public string ObservacionHistoricoPuesto { get; set; }
        public string ObservacionHistoricoSueldo { get; set; }
    }
}