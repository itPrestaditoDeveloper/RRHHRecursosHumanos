using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Permisos
{
    public class RptPermisoModel
    {
        public DateTime FechaSolicitud { get; set; }
        public string NombreEmpleado { get; set; }
        public int CodEmpleado { get; set; }
        public string Departamento { get; set; }
        public string Puesto { get; set; }
        public string Area { get; set; }
        public string Motivo { get; set; }
        public string TiempoSolicitado { get; set; }
        public DateTime FechaHoraSalida { get; set; }
        public DateTime FechaHoraRegreso { get; set; }

        public bool EsTipoPermisoDia { get; set; }

    }
}