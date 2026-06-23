using BaseTemplate.Classes.Reflection;
using BaseTemplate.DB;
using BaseTemplate.Models.CargoLaboral;
using BaseTemplate.Models.CentrosEducativos;
using BaseTemplate.Models.Idiomas;
using BaseTemplate.Models.NivelEducativo;
using BaseTemplate.Models.Profesiones;
using BaseTemplate.Models.TipoEmpresa;
using BaseTemplate.Models.TipoMotivoRetiro;
using BaseTemplate.Models.TipoParentesco;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{
    [Authorize]
    public class MantenimientosController : BaseController
    {

        #region Nivel Educativo
        [HttpGet]
        public ActionResult CrearNivelEducativo()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CrearNivelEducativoViewModel { });
        }

        [HttpPost]
        public ActionResult CrearNivelEducativo(CrearNivelEducativoViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new NivelEducativo
                    {
                        Descripcion = model.Descripcion,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoNivelEducativo = true,
                    };

                    context.NivelEducativo.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.Pk_IdNivelEducativo, modeldb.Descripcion);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }


        #endregion

        #region Profesion
        [HttpGet]
        public ActionResult CrearProfesion()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CrearProfesionesViewModel { NivelEducativo = new DropdownListSupport(GetListNivelEducativoParaSelect(), "Value", "Text") });
        }

        [HttpPost]
        public ActionResult CrearProfesion(CrearProfesionesViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new Profesiones
                    {
                        Descripcion = model.Descripcion,
                        Fk_IdNivelEducativo = model.NivelEducativo.IdDropdown,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoProfesiones = true,
                    };

                    context.Profesiones.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.Pk_IdProfesiones, modeldb.Descripcion);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        #endregion

        #region Centro Educativo

        [HttpGet]
        public ActionResult CrearCentroEducativo()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CrearCentroEducativoViewModel { IdNivelEducativo = new DropdownListSupport(GetListNivelEducativoParaSelect(), "value", "text") });
        }

        [HttpPost]
        public ActionResult CrearCentroEducativo(CrearCentroEducativoViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new DB.CentroEducativo
                    {
                        Nombre = model.Nombre,
                        Direccion = model.Direccion,
                        Telefono = model.Telefono,
                        Fk_IdNivelEducativo = model.IdNivelEducativo.IdDropdown,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoCentroEducativo = true,
                    };

                    context.CentroEducativo.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.Pk_IdCentroEducativo, modeldb.Nombre);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        #endregion

        #region Idioma
        [HttpGet]
        public ActionResult CrearIdioma()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CrearIdiomaViewModel { });
        }

        [HttpPost]
        public ActionResult CrearIdioma(CrearIdiomaViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new Idiomas
                    {
                        Descripcion = model.Descripcion,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoIdiomas = true,
                    };

                    context.Idiomas.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.Pk_IdIdiomas, modeldb.Descripcion);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        #endregion

        #region Parentesco
        [HttpGet]
        public ActionResult CrearParentesoFamiliar()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CrearTipoParentescoViewModel { });
        }

        [HttpPost]
        public ActionResult CrearParentesoFamiliar(CrearTipoParentescoViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new TipoParentesco
                    {
                        Descripcion = model.Descripcion,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoTipoParentesco = true,

                    };

                    context.TipoParentesco.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.Pk_IdTipoParentesco, modeldb.Descripcion);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }
        #endregion

        #region Tipo Empresa
        [HttpGet]
        public ActionResult CrearTipoEmpresaAntecedentes()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CrearTipoEmpresaViewModel { });
        }

        [HttpPost]
        public ActionResult CrearTipoEmpresaAntecedentes(CrearTipoEmpresaViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new TipoEmpresa
                    {
                        Descripcion = model.Descripcion,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoTipoEmpresa = true,

                    };

                    context.TipoEmpresa.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.Pk_IdTipoEmpresa, modeldb.Descripcion);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        #endregion

        #region Puesto
        [HttpGet]
        public ActionResult CrearPuestoAntecedentes()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CreateCargoLaboralViewModel
            {
                Departamento = new DropdownListSupport(GetListDepartamento(), "idDepartament", "name")
            });
        }

        [HttpPost]
        public ActionResult CrearPuestoAntecedentes(CreateCargoLaboralViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new CargoLaboral
                    {
                        DescripcionCargoLaboral = model.DescripcionCargoLaboral,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        Estado = true,
                        IdDepartamento = model.Departamento.IdDropdown
                    };

                    context.CargoLaboral.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.IdCargoLaboral, modeldb.DescripcionCargoLaboral);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        #endregion

        #region Tipo Motivo
        [HttpGet]
        public ActionResult CrearMotivoAntecedentes()
        {
            return PartialView("../Generic/_ViewPartialCreateForSelect", new CrearTipoMotivoRetiroViewModel { });
        }

        [HttpPost]
        public ActionResult CrearMotivoAntecedentes(CrearTipoMotivoRetiroViewModel model)
        {
            try
            {
                using (var context = new CoreRecursosHumanosEntities())
                {
                    var modeldb = new TipoMotivoRetiro
                    {
                        Descripcion = model.Descripcion,
                        CreadoPor = User.Identity.Name,
                        ModificadoPor = User.Identity.Name,
                        FechaCreacion = DateTime.Now,
                        FechaModificacion = DateTime.Now,
                        EstadoTipoMotivoRetiro = true,

                    };

                    context.TipoMotivoRetiro.Add(modeldb);
                    return MensajeCrearParaSelect(context.SaveChanges() > 0, modeldb.Pk_IdTipoMotivoRetiro, modeldb.Descripcion);
                }
            }
            catch (Exception e)
            {
                return MensajeException(e);
            }
        }

        #endregion

      
    }
}