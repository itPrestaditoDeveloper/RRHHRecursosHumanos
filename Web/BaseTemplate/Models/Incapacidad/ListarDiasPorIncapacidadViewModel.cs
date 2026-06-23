using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Incapacidad
{
    public class ListarDiasPorIncapacidadViewModel
    {
        public int Pk_IdDiasPorIncapacidad { get; set; }
        public int Fk_IdIncapacidad { get; set; }
        public DateTime FechaIncapacidad { get; set; }
        public decimal MontoAPagarEmpresa { get; set; }
        public decimal MontoAPagarSeguro { get; set; }
        public bool FuePagado { get; set; }
        public bool Confirmado { get; set; }
     
        
        public Nullable<int> Fk_IdDetallePlanilla { get; set; }
    }
}