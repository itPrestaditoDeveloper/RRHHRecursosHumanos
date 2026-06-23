using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.RegistroBiometricoPorPersona.ActualizarRegistroBiometricoDB
{
   public class ListarRegistrosBiometricosPorUsuarioModel
    {
        public int? MachineNumber { get; set; }
        public string IdUser { get; set; }
        public string NameUser { get; set; }
        public int dwInOutMode { get; set; }
        public DateTime DateTimeRecord { get; set; }
        public int Privilege { get; set; }
    }
}
