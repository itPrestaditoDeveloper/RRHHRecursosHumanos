using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.UsuarioBiometrico
{
    public class ListarRegistrosBiometricoPorUsuarioViewModel
    {
        public int? MachineNumber { get; set; }
        public string IdUser { get; set; }
        public string NameUser { get; set; }
        public int dwInOutMode { get; set; }
        public DateTime DateTimeRecord { get; set; }
        public int Privilege { get; set; }
        public string Planilla { get; set; }

        //public DateTime DateOnlyRecord { get; set; }

        //public DateTime TimeOnlyRecord { get; set; }
    }
}