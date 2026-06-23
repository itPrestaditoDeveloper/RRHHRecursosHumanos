using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoAccionPersonal
{
    [DisplayName("Listar Tipo de accion de personal")]
    public class ListarTipoAccionPersonalViewModel
    {
        [DisplayName("Estado Civil")]
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}