using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.SrvRRHH;
using BaseTemplate.Models.Persona;
using BaseTemplate.Models.Base;
using System.IO;
using BaseTemplate.DB;
using BaseTemplate.SrvMantenimientos;
using CrystalDecisions.Shared;
using BaseTemplate.Reportes.Personas.Reports;
using BaseTemplate.Reportes.Personas;
using System.Configuration;
using System.Data.OleDb;
using System.Data;
using BaseTemplate.Classes;
using System.ComponentModel;
using BaseTemplate.Common;
using BaseTemplate.Models.IncrementoSalarial;
using System.Globalization;
using Humanizer;
using BaseTemplate.Reportes.IncrementoSalarial;

namespace BaseTemplate.Controllers
{
    [Authorize(Roles = "rrhh_AccesoEmpleados")]
    public class PersonaController : BaseController
    {

        public void LoadSelects()
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
               // ViewBag.SelectTipoPersona = GetListTipoPersonaParaSelect();// serviceRrhh.GetDropDownListTipoPersona().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectEstadoCivil = GetListEstadoCivilParaSelect();// serviceRrhh.GetDropDownListEstadoCivil().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectNivelEducativo = GetListNivelEducativoParaSelect();// serviceRrhh.GetDropDownListNivelEducativo().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectProfesiones = GetListProfesionParaSelect();// serviceRrhh.GetDropDownListProfesiones().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectParentesco = GetListParentescoParaSelect();// serviceRrhh.GetDropDownListParentesco().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectTipoEmpresa = GetListTipoEmpresaParaSelect();// serviceRrhh.GetDropDownListTipoEmpresa().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectPuesto = GetListPuestoParaSelect();
                ViewBag.SelectPersonas = GetListEmpleadoParaSelect();// serviceRrhh.GetDropDownListPersonas().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectMotivo = GetListTipoRenunciaParaSelect();// serviceRrhh.GetDropDownListTipoMotivoRetiro().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectGeneros = GetListGeneroParaSelect(); // serviceRrhh.GetDropDownListTipoGenero().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectNacionalidades = GetListNacionalidadParaSelect();// serviceRrhh.GetDropDownListNacionalidad().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectTipoContrato = GetListTipoContratoParaSelect();// serviceRrhh.GetDropDownListTipoContrato().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectTurno = GetListTurnosParaSelect();// serviceRrhh.GetDropDownListTurnos().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectTipoPlanilla = GetListTipoPlanillaParaSelect();// serviceRrhh.GetDropDownListTipoPlanilla().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectCentroEducativo = GetListCentroEducativoParaSelect();// serviceRrhh.GetDropDownListCentroEducativo().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectIdioma = GetListIdiomaParaSelect();
                ViewBag.SelectCompania = GetListCompaniaParaSelect();// serviceRrhh.GetDropDownListEmpresas().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
            }
        }

        // GET: Persona
        [Authorize(Roles = "rrhh_AccesoListaEmpleados")]
        public ActionResult Index()
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                //ViewBag.SelectTipoPersona = GetListTipoPersonaParaSelect();// contextRrhh.TipoPersona.Where(x=>x.EstadoTipoPersona).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoPersona.ToString() }).ToList();
                ViewBag.SelectPuestos = contextRrhh.CargoLaboral.Where(x=>x.Estado).Select(x => new SelectListItem { Text = x.DescripcionCargoLaboral, Value = x.IdCargoLaboral.ToString() }).ToList();
                ViewBag.SelectGeneros = GetListGeneroParaSelect();// contextRrhh.TipoGenero.Where(x=>x.EstadoTipoGenero).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_TipoGenero.ToString() }).ToList();
                ViewBag.SelectDepartamentos = GetListDepartamentoParaSelect();// contextRrhh.Departament.Where(x => x.status).Select(x => new SelectListItem { Text = x.name, Value = x.idDepartament.ToString() }).ToList();
                ViewBag.SelectAreas = GetListAreaParaSelect();// contextRrhh.Area.Where(x => x.status).Select(x => new SelectListItem { Text = x.name, Value = x.idArea.ToString() }).ToList();
                ViewBag.SelectTipoContrato = GetListTipoContratoParaSelect();
                ViewBag.IdTipoContratoPermanente = GetConfiguracionId("TipoContrato_IdPermanente");
                return View();
            }
        }

        [Authorize(Roles = "rrhh_AccesoListaEmpleados")]
        [HttpGet]
        public ActionResult IndexCandidatos()
        { 

            ViewBag.SelectProfesiones = GetListProfesionParaSelect();
            ViewBag.SelectGeneros = GetListGeneroParaSelect();
            return View();

        }

        [HttpGet]
        public JsonResult GetListaPersonas()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
               
                var IdPersonaContratada = GetConfiguracionId("keyTipoPersonaContratada");
                var listaPersonas = Json(GetListaPersona().Where(x =>x.Estado && x.EstadoContratado && x.Fk_IdTipoPersona== IdPersonaContratada).ToList(), JsonRequestBehavior.AllowGet);
                listaPersonas.MaxJsonLength = Int32.MaxValue;
                return listaPersonas;
            }
        }

        [HttpGet]
        public JsonResult GetListaPersonasInactivas()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var IdPersonaContratada = GetConfiguracionId("keyTipoPersonaContratada");
                var listaPersonas = Json( GetListaPersona().Where(x => x.Estado && !x.EstadoContratado && x.Fk_IdTipoPersona == IdPersonaContratada).ToList(), JsonRequestBehavior.AllowGet);
                listaPersonas.MaxJsonLength = Int32.MaxValue;
                return listaPersonas;
            }
        }

        [HttpGet]
        public JsonResult GetListaCandidatos()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var IdPersonaCandidato = GetConfiguracionId("keyTipoPersonaCandidato");
                var listaPersonas = Json(GetListaPersona().Where(x => x.Estado && !x.EstadoContratado && x.Fk_IdTipoPersona == IdPersonaCandidato).ToList(), JsonRequestBehavior.AllowGet);
                listaPersonas.MaxJsonLength = Int32.MaxValue;
                return listaPersonas;
            }
        }

        

        [Authorize(Roles = "rrhh_AccesoCrearEmpleado")]
        public ActionResult Create()
        {
            
            LoadSelects();
            var correlativo = GetConfiguration<int>("Correlativo_Empleado");
            ViewBag.CargoLaboral_IdParaHistoricoLaboral = GetConfiguracion("CargoLaboral_IdParaHistoricoLaboral");
            return View(new CreatePersonaViewModel { CodigoEmpleado = correlativo, SalarioBase = 0, FechaNacimiento = DateTime.Now, FechaContratacionInicial = DateTime.Now , FechaContratacionFinal=DateTime.Now, Enfermedades=new EnfermedadesPorPersonaViewModel()});

        }

        [HttpPost]
        public ActionResult Create(CreatePersonaViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                //if (!ModelState.IsValid) return Json(new ResponseMessageViewModel { Message = "", Success = false, Title = "" });
                var persona = AutoMapper.Mapper.Map<CrearPersonaWs>(model);
                
                persona.Enfermedades.TipoSangre = model.Enfermedades.TipoSangre;
                persona.Enfermedades.Alergia = model.Enfermedades.Alergia;
                persona.Enfermedades.PadeceAlergia = model.Enfermedades.PadeceAlergia;
                persona.Enfermedades.PadeceEnfermedad = model.Enfermedades.PadeceEnfermedad;
                persona.Enfermedades.Enfermedad = model.Enfermedades.Enfermedad;
                persona.ContactoEmergencia = model.ContactoEmergencia;
                persona.ParentezcoEmergencia = model.ParentezcoEmergencia;
                persona.TelefonoEmergencia = model.TelefonoEmergencia;

                

                persona.IdTipoPersona = Convert.ToInt32(GetConfiguracion("keyTipoPersonaContratada"));
                persona.FechaContratacionFinal = GetConfiguracionId("TipoContrato_IdPermanente") == model.IdTipoContrato ? null : persona.FechaContratacionFinal;
                persona.EstadoContrato = true;
                persona.ContratoEspecial = UserConfigurationManager.ConAccesoContratoEspecial;
                if (model.Fotografia != null)
                {
                    var streamFile = model.Fotografia.InputStream;
                    var memoryStream = new MemoryStream();
                    streamFile.CopyTo(memoryStream);
                    persona.Fotografia = memoryStream.ToArray();
                }
                else
                persona.Fotografia = null;

                persona.Antecedentes = model.AntecedentesPorPersona?.Select(AutoMapper.Mapper.Map<AntecedentesPorPersonaWs>).ToList() ?? new List<AntecedentesPorPersonaWs>();
                persona.Antecedentes.ForEach(x =>
                {
                    x.IdPuesto = x.IdPuesto == 0 ? 1 : x.IdPuesto;
                });
                persona.Referencias = model.ReferenciasLaboralesPorPersona?.Select(AutoMapper.Mapper.Map<ReferenciaPorPersonaWs>).ToList() ?? new List<ReferenciaPorPersonaWs>();
                persona.Parientes = model.ParientesPorPersona?.Select(AutoMapper.Mapper.Map<ParientesPorPersonaWs>).ToList() ?? new List<ParientesPorPersonaWs>();
                persona.Familiares = model.FamiliaresPorPersona?.Select(AutoMapper.Mapper.Map<FamiliaresPorPersonaWs>).ToList() ?? new List<FamiliaresPorPersonaWs>();
                persona.NivelesEducativos = model.NivelesEducativosPorPersona?.Select(AutoMapper.Mapper.Map<NivelEducativoPorPersonaWs>).ToList() ?? new List<NivelEducativoPorPersonaWs>();
              
                persona.Idiomas = model.IdiomasPorPersona?.Select(AutoMapper.Mapper.Map<IdiomasPorPersonaWs>).ToList() ?? new List<IdiomasPorPersonaWs>();
               
                if (model.Documentos != null)
                {
                    persona.Documentos = new List<DocumentosPorPersonaWs>();

                    model.Documentos.ForEach(x =>
                    {
                        var documento = new DocumentosPorPersonaWs { IdDocumento = x.IdDocumento, CreadoPor = User.Identity.Name };
                        if (x.DocumentoAdjunto != null)
                        {
                            var streamFile = x.DocumentoAdjunto.InputStream;
                            var memoryStream = new MemoryStream();
                            streamFile.CopyTo(memoryStream);
                            documento.Adjunto = memoryStream.ToArray();
                        }
                        else
                            documento.Adjunto = null;
                        persona.Documentos.Add(documento);
                    });
                }
                persona.CodigoEmpleado = GetConfiguration<int>("Correlativo_Empleado"); 
                var response = serviceRrhh.CrearPersona(persona);
                if (response.Success)
                {
                    SetConfiguracion("Correlativo_Empleado", (persona.CodigoEmpleado + 1).ToString());
                }

                return Json(new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success }, JsonRequestBehavior.AllowGet);
            }
        }

        [Authorize(Roles = "rrhh_AccesoCrearEmpleado")]
        public ActionResult CreateCandidato()
        {
            LoadSelects();
            return View(new CrearCandidatoViewModel { FechaNacimiento = DateTime.Now, Enfermedades = new EnfermedadesPorPersonaViewModel() });

        }

        [HttpPost]
        public ActionResult CreateCandidato(CrearCandidatoViewModel model)
        {
            ///CREAR CANDIDATO RRHH
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var idCantidatados = GetConfiguracion("keyTipoPersonaCandidato").Split(',');
                var persona = AutoMapper.Mapper.Map<CrearPersonaWs>(model);
                persona.ContratoEspecial = UserConfigurationManager.ConAccesoContratoEspecial;

                persona.Enfermedades.TipoSangre = model.Enfermedades.TipoSangre;
                persona.Enfermedades.PadeceAlergia = model.Enfermedades.PadeceAlergia;
                persona.Enfermedades.Alergia = model.Enfermedades.Alergia;
                persona.Enfermedades.PadeceEnfermedad = model.Enfermedades.PadeceEnfermedad;
                persona.Enfermedades.Enfermedad = model.Enfermedades.Enfermedad;

                persona.ContactoEmergencia = model.ContactoEmergencia;
                persona.ParentezcoEmergencia = model.ParentezcoEmergencia;
                persona.TelefonoEmergencia = model.TelefonoEmergencia;

                if (model.Fotografia != null)
                {
                    var streamFile = model.Fotografia.InputStream;
                    var memoryStream = new MemoryStream();
                    streamFile.CopyTo(memoryStream);
                    persona.Fotografia = memoryStream.ToArray();
                }
                else
                    persona.Fotografia = null;
                persona.Antecedentes = model.AntecedentesPorPersona?.Select(AutoMapper.Mapper.Map<AntecedentesPorPersonaWs>).ToList() ?? new List<AntecedentesPorPersonaWs>();
                persona.Antecedentes.ForEach(x =>
                {
                    x.IdPuesto = x.IdPuesto == 0 ? 1 : x.IdPuesto;
                });
                persona.Referencias = model.ReferenciasLaboralesPorPersona?.Select(AutoMapper.Mapper.Map<ReferenciaPorPersonaWs>).ToList() ?? new List<ReferenciaPorPersonaWs>();
                persona.Parientes = model.ParientesPorPersona?.Select(AutoMapper.Mapper.Map<ParientesPorPersonaWs>).ToList() ?? new List<ParientesPorPersonaWs>();
                persona.Familiares = model.FamiliaresPorPersona?.Select(AutoMapper.Mapper.Map<FamiliaresPorPersonaWs>).ToList() ?? new List<FamiliaresPorPersonaWs>();
                persona.NivelesEducativos = model.NivelesEducativosPorPersona?.Select(AutoMapper.Mapper.Map<NivelEducativoPorPersonaWs>).ToList() ?? new List<NivelEducativoPorPersonaWs>();
                persona.Idiomas = model.IdiomasPorPersona?.Select(AutoMapper.Mapper.Map<IdiomasPorPersonaWs>).ToList() ?? new List<IdiomasPorPersonaWs>();
                persona.IdTipoPersona = Convert.ToInt32(idCantidatados.FirstOrDefault());

                var response = serviceRrhh.CrearPersona(persona);
                TempData["ResponseMessage"] = new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success };
                return Json(new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success }, JsonRequestBehavior.AllowGet);

            }


        }
  

        [HttpGet]
        public JsonResult GetNacionalidad(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var nacionalidad = contextRrhh.Nacionalidad.Find(id);
              
                return Json(nacionalidad.FormatoIdentidad, JsonRequestBehavior.AllowGet);
            }
           
        }

        [HttpGet]
        public JsonResult GetProfesionesByIdNivelEducativo(int id)
        {

            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var profesiones =contextRrhh.Profesiones.Where(x =>x.EstadoProfesiones && x.Fk_IdNivelEducativo == id).Select(c => new { id = c.Pk_IdProfesiones, text = c.Descripcion }).ToList();
                var centrosEducativos = contextRrhh.CentroEducativo.Where(x=>x.EstadoCentroEducativo && x.Fk_IdNivelEducativo==id).Select(c => new { id = c.Pk_IdCentroEducativo, text = c.Nombre }).ToList();
                return Json(new { ListaProfesiones = profesiones, ListaCentros = centrosEducativos }, JsonRequestBehavior.AllowGet);
            }
            
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            using (var servicematenimientos = new SrvRRHH.SrvRecursosHumanosClient())
            {
                var model = servicematenimientos.GetDetallePersonaById(id);

                return PartialView(model);
            }
        }

        [HttpGet]
        public ActionResult DetalleCompuesto(int id)
        {
            using (var servicematenimientos = new SrvRRHH.SrvRecursosHumanosClient())
            {
                var model = servicematenimientos.GetDetalleCompuestoPersonaById(id);
                var otroPuesto =  Convert.ToInt32(GetConfiguracion("CargoLaboral_IdParaHistoricoLaboral"));
                foreach (var antecedente in model.Antecedentes)
                {
                    if(antecedente.IdPuesto == otroPuesto)
                    {
                        antecedente.Puesto = antecedente.DescripcionDeActividades;
                    }
                }

                using(var context = new CoreRecursosHumanosEntities())
                {
                    var IdEstadoAprobado = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralAprobado");
                    model.ConPrestamo = context.Prestamo.Any(x => x.Estado && x.Fk_IdPersona == id && x.Fk_IdEstadoGeneral == IdEstadoAprobado);
                }
                return PartialView(model);
            }
        }

        [HttpGet]
        public ActionResult EditDeduccionesPorPersona(int id)
        {
            using (var servicematenimientos = new SrvRRHH.SrvRecursosHumanosClient())
            {
                ViewBag.IdPersona = id;
                ViewBag.SelectDeducciones = servicematenimientos.GetDeducciones().Select(x => new SelectListItem { Text = $"{x.Descripcion} {x.Leyenda}", Value = x.Pk_IdDeducciones }).ToList();
                return PartialView();
            }
        }

        [HttpGet]
        public JsonResult GetListaDeduccionesPorPersona(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.GetDeduccionByIdPersona(id), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public ActionResult DeshabilitarDeduccionPorPersona(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.DeshabilitarDeduccionAPersonaById(new AccionesDeEstadoPersonasWs { Id = id, ModificadoPor = User.Identity.Name }), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpPost]
        public ActionResult AddDeduccionPorPersona(int idPersona, DeduccionesPorPersonaViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.AddDeduccionAPersona(idPersona, AutoMapper.Mapper.Map<DeduccionesPorPersonaWs>(model)), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            LoadSelects();
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                return View(AutoMapper.Mapper.Map<EditPersonasViewModel>(serviceRrhh.GetEditPersona(id)));
            }
        }

        [HttpGet]
        public ActionResult EditCandidatos(int id)
        {
            LoadSelects();

            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var modelService = serviceRrhh.GetEditPersona(id);
                var model = AutoMapper.Mapper.Map<EditCandidatoViewModel>(modelService);
                return View(model);

            }
        }

        [HttpGet]
        public ActionResult CambiarEstatusRecurso(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                LoadSelects();
                ViewBag.Fk_IdPersona = id;
                var modelo = AutoMapper.Mapper.Map<GetInfoPersonasViewModel>(serviceRrhh.GetInfoPersona(id));
                return View(modelo);

            }
        }

        [HttpPost]
        public ActionResult CambiarEstatusCandidato(CambiarEstatusRecursoViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                model.Fk_IdTipoPersona = Convert.ToInt32(GetConfiguracion("keyTipoPersonaContratada"));
                model.FechaSalida = GetConfiguracionId("TipoContrato_IdPermanente") == model.Fk_IdTipoContrato ? null : model.FechaSalida;
                model.CreadoPor = User.Identity.Name;
                model.ModificadoPor = User.Identity.Name;
                model.FechaModificacion = DateTime.Now;
                model.FechaCreacion = DateTime.Now;
                model.FechaPlanilla = DateTime.Now;
                model.EstadoContrato = true;
                var modelo = AutoMapper.Mapper.Map<CambiarEstatusRecursoWs>(model);
                var response =  serviceRrhh.CambiarEstatusCandidato(modelo);
                return Json(new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult EditCandidatos(EditCandidatoViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var modelo = AutoMapper.Mapper.Map<EditarPersonaWs>(model);

                if (model.Fotografia != null)
                {
                    var streamFile = model.Fotografia.InputStream;
                    var memoryStream = new MemoryStream();
                    streamFile.CopyTo(memoryStream);
                    modelo.Fotografia = memoryStream.ToArray();
                }
                else
                    modelo.Fotografia = null;
                modelo.Antecedentes = model.AntecedentesPorPersona?.Select(AutoMapper.Mapper.Map<AntecedentesPorPersonaWs>).ToList() ?? new List<AntecedentesPorPersonaWs>();
                modelo.Referencias = model.ReferenciasLaboralesPorPersona?.Select(AutoMapper.Mapper.Map<ReferenciaPorPersonaWs>).ToList() ?? new List<ReferenciaPorPersonaWs>();
                modelo.Parientes = model.ParientesPorPersona?.Select(AutoMapper.Mapper.Map<ParientesPorPersonaWs>).ToList() ?? new List<ParientesPorPersonaWs>();
                modelo.Familiares = model.FamiliaresPorPersona?.Select(AutoMapper.Mapper.Map<FamiliaresPorPersonaWs>).ToList() ?? new List<FamiliaresPorPersonaWs>();
                modelo.NivelesEducativos = model.NivelesEducativosPorPersona?.Select(AutoMapper.Mapper.Map<NivelEducativoPorPersonaWs>).ToList() ?? new List<NivelEducativoPorPersonaWs>();
                modelo.Idiomas = model.IdiomasPorPersona?.Select(AutoMapper.Mapper.Map<IdiomasPorPersonaWs>).ToList() ?? new List<IdiomasPorPersonaWs>();
                modelo.Enfermedades.TipoSangre = model.Enfermedades.TipoSangre;
                modelo.Enfermedades.PadeceAlergia = model.Enfermedades.PadeceAlergia;
                modelo.Enfermedades.Alergia = model.Enfermedades.Alergia;
                modelo.Enfermedades.PadeceEnfermedad = model.Enfermedades.PadeceEnfermedad;
                modelo.Enfermedades.Enfermedad = model.Enfermedades.Enfermedad;
                modelo.ContactoEmergencia = model.ContactoEmergencia;
                modelo.ParentezcoEmergencia = model.ParentezcoEmergencia;
                modelo.TelefonoEmergencia = model.TelefonoEmergencia;
                
                var response = serviceRrhh.EditarPersona(modelo);  
                return Json(new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult Edit(EditPersonasViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var modelo = AutoMapper.Mapper.Map<EditarPersonaWs>(model);
                modelo.IdTipoPersona = Convert.ToInt32(GetConfiguracion("keyTipoPersonaContratada"));
                modelo.FechaContratacionFinal = GetConfiguracionId("TipoContrato_IdPermanente") == model.IdTipoContrato ? null : modelo.FechaContratacionFinal;
                if (model.Fotografia != null)
                {
                    var streamFile = model.Fotografia.InputStream;
                    var memoryStream = new MemoryStream();
                    streamFile.CopyTo(memoryStream);
                    modelo.Fotografia = memoryStream.ToArray();
                }
                else  modelo.Fotografia = null;
                var response = serviceRrhh.EditarPersonaContratada(modelo);

                return Json(new ResponseMessageViewModel { Title = response.Title, Message = response.Message, Success = response.Success }, JsonRequestBehavior.AllowGet);
            }
        }


        

        [HttpGet]
        public JsonResult GetContratado(int idTipoPersona)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var idDeTipoContratado = GetConfiguracion("keyTipoPersonaContratada").Split(',');
                return Json(idDeTipoContratado.Any(c => c == idTipoPersona.ToString()), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Informacion(int id)
        {
            using (var servicematenimientos = new SrvRRHH.SrvRecursosHumanosClient())
            {
                ViewBag.IdPersona = id;
                return PartialView();
            }
        }

        [HttpGet]
        public ActionResult InformacionCandidato(int id)
        {
            using (var servicematenimientos = new SrvRRHH.SrvRecursosHumanosClient())
            {
                ViewBag.IdPersona = id;
                return PartialView();
            }
        }

        [HttpGet]
        public JsonResult GetListaNivelesEducativosPorPersona(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.GetNivelesEducativosByIdPersona(id).Select(AutoMapper.Mapper.Map<NivelEducativoPorPersonaViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public JsonResult GetListaFamiliaresPorPersona(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.GetFamiliaresByIdPersona(id).Select(AutoMapper.Mapper.Map<FamiliaresPorPersonaViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public JsonResult GetListaAntecedentesPorPersona(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.GetAntecedentesByIdPersona(id).Select(AutoMapper.Mapper.Map<AntecedentesPorPersonaViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public JsonResult GetListaParientesPorPersona(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.GetParientesByIdPersona(id).Select(AutoMapper.Mapper.Map<ParientesPorPersonaViewModel>).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public JsonResult GetListaIdiomasPorPersona(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = Json(context.IdiomasPorPersona.Where(x => x.Fk_IdPersonas == id && x.EstadoIdiomasPorPersona).Select(x => new IdiomasPorPersonaViewModel { IdIdiomaPorPersona = x.Pk_IdIdiomasPorPersona, IdIdioma = x.Fk_IdIdiomas, Nombre = x.Idiomas.Descripcion, Estado = true }).ToList(), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public JsonResult GetListaReferenciasPorPersona(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                var lista = Json(serviceRrhh.GetReferenciasByIdPersona(id), JsonRequestBehavior.AllowGet);
                lista.MaxJsonLength = Int32.MaxValue;
                return lista;
            }
        }

        [HttpGet]
        public ActionResult CambiarEstadoNivelEducativo(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                return Json(serviceRrhh.CambiarEstadoNivelEducativoById(id), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult CambiarEstadoFamiliares(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                return Json(serviceRrhh.CambiarEstadoFamiliaresById(id), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult CambiarEstadoAntecedentes(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                return Json(serviceRrhh.CambiarEstadoAntecedentesById(id), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult CambiarEstadoParientes(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                return Json(serviceRrhh.CambiarEstadoParientesById(id), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult CambiarEstadoIdiomas(int id)
        {
            using (var contextRrhh = new CoreRecursosHumanosEntities())
            {
                var model = contextRrhh.IdiomasPorPersona.FirstOrDefault(c => c.Pk_IdIdiomasPorPersona == id);
                model.EstadoIdiomasPorPersona = false;
                var resultado = contextRrhh.SaveChanges() > 0;
                return Json(new ResponseMessageViewModel { Message = resultado ? "Se ha ejecutado transacción con exito." : "No se ha detectado cambios.", Success = resultado, Title = "Idioma Eliminado" });
            }

        }

        [HttpGet]
        public ActionResult CambiarEstadoReferencias(int id)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                return Json(serviceRrhh.CambiarEstadoReferenciasById(id), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult _EditNivelEducativo(NivelEducativoPorPersonaViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                ViewBag.SelectNivelEducativo = GetListNivelEducativoParaSelect();
                ViewBag.SelectProfesiones = GetListProfesionesByIdNivelEducativoParaSelec(model.IdNivelEducativo);
                ViewBag.SelectCentroEducativo = GetListCentrosEducativosByIdNivelEducativoParaSelec(model.IdNivelEducativo);
                return PartialView(model);
            }
        }

        [HttpPost]
        public ActionResult _EditFamiliares(FamiliaresPorPersonaViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                ViewBag.SelectParentesco = serviceRrhh.GetDropDownListParentesco().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                return PartialView(model);
            }
        }

        [HttpPost]
        public ActionResult _EditAntecedentesLaborales(AntecedentesPorPersonaViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                ViewBag.SelectMotivo = serviceRrhh.GetDropDownListTipoMotivoRetiro().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectTipoEmpresa = serviceRrhh.GetDropDownListTipoEmpresa().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectPuesto = serviceRrhh.GetDropDownListPuestos().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                
                return PartialView(model);
            }
        }

        [HttpPost]
        public ActionResult _EditParientes(ParientesPorPersonaViewModel model)
        {
            using (var serviceRrhh = new SrvRecursosHumanosClient())
            {
                ViewBag.SelectParentesco = serviceRrhh.GetDropDownListParentesco().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                ViewBag.SelectPersonas = serviceRrhh.GetDropDownListPersonas().Select(x => new SelectListItem { Text = x.Text, Value = x.IdValue.ToString() }).ToList();
                return PartialView(model);
            }
        }

        [HttpPost]
        public ActionResult _EditReferencias(ReferenciasLaboralesPorPersonaViewModel model)
        {
            return PartialView(model);
        }

        [HttpGet]
        public ActionResult _CuentasBancarias(int IdPersona)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var PersonaDb = contexto.Personas.FirstOrDefault(x => x.Pk_IdPersonas == IdPersona);
                var persona = new CuentasBancariasViewModel
                {
                    IdPersona = IdPersona,
                    CodigoEmpleado = PersonaDb.CodigoEmpleado == null ? 0 : (int)PersonaDb.CodigoEmpleado,
                    Persona = PersonaDb.Nombre + " " + PersonaDb.Apellido,
                    CuentasBancarias = PersonaDb.CuentaBancaria.Select(x => new CuentasBancariasDetalleViewModel
                    {
                        IdCuentaBancaria = x.IdCuentaBancaria,
                        IdBanco = x.IdBanco,
                        NumeroCuenta = x.NumeroCuenta,
                        Observacion = x.Observacion,
                        EstadoCuentaBancariaDb = x.EstadoCuentaBancaria
                    }).ToList()
                };

                ViewBag.Bancos = contexto.BancoRRHH.Where(x=>x.EstadoBanco).Select(x => new { id = x.IdBanco.ToString(), text = x.NombreBanco }).ToList();
                return PartialView(persona);
            }

        }

        [HttpPost]
        public JsonResult GuardarCuentasBancarias(CuentasBancariasViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var persona = contexto.Personas.Find(model.IdPersona);
                    if (model.CuentasBancarias == null) { model.CuentasBancarias = new List<CuentasBancariasDetalleViewModel>(); }

                    persona.CuentaBancaria.ToList().ForEach(x => { x.EstadoCuentaBancaria = false; });

                    model.CuentasBancarias.ToList().ForEach(x =>{
                        var cuenta = persona.CuentaBancaria.FirstOrDefault(y => y.IdCuentaBancaria == x.IdCuentaBancaria);
                        if (cuenta != null)
                        {
                            cuenta.EstadoCuentaBancaria = true;
                            cuenta.IdBanco = x.IdBanco;
                            cuenta.NumeroCuenta = x.NumeroCuenta;
                            cuenta.Observacion = x.Observacion;
                            cuenta.ModificadoPor = User.Identity.Name;
                            cuenta.FechaModificacion = DateTime.Now;              
                        }
                        else
                        {
                            contexto.CuentaBancaria.Add(new CuentaBancaria
                            {
                                IdBanco = x.IdBanco,
                                IdPersona = model.IdPersona,
                                NumeroCuenta = x.NumeroCuenta,
                                Observacion = x.Observacion,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                EstadoCuentaBancaria = true
                            });
                        }
                       
                    });
                    return Json(new { Message = "Cuentas bancareas ingresadas exitosamente", Estado = contexto.SaveChanges() > 0 }, JsonRequestBehavior.AllowGet);

                }
                catch (Exception ex)
                {
                    return Json(new { Message = ex.InnerException, Estado = false }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        //[HttpPost]
        //public JsonResult EditNivelEducativo(NivelEducativoPorPersonaViewModel model)
        //{
        //    using (var serviceRrhh = new SrvRecursosHumanosClient())
        //    {
        //        return Json(serviceRrhh.EditarNivelEducativoById(model), JsonRequestBehavior.AllowGet);
        //    }
        //}


        public ActionResult _Documentacion(int IdPersona, int CodigoEmpleado, string Nombre)
        {
            using(var context = new CoreRecursosHumanosEntities())
            {
                ViewBag.ListaTipoDocumento = GetListDocumentosParaSelect();// contexto.Documento.Where(x => x.EstadoDocumentos).Select(x => new DocumentosPorPersonaViewModel { IdDocumento = x.Pk_IdDocumento, Descripcion = x.Descripcion }).ToList();
                var persona = context.Personas.Find(IdPersona);
                return PartialView(new DocumentacionEmpleadoViewModel { IdPersona = IdPersona, Nombre = $"{persona.Nombre} {persona.Apellido}", CodigoEmpleado = persona.CodigoEmpleado??0 });
            }
            

            //ViewBag.ListDocumentos = 
        }

        public JsonResult GetDocumentosPorPersona(int id)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var listDocumentos = contexto.DocumentosPorPersona.Where(x => x.EstadoDocumentosPorPersona && x.Fk_IdPersonas == id).ToList().Select(x => new DocumentosPorPersonaViewModel
                {
                    IdDocumento = x.Fk_IdDocumento,
                    IdDocumentosPorPersona = x.Pk_IdDocumentosPorPersona,
                    Descripcion = x.Documento1.Descripcion,
                    NombreArchivo = x.Content_Type,
                    //Imagen = string.Format("data:image/gif;base64,{0}", Convert.ToBase64String(x.Documento ?? new byte[byte.MinValue]))
                }).ToList();
                var json = Json(listDocumentos, JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;

                return json;
            }
        }

        [HttpPost]
        public ActionResult GuardarDocumentoPorPersona(DocumentosPorPersonaViewModel model)
        {
            var streamFile = model.DocumentoAdjunto.InputStream;
            var memoryStream = new MemoryStream();
            streamFile.CopyTo(memoryStream);

            var modeldb = new DocumentosPorPersona
            {
                Fk_IdDocumento = model.IdDocumento,
                Fk_IdPersonas = model.IdPersona,
                Documento = memoryStream.ToArray(),
                Content_Type = model.DocumentoAdjunto.FileName,
                CreadoPor = User.Identity.Name,
                ModificadoPor = User.Identity.Name,
                FechaCreacion = DateTime.Now,
                FechaModificacion = DateTime.Now,
                EstadoDocumentosPorPersona = true,

            };

            using (var context = new CoreRecursosHumanosEntities())
            {
                context.DocumentosPorPersona.Add(modeldb);
                if (context.SaveChanges() > 0)
                {
                    return Json(new { Estado = true, Message = "Actualizado Exitosamente" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Estado = false, Message = "Error de red" }, JsonRequestBehavior.AllowGet);
                }

            }
        }

        public ActionResult DeshabilitarDocumentoPorPersona(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.DocumentosPorPersona.Find(id);
                model.EstadoDocumentosPorPersona = false;
                if (context.SaveChanges() > 0) return Json(new { Estado = true, Message = "Eliminado Exitosamente" }, JsonRequestBehavior.AllowGet);
                else return Json(new { Estado = false, Message = "Error de red" }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public JsonResult GuardarDocumentacion(DocumentacionEmpleadoViewModel model)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                try
                {
                    var ModelDb = contexto.DocumentosPorPersona.Where(x => x.EstadoDocumentosPorPersona && x.Fk_IdPersonas == model.IdPersona).ToList();

                    ModelDb.ForEach(x =>
                    {
                        if (!model.Documentos?.Any(i => i.IdDocumento == x.Fk_IdDocumento) ?? true)
                        {
                            x.EstadoDocumentosPorPersona = false;
                            x.ModificadoPor = User.Identity.Name;
                            x.FechaModificacion = DateTime.Now;
                        }
                        else
                        {
                            var modelDocumentoPorPersona = model.Documentos.FirstOrDefault(i => i.IdDocumento == x.Fk_IdDocumento);
                            modelDocumentoPorPersona.EstadoDocumento = true;
                        }
                    });


                    model.Documentos?.Where(x => !x.EstadoDocumento).ToList().ForEach(x =>
                    {
                        contexto.DocumentosPorPersona.Add(new DocumentosPorPersona
                        {
                            Fk_IdDocumento = x.IdDocumento,
                            Fk_IdPersonas = model.IdPersona,
                            CreadoPor = User.Identity.Name,
                            FechaCreacion = DateTime.Now,
                            ModificadoPor = User.Identity.Name,
                            FechaModificacion = DateTime.Now,
                            EstadoDocumentosPorPersona = true
                        });
                    });
                    if (contexto.SaveChanges() > 0)
                    {
                        return Json(new { Estado = true, Message = "Actualizado Exitosamente" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Estado = false, Message = "Error de red" }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Estado = false, Message = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public JsonResult DownloadAttachment(int id)
        {
           using (var context = new CoreRecursosHumanosEntities())
            {
                var doc = context.DocumentosPorPersona.Find(id);
                TempData["ArchivoSource"] = doc.Documento;
                TempData["FileName"] = doc.Content_Type;
                return Json(true, JsonRequestBehavior.AllowGet);
            }
 
        }


        #region Carga Masiva

        [Authorize(Roles = "rrhh_AccesoCargaMasivaEmpleado")]
        public ActionResult CreateContratadosMasivo()
        {
            LoadSelects();
            return View();
        }

        [HttpPost]
        public JsonResult CrearCargaMasivo(HttpPostedFileBase File)
        {
            try
            {
                var direccionDelArchivoTemporal = Server.MapPath(ConfigurationManager.AppSettings["DirectoryPathTemporary"] + File.FileName);
                File.SaveAs(direccionDelArchivoTemporal);
                using (var connectionOleDb = new OleDbConnection(string.Format(ConfigurationManager.ConnectionStrings["ExcelConnectionString"].ConnectionString, direccionDelArchivoTemporal, "Yes")))
                {
                    connectionOleDb.Open();
                    var dataTableInformacionCargada = new DataTable();
                    var nombreTablaALeer = connectionOleDb.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null)?.Rows[0]["TABLE_NAME"].ToString() ?? "";
                    new OleDbDataAdapter(new OleDbCommand($"select * from [{nombreTablaALeer}]", connectionOleDb)).Fill(dataTableInformacionCargada);
                    connectionOleDb.Close();
                    System.IO.File.Delete(direccionDelArchivoTemporal);

                    var ListaEstadoCivil = GetListEstadoCivil();
                    var ListaNacionalidad = GetListNacionalidad();
                    var ListaGenero = GetListTipoGenero();
                    var ListaTurno = GetListTurno();
                    var ListaPuesto = GetListPuesto();
                    var ListaTipoContrato = GetListTipoContrato();
                    var ListaTipoPlanilla = GetListTipoPlanilla();
                    var ListaCompania = GetListCompania();
                    var listData = dataTableInformacionCargada.Rows.Cast<DataRow>().ToList().Select(x => new CreatePersonaViewModel
                    {
                        Nombre = x.GetTextFromRow("Nombres"),
                        Apellido = x.GetTextFromRow("Apellidos"),
                        FechaNacimiento = x.GetDataRowValue<DateTime>("Fecha Nacimiento") ?? DateTime.Now,
                        NumeroIdentidad = x.GetTextFromRow("Nro# Identidad"),

                        IdNacionalidad = ListaNacionalidad.FirstOrDefault(z => z.Descripcion.IndexOf(x.GetTextFromRow("Nacionalidad"), StringComparison.OrdinalIgnoreCase) >= 0)?.Id ?? 0,
                        IdGenero = ListaGenero.FirstOrDefault(z => z.Descripcion.Substring(0, 1) == x.GetTextFromRow("Genero"))?.Id ?? 0,
                        IdEstadoCivil = ListaEstadoCivil.FirstOrDefault(z => z.Descripcion.IndexOf(x.GetTextFromRow("Estado Civil"), StringComparison.OrdinalIgnoreCase) >= 0)?.Id ?? 0,
                        IdTurno = string.IsNullOrEmpty(x.GetTextFromRow("Turno")) ? 0 : ListaTurno.FirstOrDefault(z => z.Descripcion.IndexOf(x.GetTextFromRow("Turno"), StringComparison.OrdinalIgnoreCase) >= 0 && z.Descripcion.IndexOf(x.GetTextFromRow("Tipo Planilla"), StringComparison.OrdinalIgnoreCase) >= 0)?.Id ?? 0,
                        IdPuesto = ListaPuesto.FirstOrDefault(z => z.DescripcionCargoLaboral.IndexOf(x.GetTextFromRow("Puesto"), StringComparison.OrdinalIgnoreCase) >= 0)?.Id ?? 0,
                        IdTipoContrato = ListaTipoContrato.FirstOrDefault(z => z.Descripcion.IndexOf(x.GetTextFromRow("Tipo Contrato"), StringComparison.OrdinalIgnoreCase) >= 0)?.Id ?? 0,
                        IdTipoPanilla = ListaTipoPlanilla.FirstOrDefault(z => z.Descripcion.IndexOf(x.GetTextFromRow("Tipo Planilla"), StringComparison.OrdinalIgnoreCase) >= 0)?.Id ?? 0,
                        IdCompania = ListaCompania.FirstOrDefault(z => z.NombreCompania.IndexOf(x.GetTextFromRow("Compania"), StringComparison.OrdinalIgnoreCase) >= 0)?.IdCompaniaRRHH ?? 0,

                        TelefonoMovil = x.GetTextFromRow("Telefono Movil"),
                        Direccion = x.GetTextFromRow("Direccion"),
                        CodigoEmpleado = x.GetDataRowValue<int>("Codigo Empleado") ?? 0,
                        FechaContratacionInicial = x.GetDataRowValue<DateTime>("Fecha de Contratacion") ?? DateTime.Now,
                        FechaContratacionFinal = x.GetDataRowValue<DateTime>("Fecha de Contratacion Final"),
                        SalarioBase = x.GetDataRowValue<decimal>("Sueldo Base") ?? 0.00m
                    }).ToList();

                    listData = listData.Where(z => !string.IsNullOrEmpty(z.Nombre)).ToList();

                    var listJson = Json(listData, JsonRequestBehavior.AllowGet);
                    listJson.MaxJsonLength = Int32.MaxValue;
                    return listJson;
                }

            }
            catch (Exception ex)
            {
                return Json(new { Cargada = false, Mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GuardarCargaMasiva(List<CreatePersonaViewModel> listEmpleados)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var ListaDeduccionesAutomaticas = contexto.Deducciones.Where(z => z.EstadoDeduccion && z.AsignacionAutomaticaAEmpleado).ToList();
                var ListaIngresoAutomaticas = contexto.Ingresos.Where(z => z.EstadoIngreso && z.AsignacionAutomaticaAEmpleado).ToList();


                var listRespuesta = (new[] { new { Estado = true, Message = "", Identidad = "" } }).ToList();
                listRespuesta.RemoveAt(0);
                listEmpleados.ForEach(x =>
                {
                    try
                    {
                        if (contexto.Personas.Any(y => y.NumeroIdentidad == x.NumeroIdentidad && y.EstadoPersona))
                        {
                            listRespuesta.Add(new { Estado = false, Message = "Empleado ya existe en la base de datos", Identidad = x.NumeroIdentidad });
                        }
                        else
                        {
                            var modelPersona = new Personas
                            {
                                Nombre = x.Nombre,
                                Apellido = x.Apellido,
                                FechaNacimiento = x.FechaNacimiento,
                                FechaContratacion = x.FechaContratacionInicial,
                                Fk_IdNacionalidad = x.IdNacionalidad,
                                NumeroIdentidad = x.NumeroIdentidad,
                                Fk_IdTipoGenero = x.IdGenero,
                                Fk_IdEstadoCivil = x.IdEstadoCivil,
                                TelefonoMovil = x.TelefonoMovil,
                                Direccion = x.Direccion,
                                Fk_IdPuesto = x.IdPuesto,
                                CodigoEmpleado = x.CodigoEmpleado,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                EstadoPersona = true,
                                EstadoContrato = true,
                                Fk_IdTipoPersona = GetConfiguracionId("keyTipoPersonaContratada"),
                                ContratoEspecial = UserConfigurationManager.ConAccesoContratoEspecial

                            };

                            modelPersona.HistoricoEmpresaPorPersonas.Add(new HistoricoEmpresaPorPersonas
                            {
                                Fk_IdCompañia = x.IdCompania,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                EstadoHistoricoEmpresaPorPersonas = true,

                            });

                            modelPersona.HistoricoContratoPorPersona.Add(new HistoricoContratoPorPersona
                            {
                                Fk_IdTipoContrato = x.IdTipoContrato,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                EstadoHistoricoContratoPorPersona = true,
                                FechaInicio = x.FechaContratacionInicial,
                                FechaFinal = x.FechaContratacionFinal,
                            });

                            modelPersona.HistoricoTurnoPorPersona.Add(new HistoricoTurnoPorPersona
                            {
                                Fk_IdTurno = x.IdTurno,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                EstadoHistoricoTurnoPorPersona = true
                            });

                            modelPersona.HistoricoPuestoPorPersona.Add(new HistoricoPuestoPorPersona
                            {
                                Fk_IdPuesto = x.IdPuesto,
                                FechaInicio = x.FechaContratacionInicial,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                EstadoHistorialPuestoPorPersona = true
                            });

                            modelPersona.HistoricoSueldoPorPersona.Add(new HistoricoSueldoPorPersona
                            {
                                Fk_IdTipoPlanilla = x.IdTipoPanilla,
                                Monto = x.SalarioBase,
                                FechaPlanilla = x.FechaContratacionInicial,
                                MontoPorHora = (x.SalarioBase / 30) / 8,
                                CreadoPor = User.Identity.Name,
                                FechaCreacion = DateTime.Now,
                                ModificadoPor = User.Identity.Name,
                                FechaModificacion = DateTime.Now,
                                EstadoHistoricoSueldoPorPesona = true
                            });

                            ListaDeduccionesAutomaticas.ForEach(z =>
                            {
                                modelPersona.DeduccionesPorPersona.Add(new DeduccionesPorPersona
                                {
                                    Fk_IdDeduccion = z.Pk_IdDeducciones,
                                    CreadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    ModificadoPor = User.Identity.Name,
                                    FechaModificacion = DateTime.Now,
                                    EstadoDeduccionesPorPersona = true
                                });
                            });

                            ListaIngresoAutomaticas.ForEach(z =>
                            {
                                modelPersona.IngresosPorPersona.Add(new IngresosPorPersona
                                {
                                    Fk_IdIngresos = z.Pk_IdIngresos,
                                    CreadoPor = User.Identity.Name,
                                    FechaCreacion = DateTime.Now,
                                    ModificadoPor = User.Identity.Name,
                                    FechaModificacion = DateTime.Now,
                                    EstadoIngresosPorPersona = true
                                });
                            });



                            contexto.Personas.Add(modelPersona);
                            contexto.SaveChanges();
                            listRespuesta.Add(new { Estado = true, Message = "", Identidad = x.NumeroIdentidad });
                        }
                    }
                    catch (Exception ex)
                    {
                        listRespuesta.Add(new { Estado = false, Message = ex.Message, Identidad = x.NumeroIdentidad });
                    }
                });
                return Json(listRespuesta, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Reportes
        [HttpPost]
        public ActionResult GetReportePdfPersonas(int[] List)
        {
            var report = new PersonasReport();
            report.ConfigureDatasource(List);

            TempData["CrystalReportSource"] = report.GetReportStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            return Json(List.Any(), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult GetReporteExcelPersonas(int[] List)
        {
            var report = new PersonasReport();
            report.ConfigureDatasource(List);

            TempData["CrystalReportSource"] = report.GetReportStream(CrystalDecisions.Shared.ExportFormatType.Excel);
            return Json(List.Any(), JsonRequestBehavior.AllowGet);


        }

        [HttpPost]
        public ActionResult GetReportePdfCandidatos(int[] List)
        {
            var report = new CandidatosReport();
            report.ConfigureDatasource(List);

            TempData["CrystalReportSource"] = report.GetReportStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            return Json(List.Any(), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult GetReporteExcelCandidatos(int[] List)
        {
            var report = new CandidatosReport();
            report.ConfigureDatasource(List);


            TempData["CrystalReportSource"] = report.GetReportStream(CrystalDecisions.Shared.ExportFormatType.Excel);
            return Json(List.Any(), JsonRequestBehavior.AllowGet);


        }

        [HttpPost]
        public ActionResult GetRptConstanciaEmpleo(int IdPersona)
        {
            var report = new ConstanciaEmpleoReport();
            report.ConfigureDatasource(IdPersona);

            TempData["CrystalReportSource"] = report.GetReportStream(ExportFormatType.PortableDocFormat);
            return Json(true, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult GetRptExpedientePersonal(int IdPersona)
        {
            var report = new ExpedientePersonalReport();
            report.ConfigureDatasource(IdPersona);

            TempData["CrystalReportSource"] = report.GetReportStream(ExportFormatType.PortableDocFormat);
            return Json(true, JsonRequestBehavior.AllowGet);
        }
        #endregion




        [HttpPost]
        public JsonResult DesactivarEmpleado(int IdPersona)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var persona = context.Personas.Find(IdPersona);
                var contrato = persona.HistoricoContratoPorPersona.FirstOrDefault(x => x.EstadoHistoricoContratoPorPersona);

                context.RetirosPorEmpleado.Add(new RetirosPorEmpleado
                {
                    Fk_IdEmpleado = IdPersona,
                    Fk_IdHistoricoContratoPorPersona = contrato.Pk_IdHistoricoContratoPorEmpleado,
                    Fk_IdTipoMotivoRetiro = GetConfiguracionId("TipoMotivoRetiro_IdSuspensionTemporal"),// model.IdTipoRetiro,
                    DiasPreaviso = 0,
                    Motivo = "Inhabilitando empleado.",
                    FechaFinalContrato = DateTime.Now,
                    Estado = true,
                    CreadoPor = User.Identity.Name,
                    ModificadoPor = User.Identity.Name,
                    FechaCreacion = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                });
                persona.EstadoContrato = false;
                var resultado = context.SaveChanges() > 0;
                return MensajeRespuesta(resultado, "Inhabilitar empleado", resultado ? "Guardado Exitosamente" : "Error al Guardar");
            }
        }

        [HttpPost]
        public JsonResult ActivarPersona(int IdPersona)
        {
            using (var context = new DB.CoreRecursosHumanosEntities())
            {
                var empleado = context.Personas.Find(IdPersona);
                empleado.EstadoContrato = true;
                empleado.EstadoPersona = true;

                var result = context.SaveChanges() > 0;
                return MensajeRespuesta(result, "Reactivar Empleado", result ? "Empleado Re-Activado exitosamente" : "Error al Reactivar");
            }
        }







    }
}