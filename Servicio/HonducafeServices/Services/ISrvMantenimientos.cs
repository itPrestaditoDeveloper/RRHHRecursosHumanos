using HonducafeServices.Clases.Base;
using HonducafeServices.Clases.Mantenimientos.EstadoCivil;
using HonducafeServices.Clases.Mantenimientos.TipoPlanilla;

using HonducafeServices.Clases.Mantenimientos.TipoGenero;
using HonducafeServices.Clases.Mantenimientos.TipoParentesco;
using HonducafeServices.Clases.Mantenimientos.TipoPersona;
using HonducafeServices.Clases.Mantenimientos.Turno;
using HonducafeServices.Clases.Mantenimientos.TipoContrato;
using HonducafeServices.Clases.Mantenimientos.TipoAccionPersonal;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using HonducafeServices.Clases.Mantenimientos.Profesion;
using HonducafeServices.Clases.Mantenimientos.NivelEducativo;
using HonducafeServices.Clases.Mantenimientos.Idiomas;
using HonducafeServices.Clases.Mantenimientos.Documento;
using HonducafeServices.Clases.Mantenimientos.Biometrico;
using HonducafeServices.Clases.Mantenimientos.TipoEmpresa;
using HonducafeServices.Clases.Mantenimientos.ConfiguracionHorasExtras;
using HonducafeServices.Clases.Mantenimientos.Deducciones;
using HonducafeServices.Clases.Mantenimientos.Ingresos;
using HonducafeServices.Clases.Mantenimientos.TipoMotivoRetiro;
using HonducafeServices.Clases.Mantenimientos.Nacionalidad;

