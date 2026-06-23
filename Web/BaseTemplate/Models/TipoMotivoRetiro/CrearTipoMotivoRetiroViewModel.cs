using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoMotivoRetiro
{
    [DisplayName(" Crear Tipo motivo retiro")]

    public class CrearTipoMotivoRetiroViewModel
    {
        public int Id { get; set; }
        [DisplayName("Descripcion")]
        public string Descripcion { get; set; }
    }
}