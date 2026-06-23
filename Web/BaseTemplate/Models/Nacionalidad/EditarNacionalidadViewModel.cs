using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Nacionalidad
{
    [DisplayName("Editar Nacionalidad")]
    public class EditarNacionalidadViewModel:CrearNacionalidadViewModel
    {
        public int Id { get; set; }
    }
}