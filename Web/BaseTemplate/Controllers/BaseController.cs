using BaseTemplate.Helpers;
using BaseTemplate.Models.Multilanguage;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using BaseTemplate.DB;
using BaseTemplate.Models.Base;
using BaseTemplate.Models.Area;
using BaseTemplate.Models.Departamento;
using BaseTemplate.Models.Bancos;
using BaseTemplate.Models.Idiomas;
using BaseTemplate.Models.Biometrico;
using System.Globalization;
using System.IO;
using BaseTemplate.Models.Feriados;
using iTextSharp.text.pdf;
using BaseTemplate.Models.Notificaciones;
using BaseTemplate.Models.EstadoCivil;
using BaseTemplate.Models.Nacionalidad;
using BaseTemplate.Models.TipoGenero;
using BaseTemplate.Models.Turno;
using BaseTemplate.Models.CargoLaboral;
using BaseTemplate.Models.TipoContrato;
using BaseTemplate.Models.TipoPlanilla;
using BaseTemplate.Models.Persona;
using BaseTemplate.Common;
using System.Web.Helpers;
using System.ComponentModel;
using BaseTemplate.Reportes.Planilla;
using CrystalDecisions.Shared;
using System.Net.Mail;
using BaseTemplate.App_Service.EmailService;
using System.Threading.Tasks;

namespace BaseTemplate.Controllers
{
    public class BaseController : Controller
    {
        public UserConfigurationManager UserConfigurationManager = new UserConfigurationManager();
        protected override IAsyncResult BeginExecuteCore(AsyncCallback callback, object state)
        {
            //Localization in Base controller:

            //string language = (string)RouteData.Values["language"] ?? "de";
            //string culture = (string)RouteData.Values["culture"] ?? "DE";


            //Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(string.Format("{0}-{1}", language, culture));
            //Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(string.Format("{0}-{1}", language, culture));

            CultureInfo en = new CultureInfo("es-ES", true)
            {
                NumberFormat = {
                    NumberDecimalSeparator =".",
                   CurrencyDecimalDigits=2,
                   NumberDecimalDigits = 2,

                   NumberGroupSeparator=",",
                   CurrencyGroupSeparator=",",
                   PerMilleSymbol=","

                },
            };
            Thread.CurrentThread.CurrentCulture = en;
            Thread.CurrentThread.CurrentUICulture = en;
            return base.BeginExecuteCore(callback, state);
        }

        public BaseController()
        {
            UserConfigurationManager = new UserConfigurationManager();
        }


        public JsonResult EsContratoPermanente(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return Json(GetConfiguracionId("TipoContrato_IdPermanente") == id, JsonRequestBehavior.AllowGet);
            }
        }

        public string Capitalize(string cadena)
        {
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            return textInfo.ToTitleCase(cadena);
        }

