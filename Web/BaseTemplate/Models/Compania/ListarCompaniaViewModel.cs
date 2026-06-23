using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Compania
{
    [DisplayName("Compania")]
    public class ListarCompaniaViewModel
    {
        public int Id { get; set; }
        public string NombreCompania { get; set; }

        public string CodCentroCosto { get; set; }
        public string NombreBiometrico { get; set; }

        public StatusSupport Estado { get; set; }
    }
}