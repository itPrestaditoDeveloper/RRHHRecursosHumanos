using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using HonducafeServices.Clases.Basculas;
using HonducafeServices.Clases.DropDownList;
using HonducafeServices.Clases.RecursosHumanos.Personas;
using HonducafeServices.Clases.Base;
using HonducafeServices.Clases.Mantenimientos.Deducciones;
using HonducafeServices.Clases.Mantenimientos.Ingresos;
using HonducafeServices.Clases.Mantenimientos.Profesion;

namespace HonducafeServices.Services
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ISrvRecursosHumanos" in both code and config file together.
    [ServiceContract]
    public interface ISrvRecursosHumanos
    {
        [OperationContract]
        string TestService();



        #region DropDownList

       
        [OperationContract]
        List<DropDownListTipoPersonaWs> GetDropDownListBiometrico();
        [OperationContract]
        List<DropDownListTipoPersonaWs> GetDropDownListTipoPersona();
        [OperationContract]
        List<DropDownListEstadoCivilWs> GetDropDownListEstadoCivil();
        [OperationContract]
        List<DropDownListNivelEducativoWs> GetDropDownListNivelEducativo();
        [OperationContract]
        List<DropDownListParentescoWs> GetDropDownListParentesco();

        [OperationContract]
        List<DropDownListPersonasWs> GetDropDownListPersonas();
        [OperationContract]
        List<DropDownListProfesionesWs> GetDropDownListProfesiones();
        [OperationContract]
        List<DropDownListPuestoWs> GetDropDownListPuestos();
        [OperationContract]
        List<DropDownListTipoEmpresa> GetDropDownListTipoEmpresa();

        [OperationContract]
        List<DropDownListMotivosRetiroWs> GetDropDownListTipoMotivoRetiro();

        [OperationContract]
        List<DropDownListTipoGeneroWs> GetDropDownListTipoGenero();

        [OperationContract]
        List<DropDownListNacionalidadWs> GetDropDownListNacionalidad();

        [OperationContract]
        List<DropDownListTurnosWs> GetDropDownListTurnos();

        [OperationContract]
        List<DropDownListTipoContratosWs> GetDropDownListTipoContrato();

        [OperationContract]
        List<DropDownListTipoPlanillaWs> GetDropDownListTipoPlanilla();

        [OperationContract]
        List<DropDownListTipoPlanillaWs> GetDropDownListCentroEducativo();

        [OperationContract]
        List<DropDownListAreaPuestoWs> GetDropDownListAreaPuesto();

        [OperationContract]
        List<DropDownListEmpresasWs> GetDropDownListEmpresas();
        #endregion

        #region Deducciones
        [OperationContract]
        List<ListarDeduccionesWs> GetDeducciones();

        #endregion

        #region Ingresos
        [OperationContract]
        List<ListarIngresosWs> GetIngresos();

        #endregion

        #region Referencias
        [OperationContract]
        List<ReferenciaPorPersonaWs> GetReferenciasByIdPersona(int id);

        [OperationContract]
        ResponseMessageWs CambiarEstadoReferenciasById(int id);

        #endregion

        #region Conocidos
        [OperationContract]
        List<ParientesPorPersonaWs> GetParientesByIdPersona(int id);

        [OperationContract]
        ResponseMessageWs CambiarEstadoParientesById(int id);

        #endregion

        #region Antecedentes
        [OperationContract]
        List<AntecedentesPorPersonaWs> GetAntecedentesByIdPersona(int id);

        [OperationContract]
        ResponseMessageWs CambiarEstadoAntecedentesById(int id);

        #endregion

        #region Familiares
        [OperationContract]
        List<FamiliaresPorPersonaWs> GetFamiliaresByIdPersona(int id);

        [OperationContract]
        ResponseMessageWs CambiarEstadoFamiliaresById(int id);

        #endregion

        #region Niveles Educativo
        [OperationContract]
        List<NivelEducativoPorPersonaWs> GetNivelesEducativosByIdPersona(int id);

        [OperationContract]
        ResponseMessageWs CambiarEstadoNivelEducativoById(int id);

        #endregion

        #region Documentos
        [OperationContract]
        List<DocumentosPorPersonaWs> GetDocumentos();
        #endregion
        #region Profesiones
        [OperationContract]
        List<ListarProfesionWs> GetProfesionesByIdNivelEducativo(int idNivelEducativo);
        #endregion
        #region Personas
        [OperationContract]
        List<ListarPersonaWs> GetListaPersona();

        [OperationContract]
        List<ListarPersonaWs> GetListaCandidatos();

        [OperationContract]
        ResponseMessageWs CrearPersona(CrearPersonaWs model);

        [OperationContract]
        List<ListaDeduccionesPorPersonaWs> GetDeduccionByIdPersona(int id);

        [OperationContract]
        DetallePersonaWs GetDetallePersonaById(int id);

        [OperationContract]
        ResponseMessageWs DeshabilitarDeduccionAPersonaById(AccionesDeEstadoPersonasWs model);

        [OperationContract]
        ResponseMessageWs AddDeduccionAPersona(int idPersona, DeduccionesPorPersonaWs model);

        [OperationContract]
        EditarPersonaWs GetEditPersona(int idPersona);

        [OperationContract]
        ResponseMessageWs EditarPersona(EditarPersonaWs model);

        [OperationContract]
        DetalleCompuestoWs GetDetalleCompuestoPersonaById(int id);

        [OperationContract]
        GetInfoPersonasWs GetInfoPersona(int idPersona);

        [OperationContract]
        ResponseMessageWs CambiarEstatusCandidato(CambiarEstatusRecursoWs modelo);

        [OperationContract]
        ResponseMessageWs EditarPersonaContratada(EditarPersonaWs model);
        #endregion

        #region EditarNivelEducativo
        [OperationContract]
        ResponseMessageWs EditarNivelEducativoById(NivelEducativoPorPersonaWs model);
        #endregion
    }
}
