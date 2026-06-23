using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class CambiarEstatusRecursoWs
    {        
        //TABLA PERSONAS
        public bool EstadoContrato { get; set; }
        public int Fk_IdPuesto { get; set; }
        public int Fk_IdTipoPersona { get; set; }
        public int CodigoEmpleado { get; set; }

        //TABLAHISTORICOTURNOPORPERSONA
        public int Fk_IdTurno { get; set; }
        public int Fk_IdPersona { get; set; }

        //TABLA HISTORICOSULEDOPORPERSONA
        public int Fk_IdTipoPlanilla { get; set; }
        public decimal MontoPorHora { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPlanilla { get; set; }

        //TABLA HISTORICOPUESTOPORPERSONA 
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaSalida { get; set; }

        //TABLA HISTORICOEMPRESAPORPERSONA
        public int Fk_IdCompania { get; set; }

        //TABLA HISTORICATIPODECONTRATO
        public int Fk_IdTipoContrato { get; set; }

        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}