        public bool ExisteCodigoEmpleado(int cod)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Personas.Any(x => x.EstadoContrato && x.CodigoEmpleado == cod);
            }
        }

        public void ActualizarEstadoPrestamo(int idPrestamo)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var prestamo = context.Prestamo.Find(idPrestamo);
                var Saldo = prestamo.MontoTotalAPagar - prestamo.DetallePrestamo.Where(x => x.Estado).ToList().Sum(x => x.Monto);
                if (Saldo <= 0)
                {
                    prestamo.Fk_IdEstadoGeneral = GetConfiguracionId("EstadoGeneral_IdEstadoGeneralCompletado");
                }
                context.SaveChanges();
            }
        }

        public DateTime RedondeoHorasExtras(DateTime Fecha)
        {
            Fecha = Fecha.AddSeconds(-(Fecha.Second));
            int ValorRedondeoHoras = ConfiguracionesManager.GetConfiguracionId("CifraRedondeoRegistroEntradaSalida");
            return Fecha.Minute <= ValorRedondeoHoras ? Fecha.AddMinutes(-(Fecha.Minute)) : Fecha.AddMinutes((60) - Fecha.Minute);
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////Mensajes Respuesta
        #region Respuesta Mensajes


        public ResponseMessageViewModel Respuesta(bool result, string TitleKey, string messageKey)
        {
            return new ResponseMessageViewModel
            {
                Title = TitleKey,
                Success = result,
                Message = messageKey,
            };
        }

        public ResponseMessageViewModel Respuesta(bool result, int Id, string TitleKey, string messageKey)
        {
            return new ResponseMessageViewModel
            {
                Title = TitleKey,
                Success = result,
                Message = messageKey,
                Id = Id
            };
        }

        public JsonResult MensajeRespuesta(bool result, string TitleKey, string messageKey)
        {
            return Json(Respuesta(result, TitleKey, messageKey), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MensajeCrear(bool result)
        {
            return Json(result ? Respuesta(true, "Crear Nuevo", "Guardado Satisfactoriamente") : Respuesta(false, "Crear Nuevo", "Error al guardar"), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MensajeEditar(bool result)
        {
            return Json(result ? Respuesta(true, "Editar registro", "Guardado Satisfactoriamente") : Respuesta(false, "Editar Registro", "Error al guardar"), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MensajeDeshabilitado(bool result)
        {
            return Json(result ? Respuesta(true, "Deshabilitar", "Deshabilitado Satisfactoriamente") : Respuesta(false, "Deshabilitar", "Error al deshabilitar"), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MensajeRegistroExistente()
        {
            return Json(Respuesta(false, "Registro Existente", "El registro ya existe en la base de datos"), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MensajeException(Exception e)
        {
            return Json(Respuesta(false, "Error", e.InnerException?.Message ?? e.Message), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MensajeCrearParaSelect(bool result, int Id, string Descripcion)
        {
            return Json(result ? Respuesta(true, Id, Descripcion, "Guardado Satisfactoriamente") : Respuesta(false, Descripcion, "Error al guardar"), JsonRequestBehavior.AllowGet);
        }


        #endregion


        #region Configuraciones


        /// ////////CONFIGURACIONES

        public T GetType<T>(object customObject)
        {

            var converter = TypeDescriptor.GetConverter(typeof(T));

            return (T)converter.ConvertFrom(customObject);

        }

        public T GetConfiguration<T>(string llave)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    return GetType<T>(context.Configuraciones.FirstOrDefault(x => x.Llave == llave).ValorLlave);
                }
            }
            catch (Exception ex)
            {

                return default(T);

            }
        }

        public int GetConfiguracionId(string llave)
        {
            return GetConfiguration<int>(llave);
        }


        public string GetConfiguracion(string llave)
        {
            return GetConfiguration<string>(llave);
        }

        public void SetConfiguracion(string llave, string valorLlave)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Configuraciones.FirstOrDefault(x => x.Llave == llave);
                model.ValorLlave = valorLlave;
                context.SaveChanges();
                //context.SetConfigurationValueOfApplication(MemoryLoaderManager.CurrentIdAplicacion, llave, valorLlave);
            }
        }

        public void SetConfiguracion(string llave, int valorLlave)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Configuraciones.FirstOrDefault(x => x.Llave == llave);
                model.ValorLlave = valorLlave.ToString();
                context.SaveChanges();
            }
        }

        public int GetCorrelativo(string llave)
        {
            return GetConfiguracionId(llave);

        }


        public void SumarCorrelativo(string llave)
        {
            SetConfiguracion(llave, GetConfiguracionId(llave) + 1);
        }

        #endregion


        #region Cargar Listas

        public List<ListarPersonaViewModel> GetListaPersona()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Personas.Where(x => x.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial).Select(AutoMapper.Mapper.Map<ListarPersonaViewModel>).ToList();
            }

        }


        public List<ListarEstadoCivilViewModel> GetListEstadoCivil()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.EstadoCivil
                    .Where(x => x.EstadoEstadoCivil)
                    .Select(x => new ListarEstadoCivilViewModel { Id = x.Pk_IdEstadoCivil, Descripcion = x.Descripcion })
                    .ToList();
            }
        }

        public List<ListarNacionalidadViewModel> GetListNacionalidad()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Nacionalidad
                    .Where(x => x.EstadoNacionalidad)
                    .Select(x => new ListarNacionalidadViewModel { Id = x.Pk_IdNacionalidad, Descripcion = x.Descripcion })
                    .ToList();
            }
        }

        public List<ListarTipoGeneroViewModel> GetListTipoGenero()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoGenero.Where(x => x.EstadoTipoGenero).Select(x => new ListarTipoGeneroViewModel { Descripcion = x.Descripcion, Id = x.Pk_TipoGenero }).ToList();
            }
        }

        public List<ListarTurnoViewModel> GetListTurno()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                //var ListaIdTurno =  GetConfiguracion("Turno_KeysASeleccionarParaEmpleado").Split(',').Select(x => Convert.ToInt32(x)).ToList();
                //return context.Turno.Where(x => x.EstadoTurno && ListaIdTurno.Any(z=>z==x.Pk_IdTurno)).Select(x => new ListarTurnoViewModel { Descripcion = x.Descripcion, Id = x.Pk_IdTurno }).ToList();

                return context.Turno.Where(x => x.EstadoTurno).Select(x => new ListarTurnoViewModel { Descripcion = x.Descripcion, Id = x.Pk_IdTurno }).ToList();
            }
        }

        public List<ListCargoLaboralViewModel> GetListPuesto()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.CargoLaboral.Where(x => x.Estado).Select(x => new ListCargoLaboralViewModel { DescripcionCargoLaboral = x.DescripcionCargoLaboral, Id = x.IdCargoLaboral }).ToList();
            }
        }

        public List<ListarTipoContratoViewModel> GetListTipoContrato()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoContrato.Where(x => x.EstadoTipoContrato).Select(x => new ListarTipoContratoViewModel { Descripcion = x.Descripcion, Id = x.Pk_IdTipoContrato }).ToList();
            }
        }

        public List<ListarTipoPlanillaViewModel> GetListTipoPlanilla()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoPlanilla.Where(x => x.EstadoTipoPlanilla).Select(x => new ListarTipoPlanillaViewModel { Descripcion = x.Descripcion, Id = x.Pk_IdTipoPlanilla }).ToList();
            }
        }

        public List<ListarBiometricoViewModel> GetListBiometrico()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Biometrico
                    .Where(x => x.EstadoBiometrico)
                    .Select(x => new ListarBiometricoViewModel { Id = x.Pk_IdBiometrico, CodigoBiometrico = x.CodigoBiometrico, Descripcion = x.Descripcion })
                    .ToList();
            }
        }

        public List<ListCompaniaViewModel> GetListCompania()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.CompaniaRRHH
                    .Where(x => x.Estado)
                    .Select(AutoMapper.Mapper.Map<ListCompaniaViewModel>)
                    .ToList();
            }
        }

        public List<ListAreaGeneralViewModel> GetListArea()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var lista = context.Area
                    .Where(x => x.status)
                    .Select(AutoMapper.Mapper.Map<ListAreaGeneralViewModel>)
                    .ToList();
                return lista;
            }
        }

        public List<ListDeptoGeneralViewModel> GetListDepartamento()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Departament
                    .Where(x => x.status)
                    .Select(AutoMapper.Mapper.Map<ListDeptoGeneralViewModel>)
                    .ToList();
            }
        }

        public List<ListBancosViewModel> GetListBancos()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return contexto.BancoRRHH.Where(x => x.EstadoBanco).Select(x => new ListBancosViewModel { IdBanco = x.IdBanco, Banco = x.NombreBanco }).ToList();
            }
        }

        public List<ListarIdiomaViewModel> GetListIdioma()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Idiomas.Where(x => x.EstadoIdiomas).Select(x => new ListarIdiomaViewModel { Descripcion = x.Descripcion, Id = x.Pk_IdIdiomas }).ToList();
            }
        }

        #endregion


        #region Listas Para Select

        public List<SelectListItem> GetListTipoRegistroParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoRegistroDiario.Where(x => x.Estado).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoRegistroDiario.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoRegistroParaSelectEnVentanaDeResumenHorasTrabajadas()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var ListaId = GetConfiguracion("TipoRegistroDiario_KeysIdSeleccionables").Split(',').Select(x => Convert.ToInt32(x)).ToList();
                return context.TipoRegistroDiario.Where(x => x.Estado && ListaId.Any(z => z == x.Pk_IdTipoRegistroDiario)).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoRegistroDiario.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListEstadoCivilParaSelect()
        {
            return GetListEstadoCivil().Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Descripcion }).ToList();
        }

        public List<SelectListItem> GetListNacionalidadParaSelect()
        {
            return GetListNacionalidad().Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Descripcion }).ToList();
        }

        public List<SelectListItem> GetListTipoContratoParaSelect()
        {
            return GetListTipoContrato().Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Descripcion }).ToList();
        }

        public List<SelectListItem> GetListTurnosParaSelect()
        {
            return GetListTurno().Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Descripcion }).ToList();
        }


        public List<SelectListItem> GetListBiometricoParaSelect()
        {
            return GetListBiometrico().Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.CodigoBiometrico + " | " + x.Descripcion
            }).ToList();
        }

        public List<SelectListItem> GetListTipoPersonaParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoPersona.Where(x => x.EstadoTipoPersona).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoPersona.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListPuestoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.CargoLaboral.Where(x => x.Estado).Select(x => new SelectListItem { Text = x.DescripcionCargoLaboral + "/" + x.Departament.name + "/" + x.Departament.Area.name, Value = x.IdCargoLaboral.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListCentroEducativoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.CentroEducativo.Where(x => x.EstadoCentroEducativo).Select(x => new SelectListItem { Text = x.Nombre, Value = x.Pk_IdCentroEducativo.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListIdiomaParaSelect()
        {

            return GetListIdioma().Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Id.ToString() }).ToList();

        }

        public List<SelectListItem> GetListNivelEducativoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.NivelEducativo.Where(x => x.EstadoNivelEducativo ?? false).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdNivelEducativo.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListGeneroParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoGenero.Where(x => x.EstadoTipoGenero).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_TipoGenero.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListDepartamentoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Departament.Where(x => x.status).Select(x => new SelectListItem { Text = x.name, Value = x.idDepartament.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListAreaParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Area.Where(x => x.status).Select(x => new SelectListItem { Text = x.name, Value = x.idArea.ToString() }).ToList();
            }
        }


        public List<SelectListItem> GetListProfesionParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Profesiones.Where(x => x.EstadoProfesiones).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdProfesiones.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListCompaniaParaSelect()
        {

            return GetListCompania().Select(x => new SelectListItem { Text = x.NombreCompania, Value = x.IdCompaniaRRHH.ToString() }).ToList();

        }

        public List<SelectListItem> GetListProfesionesByIdNivelEducativoParaSelec(int idNivel)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Profesiones.Where(x => x.EstadoProfesiones && x.Fk_IdNivelEducativo == idNivel).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdProfesiones.ToString() }).ToList();
                // var centrosEducativos = contextRrhh.CentroEducativo.Where(x => x.EstadoCentroEducativo && x.Fk_IdNivelEducativo == id).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdProfesiones.ToString() }).ToList();
                // return context.Profesiones.Where(x => x.EstadoProfesiones).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdProfesiones.ToString() }).ToList();
            }
        }
        public List<SelectListItem> GetListCentrosEducativosByIdNivelEducativoParaSelec(int idNivel)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {

                return context.CentroEducativo.Where(x => x.EstadoCentroEducativo && x.Fk_IdNivelEducativo == idNivel).Select(x => new SelectListItem { Text = x.Nombre, Value = x.Pk_IdCentroEducativo.ToString() }).ToList();

            }
        }

        public List<SelectListItem> GetListDocumentosParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.Documento.Where(x => x.EstadoDocumentos).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdDocumento.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoPermisoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoPermiso.Where(x => x.Estado).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoPermiso.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoPlanillaParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoPlanilla.Where(x => x.EstadoTipoPlanilla).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoPlanilla.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListEmpleadoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var IdPersonaContratada = GetConfiguracionId("keyTipoPersonaContratada");
                return context.Personas.Where(x => x.ContratoEspecial == UserConfigurationManager.ConAccesoContratoEspecial && x.EstadoContrato && x.EstadoPersona && x.Fk_IdTipoPersona == IdPersonaContratada).Select(x => new SelectListItem { Text = x.CodigoEmpleado + " | " + x.Nombre + " " + x.Apellido, Value = x.Pk_IdPersonas.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoEmpresaParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {

                return context.TipoEmpresa.Where(x => x.EstadoTipoEmpresa).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoEmpresa.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListParentescoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {

                return context.TipoParentesco.Where(x => x.EstadoTipoParentesco).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoParentesco.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoRenunciaParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoMotivoRetiro.Where(x => x.EstadoTipoMotivoRetiro).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoMotivoRetiro.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoPrestamoParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoPrestamo.Where(x => x.Estado).Select(x => new SelectListItem { Text = x.DescripcionTipoPrestamo, Value = x.Pk_TipoPrestamo.ToString() }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoDemandaParaSelect()
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                return context.TipoDemanda.Where(x => x.Estado).Select(x => new SelectListItem { Text = x.Descripcion, Value = x.Pk_IdTipoDemanda.ToString() }).ToList();
            }
        }


        #endregion

        //////MULTILENGUAJE

        #region MultiLenguaje


        public ActionResult GetLanguages()
        {
            var listaLanguageViewModel = new List<ListLanguageViewModel>();
            //var idSelectedlanguage = Convert.ToInt32(Request.Cookies["idLanguage"]?.Value ?? ConfigurationManager.AppSettings["IdDefaultLanguage"]);
            //MemoryLoaderManager.ListLanguage.ForEach(x => { listaLanguageViewModel.Add(new ListLanguageViewModel { IdLanguage = x.IdLanguage, LanguageName = x.Name, Selected = idSelectedlanguage == x.IdLanguage, FlagClass = "flag " + x.FlagClass }); });
            return PartialView(listaLanguageViewModel);
        }

        [HttpPost]
        public ActionResult SetCurrentLanguage(int idLanguage)
        {

            return Json(new { Messages = false }, JsonRequestBehavior.AllowGet);
            //var messagesLenguagesList = MemoryLoaderManager.ListaMessage.Where(x => x.IdLanguage == idLanguage).Select(x => new { IdDictionary = x.IdDictionary, Message = x.Message }).ToList();
            //if (messagesLenguagesList == null) return null;
            //HttpContext.Response.Cookies.Add((new HttpCookie("idLanguage", idLanguage.ToString()) { Expires = DateTime.Now.AddHours(12) }));
            //return Json(new { Messages = messagesLenguagesList }, JsonRequestBehavior.AllowGet);
        }


        #endregion

        #region Exportar


        [HttpGet]
        public ActionResult GetReportePdf()
        {
            try
            {
                var reportStream = TempData["CrystalReportSource"] as Stream;
                return File(reportStream, "application/pdf");

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        [HttpGet]
        public ActionResult GetReporteExcel()
        {
            try
            {
                var reportStream = TempData["CrystalReportSource"] as Stream;
                return File(reportStream, "application/octet-stream", $"Test.xlsx");

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet]
        public FileResult GetArchivoElectronicoPlanilla()
        {
            try
            {
                var reportStream = TempData["ArchivoSource"] as byte[];
                var NombreArchivo = TempData["FileName"] as string;
                return File(reportStream, "text/plain", NombreArchivo);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet]
        public FileResult ExportarArchivo()
        {
            try
            {
                var report = TempData["ArchivoSource"] as byte[];
                var fileName = TempData["FileName"] as string;
                return File(report, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public MemoryStream UnirReportes(List<MemoryStream> ListaReporteStream)
        {

            byte[] bytes;
            using (MemoryStream finalStream = new MemoryStream())
            {
                var copy = new PdfCopyFields(finalStream);

                foreach (MemoryStream ms in ListaReporteStream)
                {
                    ms.Position = 0;
                    copy.AddDocument(new PdfReader(ms));
                    ms.Dispose();
                }
                copy.Close();

                bytes = finalStream.ToArray();
            }
            return new MemoryStream(bytes);
        }

        #endregion



        public List<ListarFeriadosViewModel> GetListFeriados()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var listaferiados = contexto.Feriado.Where(x => x.Estado).Select(AutoMapper.Mapper.Map<ListarFeriadosViewModel>).ToList();
                var hoy = DateTime.Now.Date;
                var feriadosSiguientes = listaferiados.Where(x => x.Fecha.Date <= hoy && x.EsRecurrente).Select(x => new ListarFeriadosViewModel { Id = x.Id, Descripcion = x.Descripcion + " " + (x.Fecha.Year + ((hoy.Year - x.Fecha.Year) == 0 ? 1 : hoy.Year - x.Fecha.Year)), EsRecurrente = x.EsRecurrente, Estado = x.Estado, EsTodoElDia = x.EsTodoElDia, Fecha = x.Fecha.AddYears(((hoy.Year - x.Fecha.Year) == 0 ? 1 : hoy.Year - x.Fecha.Year)), HoraFinal = x.HoraFinal, HoraInicio = x.HoraInicio }).ToList();
                listaferiados.AddRange(feriadosSiguientes);
                return listaferiados;
            }
        }





        public List<SelectListItem> GetListTipoInstitucionesMedicas()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return contexto.TipoInstitucionMedica.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoInstitucionMedica.ToString(), Text = x.Descripcion }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoPresuncionDeRiesgos()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return contexto.TipoPresuncionDeRiesgo.Where(x => x.Estado).Select(x => new SelectListItem { Value = x.Pk_IdTipoPresuncionDeRiesgo.ToString(), Text = x.Descripcion }).ToList();
            }
        }

        public List<SelectListItem> GetListTipoDeLlamadaDeAtencionParaSelect()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return contexto.TiposLlamadosDeAtencion.Where(x => x.EstadoTipoLlamadosDeAtencion).Select(x => new SelectListItem { Value = x.Pk_IdTiposLlamadosDeAtencion.ToString(), Text = x.Descripcion }).ToList();
            }
        }

        public List<SelectListItem> GetListNivelesDeFaltaParaSelect()
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                return contexto.NivelDeGravedad.Where(x => x.EstadoNivelDeGravedad).Select(x => new SelectListItem { Value = x.Pk_IdNivelDeGravedad.ToString(), Text = x.Descripcion }).ToList();
            }
        }


        /// Imagenes

        public byte[] ReSizeImage(Stream stream)
        {
            try
            {
                using (var readerByteArray = new BinaryReader(stream))
                {

                    var image = new WebImage(stream);

                    var widthImage = 500;

                    var heightImage = 500;

                    image.Resize(widthImage, heightImage);

                    return image.GetBytes();
                }

            }
            catch (Exception ex)
            {
                return default(byte[]);
            }

        }


        [HttpGet]
        public FileResult GetImagenEmpleado(int id)
        {
            using (var context = new CoreRecursosHumanosEntities())
            {
                var model = context.Personas.Find(id);
                return File(model.Fotografia ?? new byte[byte.MinValue], "image/gif");
            }
        }



        public async Task<object> EnviarCorreoPlanilla(int IdPlanilla, int IdDetallePlanilla = 0, int IdEmpleado = 0)
        {
            using (var contexto = new CoreRecursosHumanosEntities())
            {
                var _emailTemplateService = new EmailTemplateService();
                var modelCorreo = new SendEmailViewModel();
                var error = new List<string>();

                //var empleado = contexto.Personas.FirstOrDefault(x => x.Pk_IdPersonas == IdEmpleado);
                var confNovanet = GetConfiguracion("Area_IdAreaNovanet").Split(',').Select(x => Convert.ToInt32(x)).ToList();

                var planilla = contexto.Planilla.FirstOrDefault(x => x.Pk_IdPlanilla == IdPlanilla);

                var detalle = new List<DetallePlanilla>();
                //var empleados = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).Select(x => x.Fk_IdPersonas).ToList();
                if (IdDetallePlanilla == 0)
                {
                    detalle = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla).ToList();
                }
                else
                {
                    detalle = planilla.DetallePlanilla.Where(x => x.EstadoDetallePlanilla && x.Pk_IdDetallePlanilla == IdDetallePlanilla).ToList();
                }

                foreach (var detallePlanilla in detalle)
                {

                    var empleado = detallePlanilla.Personas;


                    if (string.IsNullOrEmpty(empleado.CorreoElectronicoLaboral))
                    {
                        error.Add($"El correo al empleado { empleado.Nombre } {empleado.Apellido } no existente. <br/> <br/>");
                        continue;
                    }

                    modelCorreo.DestinationEmail = empleado.CorreoElectronicoLaboral;
                    modelCorreo.Subject = $"Boleta de pago - {empleado.Nombre} {empleado.Apellido}.pdf";


                    var report = new ComprobantePagoPlanillaPorPersonaReport();
                    report.ConfigureDatasource(new { IdPlanilla, IdDetallePlanilla = detallePlanilla.Pk_IdDetallePlanilla });

                    var reporte = report.GetReportStream(ExportFormatType.PortableDocFormat);// reportDocument.ExportToStream(ExportFormatType.PortableDocFormat);



                    modelCorreo.Attachment = new Attachment(reporte, $"Comprobante planilla #{planilla.CorrelativoPlanilla} - {empleado.Nombre} {empleado.Apellido}.pdf");

                    //var memoryStream = new MemoryStream();
                    //reporte.CopyTo(memoryStream);
                    //var reporteHMTL = memoryStream.ToArray();

                    modelCorreo.Body = $"Hola {empleado.Nombre} {empleado.Apellido},  <br/><br/>Adjunto encontrara su boleta de pago correspondiente a {planilla.Descripcion}.<br/><br/>Nota: Favor no responder este correo, cualquier consulta al respecto comunicarse con Recursos Humanos. <br/><br/>Saludos.";
                    try
                    {
                        modelCorreo.IdArea = planilla.IdArea ?? 1;

                        await _emailTemplateService.EnviarPlanilla(modelCorreo);


                    }
                    catch (Exception ex)
                    {
                        error.Add($"Correo: {empleado.CorreoElectronicoLaboral} | Empleado { empleado.Nombre } {empleado.Apellido } | Error: no pudo ser enviado: {ex.Message} <br/> <br/>");
                    }

                }
                if (error.Any())
                {
                    modelCorreo.DestinationEmail = "sistemas@miprestadito.com";
                    modelCorreo.Subject = $"Error de envio comprobante planilla #{planilla.CorrelativoPlanilla}";
                    modelCorreo.Body = "";
                    modelCorreo.Attachment = null;
                    foreach (var e in error)
                    {
                        modelCorreo.Body += e;
                    }

                    await _emailTemplateService.EnviarPlanilla(modelCorreo);
                }



                return new { Estado = true, Mensaje = "Planilla enviada", error };

            }




        }


    }
}