namespace HonducafeServices.Services
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ISrvMantenimientos" in both code and config file together.
    [ServiceContract]
    public interface ISrvMantenimientos
    {
        [OperationContract]
        void DoWork();

        [OperationContract]
        CrearEstadoCivilResponse CrearEstadoCivil(CrearEstadoCivilWs estadoCivil);
        [OperationContract]
        List<ListarEstadoCivilWs> GetListaEstadoCivil();
        [OperationContract]
        CambiarEstadoEstadoCivilWs CambiarEstadoEstadoCivilByIdEstadoCivil(int idEstadoCivil);
        [OperationContract]
        EditarEstadoCivilResponse EditarEstadoCivil(EditarEstadoCivilWs estadoCivil);
        [OperationContract]
        ListarEstadoCivilWs GetEstadoCivilById(int id);
        //Contract Tipo Genero
        [OperationContract]
        CrearTipoGeneroResponse CrearTipoGenero(CrearTipoGeneroWs tipoGenero);
        [OperationContract]
        List<ListTipoGeneroWs> GetListaTipoGenero();
        [OperationContract]
        CambiarEstadoTipoGeneroWs CambiarEstadoTipoGeneroByIdTipoGenero(int idTipoGenero);
        [OperationContract]
        EditTipoGeneroResponse EditarTipoGenero(EditTipoGeneroWs estadoCivil);
        [OperationContract]
        ListTipoGeneroWs GetTipoGeneroById(int id);
        //Contract Turnos
        [OperationContract]
        CrearTurnoResponse CrearTurno(CrearTurnoWs turno);
        [OperationContract]
        List<ListarTurnoWs> GetListaTurno();
        [OperationContract]
        CambiarEstadoTurnoWs CambiarEstadoTurnoById(int idTurno);
        [OperationContract]
        EditarTurnoResponse EditarTurno(EditarTurnoWs turno);
        [OperationContract]
        ListarTurnoWs GetTurnoById(int id);
        //Contract TipoParentes
        [OperationContract]
        CreaTipoParentescoResponse CrearTipoParentesco(CrearTipoParentescoWs tipoParentesco);
        [OperationContract]
        List<ListTipoParentescoWs> GetListaTipoParentesco();
        [OperationContract]
        CambiarEstadoTipoParentescoWs CambiarEstadoTipoParentescoById(int idTipoParentesco);
        [OperationContract]
        EditTipoParentescoResponse EditarTipoParentesco(EditTipoParentescoWs tipoParentesco);
        [OperationContract]
        ListTipoParentescoWs GetTipoParentescoById(int id);
        //Contrat tipo persona
        [OperationContract]
        CrearTipoPersonaResponse CrearTipoPersona(CrearTipoPersonaWs tipoPersona);
        [OperationContract]
        List<ListarTipoPersonaWs> GetListaTipoPersona();
        [OperationContract]
        CambiarEstadoTipoPersonaWs CambiarEstadoTipoPersonaById(int idTipoPErsona);
        [OperationContract]
        EditarTipoPersonaResponse EditarTipoPersona(EditarTipoPersonaWs tipoPersona);
        [OperationContract]
        ListarTipoPersonaWs GetTipoPersonaById(int id);
        //contract tipo planilla
        [OperationContract]
        CrearTipoPlanillaResponse CrearTipoPlanilla(CrearTipoPlanillaWs tipoPlanilla);
        [OperationContract]
        List<ListarTipoPlanillaWs> GetListaTipoPlanilla();
        [OperationContract]
        CambiarEstadoTipoPlanillaWs CambiarEstadoTipoPlanillaById(int idTipoPlanilla);
        [OperationContract]
        EditarTipoPlanillaResponse EditarTipoPlanilla(EditarTipoPlanillaWs tipoPlanilla);
        [OperationContract]
        ListarTipoPlanillaWs GetTipoPlanillaById(int id);
        //contract tipo Contrato
        [OperationContract]
        CrearTipoContratoResponse CrearTipoContrato(CrearTipoContratoWs tipoContrato);
        [OperationContract]
        List<ListarTipoContratoWs> GetListaTipoContrato();
        [OperationContract]
        CambioEstadoTipoContratoWs CambiarEstadoTipoContratoById(int idTipoContrato);
        [OperationContract]
        EditarTipoContratoResponse EditarTipoContrato(EditarTipoContratoWs tipoContrato);
        [OperationContract]
        ListarTipoContratoWs GetTipoContratoById(int id);
        //contract tipo accion personal
        [OperationContract]
        CrearTipoAccionPersonalResponse CrearTipoAccionPersonal(CrearTipoAccionPersonalWs tipoAccionPersonal);
        [OperationContract]
        List<ListarTipoAccionPersonalWs> GetListaAccionPersonal();
        [OperationContract]
        CambioEstadoTipoAccionPersonalWs CambiarEstadoTipoAccionPersonalById(int idTipoAccionPersonal);
        [OperationContract]
        EditarTipoAccionPersonalResponse EditarTipoAccionPersonal(EditarTipoAccionPersonalWs tipoAccionPersonal);
        [OperationContract]
        ListarTipoAccionPersonalWs GetTipoAccionPersonalById(int id);
        //contract profesiones
        [OperationContract]
        CrearProfesionResponse CrearProfesion(CrearProfesionWs tipoProfesion);
        [OperationContract]
        List<ListarProfesionWs> GetListaProfesion();
        [OperationContract]
        CambiarEstadoProfesionWs CambiarEstadoProfesionById(int idProfesion);
        [OperationContract]
        EditarProfesionResponse EditarProfesion(EditarProfesionWs tipoProfesion);
        [OperationContract]
        ListarProfesionWs GetTipoProfesionById(int id);
        //contract nivel educativo
        [OperationContract]
        CrearNivelEducativoResponse CrearNivelEducativo(CrearNivelEducativoWs tipoNivelEducativo);
        [OperationContract]
        List<ListarNivelEducativoWs> GetListaNivelEducativo();
        [OperationContract]
        CambiarEstadoNivelEducativoWs CambiarEstadoNivelEducativoById(int idNivelEducativo);
        [OperationContract]
        EditarNivelEducativoResponse EditarNivelEducativo(EditarNivelEducativoWs tipoNivelEducativo);
        [OperationContract]
        ListarNivelEducativoWs GetNivelEducativoById(int id);
        //contract idiomas
        [OperationContract]
        CrearIdiomaResponse CrearIdioma(CrearIdiomaWs tipoIdioma);
        [OperationContract]
        List<ListarIdiomaWs> GetListaIdioma();
        [OperationContract]
        CambiarEstadoIdiomaWs CambiarEstadoIdiomaById(int idIdioma);
        [OperationContract]
        EditarIdiomaResponse EditarIdioma(EditarIdiomaWs tipoIdioma);
        [OperationContract]
        ListarIdiomaWs GetIdiomaById(int id);
        //contract Documento
        [OperationContract]
        CrearDocumentoResponse CrearDocumento(CrearDocumentoWs document);
        [OperationContract]
        List<ListarDocumentoWs> GetListaDocumento();
        [OperationContract]
        CambiarEstadoDocumentoWs CambiarEstadoDocumentoById(int idDocumento);
        [OperationContract]
        EditarDocumentoResponse EditarDocumento(EditarDocumentoWs document);
        [OperationContract]
        ListarDocumentoWs GetDocumentoById(int id);
        //contract Biometrico
        [OperationContract]
        CrearBiometricoResponse CrearBiometrico(CrearBiometricoWs biometric);
        [OperationContract]
        List<ListarBiometricoWs> GetListaBiometricos();
        [OperationContract]
        CambiarEstadoBiometricoWs CambiarEstadoBiometricoById(int idBiometrico);
        [OperationContract]
        EditarBiometricoResponse EditarBiometrico(EditarBiometricoWs biometric);
        [OperationContract]
        ListarBiometricoWs GetBiometricoById(int id);
        //contract Tipo empresa
        [OperationContract]
        CrearTipoEmpresaResponse CrearTipoEmpresa(CrearTipoEmpresaWs tipoEmpresa);
        [OperationContract]
        List<ListarTipoEmpresaWs> GetListaTipoEmpresa();
        [OperationContract]
        CambiarEstadoTipoEmpresaWs CambiarEstadoTipoEmpresaById(int idTipoEmpresa);
        [OperationContract]
        EditarTipoPersonaResponse EditarTipoEmpresa(EditarTipoEmpresaWs tipoEmpresa);
        [OperationContract]
        ListarTipoEmpresaWs GetTipoEmpresaById(int id);
        //contract ConfiguracionHorasExtras
        [OperationContract]
        CrearConfiguracionHorasExtrasResponse CrearConfiguracionHorasExtras(CrearConfiguracionHorasExtrasWs confHoraExtra);
        [OperationContract]
        List<ListarConfiguracionHorasExtrasWs> GetListConfiguracionHorasExtras();
        [OperationContract]
        CambiarEstadoConfiguracionHorasExtrasWs CambiarEstadoConfiguracionHorasExtras(int IdConfHorasExtras);
        [OperationContract]
        EditarConfiguracionHorasExtrasResponse EditarConfHorasExtras(EditarConfirguracionHorasExtrasWs confHoraExtra);
        [OperationContract]
        ListarConfiguracionHorasExtrasWs GetConfiguracionHorasExtrasById(int id);
        //contract Deducciones
        [OperationContract]
        CrearDeduccionesResponse CrearDeducciones(CrearDeduccionesWs deduccion);
        [OperationContract]
        List<ListarDeduccionesWs> GetListDeducciones();
        [OperationContract]
        CambiarEstadoDeduccionesWs CambiarEstadoDeducciones(int idDeduccion);
        [OperationContract]
        EditarDeduccionesResponse EditarDeducciones(EditarDeduccionesWs deduccion);



        //contract Ingresos
        [OperationContract]
        CrearIngresosResponse CrearIngresos(CrearIngresosWs model);
        [OperationContract]
        List<ListarIngresosWs> GetListIngresos();
        [OperationContract]
        List<ListarDetalleIngresosWs> GetListDetalleIngresosByIdIngreso(int id);
        [OperationContract]
        CambiarEstadoIngresosWs CambiarEstadoIngresos(int idIngresos);
        [OperationContract]
        CambiarEstadoIngresosWs CambiarEstadoDetalleIngresos(int idDetalleIngresos);
        [OperationContract]
        EditarIngresosResponse EditarIngresos(EditarIngresosWs model);
        [OperationContract]
        EditarIngresosWs GetEditIngresos(int id);
        [OperationContract]
        List<EditarDetalleIngresosWs> GetDetalleIngresosById(int id);


        //contract TipoMotivoRetiro
        [OperationContract]
        CrearTipoMotivoRetiroResponse CrearTipoMotivoRetiro(CrearTipoMotivoRetiroWs tipoMotivoRetiro);
        [OperationContract]
        List<ListarTipoMotivoRetiroWs> GetListaTipoMotivoRetiro();
        [OperationContract]
        CambiarEstadoTipoMotivoRetiroWs CambiarEstadoTipoMotivoRetiro(int iDtipoMotivoRetiro);
        [OperationContract]
        EditarTipoMotivoRetiroResponse EditarTipoMotivoRetiro(EditarTipoMotivoRetiroWs tipoMotivoRetiro);
        [OperationContract]
        ListarTipoMotivoRetiroWs GetTipoMotivoRetiroById(int id);

        [OperationContract]
        List<ListarDetalleDeduccionesWs> GetListDetalleDeduccionesByIdDeduccion(int id);

        [OperationContract]
        List<EditarDetalleDeduccionWs> GetDetalleDeduccionById(int id);

        [OperationContract]
        EditarDeduccionesWs GetEditDeduccion(int id);

        [OperationContract]
        CambiarEstadoDeduccionesWs CambiarEstadoDetalleDeducciones(int idDetalleDeduccion);


        [OperationContract]
        List<ListarNacionalidadWs> GetNacionalidades();
        [OperationContract]
        ResponseMessageWs CrearNacionalidad(CrearNacionalidadWs model);
        [OperationContract]
        EditarNacionalidadWs GetEditNacionalidadById(int idNacionalidad);
        [OperationContract]
        ResponseMessageWs EditNacionalidad(EditarNacionalidadWs model);
        [OperationContract]
        ResponseMessageWs CambiarEstadoNacionalidadById(int idNacionalidad);

        [OperationContract]
       ListarNacionalidadWs GetNacionalidad(int id);
    }
}
