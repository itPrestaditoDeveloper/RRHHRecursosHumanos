using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace BaseTemplate.Models.ConfiguracionHorasExtras
{
    [DisplayName("Configuracion de horas extras")]
    public class ListarConfiguracionHorasExtrasViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int Porcentaje{ get; set; }
        public decimal Monto { get; set; }
        public StatusSupport Estado { get; set; }
    }
}