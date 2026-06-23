using HCF.Application.Biometrico.Estructura.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using BaseTemplate.DB;
using HCF.Application.Biometrico.Estructura.Info;
using HCF.Application.Configuracion.Queries;
using HCF.Application.DB;

namespace HCF.Application.RegistroBiometricoPorPersona.ActualizarRegistroBiometricoDB
{
    public class ActualizarRegistroBiometricoCommand : IActualizarRegistroBiometricoCommand
    {
        private readonly IServicioConfiguracion _configurationService;
        private DeviceManipulator manipulator = new DeviceManipulator();

        public ActualizarRegistroBiometricoCommand(IServicioConfiguracion configurationService)
        {
            _configurationService = configurationService;
        }


        public bool Ejecutar(string UserName)
        {
            try {
                using (var context = new HCFEntitiesApplication())
                {
                    var listaBiometrico = context.Biometrico.Where(x => x.EstadoBiometrico).ToList();
                    var FechaMinima = DateTime.Now.AddDays(-(_configurationService.GetConfiguration<int>("CantidadDiasAEvaluar_ActualizarRegistroBiometrico")));
                    var listaPersona = context.Personas.Where(z => z.EstadoPersona).Select(x => new { id = x.Pk_IdPersonas, codigo = (x.CodigoEmpleado).ToString() }).ToList();
                    var listaRegistrosBiometricosActuales = context.RegistroBiometricoPorPersonas.Select(x => new { Fecha = x.FechaHoraRegistro, Codigo = (x.Personas.CodigoEmpleado ?? 0).ToString() }).ToList();

                    foreach (var bio in listaBiometrico)
                    {
                        var ListBiometric = GetLogDataBiometric(bio.Ip, bio.NumeroPuerto, Convert.ToInt32(bio.CodigoBiometrico)).Where(x => x.DateTimeRecord > FechaMinima).ToList();

                        ListBiometric.ForEach(x => {
                            if (!listaRegistrosBiometricosActuales.Any(z => z.Fecha == x.DateTimeRecord && z.Codigo == x.IdUser) && listaPersona.Any(z => z.codigo == x.IdUser))
                            {
                                var persona = listaPersona.FirstOrDefault(z => z.codigo == x.IdUser);
                                context.RegistroBiometricoPorPersonas.Add(new RegistroBiometricoPorPersonas
                                {
                                    Fk_IdPersona = persona.id,
                                    FechaHoraRegistro = x.DateTimeRecord,
                                    CreadoPor = UserName,
                                    ModificadoPor = UserName,
                                    EstadoRegistroBiometricoPorPersonas = true,
                                    FechaCreacion = DateTime.Now,
                                    FechaModificacion = DateTime.Now,
                                    TipoRegistro = x.dwInOutMode,
                                    MachineNumber = x.MachineNumber

                                });
                            }
                        });
                    }
                    return context.SaveChanges() > 0;
                }
            } catch(Exception e)
            {
                return false;
            }
            
        }


        public List<ListarRegistrosBiometricosPorUsuarioModel> GetLogDataBiometric(string ip, int portnumber, int machinenumber)
        {

            var Lista = new List<ListarRegistrosBiometricosPorUsuarioModel>();
            try
            {
                var objZkeeper = new ZkemClient();
                if (objZkeeper.Connect_Net(ip, portnumber))
                {
                    ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, machinenumber).ToList();

                    if (lstMachineInfo != null)
                    {
                        foreach (var registro in lstMachineInfo)
                        {
                            Lista.Add(new ListarRegistrosBiometricosPorUsuarioModel
                            {
                                MachineNumber = registro.MachineNumber,
                                IdUser = registro.IndRegID.ToString(),
                                NameUser = registro.NameUser,
                                dwInOutMode = registro.dwInOutMode,
                                DateTimeRecord = registro.DateTimeRecord,

                            });
                        }
                    }
                    objZkeeper.Disconnect();
                };
                return Lista;
            }
            catch(Exception e)
            {
                return Lista;
            }
           
           
        }


    }
}
