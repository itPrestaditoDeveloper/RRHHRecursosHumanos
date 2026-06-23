using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Permisos
{
    public class CrearPermisoViewModel
    {
        public int Pk_IdPermisos { get; set; }

        [Required]
        [Display(Name = "Seleccionar Empleado")]
        public int Fk_IdEmpleado { get; set; }

        [Required]
        [Display(Name = "Seleccionar Tipo Permiso")]
        public int Fk_IdTipoPermiso { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        [Display(Name = "Fecha Solicitud")]
        public DateTime FechaSolicitud { get; set; }

        public string Motivo { get; set; }

        [Display(Name = "Permiso Por Dias")]
        public bool PermisoPorDias { get; set; }

        [Required]
        [Display(Name = "Tiempo Solicitado")]
        public int TiempoSolicitado { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        [Display(Name = "Fecha Salida")]
        public System.DateTime FechaHoraSalida { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        [Display(Name = "Fecha Regreso")]
        public System.DateTime FechaHoraRegreso { get; set; }

        [Display(Name = "Hora Salida")]
        public TimeSpan HoraSalida { get; set; }

        [Display(Name = "Hora Regreso")]
        public TimeSpan HoraRegreso { get; set; }

        [Display(Name ="Tomar dias de permiso como vacaciones?")]
        public bool CuentaComoVacacion { get; set; }

        public bool EsEditar { get; set; }

        [Display(Name="Con Goce De Salario")]
        public bool ConGoceDeSalario { get; set; }

    }
}