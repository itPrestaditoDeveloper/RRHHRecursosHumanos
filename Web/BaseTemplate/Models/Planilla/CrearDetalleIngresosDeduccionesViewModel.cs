using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class CrearDetalleIngresosDeduccionesViewModel
    {
        //public int IdPersona { get; set; }
        //public DateTime FechaFinal { get; set; }
        //public DateTime FechaInicial { get; set; }

        //public bool Existente { get; set; }
        public int IdDetalle { get; set; }




        //mantenimiento

        public int Pk_IdIngresosDeduccionPorDetallePlanilla { get; set; }
      //  public int Fk_IdDetallePlanilla { get; set; }
        public int Fk_IdIngresosDeduccion { get; set; }

        public int Fk_IdPersonas { get; set; }
        public int CodEmpleado { get; set; }
        public string NombrePersona { get; set; }



        public decimal TotalMontoManual { get; set; }
      
        public string CuentaContable { get; set; }
        public string Observacion { get; set; }


    }
}