using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace BaseTemplate.Models.Biometrico
{
    [DisplayName("Lista Biometrico")]

    public class ListarBiometricoViewModel
    {
        public string CodigoBiometrico { get; set; }
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
        public string Ip { get; set; }
        public string MacAddres { get; set; }
    }
}