using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Compania
{
    [DisplayName("Editar Compañia")]
    public class EditarCompaniaViewModel : CrearCompaniaViewModel
    {
        public int Id { get; set; }
       
    }
}