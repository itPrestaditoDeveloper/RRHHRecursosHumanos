using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.BancoRRHH
{
    [DisplayName("Listar Bancos")]
    public class ListarBancoRRHHViewModel
    {
        public int Id { get; set; }
        //[Required]
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
        //[EmailAddress]
        public string Correo { get; set; }
        //[Required]
        public string Direccion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}