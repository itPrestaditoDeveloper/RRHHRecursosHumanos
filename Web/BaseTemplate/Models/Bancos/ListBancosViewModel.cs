using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Bancos
{
    [DisplayName("Listar Bancos")]
    public class ListBancosViewModel
    {
        public int IdBanco { get; set; }
        public string Banco { get; set; }
    }
}