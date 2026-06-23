using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.RegistroBiometricoPorPersona.ActualizarRegistroBiometricoDB
{
   public interface IActualizarRegistroBiometricoCommand
    {
        bool Ejecutar(string userName);
    }
}
