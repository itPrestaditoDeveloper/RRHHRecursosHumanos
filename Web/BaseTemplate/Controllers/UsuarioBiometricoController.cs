//using BaseTemplate.Biometrico.Info;
//using BaseTemplate.Biometrico.Utilities;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Persona;
using BaseTemplate.Models.UsuarioBiometrico;
using BaseTemplate.SrvRRHH;
//using HCF.Application.RegistroBiometricoPorPersona.ActualizarRegistroBiometricoDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
//using HCF.Application.RegistroBiometricoPorPersona.ActualizarRegistroBiometricoDB;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoBiometrico")]
    public class UsuarioBiometricoController : BaseController
    {
        public UsuarioBiometricoController() { }

        //private readonly IActualizarRegistroBiometricoCommand _actualizarRegistroBiometricoCommand;

        //DeviceManipulator manipulator = new DeviceManipulator();
        //string ipAddress = "";
        //int portNumber = 0;
        //int MachineNumber = 0;

        //public UsuarioBiometricoController(IActualizarRegistroBiometricoCommand actualizarRegistroBiometricoCommand)
        //{
        //    _actualizarRegistroBiometricoCommand = actualizarRegistroBiometricoCommand;
        //    using (var context = new CoreRecursosHumanosEntities())
        //    {
        //        var Biometricomodel = context.Biometrico.Find(Convert.ToInt32(GetConfiguracion("KeyIdBiometricoPrincipal")));
        //        ipAddress = Biometricomodel.Ip;
        //        portNumber = Biometricomodel.NumeroPuerto;
        //        MachineNumber = Convert.ToInt32(Biometricomodel.CodigoBiometrico);
        //    }
        //}
        //private void RaiseDeviceEvent(object sender, string actionType)
        //{
        //    switch (actionType)
        //    {
        //        case UniversalStatic.acx_Disconnect:
        //            {
        //                break;
        //            }

        //        default:
        //            break;
        //    }

        //}

        public ActionResult IndexInfoUsuarioDeBiometrico()
        {
            return View();
        }

        //public JsonResult GetListaInfoUsuariosDeBiometrico()
        //{
        //    try
        //    {
        //        var Lista = new List<ListarRegistrosBiometricoPorUsuarioViewModel>();
        //        var objZkeeper = new ZkemClient();
        //        if (objZkeeper.Connect_Net(ipAddress, portNumber))
        //        {
        //            ICollection<UserInfo> lstMachineInfo = manipulator.GetAllUserInfo(objZkeeper, MachineNumber).ToList();

        //            if (lstMachineInfo != null)
        //            {
        //                foreach (var registro in lstMachineInfo)
        //                {
        //                    Lista.Add(new ListarRegistrosBiometricoPorUsuarioViewModel
        //                    {
        //                        MachineNumber = registro.MachineNumber,
        //                        IdUser = registro.EnrollNumber,
        //                        NameUser = registro.Name,
        //                        Privilege = registro.Privelage

        //                    });
        //                }
        //            }
        //            objZkeeper.Disconnect();

        //        };
        //        var jsonResult = Json(Lista, JsonRequestBehavior.AllowGet);
        //        jsonResult.MaxJsonLength = Int32.MaxValue;
        //        return jsonResult;
               
        //    }
        //    catch (Exception e)
        //    {
        //        return Json(null, JsonRequestBehavior.AllowGet);
        //    }
        //}


        public ActionResult IndexRegistroBiometroUsuario()
        {
            return View();
        }

        //public JsonResult GetListaRegistrosBiometricosUsuario()
        //{
        //    try
        //    {
        //        var jsonResult = Json(GetLogDataBiometric(), JsonRequestBehavior.AllowGet);
        //        jsonResult.MaxJsonLength = Int32.MaxValue;
        //        return jsonResult;
        //    }
        //    catch (Exception e)
        //    {
        //        return Json(null, JsonRequestBehavior.AllowGet);
        //    }
        //}


        public ActionResult IndexRegistroBiometroUsuarioEnDB()
        {
            ViewBag.SelectBiometrico = GetListBiometricoParaSelect();
            return View();
        }

        public JsonResult GetListaRegistrosBiometricosUsuarioEnDB()
        {
            try
            {
                using(var context = new CoreRecursosHumanosEntities())
                {
                    var FechaInicial = DateTime.Now.AddDays(-30);
                    var lista = context.RegistroBiometricoPorPersonas.Where(x => x.EstadoRegistroBiometricoPorPersonas && x.FechaHoraRegistro>FechaInicial).Select(x=> new ListarRegistrosBiometricoPorUsuarioViewModel
                    {
                        MachineNumber = x.MachineNumber,// x.Personas.BiometricoPorPersona.Any(z=>z.EstadoBiometricoPorPesona)? x.Personas.BiometricoPorPersona.FirstOrDefault(z => z.EstadoBiometricoPorPesona).Biometrico.CodigoBiometrico : "",
                        IdUser = (x.Personas.CodigoEmpleado??0).ToString(),
                        NameUser = x.Personas.Nombre +" "+x.Personas.Apellido,
                        dwInOutMode = x.TipoRegistro??0,
                        DateTimeRecord = x.FechaHoraRegistro??DateTime.Now,
                        Planilla = x.Personas.HistoricoSueldoPorPersona.FirstOrDefault(i=>i.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion
                    }).ToList();
                    var jsonResult = Json(lista, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = Int32.MaxValue;
                    return jsonResult;

                }
               
            }
            catch (Exception e)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }

        
       public JsonResult GetListaRegistrosBiometricosUsuarioEnDBPorDiaTrabajado(int id)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var DiaTrabajado = context.ResumenHorasTrabajadas.Find(id);
                    var fechaInicial = DiaTrabajado.FechaRegistro.Date;
                    var fechaFinal = DiaTrabajado.FechaRegistro.AddDays(2).Date;
                  
                    var lista = context.RegistroBiometricoPorPersonas.Where(x => x.Fk_IdPersona==DiaTrabajado.Fk_IdEmpleado && x.EstadoRegistroBiometricoPorPersonas && fechaInicial<= (x.FechaHoraRegistro??DateTime.Now) && (x.FechaHoraRegistro??DateTime.Now) <= fechaFinal).Select(x => new ListarRegistrosBiometricoPorUsuarioViewModel
                    {
                        MachineNumber = x.MachineNumber,// x.Personas.BiometricoPorPersona.Any(z=>z.EstadoBiometricoPorPesona)? x.Personas.BiometricoPorPersona.FirstOrDefault(z => z.EstadoBiometricoPorPesona).Biometrico.CodigoBiometrico : "",
                        IdUser = (x.Personas.CodigoEmpleado ?? 0).ToString(),
                        NameUser = x.Personas.Nombre + " " + x.Personas.Apellido,
                        dwInOutMode = x.TipoRegistro ?? 0,
                        DateTimeRecord = x.FechaHoraRegistro ?? DateTime.Now,
                        Planilla = x.Personas.HistoricoSueldoPorPersona.FirstOrDefault(i => i.EstadoHistoricoSueldoPorPesona).TipoPlanilla.Descripcion
                    }).ToList();
                    var jsonResult = Json(lista, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = Int32.MaxValue;
                    return jsonResult;

                }

            }
            catch (Exception e)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }

        //public ActionResult ActualizarDBLogData()
        //{
        //     return Json(_actualizarRegistroBiometricoCommand.Ejecutar(User.Identity.Name), JsonRequestBehavior.AllowGet);
        //}

        //public  List<ListarRegistrosBiometricoPorUsuarioViewModel> GetLogDataBiometric()
        //{
        //    var Lista = new List<ListarRegistrosBiometricoPorUsuarioViewModel>();
        //    var objZkeeper = new ZkemClient();
        //    if (objZkeeper.Connect_Net(ipAddress, portNumber))
        //    {
        //        ICollection<MachineInfo> lstMachineInfo = manipulator.GetLogData(objZkeeper, MachineNumber).ToList();

        //        if (lstMachineInfo != null)
        //        {
        //            foreach (var registro in lstMachineInfo)
        //            {
        //                Lista.Add(new ListarRegistrosBiometricoPorUsuarioViewModel
        //                {
        //                    MachineNumber = registro.MachineNumber,
        //                    IdUser = registro.IndRegID.ToString(),
        //                    NameUser = registro.NameUser,
        //                    dwInOutMode = registro.dwInOutMode,
        //                    DateTimeRecord = registro.DateTimeRecord,
 
        //                });
        //            }
        //        }
        //        objZkeeper.Disconnect();

        //    };

        //    return Lista;

        //}


        //[HttpPost]
        //public ActionResult CrearPersonaBiometrico(CreatePersonaViewModel model)
        //{
        //    using (var serviceRrhh = new SrvRecursosHumanosClient())
        //    {
        //        //if (!ModelState.IsValid) return Json(new ResponseMessageViewModel { Message = "", Success = false, Title = "" });
        //        var persona = AutoMapper.Mapper.Map<CrearPersonaWs>(model);
        //        var response = serviceRrhh.CrearPersona(persona);
        //        var objZkeeper = new ZkemClient();
        //        objZkeeper.Connect_Net(ipAddress, portNumber);
        //        manipulator.PushUserDataToDevice(objZkeeper, MachineNumber, persona.CodigoEmpleado.ToString(), persona.Nombre + " " + persona.Apellido);
        //        objZkeeper.Disconnect();



        //        TempData["ResponseMessage"] = new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success };
        //        return Json(new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success }, JsonRequestBehavior.AllowGet);
        //    }
        //}


        [HttpGet]
        public ActionResult TestHuella()
        {
            return View();
        }



        [HttpGet]
        public ActionResult RegistrarPersonaEnBiometrico(int IdPersona)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                ViewBag.ListaIndice = context.TipoIndice.Where(x => x.Estado).Select(x => new SelectListItem {Value = x.IdTipoIndice.ToString(), Text = x.Descripcion }).ToList();
               
                var persona = context.Personas.Find(IdPersona);

                var Biometrico = persona.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas)?.CompaniaRRHH?.Biometrico?? context.Biometrico.Find(Convert.ToInt32(GetConfiguracion("KeyIdBiometricoPrincipal")));

                return PartialView(new ListarPersonaViewModel {
                   IdPersona = persona.Pk_IdPersonas,
                   Nombre = persona.CodigoEmpleado + " | " + persona.Nombre +" " + persona.Apellido,
                   NroIdentidad = persona.NumeroIdentidad,
                   Genero = persona.TipoGenero.Descripcion,
                   Puesto = persona.CargoLaboral?.DescripcionCargoLaboral??"",
                   TipoPersona = persona.TipoPersona.Descripcion,
                   CodigoEmpleado = persona.CodigoEmpleado??0,
                   InfoBiometrico = Biometrico.CodigoBiometrico +" - "+ Biometrico.Descripcion,
                   IdBiometrico =Biometrico.Pk_IdBiometrico
                });
            }

        }

        //public ActionResult RegistrarPersonaEnBiometrico(CrearRegistroPersonaBiometrico model)
        //{
 
        //    using(var context = new CoreRecursosHumanosEntities())
        //    {
        //        var persona = context.Personas.Find(model.IdPersona);
                
        //        var RegistroExistente = context.HuellaDigitalPorPersona.FirstOrDefault(x => x.IdPersona == model.IdPersona && x.Fk_IdTipoIndice == model.Indice && x.Estado);
               
        //        if (RegistroExistente != null)
        //        {
        //            RegistroExistente.HuellaDigital = Convert.FromBase64String(model.HuellaDigital);
        //            RegistroExistente.ModificadoPor = User.Identity.Name;
        //            RegistroExistente.FechaModificacion = DateTime.Now;
        //        }
        //        else
        //        {
                    
        //            context.HuellaDigitalPorPersona.Add(new HuellaDigitalPorPersona {
        //                IdPersona = model.IdPersona,
        //                Fk_IdTipoIndice = model.Indice,
        //                HuellaDigital = Convert.FromBase64String(model.HuellaDigital),
        //                CreadoPor = User.Identity.Name,
        //                ModificadoPor = User.Identity.Name,
        //                FechaCreacion = DateTime.Now,
        //                FechaModificacion = DateTime.Now,
        //                Estado = true
        //            });
        //        }

        //        var tipoIndice = context.TipoIndice.Find(model.Indice);
        //        var GuardadoEnDB = context.SaveChanges()>0;
        //        var GuardadoEnBio = false;

        //        try
        //        {
        //            var Biometrico = persona.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas)?.CompaniaRRHH?.Biometrico;
        //            if (Biometrico != null) ActualizarBiometrico(Biometrico.Ip, Biometrico.NumeroPuerto, Biometrico.CodigoBiometrico);

        //            var objZkeeper = new ZkemClient();
        //            if (objZkeeper.Connect_Net(ipAddress, portNumber))
        //            {

        //                if (objZkeeper.BeginBatchUpdate(MachineNumber, 1))
        //                {
        //                    GuardadoEnBio = manipulator.PushUserDataToDevice(objZkeeper, MachineNumber, persona.CodigoEmpleado.ToString(), persona.Nombre + " " + persona.Apellido);
        //                    if (GuardadoEnBio)
        //                        GuardadoEnBio = objZkeeper.SetUserTmpExStr(MachineNumber, persona.CodigoEmpleado.ToString(), tipoIndice.Indice, 0, model.HuellaDigital);
        //                }
        //                objZkeeper.BatchUpdate(MachineNumber);

        //                objZkeeper.Disconnect();

        //            }
        //            return Json(new { msg1 = GuardadoEnDB ? "Guardado en DB" : "Error al guardar en DB", msg2 = GuardadoEnBio ? "Guardado en Biometrico" : "Error al guardar en Biometrico" }, JsonRequestBehavior.AllowGet);
        //        }
        //        catch (Exception e)
        //        {
        //            return Json(new { msg1 = GuardadoEnDB ? "Guardado en DB" : "Error al guardar en DB", msg2 = GuardadoEnBio ? "Guardado en Biometrico" : "Error al guardar en Biometrico" }, JsonRequestBehavior.AllowGet);
        //        }
        //    }   
        //}

        //[HttpGet]
        //public ActionResult RegistrarHuellaExistenteEnBiometrico(int IdHuella)
        //{
        //    using (var context = new CoreRecursosHumanosEntities())
        //    {
        //        var model = context.HuellaDigitalPorPersona.Find(IdHuella);
        //        var Biometrico = model.Personas.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas)?.CompaniaRRHH?.Biometrico;
        //        if(Biometrico !=null)ActualizarBiometrico(Biometrico.Ip, Biometrico.NumeroPuerto, Biometrico.CodigoBiometrico);
               
        //        var GuardadoEnBio = false;

        //        var objZkeeper = new ZkemClient();

        //        if (objZkeeper.Connect_Net(ipAddress, portNumber))
        //        {
        //            if (objZkeeper.BeginBatchUpdate(MachineNumber, 1))
        //            {
        //                GuardadoEnBio = manipulator.PushUserDataToDevice(objZkeeper, MachineNumber, model.Personas.CodigoEmpleado.ToString(), model.Personas.Nombre + " " + model.Personas.Apellido);
        //                if(GuardadoEnBio)
        //                GuardadoEnBio = objZkeeper.SetUserTmpExStr(MachineNumber, model.Personas.CodigoEmpleado.ToString(), model.TipoIndice.Indice, 0, Convert.ToBase64String(model.HuellaDigital));

        //            }
        //            objZkeeper.BatchUpdate(MachineNumber);
        //            // GuardadoEnBio= objZkeeper.RestartDevice(MachineNumber);
        //           objZkeeper.Disconnect();
        //        }

        //        return Json(GuardadoEnBio, JsonRequestBehavior.AllowGet);
        //    }
        //}

        //void ActualizarBiometrico(string ip, int numeroPuerto, string machineNumber)
        //{
            
        //    ipAddress = ip;
        //    portNumber = numeroPuerto;
        //    MachineNumber = Convert.ToInt32(machineNumber);
        //}


        [HttpGet]
        public ActionResult VerHuellasPorPersona(int idPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Personas.Find(idPersona);
                var Biometrico = model.HistoricoEmpresaPorPersonas.FirstOrDefault(x => x.EstadoHistoricoEmpresaPorPersonas)?.CompaniaRRHH?.Biometrico ?? context.Biometrico.Find(Convert.ToInt32(GetConfiguracion("KeyIdBiometricoPrincipal")));

                return PartialView(new ListarPersonaViewModel {
                    Nombre =model.CodigoEmpleado+" | "+ model.Nombre +" "+model.Apellido,
                    IdPersona = model.Pk_IdPersonas,
                    CodigoEmpleado = model.CodigoEmpleado??0,
                    InfoBiometrico = Biometrico.CodigoBiometrico + " - " + Biometrico.Descripcion,
                    IdBiometrico = Biometrico.Pk_IdBiometrico
                });
            }
        }

        [HttpGet]
        public JsonResult CargarListaHuellasPorPersona(int idPersona)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.HuellaDigitalPorPersona.Where(x => x.IdPersona == idPersona && x.Estado).Select(x=> new ListarHuellaPorPersonaViewModel {
                    Id = x.IdHuellaDigitalPorPersona,
                    IdPersona = x.IdPersona,
                    Descripcion = x.TipoIndice.Descripcion,
                    Imagen =  x.HuellaDigital,
                    Indice = x.TipoIndice.Indice
                }).ToList();

                lista.ForEach(x => {
                    x.UrlImagen = string.Format("data:image/gif;base64,{0}", Convert.ToBase64String(x.Imagen));
                });

                return Json(lista, JsonRequestBehavior.AllowGet);
            }
        }






    }
}