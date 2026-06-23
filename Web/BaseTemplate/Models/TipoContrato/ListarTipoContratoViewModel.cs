using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using BaseTemplate.Classes.Reflection;

namespace BaseTemplate.Models.TipoContrato
{
    [DisplayName("Tipo de contrato")]
    public class ListarTipoContratoViewModel
    {

        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}